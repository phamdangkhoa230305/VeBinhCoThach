"""Render licensed public trajectory datasets into the game's PNG contract."""
import argparse
import hashlib
import json
import random
import re
from collections import Counter, defaultdict
from pathlib import Path, PurePosixPath
from zipfile import ZipFile

import numpy as np
from PIL import Image, ImageDraw

LABELS = ('meteor', 'wind', 'barrier', 'invalid')
SOURCES = {
    'culm': ('Complex Upper-Limb Movements v1.0.0, Miranda et al., PhysioNet',
             'https://doi.org/10.13026/C24T0M', 'ODC-BY-1.0'),
    '3cent': ('3cent-dataset, Davide Spano and the authors of the 3-cent recognition method',
              'https://github.com/davidespano/3cent-dataset', 'MIT'),
    'quickdraw': ('Quick, Draw! Dataset, Google, Inc.',
                  'https://github.com/googlecreativelab/quickdraw-dataset', 'CC-BY-4.0'),
}
CLASSIC = {'triangle': 'meteor', 'spiral': 'wind', 'circle': 'barrier'}
NEGATIVE = {'culm': {'flower', 'supermegacloud', 'unplanned'},
            '3cent': {'pigtail', 'zig-zag', 'rectangle', 'star', 'check', 'v', 'x'}}
ARCHIVES = {'culm': 'culm-csvFiles.zip.tmp', '3cent': '3cent.zip.tmp'}


def render(strokes):
    all_points = np.concatenate(strokes)
    center = (all_points.min(axis=0) + all_points.max(axis=0)) / 2
    span = np.ptp(all_points, axis=0).max()
    if not np.isfinite(all_points).all() or span <= 0:
        raise ValueError('Empty or invalid stroke')
    image = Image.new('L', (256, 256), 255)
    draw = ImageDraw.Draw(image)
    for stroke in strokes:
        vertices = [tuple(point) for point in (stroke - center) * (217 / span) + 128]
        if len(vertices) >= 2:
            draw.line(vertices, fill=0, width=5, joint='curve')
        for x, y in (vertices[0], vertices[-1]):
            draw.ellipse((x-2, y-2, x+2, y+2), fill=0)
    return image


def trim_lifts(xyz):
    """Limit a planar recording to its longest contiguous segment near the surface."""
    height = xyz[:, 2]
    distance = np.abs(height - np.median(height))
    if np.quantile(distance, .75) > .008:
        return xyz
    keep = distance < max(.004, np.quantile(distance, .75) * 2)
    edges = np.flatnonzero(np.diff(np.r_[False, keep, False]))
    if not len(edges):
        return xyz
    start, end = max(zip(edges[::2], edges[1::2]), key=lambda run: run[1]-run[0])
    return xyz[start:end] if end - start >= .65 * len(xyz) else xyz


def trajectories(cache, source):
    with ZipFile(cache / ARCHIVES[source]) as archive:
        for member in sorted(archive.namelist()):
            path = PurePosixPath(member)
            if path.suffix != '.csv' or '__MACOSX' in member:
                continue
            shape = re.sub(r'\d+$', '', path.stem).lower()
            label = CLASSIC.get(shape)
            if not label and shape not in NEGATIVE[source]:
                continue
            lines = archive.read(member).decode('utf-8-sig').splitlines()
            if source == 'culm':
                xyz = np.array([[float(n) for n in line.split(';')[1:4]] for line in lines[1:] if line.strip()])
                xyz = trim_lifts(xyz)
            else:
                xyz = np.array([[float(n) for n in line.split()[:3]] for line in lines if line.strip()])
            if len(xyz) < 8 or not np.isfinite(xyz).all():
                continue
            xy = xyz[:, :2] * [1, -1]
            span = np.ptp(xy, axis=0)
            if label and (span.max() <= 0 or span.min()/span.max() < .28):
                continue
            yield path.parent.name, label or 'invalid', member, [xy], {'sourceShape': shape}


