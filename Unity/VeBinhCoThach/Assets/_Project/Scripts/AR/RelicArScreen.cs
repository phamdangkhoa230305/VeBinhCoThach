using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.AR
{
    public sealed class RelicArScreen : MonoBehaviour
    {
        [SerializeField] private CastleUiAssets _assets;
        [SerializeField] private ARSession _session;
        [SerializeField] private ARTrackedImageManager _images;
        [SerializeField] private Camera _camera;
        [SerializeField] private Material _relicMaterial;
        private ARCameraManager _cameraManager;
        private ARInputManager _inputManager;
        private RelicArUi _ui;
        private ICampaignStore _store;
        private readonly Dictionary<TrackableId,ARTrackedImage> _tracked = new();
        private Transform _target;
        private bool _starting, _hardwareStarted, _paused, _focusLost, _settingsWasOpen;
        public RelicArModel Model { get; private set; }
        public RelicArVisual Visual { get; private set; }
        public CastleUiAssets Assets => _assets;

        public void Configure(CastleUiAssets assets,ARSession session,ARTrackedImageManager images,Camera camera,Material material)
        { _assets=assets;_session=session;_images=images;_camera=camera;_relicMaterial=material; }
        public void UseProgressStore(ICampaignStore store)
        {
            _store=store;
            if(_ui!=null){BindModel();Restart();}
        }
        private void Awake()
        {
            if(_camera!=null)_cameraManager=_camera.GetComponent<ARCameraManager>();
            if(_session!=null)_inputManager=_session.GetComponent<ARInputManager>();
            StopHardware();
        }
        private void OnEnable()
        {
            ARSession.stateChanged+=SessionChanged;
            if(_images!=null)_images.trackablesChanged.AddListener(ImagesChanged);
        }
        private void Start()
        {
            if(_assets==null || _session==null || _images==null || _camera==null || _cameraManager==null || _inputManager==null || _relicMaterial==null)
            { Debug.LogError("Relic AR scene configuration is incomplete."); return; }
            _store ??= new LocalCampaignStore();
            Visual=new GameObject("Relic AR visual",typeof(RelicArVisual)).GetComponent<RelicArVisual>();
            // World-space content must never inherit a screen-space Canvas transform.
            Visual.Initialize(_camera,_relicMaterial);
            _ui=new RelicArUi(this,_assets.InterfaceFont);
            BindModel();Restart();
        }
        private void BindModel()
        {
            if(Model!=null)Model.Changed-=Refresh;
            Model=new RelicArModel(_store.Load(),RelicArNavigation.RequestedRelic);
            Model.Changed+=Refresh;Refresh();
        }
        public bool SelectRelic(int index) => Model!=null && Model.Select(index);
        public void Restart()
        {
            if(_starting || Model==null)return;
            StopHardware();
            if(Model.OwnedCount==0){Refresh();return;}
            StartCoroutine(Prepare());
        }
        private IEnumerator Prepare()
        {
            _starting=true;Model.SetMode(RelicArMode.Starting);
            if(Application.isEditor || Application.platform!=RuntimePlatform.Android)
            { Model.SetMode(RelicArMode.EditorUnavailable);_starting=false;yield break; }
#if UNITY_ANDROID && !UNITY_EDITOR
            if(!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Camera))
            {
                bool answered=false;
                var callbacks=new UnityEngine.Android.PermissionCallbacks();
                callbacks.PermissionGranted+=_=>answered=true;
                callbacks.PermissionDenied+=_=>answered=true;
                callbacks.PermissionDeniedAndDontAskAgain+=_=>answered=true;
                UnityEngine.Android.Permission.RequestUserPermission(UnityEngine.Android.Permission.Camera,callbacks);
                float until=Time.realtimeSinceStartup+30;
                while(!answered && Time.realtimeSinceStartup<until)yield return null;
                if(!UnityEngine.Android.Permission.HasUserAuthorizedPermission(UnityEngine.Android.Permission.Camera))
                { Model.SetMode(RelicArMode.PermissionDenied);_starting=false;yield break; }
            }
#endif
            while(Model.Suspended)yield return null;
            yield return ARSession.CheckAvailability();
            if(ARSession.state==ARSessionState.Unsupported || ARSession.state==ARSessionState.None)
            {Model.SetMode(RelicArMode.Unsupported);_starting=false;yield break;}
            if(ARSession.state==ARSessionState.NeedsInstall)yield return ARSession.Install();
            if(ARSession.state==ARSessionState.NeedsInstall || ARSession.state==ARSessionState.Installing)
            {Model.SetMode(RelicArMode.InstallRequired);_starting=false;yield break;}
            if(ARSession.state==ARSessionState.Unsupported)
            {Model.SetMode(RelicArMode.Unsupported);_starting=false;yield break;}
            while(Model.Suspended)yield return null;
            if(_images.referenceLibrary==null)
            {Model.SetMode(RelicArMode.ConfigurationError);_starting=false;yield break;}
            _hardwareStarted=true;
            _inputManager.enabled=true;_session.enabled=true;_cameraManager.enabled=true;_images.enabled=true;
            _starting=false;
            if(ARSession.state==ARSessionState.SessionTracking)Model.SetMode(RelicArMode.Scanning);
        }
        private void SessionChanged(ARSessionStateChangedEventArgs args)
        {
            if(!_hardwareStarted || Model==null)return;
            if(args.state==ARSessionState.Unsupported)Model.SetMode(RelicArMode.Unsupported);
            else if(args.state==ARSessionState.SessionTracking)Model.SetMode(RelicArMode.Scanning);
            else Model.SetMode(RelicArMode.Starting);
        }
        private void ImagesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args)
        {
            if(!_hardwareStarted || Model==null || Model.Suspended)return;
            foreach(var image in args.added)Record(image);
            foreach(var image in args.updated)Record(image);
            foreach(var pair in args.removed)_tracked.Remove(pair.Key);
            UpdateTarget();
        }
        private void Record(ARTrackedImage image)
        {
            if(image!=null && image.referenceImage.name=="castle-marker" && image.trackingState==TrackingState.Tracking)
                _tracked[image.trackableId]=image;
            else if(image!=null)_tracked.Remove(image.trackableId);
        }
        private void UpdateTarget()
        {
            _target=null;
            if(_hardwareStarted && Model!=null && !Model.Suspended && ARSession.state==ARSessionState.SessionTracking)
                foreach(var image in _tracked.Values)
                    if(image!=null && image.trackingState==TrackingState.Tracking){_target=image.transform;break;}
            Model?.SetTracked(_target!=null);
            if(Visual!=null)Visual.SetMarker(_target,Model!=null && Model.CanDisplay);
        }
        private void Refresh()
        {
            if(Model==null)return;
            if(Visual!=null && Model.Selected>=0)
                Visual.Select(_assets.Maps[0].SelectedAnimations.Clip("relic_"+RelicArInfo.Id(Model.Selected)),RelicArInfo.Tint(Model.Selected));
            if(Visual!=null)Visual.SetMarker(_target,Model.CanDisplay);
            _ui?.Refresh(Model);
        }
        private void Update()
        {
            if(Model==null)return;
            UpdateTarget();
            bool settingsOpen=VeBinhCoThach.Audio.GameAudio.Current!=null && VeBinhCoThach.Audio.GameAudio.Current.SettingsOpen;
            if(Keyboard.current!=null && Keyboard.current.escapeKey.wasPressedThisFrame && !settingsOpen && !_settingsWasOpen)Return();
            _settingsWasOpen=settingsOpen;
        }
        private void LateUpdate()=>_ui?.Fit();
        public void Return(){StopAllCoroutines();_starting=false;StopHardware();RelicArNavigation.ReturnToCollection(Model?.Selected ?? -1);}
        private void StopHardware()
        {
            _hardwareStarted=false;_target=null;_tracked.Clear();
            if(_images!=null)_images.enabled=false;
            if(_cameraManager!=null)_cameraManager.enabled=false;
            if(_session!=null)_session.enabled=false;
            if(_inputManager!=null)_inputManager.enabled=false;
            Model?.SetTracked(false);
            if(Visual!=null)Visual.SetMarker(null,false);
        }
        private void ApplySuspension()
        {
            if(Model==null)return;
            bool suspended=_paused || _focusLost;
            Model.SetSuspended(suspended);
            if(suspended)StopHardware();
            else if(!_starting && (Model.Mode==RelicArMode.Scanning || Model.Mode==RelicArMode.Starting))Restart();
        }
        private void OnApplicationPause(bool paused){_paused=paused;ApplySuspension();}
        private void OnApplicationFocus(bool focus){_focusLost=!focus;ApplySuspension();}
        private void OnDisable()
        {
            StopAllCoroutines();_starting=false;StopHardware();
            ARSession.stateChanged-=SessionChanged;
            if(_images!=null)_images.trackablesChanged.RemoveListener(ImagesChanged);
        }
        private void OnDestroy(){if(Model!=null)Model.Changed-=Refresh;_ui?.Dispose();if(Visual!=null)Destroy(Visual.gameObject);}
    }
}
