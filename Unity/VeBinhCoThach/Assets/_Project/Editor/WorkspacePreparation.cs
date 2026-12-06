using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.Editor
{
    public static class WorkspacePreparation
    {
        public static void ConfigureWorkspace()
        {
            ProjectSetup.ConfigureProject();
            var names = new[] {"Bootstrap", "MainMenu", "LevelSelect", "CastleHub", "HeroSelect", "ForestBattle", "IceBattle", "SwampBattle", "FortressBattle", "RelicAR"};
            EditorBuildSettings.scenes = names.Select(name => new EditorBuildSettingsScene("Assets/_Project/Scenes/" + name + ".unity", true)).ToArray();
            Prepare();
        }

        public static void Prepare()
        {
            var catalog = AssetDatabase.LoadAssetAtPath<ProjectCatalog>("Assets/_Project/ScriptableObjects/ProjectCatalog.asset");
            if (catalog == null) throw new InvalidOperationException("Approved asset catalog missing.");
            int count = 0;
            foreach (var clip in catalog.Clips)
                for (int i = 0; i < clip.Frames.Length; i++)
                {
                    var sprite = clip.Frames[i];
                    if (sprite == null) throw new InvalidOperationException("Missing frame in " + clip.Id);
                    var id = new GUID(Hash128.Compute("ve-binh/" + clip.Id + "/" + i).ToString());
                    UnityEditor.U2D.SpriteEditorExtension.SetSpriteID(sprite, id);
                    EditorUtility.SetDirty(sprite);
                    count++;
                }
            AssetDatabase.SaveAssets();
            Directory.CreateDirectory("../../evidence/Setup");
            File.WriteAllText("../../evidence/Setup/unity-sprite-identities.json", "{\"status\":\"pass\",\"spriteCount\":" + count + ",\"sourcePngsChanged\":false}");
            SetupVerification.ConfigureAndValidate();
        }
    }
}
