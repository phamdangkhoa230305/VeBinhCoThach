using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using VeBinhCoThach.Core;
using VeBinhCoThach.Data;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Editor
{
    public static class SelectedAnimationIntegration
    {
        public const string Root="Assets/_Project";
        public const string LibraryPath=Root+"/ScriptableObjects/SelectedAnimations/Library.asset";
        [Serializable] private sealed class Input { public string revision;public int sampleRate;public Clip[] clips; }
        [Serializable] private sealed class Clip { public string id,owner,state;public bool loop;public float duration,ppu;public string[] atlases;public Frame[] frames;public float[] events; }
        [Serializable] private sealed class Frame { public int page,x,y,w,h;public float duration,pivotX,pivotY,emitterX,emitterY; }
        private static readonly string[] Ids={"archer","hoatinh","frost","lightning","beetle","wolf","tortoise","bat","serpent","slime"};
        private static readonly string[] Names={"Cung thủ Gió","Hỏa Tinh","Băng Lam","Lôi Vũ","Bọ Hung Gai","Sói hoang","Rùa Đá Giáp","Dơi bóng đêm","Rắn Chúa Hắc Thạch","Slime xanh ngọc"};
        [MenuItem("Ve Binh/Animation/Import selected 26-10 and connect game")]
        public static void Install()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Stop play mode before importing animation.");
            for(int i=0;i<EditorSceneManager.sceneCount;i++)if(EditorSceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Save scene edits before animation integration.");
            var source=JsonUtility.FromJson<Input>(File.ReadAllText(Root+"/SourceData/selected-animations.json"));
            if(source.revision!="consolidated-26-10-6.4")throw new InvalidOperationException("Unexpected selected revision.");
            string folder=Root+"/ScriptableObjects/SelectedAnimations";Directory.CreateDirectory(folder);Directory.CreateDirectory(Root+"/Prefabs/Selected");AssetDatabase.Refresh();
            foreach(string texture in source.clips.SelectMany(c=>c.atlases).Distinct())
            {
                string path=Root+"/Art/SelectedAnimations/"+texture;var importer=(TextureImporter)AssetImporter.GetAtPath(path);
                importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.alphaIsTransparency=true;importer.spritePixelsPerUnit=140;
                importer.mipmapEnabled=false;importer.filterMode=FilterMode.Bilinear;importer.wrapMode=TextureWrapMode.Clamp;importer.maxTextureSize=2048;
                importer.textureCompression=TextureImporterCompression.Compressed;importer.crunchedCompression=false;
                importer.SetPlatformTextureSettings(new TextureImporterPlatformSettings{name="Android",overridden=true,maxTextureSize=2048,format=TextureImporterFormat.ASTC_6x6,compressionQuality=80});
                if(AssetDatabase.WriteImportSettingsIfDirty(path))AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);
            }
            var clips=new List<SpriteClipDefinition>();
            foreach(var input in source.clips)
            {
                var clip=GetOrCreate<SpriteClipDefinition>(folder+"/"+input.id+".asset");
                var previous=AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(clip)).OfType<Sprite>().ToDictionary(sprite=>sprite.name);
                var textures=input.atlases.Select(a=>AssetDatabase.LoadAssetAtPath<Texture2D>(Root+"/Art/SelectedAnimations/"+a)).ToArray();
                var sprites=new Sprite[input.frames.Length];var emitters=new Vector2[sprites.Length];
                for(int i=0;i<sprites.Length;i++)
                {
                    var f=input.frames[i];var texture=textures[f.page];
                    string spriteName=input.id+"_"+i.ToString("000");
                    if(!previous.TryGetValue(spriteName,out sprites[i])){sprites[i]=Sprite.Create(texture,new Rect(f.x,texture.height-f.y-f.h,f.w,f.h),new Vector2(f.pivotX/f.w,1-f.pivotY/f.h),input.ppu,0,SpriteMeshType.FullRect);sprites[i].name=spriteName;AssetDatabase.AddObjectToAsset(sprites[i],clip);}
                    emitters[i]=new Vector2(f.emitterX,f.emitterY)/input.ppu;
                }
                clip.Configure(input.id,sprites,input.frames.Select(f=>f.duration).ToArray(),input.loop,input.ppu);clip.ConfigureEvents(input.events,emitters);EditorUtility.SetDirty(clip);clips.Add(clip);
            }
            // Split the already approved eight-frame VFX into flight and impact.
            foreach(string id in new[]{"archer","frost","lightning","fire-impact"})
            {
                var original=clips.Single(c=>c.Id=="vfx_"+id);int half=original.Frames.Length/2;
                for(int k=0;k<2;k++)
                {
                    string suffix=k==0?"_flight":"_impact";var clip=GetOrCreate<SpriteClipDefinition>(folder+"/vfx_"+id+suffix+".asset");
                    clip.Configure("vfx_"+id+suffix,original.Frames.Skip(k*half).Take(half).ToArray(),original.Durations.Skip(k*half).Take(half).ToArray(),k==0,140);EditorUtility.SetDirty(clip);clips.Add(clip);
                }
            }
            var arrowSource=clips.Single(c=>c.Id=="vfx_archer");
            var arrow=GetOrCreate<SpriteClipDefinition>(folder+"/archer_vfx.asset");
            arrow.Configure("archer_vfx",Enumerable.Range(0,8).Select(i=>arrowSource.Frames[i*2]).ToArray(),Enumerable.Repeat(1f/12,8).ToArray(),false,140);EditorUtility.SetDirty(arrow);clips.Add(arrow);
            var library=GetOrCreate<SelectedAnimationLibrary>(LibraryPath);
            library.Configure(source.revision,clips.ToArray(),Array.Empty<CombatantDefinition>());EditorUtility.SetDirty(library);AssetDatabase.SaveAssets();
            var material=AssetDatabase.LoadAssetAtPath<Material>(Root+"/Art/SpriteUnlit.mat");
            var settings=AssetDatabase.FindAssets("t:BattleSettings").Select(g=>AssetDatabase.LoadAssetAtPath<BattleSettings>(AssetDatabase.GUIDToAssetPath(g))).ToArray();
            var currentPrefabs=new DefenderTower[4];currentPrefabs[0]=settings[0].ArcherPrefab;
            for(int i=1;i<4;i++)
            {
                var id=Ids[i];var definition=GetOrCreate<UnitDefinition>(folder+"/Unit_"+id+".asset");definition.Configure(id,Names[i],UnitCategory.Defender,clips.Where(c=>c.Id.StartsWith(id+"_")&&!c.Id.EndsWith("_effect")).ToArray());EditorUtility.SetDirty(definition);
                string prefabPath=Root+"/Prefabs/Gameplay/Selected_"+id+".prefab";
                bool existing=AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath)!=null;var actor=existing?PrefabUtility.LoadPrefabContents(prefabPath):new GameObject(Names[i]);
                if(actor.GetComponent<ActorVisual>()==null)
                {
                    var visual=new GameObject("Visual",typeof(SpriteRenderer),typeof(Animator),typeof(SpriteAnimationPlayer));visual.transform.SetParent(actor.transform,false);
                    actor.AddComponent<ActorVisual>().Configure(definition,visual.GetComponent<Animator>(),visual.GetComponent<SpriteRenderer>());
                    actor.AddComponent<BattleActorView>();actor.AddComponent<SelectedMageTower>();
                }
                Bind(actor,library,id,material);actor.GetComponent<SelectedMageTower>().Configure((DefenderKind)i);
                var saved=PrefabUtility.SaveAsPrefabAsset(actor,prefabPath);currentPrefabs[i]=saved.GetComponent<DefenderTower>();
                if(existing)PrefabUtility.UnloadPrefabContents(actor);else UnityEngine.Object.DestroyImmediate(actor);
            }
            // Update existing prefab assets in place. Their GUIDs and gameplay
            // components, pooling references and scene links remain intact.
            foreach(string guid in AssetDatabase.FindAssets("t:Prefab",new[]{Root+"/Prefabs"}))
            {
                string path=AssetDatabase.GUIDToAssetPath(guid);var prefab=PrefabUtility.LoadPrefabContents(path);
                var actor=prefab.GetComponent<ActorVisual>();string id=actor!=null&&actor.Definition!=null?actor.Definition.Id:null;
                if(id=="boss")id="serpent";
                if(id!=null&&id!="cannon"&&library.Clip(id+"_"+(new[]{"archer","hoatinh","frost","lightning"}.Contains(id)?"idle":"move"))!=null)
                {Bind(prefab,library,id,material);PrefabUtility.SaveAsPrefabAsset(prefab,path);}
                PrefabUtility.UnloadPrefabContents(prefab);
            }
            // UI portraits use a fixed crop of the same registered idle cells.
            foreach(string id in Ids.Take(4))
            {
                var idle=library.Clip(id+"_idle");var portrait=GetOrCreate<SpriteClipDefinition>(folder+"/"+id+"_portrait.asset");
                var previousPortraits=AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GetAssetPath(portrait)).OfType<Sprite>().ToDictionary(sprite=>sprite.name);
                var frames=new Sprite[idle.Frames.Length];
                for(int i=0;i<frames.Length;i++){var sprite=idle.Frames[i];var r=sprite.rect;r.height=288;string spriteName=id+"_portrait_"+i;if(!previousPortraits.TryGetValue(spriteName,out frames[i])){frames[i]=Sprite.Create(sprite.texture,r,new Vector2(.5f,.5f),140,0,SpriteMeshType.FullRect);frames[i].name=spriteName;AssetDatabase.AddObjectToAsset(frames[i],portrait);}}
                portrait.Configure(id+"_portrait",frames,idle.Durations,true,140);EditorUtility.SetDirty(portrait);clips.Add(portrait);
            }
            library.Configure(source.revision,clips.ToArray(),Array.Empty<CombatantDefinition>());EditorUtility.SetDirty(library);
            foreach(var config in settings)
            {
                config.SelectedAnimations=library;config.SelectedDefenderPrefabs=currentPrefabs;
                config.ArcherSkill.ArrowVfx=arrow;
                config.CannonPrefab=null;config.CannonballPrefab=null;config.CannonSkill.Animation=null;config.CannonSkill.Vfx=null;
                config.FrostTiers=config.ArcherTiers.Select(t=>new DefenderTier{Damage=Mathf.Max(12,t.Damage-3),Range=t.Range,AttackPeriod=1.3f,UpgradeCost=t.UpgradeCost}).ToArray();
                config.LightningTiers=config.ArcherTiers.Select(t=>new DefenderTier{Damage=t.Damage+4,Range=t.Range+.3f,AttackPeriod=1.6f,UpgradeCost=t.UpgradeCost}).ToArray();
                var archer=library.Clip("archer_skill");config.ArcherSkill.Animation=archer;config.ArcherSkill.ReleaseTimes=archer.EventTimes;config.ArcherSkill.MuzzleOffsets=archer.EventTimes.Select(t=>archer.Emitters[Mathf.Min(archer.Emitters.Length-1,Mathf.RoundToInt(t*24))]).ToArray();
                if(config.Enemies.Any(e=>e.Id=="slime"))
                {
                    var slime=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/Gameplay/Enemy_slime.prefab");
                    if(slime==null){var original=AssetDatabase.LoadAssetAtPath<GameObject>(Root+"/Prefabs/slime.prefab");var instance=(GameObject)PrefabUtility.InstantiatePrefab(original);instance.name="Enemy_slime";if(instance.GetComponent<EnemyAgent>()==null)instance.AddComponent<EnemyAgent>();slime=PrefabUtility.SaveAsPrefabAsset(instance,Root+"/Prefabs/Gameplay/Enemy_slime.prefab");UnityEngine.Object.DestroyImmediate(instance);}
                    foreach(var enemy in config.Enemies.Where(e=>e.Id=="slime"))enemy.Prefab=slime.GetComponent<EnemyAgent>();
                }
                EditorUtility.SetDirty(config);
            }
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(Root+"/Scenes/MainMenu.unity");
            foreach(var gallery in UnityEngine.Object.FindObjectsByType<CampaignGallery>(FindObjectsInactive.Include,FindObjectsSortMode.None))
            {
                bool relic=gallery.name=="CỔ VẬT";var pictures=gallery.GetComponentsInChildren<Image>(true).Where(i=>i.transform.parent==gallery.transform&&i.sprite!=null).OrderBy(i=>i.rectTransform.anchoredPosition.x).ToArray();
                var selected=relic?clips.Where(c=>c.Id.StartsWith("relic_")).ToArray():Ids.Take(4).Select(id=>library.Clip(id+"_portrait")).ToArray();
                for(int i=0;i<Math.Min(pictures.Length,selected.Length);i++){var item=pictures[i].GetComponent<AnimatedGalleryItem>()??pictures[i].gameObject.AddComponent<AnimatedGalleryItem>();item.Configure(selected[i]);EditorUtility.SetDirty(item);}
            }
            EditorSceneManager.SaveOpenScenes();
            var catalog=AssetDatabase.LoadAssetAtPath<ProjectCatalog>(Root+"/ScriptableObjects/ProjectCatalog.asset");
            var units=Ids.Select(id=>AssetDatabase.LoadAssetAtPath<UnitDefinition>(folder+"/Unit_"+id+".asset")).ToArray();catalog.Configure(units,catalog.Levels,clips.ToArray());EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();SelectedAssetFinalization.Apply();Validate();
            Directory.CreateDirectory("../../evidence/AnimationIntegration");File.WriteAllText("../../evidence/AnimationIntegration/unity-import.json",JsonUtility.ToJson(new Report{revision=library.Revision,clips=clips.Count,frames=clips.Sum(c=>c.Frames.Length),settings=settings.Length,editor=Application.unityVersion},true));
            Debug.Log("CURRENT_ANIMATION_IMPORTED: "+library.Revision+"; existing battle sessions preserved.");
        }
        private static void Bind(GameObject root,SelectedAnimationLibrary library,string id,Material material)
        {
            var actor=root.GetComponent<ActorVisual>();var renderer=actor.Renderer;var animator=actor.Animator;
            var unit=GetOrCreate<UnitDefinition>(Root+"/ScriptableObjects/SelectedAnimations/Unit_"+id+".asset");
            bool defender=Array.IndexOf(Ids,id)<4;unit.Configure(id,Names[Array.IndexOf(Ids,id)],defender?UnitCategory.Defender:UnitCategory.Enemy,library.Clips.Where(c=>c.Id.StartsWith(id+"_")&&!c.Id.EndsWith("_effect")).ToArray());EditorUtility.SetDirty(unit);actor.Configure(unit,animator,renderer);
            animator.enabled=false;animator.runtimeAnimatorController=null;renderer.transform.localPosition=Vector3.zero;renderer.transform.localScale=Vector3.one;renderer.transform.localRotation=Quaternion.identity;renderer.sharedMaterial=material;renderer.sortingLayerName="Characters";
            var player=renderer.GetComponent<SpriteAnimationPlayer>()??renderer.gameObject.AddComponent<SpriteAnimationPlayer>();
            player.Configure(renderer,library.Clip(id+"_"+(new[]{"archer","hoatinh","frost","lightning"}.Contains(id)?"idle":"move")));
            var view=root.GetComponent<BattleActorView>()??root.AddComponent<BattleActorView>();view.ConfigureSelected(library,id,player);
        }
        private static T GetOrCreate<T>(string path) where T:ScriptableObject
        {var asset=AssetDatabase.LoadAssetAtPath<T>(path);if(asset!=null)return asset;asset=ScriptableObject.CreateInstance<T>();AssetDatabase.CreateAsset(asset,path);return asset;}
        [MenuItem("Ve Binh/Animation/Validate selected integration")]
        public static void Validate()
        {
            var library=AssetDatabase.LoadAssetAtPath<SelectedAnimationLibrary>(LibraryPath);
            foreach(string id in Ids)foreach(string state in Array.IndexOf(Ids,id)<4?new[]{"idle","attack","skill"}:new[]{"move","hit","death","frozen"})
                if(library.Clip(id+"_"+state)==null)throw new InvalidOperationException("Missing state "+id+"/"+state);
            foreach(var clip in library.Clips)if(clip.Frames.Any(s=>s==null)||clip.Frames.Length!=clip.Durations.Length||clip.Durations.Any(t=>t<=0))throw new InvalidOperationException("Invalid clip "+clip.Id);
            foreach(var config in AssetDatabase.FindAssets("t:BattleSettings").Select(g=>AssetDatabase.LoadAssetAtPath<BattleSettings>(AssetDatabase.GUIDToAssetPath(g))))
                if(config.SelectedDefenderPrefabs.Length!=4||config.SelectedDefenderPrefabs.Any(p=>p==null)||config.SelectedAnimations!=library)throw new InvalidOperationException("Incomplete active roster.");
            Debug.Log("CURRENT_ANIMATION_VALIDATED: four selected defenders, six enemies, spells and relics.");
        }
        [Serializable] private sealed class Report {public string revision,editor;public int clips,frames,settings;}
    }
}
