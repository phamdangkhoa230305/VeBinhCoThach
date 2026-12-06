using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.XR.ARFoundation;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using VeBinhCoThach.Core;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.Editor
{
    public static class ProjectSetup
    {
        private const string Root="Assets/_Project";
        private static readonly string[] MapIds={"forest","ice","swamp","fortress"};
        private static readonly string[] BattleScenes={"ForestBattle","IceBattle","SwampBattle","FortressBattle"};
        private static readonly Color Gold=new Color(.82f,.69f,.43f);
        [Serializable] private sealed class ImportData{public ClipInput[] clips;public MapInput[] maps;public UiInput ui;}
        [Serializable] private sealed class ClipInput{public string id,owner,state,image;public float reference;public bool loop;public float[] durations;public FrameInput[] frames;}
        [Serializable] private sealed class FrameInput{public int x,y,w,h;public float pivotX,pivotY;}
        [Serializable] private sealed class MapInput{public string id,displayName,image;public Vector2[] pads;public RouteData[] routes;public int gateCount;}
        [Serializable] private sealed class UiInput{public string background,title,world;}
        private static ImportData _input;
        private static Dictionary<string,SpriteClipDefinition> _clips;
        private static List<LevelDefinition> _levels;
        private static Font _font;

        [MenuItem("Ve Binh/Setup/Generate project foundation")]
        public static void Generate()
        {
            if(AssetDatabase.LoadAssetAtPath<SelectedAnimationLibrary>(SelectedAnimationIntegration.LibraryPath)!=null)throw new InvalidOperationException("Legacy foundation generator retired. Use Ve Binh/Animation/Import selected 26-10 and connect game.");
            _input=JsonUtility.FromJson<ImportData>(File.ReadAllText(Root+"/SourceData/import-catalog.json"));
            if(_input.clips.Length!=41||_input.maps.Length!=4)throw new InvalidOperationException("Unexpected selected asset catalog.");
            foreach(var path in new[]{"Clips","Units","Levels"})Directory.CreateDirectory(Root+"/ScriptableObjects/"+path);
            Directory.CreateDirectory(Root+"/Animation");
            AssetDatabase.Refresh();
            ConfigureProject();
            var textures=_input.clips.Select(c=>c.image).Concat(_input.maps.Select(m=>m.image)).Concat(new[]{_input.ui.background,_input.ui.title,_input.ui.world}).Distinct();
            foreach(var path in textures)
            {
                var importer=(TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
                importer.spritePixelsPerUnit=100;importer.alphaIsTransparency=true;
                importer.maxTextureSize=4096;importer.textureCompression=TextureImporterCompression.Uncompressed;
                importer.mipmapEnabled=false;importer.filterMode=FilterMode.Bilinear;
                importer.SaveAndReimport();
            }
            _clips=new Dictionary<string,SpriteClipDefinition>();
            foreach(var source in _input.clips)CreateClip(source);
            var units=new List<UnitDefinition>();
            var names=new Dictionary<string,string>{{"archer","Cung thủ Gió"},{"cannon","Pháo thủ Thiết Giáp"},{"frost","Pháp sư Băng Lam"},{"lightning","Pháp sư Lôi Vũ"},{"beetle","Bọ Hung Gai"},{"wolf","Sói hoang"},{"tortoise","Rùa Đá Giáp"},{"bat","Dơi bóng đêm"},{"boss","Boss Rắn Chúa"},{"slime","Slime xanh ngọc"}};
            var actors=_input.clips.Where(c=>c.state=="idle"||c.state=="move").Select(c=>c.owner).Distinct();
            foreach(var id in actors)
            {
                var unit=ScriptableObject.CreateInstance<UnitDefinition>();
                bool defender=_clips.ContainsKey(id+"_idle");
                unit.Configure(id,names.ContainsKey(id)?names[id]:id,defender?UnitCategory.Defender:UnitCategory.Enemy,_clips.Values.Where(c=>c.Id.StartsWith(id+"_")&& !c.Id.EndsWith("_vfx")).ToArray());
                string path=Root+"/ScriptableObjects/Units/"+id+".asset";
                if(AssetDatabase.LoadAssetAtPath<UnitDefinition>(path)!=null)AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(unit,path);units.Add(unit);CreateActorPrefab(unit,defender);
            }
            _levels=new List<LevelDefinition>();
            foreach(var map in _input.maps)
            {
                var level=ScriptableObject.CreateInstance<LevelDefinition>();
                level.Configure(map.id,map.displayName,AssetDatabase.LoadAssetAtPath<Sprite>(map.image),map.pads,map.routes,map.gateCount);
                var path=Root+"/ScriptableObjects/Levels/"+map.id+".asset";
                if(AssetDatabase.LoadAssetAtPath<LevelDefinition>(path)!=null)AssetDatabase.DeleteAsset(path);
                AssetDatabase.CreateAsset(level,path);_levels.Add(level);
            }
            var catalog=AssetDatabase.LoadAssetAtPath<ProjectCatalog>(Root+"/ScriptableObjects/ProjectCatalog.asset");
            if(catalog==null){catalog=ScriptableObject.CreateInstance<ProjectCatalog>();AssetDatabase.CreateAsset(catalog,Root+"/ScriptableObjects/ProjectCatalog.asset");}
            catalog.Configure(units.ToArray(),_levels.ToArray(),_clips.Values.ToArray());EditorUtility.SetDirty(catalog);
            _font=AssetDatabase.LoadAssetAtPath<Font>(Root+"/Art/Fonts/Campaign/Lora-SemiBold.ttf");
            if(_font==null)_font=Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            NewScene();new GameObject("Bootstrap",typeof(Bootstrap));SaveScene("Bootstrap");
            CreateMainMenu();CreateLevelSelect();
            for(int i=0;i<4;i++)CreateBattle(_levels[i],BattleScenes[i]);
            CreateARScene();
            var scenes=new List<string>{"Bootstrap","MainMenu","LevelSelect"};scenes.AddRange(BattleScenes);scenes.Add("RelicAR");
            EditorBuildSettings.scenes=scenes.Select(s=>new EditorBuildSettingsScene(Root+"/Scenes/"+s+".unity",true)).ToArray();
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(Root+"/Scenes/MainMenu.unity");
            Directory.CreateDirectory("../../evidence/Setup");
            File.WriteAllText("../../evidence/Setup/unity-foundation.json",JsonUtility.ToJson(new SetupReport{editor=Application.unityVersion,clips=_clips.Count,frames=_clips.Values.Sum(c=>c.Frames.Length),units=units.Count,levels=_levels.Count,scenes=scenes.Count},true));
            Debug.Log("VE_BINH_SETUP_OK: 41 clips, 372 frames, 10 unit prefabs, four maps and eight scenes generated. Gameplay not implemented.");
        }

        [Serializable] private sealed class SetupReport{public string editor;public int clips,frames,units,levels,scenes;public bool gameplayImplemented=false;public bool arDeviceValidated=false;}
        private static void CreateClip(ClipInput source)
        {
            string path=Root+"/ScriptableObjects/Clips/"+source.id+".asset";
            if(AssetDatabase.LoadAssetAtPath<SpriteClipDefinition>(path)!=null)AssetDatabase.DeleteAsset(path);
            var clip=ScriptableObject.CreateInstance<SpriteClipDefinition>();AssetDatabase.CreateAsset(clip,path);
            var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(source.image);
            var sprites=new Sprite[source.frames.Length];
            for(int i=0;i<sprites.Length;i++)
            {
                var f=source.frames[i];var rect=new Rect(f.x,texture.height-f.y-f.h,f.w,f.h);
                if(rect.xMin<0||rect.yMin<0||rect.xMax>texture.width||rect.yMax>texture.height)throw new InvalidOperationException(source.id+" rectangle outside source texture.");
                // A few airborne poses have pivots below their crop. Preserve the
                // virtual ground by adding the offset in animation keyframes.
                var pivot=new Vector2(Mathf.Clamp01(f.pivotX/f.w),Mathf.Clamp01(1-f.pivotY/f.h));
                sprites[i]=Sprite.Create(texture,rect,pivot,100,0,SpriteMeshType.FullRect);
                UnityEditor.U2D.SpriteEditorExtension.SetSpriteID(sprites[i],new GUID(Hash128.Compute("ve-binh/"+source.id+"/"+i).ToString()));
                sprites[i].name=source.id+"_"+i.ToString("00");AssetDatabase.AddObjectToAsset(sprites[i],clip);
            }
            clip.Configure(source.id,sprites,source.durations,source.loop,source.reference);EditorUtility.SetDirty(clip);_clips.Add(source.id,clip);
            var animation=new AnimationClip{name=source.id,frameRate=12};
            var keys=new ObjectReferenceKeyframe[sprites.Length+1];float time=0;
            for(int i=0;i<sprites.Length;i++){keys[i]=new ObjectReferenceKeyframe{time=time,value=sprites[i]};time+=source.durations[i];}
            keys[sprites.Length]=new ObjectReferenceKeyframe{time=time,value=source.loop?sprites[0]:sprites[sprites.Length-1]};
            AnimationUtility.SetObjectReferenceCurve(animation,EditorCurveBinding.PPtrCurve("",typeof(SpriteRenderer),"m_Sprite"),keys);
            var positions=new Keyframe[sprites.Length+1];time=0;
            float scale=(source.state=="idle"||source.state=="attack"||source.state=="skill"?1.7f:1.4f)*100f/source.reference;
            for(int i=0;i<sprites.Length;i++)
            {var f=source.frames[i];positions[i]=new Keyframe(time,(f.pivotY-f.h+sprites[i].pivot.y)*scale/100);time+=source.durations[i];}
            positions[sprites.Length]=new Keyframe(time,source.loop?positions[0].value:positions[sprites.Length-1].value);
            animation.SetCurve("",typeof(Transform),"localPosition.y",new AnimationCurve(positions));
            animation.SetCurve("",typeof(Transform),"localScale.x",AnimationCurve.Constant(0,time,scale));
            animation.SetCurve("",typeof(Transform),"localScale.y",AnimationCurve.Constant(0,time,scale));
            animation.SetCurve("",typeof(Transform),"localScale.z",AnimationCurve.Constant(0,time,scale));
            var settings=AnimationUtility.GetAnimationClipSettings(animation);settings.loopTime=source.loop;AnimationUtility.SetAnimationClipSettings(animation,settings);
            var animPath=Root+"/Animation/"+source.id+".anim";
            if(AssetDatabase.LoadAssetAtPath<AnimationClip>(animPath)!=null)AssetDatabase.DeleteAsset(animPath);
            AssetDatabase.CreateAsset(animation,animPath);
        }

        private static void CreateActorPrefab(UnitDefinition unit,bool defender)
        {
            string controllerPath=Root+"/Animation/"+unit.Id+".controller";
            if(AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath)!=null)AssetDatabase.DeleteAsset(controllerPath);
            var controller=AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            foreach(var clip in unit.Clips)
            {
                string stateName=clip.Id.Substring(unit.Id.Length+1);
                var state=controller.layers[0].stateMachine.AddState(stateName);
                state.motion=AssetDatabase.LoadAssetAtPath<AnimationClip>(Root+"/Animation/"+clip.Id+".anim");
                if(stateName==(defender?"idle":"move"))controller.layers[0].stateMachine.defaultState=state;
            }
            var root=new GameObject(unit.Id);var visual=new GameObject("Visual",typeof(SpriteRenderer),typeof(Animator));visual.transform.SetParent(root.transform,false);
            var defaultClip=unit.Clips.First(c=>c.Id.EndsWith(defender?"_idle":"_move"));
            visual.transform.localScale=Vector3.one*(defender?1.7f:1.4f)*100f/defaultClip.SourceReference;
            var renderer=visual.GetComponent<SpriteRenderer>();renderer.sprite=defaultClip.Frames[0];renderer.sortingLayerName="Characters";renderer.sharedMaterial=SpriteMaterial();
            visual.GetComponent<Animator>().runtimeAnimatorController=controller;
            root.AddComponent<ActorVisual>().Configure(unit,visual.GetComponent<Animator>(),renderer);
            PrefabUtility.SaveAsPrefabAsset(root,Root+"/Prefabs/"+unit.Id+".prefab");UnityEngine.Object.DestroyImmediate(root);
        }

        [MenuItem("Ve Binh/Setup/Repair virtual ground anchors")]
        public static void RepairGroundAnchors()
        {
            var input=JsonUtility.FromJson<ImportData>(File.ReadAllText(Root+"/SourceData/import-catalog.json"));
            foreach(var source in input.clips)
            {
                var data=AssetDatabase.LoadAssetAtPath<SpriteClipDefinition>(Root+"/ScriptableObjects/Clips/"+source.id+".asset");
                var animation=AssetDatabase.LoadAssetAtPath<AnimationClip>(Root+"/Animation/"+source.id+".anim");
                var positions=new Keyframe[source.frames.Length+1];float time=0;
                float scale=(source.state=="idle"||source.state=="attack"||source.state=="skill"?1.7f:1.4f)*100f/source.reference;
                for(int i=0;i<source.frames.Length;i++)
                {var f=source.frames[i];positions[i]=new Keyframe(time,(f.pivotY-f.h+data.Frames[i].pivot.y)*scale/100);time+=source.durations[i];}
                positions[source.frames.Length]=new Keyframe(time,source.loop?positions[0].value:positions[source.frames.Length-1].value);
                animation.SetCurve("",typeof(Transform),"localPosition.y",new AnimationCurve(positions));EditorUtility.SetDirty(animation);
            }
            AssetDatabase.SaveAssets();Debug.Log("VE_BINH_GROUND_ANCHORS_OK: below-crop virtual ground preserves upward airborne poses.");
        }

        public static void ConfigureProject()
        {
            PlayerSettings.companyName="VeBinhCoThach";PlayerSettings.productName="Vệ Binh Cổ Thạch";
            PlayerSettings.bundleVersion="0.1.0";PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android,"com.vebinhcothach.game");
            PlayerSettings.defaultInterfaceOrientation=UIOrientation.LandscapeLeft;
            PlayerSettings.defaultScreenWidth=1920;PlayerSettings.defaultScreenHeight=1080;
            PlayerSettings.Android.minSdkVersion=AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetArchitectures=AndroidArchitecture.ARM64;
            PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android,ScriptingImplementation.IL2CPP);
            var pipeline=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/UniversalRP.asset");
            GraphicsSettings.defaultRenderPipeline=pipeline;QualitySettings.renderPipeline=pipeline;
            var settings=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
            var input=settings.FindProperty("activeInputHandler");if(input!=null)input.intValue=1;settings.ApplyModifiedPropertiesWithoutUndo();
            var tags=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            var layers=tags.FindProperty("m_SortingLayers");
            foreach(var name in new[]{"Background","Characters","Effects"})
            {
                bool exists=false;for(int i=0;i<layers.arraySize;i++)if(layers.GetArrayElementAtIndex(i).FindPropertyRelative("name").stringValue==name)exists=true;
                if(exists)continue;
                layers.InsertArrayElementAtIndex(layers.arraySize);var layer=layers.GetArrayElementAtIndex(layers.arraySize-1);layer.FindPropertyRelative("name").stringValue=name;layer.FindPropertyRelative("uniqueID").intValue=Animator.StringToHash(name);
            }
            tags.ApplyModifiedPropertiesWithoutUndo();
        }
        private static Material SpriteMaterial()
        {
            const string path=Root+"/Art/SpriteUnlit.mat";
            var material=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(material!=null)return material;
            material=new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));AssetDatabase.CreateAsset(material,path);return material;
        }

        private static void NewScene()
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            var camera=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener));camera.tag="MainCamera";camera.transform.position=new Vector3(0,0,-10);
            var c=camera.GetComponent<Camera>();c.orthographic=true;c.orthographicSize=9.4f;c.clearFlags=CameraClearFlags.SolidColor;c.backgroundColor=new Color(.035f,.075f,.09f);
            camera.AddComponent<UniversalAdditionalCameraData>();
        }
        private static void SaveScene(string name)=>EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(),Root+"/Scenes/"+name+".unity");
        private static RectTransform Rect(string name,Transform parent,Vector2 position,Vector2 size)
        {
            var r=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();r.SetParent(parent,false);r.anchorMin=r.anchorMax=new Vector2(.5f,.5f);r.anchoredPosition=position;r.sizeDelta=size;return r;
        }
        private static Transform Canvas()
        {
            var go=new GameObject("UI",typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));go.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            var scaler=go.GetComponent<CanvasScaler>();scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;scaler.referenceResolution=new Vector2(1920,1080);scaler.matchWidthOrHeight=.5f;
            new GameObject("EventSystem",typeof(EventSystem),typeof(InputSystemUIInputModule));return go.transform;
        }
        private static Text Label(Transform parent,string text,Vector2 pos,Vector2 size,int fontSize,Color color)
        {
            var r=Rect("Text",parent,pos,size);var label=r.gameObject.AddComponent<Text>();label.text=text;label.font=_font;label.fontSize=fontSize;label.alignment=TextAnchor.MiddleCenter;label.color=color;label.raycastTarget=false;return label;
        }
        private static Image Picture(Transform parent,Sprite sprite,Vector2 pos,Vector2 size)
        {var r=Rect("Image",parent,pos,size);var image=r.gameObject.AddComponent<Image>();image.sprite=sprite;image.preserveAspect=true;image.raycastTarget=false;return image;}
        private static Button Button(Transform parent,string text,Vector2 pos,Vector2 size,bool primary=false)
        {
            var r=Rect(text,parent,pos,size);var image=r.gameObject.AddComponent<Image>();image.color=primary?Gold:new Color(.12f,.26f,.29f,.96f);
            var button=r.gameObject.AddComponent<Button>();var colors=button.colors;colors.highlightedColor=new Color(1,.94f,.78f);colors.pressedColor=new Color(.75f,.8f,.8f);button.colors=colors;
            var outline=r.gameObject.AddComponent<Outline>();outline.effectColor=new Color(.76f,.66f,.41f,.7f);outline.effectDistance=new Vector2(2,-2);
            Label(r,text,Vector2.zero,size,primary?34:26,primary?new Color(.07f,.17f,.19f):new Color(.96f,.91f,.76f));return button;
        }
        private static void SceneButton(Transform parent,string text,Vector2 pos,Vector2 size,string scene,bool primary=false)=>Button(parent,text,pos,size,primary).gameObject.AddComponent<SceneLink>().Configure(scene);

        private static void CreateMainMenu()
        {
            NewScene();var canvas=Canvas();Picture(canvas,AssetDatabase.LoadAssetAtPath<Sprite>(_input.ui.background),Vector2.zero,new Vector2(2160,1200));
            Picture(canvas,AssetDatabase.LoadAssetAtPath<Sprite>(_input.ui.title),new Vector2(0,220),new Vector2(760,340));
            SceneButton(canvas,"BẮT ĐẦU",new Vector2(0,-45),new Vector2(540,90),"LevelSelect",true);
            var heroPanel=CreateGallery(canvas,"NHÂN VẬT",new[]{"archer_idle","cannon_idle","frost_idle","lightning_idle"});
            var relicPanel=CreateGallery(canvas,"CỔ VẬT",_input.clips.Where(c=>c.state=="relic").Select(c=>c.id).ToArray());
            Button(canvas,"Nhân vật",new Vector2(-145,-160),new Vector2(250,72)).gameObject.AddComponent<PanelLink>().Configure(heroPanel,true);
            Button(canvas,"Cổ vật",new Vector2(145,-160),new Vector2(250,72)).gameObject.AddComponent<PanelLink>().Configure(relicPanel,true);
            var help=CreateTextPanel(canvas,"CÁCH CHƠI","1. Chọn bệ trống, chọn quân rồi bấm Đặt quân.\n2. Hạ quái nhận vàng; chọn quân để nâng cấp hoặc bán.\n3. Quân tự đánh và dùng kỹ năng khi hồi xong.\n4. Thắng Rừng (6 đợt) mở Pháo thủ và ải Băng.\n5. Thắng Băng (8 đợt, 2 cổng) mở Băng Lam và Đầm Lầy.\n6. Tạm dừng hoặc đổi tốc độ ×1/×2 ở thanh trên.");
            var settings=CreateTextPanel(canvas,"CÀI ĐẶT","Nền tảng: Android • Màn hình ngang\nNhạc, âm thanh và tùy chọn sẽ được nối trong gameplay.");
            Button(canvas,"Cách chơi",new Vector2(-145,-250),new Vector2(250,72)).gameObject.AddComponent<PanelLink>().Configure(help,true);
            Button(canvas,"Cài đặt",new Vector2(145,-250),new Vector2(250,72)).gameObject.AddComponent<PanelLink>().Configure(settings,true);
            // Popups must render above the main buttons in the overlay canvas.
            foreach(var panel in new[]{heroPanel,relicPanel,help,settings})panel.transform.SetAsLastSibling();
            SaveScene("MainMenu");
        }
        private static GameObject Panel(Transform canvas,string title)
        {
            var panel=Rect(title,canvas,Vector2.zero,new Vector2(1480,780));panel.gameObject.AddComponent<Image>().color=new Color(.035f,.09f,.12f,.98f);
            Label(panel,title,new Vector2(0,300),new Vector2(1000,80),38,Gold);
            Button(panel,"ĐÓNG",new Vector2(0,-300),new Vector2(240,65)).gameObject.AddComponent<PanelLink>().Configure(panel.gameObject,false);return panel.gameObject;
        }
        private static GameObject CreateGallery(Transform canvas,string title,string[] ids)
        {
            var panel=Panel(canvas,title);
            for(int i=0;i<ids.Length;i++)
            {Picture(panel.transform,_clips[ids[i]].Frames[0],new Vector2((i-1.5f)*310,30),new Vector2(270,350));Label(panel.transform,ids[i].Replace("_idle","").Replace("_relic",""),new Vector2((i-1.5f)*310,-190),new Vector2(300,55),22,Color.white);}
            panel.SetActive(false);return panel;
        }
        private static GameObject CreateTextPanel(Transform canvas,string title,string body)
        {var panel=Panel(canvas,title);Label(panel.transform,body,Vector2.zero,new Vector2(1250,350),28,Color.white);panel.SetActive(false);return panel;}
        private static void CreateLevelSelect()
        {
            NewScene();var canvas=Canvas();Picture(canvas,AssetDatabase.LoadAssetAtPath<Sprite>(_input.ui.world),Vector2.zero,new Vector2(1760,990));
            Label(canvas,"BỐN MIỀN CỔ THẠCH",new Vector2(0,460),new Vector2(1000,80),42,Gold);
            var positions=new[]{new Vector2(-650,280),new Vector2(650,280),new Vector2(-650,-280),new Vector2(650,-280)};
            for(int i=0;i<4;i++)SceneButton(canvas,_levels[i].DisplayName,positions[i],new Vector2(430,95),BattleScenes[i]);
            SceneButton(canvas,"TRỞ VỀ",new Vector2(0,-460),new Vector2(250,70),"MainMenu");SaveScene("LevelSelect");
        }
        private static void CreateBattle(LevelDefinition level,string name)
        {
            NewScene();var map=new GameObject(level.Id+"_Map",typeof(SpriteRenderer));var renderer=map.GetComponent<SpriteRenderer>();renderer.sprite=level.Background;renderer.sortingLayerName="Background";
            renderer.sharedMaterial=level.MapSpriteMaterial!=null?level.MapSpriteMaterial:SpriteMaterial();map.transform.localScale=Vector3.one*(32f/level.Background.bounds.size.x);
            var authoring=new GameObject("MapLayout");authoring.AddComponent<MapAuthoring>().Configure(level);
            for(int i=0;i<level.Pads.Length;i++){var pad=new GameObject("Placement_"+(i+1).ToString("00"));pad.transform.SetParent(authoring.transform);pad.transform.position=LevelDefinition.MapToWorld(level.Pads[i]);}
            for(int route=0;route<level.Routes.Length;route++)
            {var parent=new GameObject("Route_"+(route+1));parent.transform.SetParent(authoring.transform);for(int i=0;i<level.Routes[route].points.Length;i++){var p=new GameObject("Waypoint_"+i.ToString("00"));p.transform.SetParent(parent.transform);p.transform.position=LevelDefinition.MapToWorld(level.Routes[route].points[i]);}}
            var canvas=Canvas();Label(canvas,level.DisplayName,new Vector2(0,480),new Vector2(1000,70),34,Gold);
            Label(canvas,"Bản đồ đã sẵn sàng để dựng gameplay",new Vector2(0,-480),new Vector2(1000,60),24,Color.white);
            SceneButton(canvas,"CHỌN ẢI",new Vector2(-760,480),new Vector2(260,60),"LevelSelect");SaveScene(name);
        }
        private static void CreateARScene()
        {
            NewScene();UnityEngine.Object.DestroyImmediate(Camera.main.gameObject);
            new GameObject("AR Session",typeof(ARSession));var origin=new GameObject("XR Origin",typeof(XROrigin));
            var offset=new GameObject("Camera Offset");offset.transform.SetParent(origin.transform,false);
            var camera=new GameObject("AR Camera",typeof(Camera),typeof(AudioListener),typeof(ARCameraManager),typeof(ARCameraBackground));camera.transform.SetParent(offset.transform,false);camera.tag="MainCamera";
            origin.GetComponent<XROrigin>().Camera=camera.GetComponent<Camera>();origin.GetComponent<XROrigin>().CameraFloorOffsetObject=offset;
            origin.AddComponent<ARTrackedImageManager>();
            var canvas=Canvas();Label(canvas,"CỔ VẬT AR",new Vector2(0,460),new Vector2(900,80),38,Gold);
            Label(canvas,"Khung AR đã được chuẩn bị. Cần gán thẻ theo dõi và kiểm tra trên điện thoại.",new Vector2(0,-420),new Vector2(1400,100),24,Color.white);
            SceneButton(canvas,"TRỞ VỀ",new Vector2(-760,460),new Vector2(260,65),"MainMenu");SaveScene("RelicAR");
        }
    }
}