def spiral_score(points):
    """Select an independent shell stroke, never convert a whole snail to Wind."""
    if len(points) < 11:
        return 0.0
    lengths = np.r_[0, np.cumsum(np.linalg.norm(np.diff(points, axis=0), axis=1))]
    span = np.ptp(points, axis=0).max()
    if span < 35 or lengths[-1] < 2.2 * span:
        return 0.0
    steps = np.linspace(0, lengths[-1], 72)
    dense = np.column_stack([np.interp(steps, lengths, points[:, axis]) for axis in range(2)])
    best = 0.0
    for stroke in (dense, dense[::-1]):
        for offset_x in (-.10, 0, .10):
            for offset_y in (-.10, 0, .10):
                center = stroke[-1] + span * np.array([offset_x, offset_y])
                path = stroke - center
                radius = np.linalg.norm(path, axis=1)
                angle = np.unwrap(np.arctan2(path[:, 1], path[:, 0]))
                changes = np.diff(angle[:-4])
                total = abs(changes.sum())
                consistency = total / max(np.abs(changes).sum(), .001)
                correlation = np.corrcoef(np.arange(len(radius)), radius)[0, 1]
                if total > 6.9 and consistency > .89 and correlation < -.77 and np.mean(radius[-8:]) < .56 * np.mean(radius[:8]):
                    best = max(best, min(total / (2*np.pi), 2.6) * consistency * -correlation)
    return best


def quickdraw_records(cache, category):
    path = cache / f'quickdraw-{category}.partial.ndjson'
    data = path.read_bytes()
    if not data.endswith(b'\n'):
        data = data.rsplit(b'\n', 1)[0]
    for line in data.splitlines():
        row = json.loads(line)
        if row.get('word') != category or not row.get('recognized'):
            continue
        strokes = [np.array(stroke, dtype=float).T for stroke in row['drawing'] if len(stroke[0]) >= 2]
        if strokes and np.ptp(np.concatenate(strokes), axis=0).max() >= 35:
            yield str(row['key_id']), strokes


def quickdraw(cache):
    rng = random.Random(19)
    for category in ('circle', 'triangle', 'square', 'squiggle', 'star', 'zigzag'):
        samples = list(quickdraw_records(cache, category))
        rng.shuffle(samples)
        limit = 72 if category in CLASSIC else 18
        for key, strokes in samples[:limit]:
            yield 'unattributed', CLASSIC.get(category, 'invalid'), key, strokes, {'sourceShape': category}

    candidates = []
    for key, strokes in quickdraw_records(cache, 'snail'):
        if len(strokes) < 2:
            continue
        index, best = max(enumerate(strokes), key=lambda item: spiral_score(item[1]))
        score = spiral_score(best)
        if score > 0:
            candidates.append((score, key, index, best))
    for score, key, index, stroke in sorted(candidates, reverse=True)[:72]:
        yield 'unattributed', 'wind', key, [stroke], {'sourceShape': 'snail', 'extractedStrokeIndex': index, 'qualityScore': round(score, 4)}


def provenance(cache):
    paths = [cache/name for name in ARCHIVES.values()] + sorted(cache.glob('quickdraw-*.partial.ndjson'))
    files = []
    for path in paths:
        if path.name == ARCHIVES['culm']:
            url = 'https://physionet.org/files/culm/1.0.0/csvFiles.zip'
        elif path.name == ARCHIVES['3cent']:
            url = 'https://codeload.github.com/davidespano/3cent-dataset/zip/refs/heads/master'
        else:
            category = path.name.removeprefix('quickdraw-').removesuffix('.partial.ndjson')
            url = f'https://storage.googleapis.com/quickdraw_dataset/full/simplified/{category}.ndjson'
        files.append({'file': path.name, 'url': url, 'bytes': path.stat().st_size,
                      'sha256': hashlib.sha256(path.read_bytes()).hexdigest()})
    return {'sources': SOURCES, 'downloads': files, 'quickdrawWriterIdsAvailable': False,
            'transforms': 'XY projection of recorded motion, optional CULM pen-lift trim, render dark strokes on white. For Quick, Draw! snail, retain only a separately drawn spiral stroke.',
            'syntheticSamples': False, 'androidSamples': False}


