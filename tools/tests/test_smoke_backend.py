"""Regress old model-absent assumptions and unrequested container restarts."""
import importlib.util
from pathlib import Path
import pytest

spec = importlib.util.spec_from_file_location('smoke_backend', Path(__file__).parents[1]/'smoke_backend.py')
smoke = importlib.util.module_from_spec(spec)
spec.loader.exec_module(smoke)


def test_ready_model_succeeds_without_progress_writes_or_restart(monkeypatch):
    paths = []
    def request(path, method='GET', body=None):
        paths.append((path, method))
        return {'status': 'ok', 'modelReady': True} if path == '/health' else {'status': 'ready'}
    monkeypatch.setattr(smoke, 'call', request)
    monkeypatch.setattr(smoke.subprocess, 'run', lambda *a, **k: pytest.fail('Read-only smoke must not restart Docker.'))
    result = smoke.run_smoke()
    assert result['status'] == 'pass' and result['containerRestarted'] is False
    assert paths == [('/health', 'GET'), ('/ready', 'GET')]


def test_healthy_service_without_model_is_not_ready(monkeypatch):
    monkeypatch.setattr(smoke, 'call', lambda *a, **k: {'status': 'ok', 'modelReady': False})
    with pytest.raises(RuntimeError, match='trained model must be ready'):
        smoke.run_smoke()


def test_conflicting_readiness_response_is_rejected(monkeypatch):
    monkeypatch.setattr(smoke, 'call', lambda path: {'status': 'ok', 'modelReady': True} if path == '/health' else {'status': 'loading'})
    with pytest.raises(RuntimeError, match='readiness endpoint'):
        smoke.run_smoke()


def test_opt_in_restart_checks_idempotency_and_persistence(monkeypatch):
    saved = {'revision': 1, 'completedLevels': ['forest']}
    progress_reads = iter([{'revision': 0}, saved])
    writes = []; restarts = []
    def request(path, method='GET', body=None):
        if path == '/health': return {'status': 'ok', 'modelReady': True}
        if path == '/ready': return {'status': 'ready'}
        if method == 'PUT':
            writes.append(body.copy()); return saved
        return next(progress_reads)
    monkeypatch.setattr(smoke, 'call', request)
    monkeypatch.setattr(smoke.subprocess, 'run', lambda args, **kwargs: restarts.append(args))
    result = smoke.run_smoke(restart=True)
    assert restarts == [['docker', 'compose', 'restart', 'api']]
    assert len(writes) == 2 and writes[0] == writes[1]
    assert result['progressPersistedAfterContainerRestart'] is True
