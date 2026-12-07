"""Regression tests for losing ADB reverse mappings after a USB reconnect."""
from pathlib import Path
import importlib.util
from types import SimpleNamespace
import pytest

spec = importlib.util.spec_from_file_location('android_connection', Path(__file__).parents[1]/'android_connection.py')
connection = importlib.util.module_from_spec(spec)
spec.loader.exec_module(connection)


def responses(*rows):
    calls = []
    iterator = iter(rows)
    def run(args, **kwargs):
        calls.append(args)
        code, text = next(iterator)
        return SimpleNamespace(returncode=code, stdout=text, stderr='')
    return run, calls


def test_disconnected_phone_does_not_change_any_mapping():
    run, calls = responses((1, 'offline'))
    result = connection.ensure_reverse('adb.exe', 'phone-1', run)
    assert not result['mappingReady'] and len(calls) == 1


def test_existing_project_mapping_preserves_unrelated_debug_ports():
    run, calls = responses((0, 'device'), (0, 'UsbFfs tcp:55504 tcp:55504\nUsbFfs tcp:18801 tcp:18801'))
    result = connection.ensure_reverse('adb.exe', 'phone-1', run)
    assert result['mappingReady'] and not result['repaired']
    assert all('--remove-all' not in command for command in calls)
    assert len(calls) == 2


def test_reconnected_phone_gets_missing_mapping_and_readback():
    run, calls = responses((0, 'device'), (0, 'UsbFfs tcp:55504 tcp:55504'), (0, '18801'), (0, 'UsbFfs tcp:18801 tcp:18801'))
    result = connection.ensure_reverse('adb.exe', 'phone-1', run)
    assert result['mappingReady'] and result['repaired']
    assert calls[2] == ['adb.exe', '-s', 'phone-1', 'reverse', 'tcp:18801', 'tcp:18801']


def test_failed_reverse_is_not_reported_as_connected():
    run, _ = responses((0, 'device'), (0, ''), (1, ''))
    assert not connection.ensure_reverse('adb.exe', 'phone-1', run)['mappingReady']


def test_reverse_success_without_readback_is_not_reported_as_connected():
    run, _ = responses((0, 'device'), (0, ''), (0, '18801'), (0, ''))
    assert not connection.ensure_reverse('adb.exe', 'phone-1', run)['mappingReady']


def test_invalid_serial_is_rejected_before_spawning_adb():
    with pytest.raises(ValueError):
        connection.ensure_reverse('adb.exe', 'wrong;serial', lambda *a, **kw: pytest.fail('Unexpected ADB call'))
