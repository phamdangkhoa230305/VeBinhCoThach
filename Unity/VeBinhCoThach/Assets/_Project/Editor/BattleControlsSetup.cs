using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Editor
{
    public static class BattleControlsSetup
    {
        private const string ArtRoot="Assets/_Project/Art/BattleControls/";
        private const string Config="Assets/_Project/ScriptableObjects/Gameplay/BattleDockArt.asset";
        [MenuItem("Ve Binh/Apply approved battle controls")]
        public static void Apply()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling)throw new InvalidOperationException("Wait for edit mode and compilation.");
            for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Save scene edits before applying battle controls.");
            string original=SceneManager.GetActiveScene().path;
            foreach(string file in Directory.GetFiles(ArtRoot,"*.png"))
            {
                AssetDatabase.ImportAsset(file,ImportAssetOptions.ForceSynchronousImport);
                var importer=(TextureImporter)AssetImporter.GetAtPath(file);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
                importer.alphaIsTransparency=true;importer.mipmapEnabled=false;importer.wrapMode=TextureWrapMode.Clamp;importer.filterMode=FilterMode.Bilinear;
                importer.textureCompression=TextureImporterCompression.Uncompressed;importer.maxTextureSize=2048;importer.SaveAndReimport();
            }
            Directory.CreateDirectory(Path.GetDirectoryName(Config));
            var art=AssetDatabase.LoadAssetAtPath<BattleDockAssets>(Config);if(art==null){art=ScriptableObject.CreateInstance<BattleDockAssets>();AssetDatabase.CreateAsset(art,Config);}
            art.InterfaceFont=AssetDatabase.LoadAssetAtPath<Font>(AssetDatabase.FindAssets("Lora-SemiBold t:Font").Select(AssetDatabase.GUIDToAssetPath).First(p=>Path.GetFileName(p)=="Lora-SemiBold.ttf"));
            art.HeadingFont=AssetDatabase.LoadAssetAtPath<Font>("Assets/_Project/Art/Fonts/Campaign/Lora-SemiBold.ttf");
            art.HeroPlate=Sprite("hero-plate");art.GoldPlate=Sprite("gold-plate");art.SpellWheel=Sprite("spell-wheel");art.ActivateDisc=Sprite("activate-disc");art.DrawingPlate=Sprite("drawing-plate");art.DrawingGrid=Sprite("drawing-grid");
            string[] ids={"archer","hoatinh","frost","lightning"};art.Portraits=ids.Select(id=>Sprite(id+"-portrait")).ToArray();art.SelectedPortraits=ids.Select(id=>Sprite(id+"-selected")).ToArray();EditorUtility.SetDirty(art);AssetDatabase.SaveAssets();
            try
            {
                foreach(string name in new[]{"ForestBattle","IceBattle","SwampBattle","FortressBattle"})
                {
                    var scene=EditorSceneManager.OpenScene("Assets/_Project/Scenes/"+name+".unity",OpenSceneMode.Single);
                    var hud=UnityEngine.Object.FindObjectsByType<BattleHud>(FindObjectsInactive.Include,FindObjectsSortMode.None).Single();hud.ConfigureDeploymentArt(art);EditorUtility.SetDirty(hud);EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
                }
            }
            finally{if(!string.IsNullOrEmpty(original))EditorSceneManager.OpenScene(original,OpenSceneMode.Single);}
            Debug.Log("Approved battle controls applied to four existing battle scenes.");
        }
        private static Sprite Sprite(string id)
        {var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(ArtRoot+id+".png");if(sprite==null)throw new InvalidOperationException("Missing approved UI art: "+id);return sprite;}
    }
}
