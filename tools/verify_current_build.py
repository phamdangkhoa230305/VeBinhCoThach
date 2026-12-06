"""Compatibility entry point for the canonical current-APK verifier."""
from pathlib import Path
from datetime import datetime,timezone
import argparse,json
from record_build_evidence import ROOT,PROJECT,OUT,FINGERPRINT_SCHEME,inputs_hash,verify

def main():
    parser=argparse.ArgumentParser()
    parser.add_argument('--capture',action='store_true')
    parser.add_argument('--evidence',default='evidence/Setup')
    args=parser.parse_args()
    destination=(ROOT/args.evidence).resolve()
    if not destination.is_relative_to((ROOT/'evidence').resolve()):
        raise ValueError('Evidence must remain within the project evidence directory.')
    destination.mkdir(parents=True,exist_ok=True)
    if args.capture:
        result={'capturedAt':datetime.now(timezone.utc).isoformat(),'project':str(PROJECT),
                'inputSha256':inputs_hash(),'inputFingerprintScheme':FINGERPRINT_SCHEME}
        filename='build-inputs.json'
    else:
        result=verify(OUT/'android-build-result.json')
        filename='android-verified.json'
    (destination/filename).write_text(json.dumps(result,indent=2),encoding='utf-8')
    print(json.dumps(result))

if __name__=='__main__':main()
