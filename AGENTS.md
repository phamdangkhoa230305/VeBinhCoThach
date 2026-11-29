# Project conventions

- Setup scope is D:/CNM only. Keep project dependencies in local venvs and project data/configuration under this root. Do not change machine/user PATH, global Git/Python settings, Docker Desktop storage settings, or other projects. Reuse installed Unity/Python/Docker as external prerequisites; this workspace is not a portable copy of those applications. Launch tooling through the project scripts so pip/Gradle/UPM caches use .cache/ with process-scoped environment variables.

- Product: Vệ Binh Cổ Thạch, a pure 2D tower-defense game for Android. AR scope is relic presentation. Current plan: docs/KE-HOACH-14-NGAY.md (one person, two weeks, full feature/visual scope).
- Unity project: Unity/VeBinhCoThach, editor 6000.6.5f1, URP 2D. Gameplay sources live under Assets/_Project/Scripts; namespace VeBinhCoThach. Keep shared ScriptableObject configuration separate from mutable instance state.
- Approved runtime animation is revision consolidated-26-10-6.4 in Assets/_Project/Art/SelectedAnimations. The sole current viewer is outputs/tong-hop-animation-da-chot-31-10 and its ZIP. Earlier animation packages/archives were deleted at the user's explicit request on 31/10/2026; do not recreate backups or old versions unless asked. Approved map/menu source is outputs/ban-do-va-giao-dien; preserve the four selected heroes, six enemies and four maps.
- tools/Unity.ps1 supports Open, Verify, Tests, PlayTests, Capture and BuildAndroid. Close an open editor before batch commands on the same project. Generate recreates generated scenes/prefabs/clips; use only when deliberately rebuilding foundation, preserving subsequent scene edits first.
- Backend uses .venv; training uses .venv-ml. Dependency locks are checked in. Local Docker API is bound to 127.0.0.1:18801. Do not assume this address is reachable from an Android device or is a cloud deployment.
- Model absence must remain explicit (503 for prediction/readiness); do not simulate inference or invent metrics. Never put cloud credentials or installation tokens in source/logs.
- Relevant checks: python tools/validate_assets.py; .venv/Scripts/python.exe -m pytest backend/tests -q -o pythonpath=backend; Unity Edit/Play Mode smoke tests. Run checks appropriate to the change.
- Record actual setup/test/build evidence under evidence/. Scene scaffolding, HTML previews and environment checks do not establish finished gameplay, AR tracking, trained DL or cloud integration.
- Do not commit/push or deploy paid/public services unless requested. Git is initialized locally; outputs and archive history stay on disk and are ignored.

- Unity MCP is connected to this project. Prefer MCP while the Editor is open; inspect project/instance/state resources first and wait for compilation/domain reload before follow-up mutations. Never run batch Unity concurrently on the same project. See docs/UNITY-MCP-WORKFLOW.md.