def sheet(output, rows):
    wind = [row for row in rows if row['source'] == 'quickdraw' and row['label'] == 'wind']
    if not wind:
        raise ValueError('No Quick, Draw! spiral strokes survived screening')
    page = Image.new('RGB', (900, ((len(wind)+9)//10)*100), '#e1e8e6')
    draw = ImageDraw.Draw(page)
    for index, row in enumerate(wind):
        x, y = (index%10)*90, (index//10)*100
        with Image.open(output / row['path']) as source:
            page.paste(source.resize((80,80)), (x+5,y+3))
        draw.text((x+8,y+82), str(index+1), fill='black')
    page.save(output/'quickdraw-spirals-review.png')


def write_splits(output, rows):
    """Reserve participants from each trajectory source and keep anonymous drawings in train."""
    assignments = {'train': {'quickdraw-unattributed'}, 'validation': set(), 'test': set()}
    rng = random.Random(42)
    for source in ('culm', '3cent'):
        subjects = sorted({row['group'] for row in rows if row['source'] == source})
        rng.shuffle(subjects)
        reserved = max(2, round(len(subjects)*.20))
        assignments['test'].update(subjects[:reserved])
        assignments['validation'].update(subjects[reserved:2*reserved])
        assignments['train'].update(subjects[2*reserved:])
    target = output/'splits'
    target.mkdir(exist_ok=True)
    seen = {}
    result = {}
    for name, subjects in assignments.items():
        data = []
        for row in rows:
            if row['group'] not in subjects:
                continue
            digest = hashlib.sha256((output/row['path']).read_bytes()).hexdigest()
            previous = seen.setdefault(digest, name)
            if previous != name:
                raise ValueError('Identical PNG in separate splits: ' + row['path'])
            data.append({**row, 'path': 'ml/data/' + row['path']})
        counts = Counter(row['label'] for row in data)
        if set(counts) != set(LABELS):
            raise ValueError('Missing labels in ' + name)
        (target/(name+'.json')).write_text(json.dumps(data, indent=2)+'\n', encoding='utf-8')
        result[name] = {'groups': sorted(subjects), 'size': len(data), 'labels': counts,
                        'sources': Counter(row['source'] for row in data)}
    (target/'split-info.json').write_text(json.dumps(result, indent=2)+'\n', encoding='utf-8')
    return result


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--cache', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    parser.add_argument('--split-only', action='store_true', help='Split an existing import after visually reviewing it')
    parser.add_argument('--exclude-spiral', type=int, action='append', default=[], help='Exclude a numbered Quick, Draw! sample from the contact sheet')
    args = parser.parse_args()
    output = args.output.resolve()
    if args.split_only:
        report = json.loads((output/'source-manifest.json').read_text(encoding='utf-8'))
        wind = [row for row in report['samples'] if row['source'] == 'quickdraw' and row['label'] == 'wind']
        excluded = {wind[i-1]['path'] for i in args.exclude_spiral if 1 <= i <= len(wind)}
        rows = [row for row in report['samples'] if row['path'] not in excluded]
        report['excludedDuringVisualReview'] = sorted(excluded)
        included = defaultdict(Counter)
        for row in rows:
            included[row['source']][row['label']] += 1
        report['includedCounts'] = included
        splits = write_splits(output, rows)
        report['splitInfo'] = splits
        (output/'source-manifest.json').write_text(json.dumps(report, ensure_ascii=False, indent=2)+'\n', encoding='utf-8')
        print(json.dumps(splits))
        return
    rows = []
    for source in SOURCES:
        iterator = quickdraw(args.cache) if source == 'quickdraw' else trajectories(args.cache, source)
        for subject, label, reference, strokes, detail in iterator:
            stem = hashlib.sha256((source + ':' + reference).encode()).hexdigest()[:18]
            path = Path('raw') / (source + '-' + subject) / 'public-v1' / label / (stem+'.png')
            destination = output / path
            destination.parent.mkdir(parents=True, exist_ok=True)
            render(strokes).save(destination)
            rows.append({'path': path.as_posix(), 'source': source, 'group': source + '-' + subject,
                         'label': label, 'reference': reference, **detail})
    if len({row['path'] for row in rows}) != len(rows):
        raise ValueError('Duplicate sample IDs')
    totals = defaultdict(Counter)
    for row in rows:
        totals[row['source']][row['label']] += 1
    report = provenance(args.cache)
    report.update(counts=totals, samples=rows)
    (output/'source-manifest.json').write_text(json.dumps(report, ensure_ascii=False, indent=2)+'\n', encoding='utf-8')
    sheet(output, rows)
    print(json.dumps(totals))


if __name__ == '__main__':
    main()
