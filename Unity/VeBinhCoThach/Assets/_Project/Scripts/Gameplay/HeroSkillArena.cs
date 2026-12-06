using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using VeBinhCoThach.Audio;

namespace VeBinhCoThach.Gameplay
{
    /// <summary>Live, isolated rendering of the same prefabs and effects used in battle.</summary>
    [DefaultExecutionOrder(1000)]
    public sealed class HeroSkillArena : MonoBehaviour
    {
        private static readonly Vector3 Origin=new(10000,0,0);
        private readonly List<LineRenderer> _lines=new();
        private BattleSettings _settings;
        private RawImage _image;
        private GameObject _world;
        private Camera _camera;
        private RenderTexture _texture;
        private BattleSession _battle;
        private DefenderTower _tower;
        private bool _started;
        private float _tail;
        private int _hero,_stars=1;
        public bool Playing {get;private set;}
        public DefenderTower Tower=>_tower;
        public RenderTexture Texture=>_texture;
        public BattleSession Sandbox=>_battle;

        internal void Configure(BattleSettings settings,RawImage image)
        {_settings=settings;_image=image;}

        public void Select(int hero,int stars)
        {
            ClearWorld();_hero=Mathf.Clamp(hero,0,3);_stars=Mathf.Clamp(stars,1,3);
            if(_texture==null)
            {
                int height=Mathf.RoundToInt(1440*_image.rectTransform.rect.height/_image.rectTransform.rect.width/2)*2;
                _texture=new RenderTexture(1440,height,24,RenderTextureFormat.ARGB32)
                {name="Sharp live hero skill arena",filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp,antiAliasing=1};
                _texture.Create();_image.texture=_texture;
            }
            _world=new GameObject("Hero skill sandbox");
            _battle=_world.AddComponent<BattleSession>();
            var spawner=_world.AddComponent<BattleSpawner>();
            _battle.InitializeSkillPresentation(_settings,spawner);
            _tower=Instantiate(_settings.SelectedDefenderPrefabs[_hero],Origin,Quaternion.identity,_world.transform);
            _tower.name="Hall hero "+DefenderRoster.Id((DefenderKind)_hero);
            _tower.Initialize(_battle,0);_tower.PrepareSkillPresentation(_stars);_tower.enabled=false;
            var offsets=new[]{new Vector3(2.2f,0),new Vector3(2.8f,1),new Vector3(2.6f,-1)};
            foreach(var offset in offsets)
            {
                var enemy=spawner.Spawn(_settings.Enemies[0],10000);
                enemy.enabled=false;enemy.transform.position=Origin+offset;
                var view=enemy.GetComponent<BattleActorView>();view.Face(-1);view.Depth(enemy.transform.position.y);
            }
            var cameraObject=new GameObject("Hall skill camera",typeof(Camera));cameraObject.transform.SetParent(_world.transform,false);
            _camera=cameraObject.GetComponent<Camera>();_camera.enabled=false;
            _camera.clearFlags=CameraClearFlags.SolidColor;_camera.backgroundColor=Color.clear;
            _camera.orthographic=true;_camera.orthographicSize=_hero==2?Mathf.Max(3.9f,_tower.Stats.Range*.85f):_hero==3?2.7f:2.4f;
            _camera.aspect=(float)_texture.width/_texture.height;_camera.nearClipPlane=.1f;_camera.farClipPlane=50;
            _camera.transform.position=Origin+new Vector3(.85f,1.1f,-10);
            _camera.allowHDR=false;_camera.allowMSAA=false;
            var data=_camera.GetUniversalAdditionalCameraData();data.renderPostProcessing=false;data.renderShadows=false;data.allowXRRendering=false;
            data.requiresColorOption=CameraOverrideOption.Off;data.requiresDepthOption=CameraOverrideOption.Off;
        }

        public void PlaySkill()
        {
            if(_settings==null||!isActiveAndEnabled)return;
            // Recreate all actors/effects together so replay and rapid changes
            // can never keep an old projectile, frozen target or former hero.
            Select(_hero,_stars);Playing=true;_started=false;_tail=0;
            _battle.RunSkillPresentation(true);_tower.enabled=true;
        }
        public void StopSkill()=>Select(_hero,_stars);

        private void Update()
        {
            if(!Playing||_tower==null)return;
            bool settingsOpen=GameAudio.Current!=null&&GameAudio.Current.SettingsOpen;
            _battle.PauseSkillPresentation(settingsOpen);
            if(settingsOpen)return;
            if(_tower.IsUsingSkill)_started=true;
            else if(_started)
            {
                _tower.enabled=false;_tail+=Time.deltaTime;
                if(_tail>=.45f){Playing=false;_battle.RunSkillPresentation(false);}
            }
        }

        private void LateUpdate()
        {
            if(_camera==null||_texture==null)return;
            // Health lines are intentionally hidden in this presentation only.
            _world.GetComponentsInChildren(true,_lines);
            foreach(var line in _lines)line.enabled=false;
            RenderPipeline.SubmitRenderRequest(_camera,new UniversalRenderPipeline.SingleCameraRequest{destination=_texture});
        }

        private void ClearWorld()
        {
            Playing=false;_started=false;_tower=null;_battle=null;_camera=null;
            if(_world!=null){_world.SetActive(false);Destroy(_world);_world=null;}
        }
        private void OnDisable()
        {
            ClearWorld();if(_image!=null)_image.texture=null;
            if(_texture!=null){_texture.Release();Destroy(_texture);_texture=null;}
        }
        private void OnDestroy(){if(_texture!=null){_texture.Release();Destroy(_texture);}}
    }
}
