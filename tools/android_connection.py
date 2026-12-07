"""Maintain this project's USB reverse mapping for one explicitly registered phone."""
import argparse
import json
import os
import re
import subprocess
import time
from datetime import datetime, timezone
from pathlib import Path

PORT = 'tcp:18801'


def ensure_reverse(adb, serial, run=subprocess.run):
    """Touch only this serial/port; preserve all unrelated ADB connections."""
    if not re.fullmatch(r'[A-Za-z0-9_-]{1,64}', serial):
        raise ValueError('Invalid Android serial.')

    def command(*args):
        return run([str(adb), '-s', serial, *args], capture_output=True,
                   text=True, encoding='utf-8', errors='replace', timeout=10)

    def mapped(value):
        return any(line.split()[-2:] == [PORT, PORT] for line in value.splitlines())

    state = command('get-state')
    if state.returncode or state.stdout.strip() != 'device':
        return {'mappingReady': False, 'repaired': False, 'reason': 'device-unavailable'}
    current = command('reverse', '--list')
    if current.returncode:
        return {'mappingReady': False, 'repaired': False, 'reason': 'cannot-read-mapping'}
    if mapped(current.stdout):
        return {'mappingReady': True, 'repaired': False, 'reason': None}
    repair = command('reverse', PORT, PORT)
    if repair.returncode:
        return {'mappingReady': False, 'repaired': False, 'reason': 'cannot-create-mapping'}
    verified = command('reverse', '--list')
    ready = verified.returncode == 0 and mapped(verified.stdout)
    return {'mappingReady': ready, 'repaired': ready,
            'reason': None if ready else 'mapping-not-confirmed'}


def main():
    parser = argparse.ArgumentParser()
    parser.add_argument('--serial', required=True)
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument('--watch', action='store_true')
    mode.add_argument('--stop', action='store_true')
    args = parser.parse_args()
    if not re.fullmatch(r'[A-Za-z0-9_-]{1,64}', args.serial):
        parser.error('Invalid Android serial.')
    root = Path(__file__).resolve().parents[1]
    version = (root/'Unity/VeBinhCoThach/ProjectSettings/ProjectVersion.txt').read_text().splitlines()[0].split(':', 1)[1].strip()
    adb = Path('C:/Program Files/Unity/Hub/Editor')/version/'Editor/Data/PlaybackEngines/AndroidPlayer/SDK/platform-tools/adb.exe'
    directory = root/'.cache/android'
    directory.mkdir(parents=True, exist_ok=True)
    status_path = directory/('gesture-connection-'+args.serial+'.json')
    stop_path = directory/('gesture-connection-'+args.serial+'.stop')
    if args.stop:
        stop_path.write_text('stop', encoding='utf-8')
        return 0
    repairs = 0
    lock = None
    if args.watch:
        # File locking is process-local coordination; no startup task or global settings.
        import msvcrt
        lock = (directory/('gesture-connection-'+args.serial+'.lock')).open('a+b')
        lock.seek(0, 2)
        if not lock.tell():
            lock.write(b'0'); lock.flush()
        lock.seek(0)
        try:
            msvcrt.locking(lock.fileno(), msvcrt.LK_NBLCK, 1)
        except OSError:
            lock.close()
            return 0
        stop_path.unlink(missing_ok=True)
    try:
        while True:
            if args.watch and stop_path.exists():
                stop_path.unlink(missing_ok=True)
                return 0
            try:
                state = ensure_reverse(adb, args.serial)
            except (OSError, subprocess.TimeoutExpired) as error:
                state = {'mappingReady': False, 'repaired': False, 'reason': type(error).__name__}
            repairs += int(state['repaired'])
            record = {**state, 'serial': args.serial, 'port': 18801, 'pid': os.getpid(),
                      'repairCount': repairs, 'updatedAt': datetime.now(timezone.utc).isoformat(),
                      'scope': 'USB mapping only; service readiness/inference are checked separately.'}
            temporary = status_path.with_suffix('.tmp')
            temporary.write_text(json.dumps(record, indent=2), encoding='utf-8')
            temporary.replace(status_path)
            if not args.watch:
                print(json.dumps(record))
                return 0 if state['mappingReady'] else 1
            time.sleep(3)
    finally:
        if lock is not None:
            lock.close()


if __name__ == '__main__':
    raise SystemExit(main())
