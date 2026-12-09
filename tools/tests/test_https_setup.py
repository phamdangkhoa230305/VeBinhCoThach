"""HTTPS setup guards: no downgrade, credential URLs or premature catalog edits."""
from pathlib import Path
import sys

import pytest

TOOLS = Path(__file__).resolve().parents[1]
sys.path.insert(0, str(TOOLS))
import check_https_backend as hosted
from configure_https_endpoint import configured_catalog


@pytest.mark.parametrize('url', [
    'http://example.com', 'http://127.0.0.1:18801', 'file:///private/key',
    'https://user:password@example.com', 'https://example.com?token=secret',
    'https://example.com#fragment', 'https://example.com:wrong',
    'https://example.com\\other', 'https://example.com\n', '',
])
def test_hosted_url_rejects_insecure_or_embedded_credentials(url):
    with pytest.raises(hosted.EndpointError):
        hosted.endpoint_url(url)


def test_local_http_is_only_an_explicit_test_exception():
    assert hosted.endpoint_url('http://127.0.0.1:18803/', True) == 'http://127.0.0.1:18803'
    with pytest.raises(hosted.EndpointError):
        hosted.endpoint_url('http://192.168.1.1:18801', True)


def test_wrong_model_cannot_authorize_endpoint_change(monkeypatch):
    responses = iter([{'modelReady': True, 'modelVersion': 'old-model', 'labels': hosted.LABELS,
                       'confidenceThreshold': .55}, {'status': 'ready'}])
    monkeypatch.setattr(hosted, 'request_json', lambda *a, **k: next(responses))
    with pytest.raises(hosted.EndpointError, match='approved real model'):
        hosted.check_contract('https://service.example', wait_seconds=0)


def test_sleeping_host_html_does_not_count_as_ready(monkeypatch):
    def starting(*a, **k):
        raise hosted.EndpointError('Host still starting')
    monkeypatch.setattr(hosted, 'request_json', starting)
    with pytest.raises(hosted.EndpointError, match='starting'):
        hosted.check_contract('https://service.example', wait_seconds=0)


def test_catalog_switch_preserves_model_threshold_and_asset_references():
    original = ('  _units: [{fileID: 1, guid: original}]\n'
                '  _apiBaseUrl: http://127.0.0.1:18801\n  _developmentEndpoint: 1\n'
                '  _gestureModelVersion: gesture-quickdraw-zigzag-3class-v1\n'
                '  _gestureConfidenceThreshold: 0.55\n')
    result = configured_catalog(original, 'https://service.example/')
    assert '  _apiBaseUrl: https://service.example\n' in result
    assert '  _developmentEndpoint: 0\n' in result
    assert result.split('  _gestureModelVersion:', 1)[1] == original.split('  _gestureModelVersion:', 1)[1]
    assert result.split('  _apiBaseUrl:', 1)[0] == original.split('  _apiBaseUrl:', 1)[0]


def test_unknown_catalog_layout_is_not_silently_rewritten():
    with pytest.raises(hosted.EndpointError, match='exactly one'):
        configured_catalog('  _developmentEndpoint: 1\n', 'https://service.example')


def test_network_or_readiness_failure_leaves_catalog_untouched(tmp_path, monkeypatch):
    import configure_https_endpoint as configure
    catalog = tmp_path / 'Unity/VeBinhCoThach/Assets/_Project/ScriptableObjects/ProjectCatalog.asset'
    catalog.parent.mkdir(parents=True)
    catalog.write_text('original bytes', encoding='utf-8')
    monkeypatch.setattr(configure, 'ROOT', tmp_path)
    monkeypatch.setattr(sys, 'argv', ['configure_https_endpoint.py', '--url', 'https://service.example', '--apply'])
    def unavailable(*a, **k):
        raise hosted.EndpointError('Not ready')
    monkeypatch.setattr(configure, 'check_contract', unavailable)
    with pytest.raises(hosted.EndpointError):
        configure.main()
    assert catalog.read_text(encoding='utf-8') == 'original bytes'
