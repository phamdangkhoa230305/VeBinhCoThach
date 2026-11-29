using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using VeBinhCoThach.Data;

namespace VeBinhCoThach.Editor
{
    public static class MapPaletteSetup
    {
        private const string Folder = "Assets/_Project/Art/MapPalette/";
        public const string Evidence = "../../../evidence/MapPalette-2026-11-15";
        private static readonly string[] Ids = { "forest", "ice", "swamp", "fortress" };
        private static readonly string[] Scenes = { "ForestBattle", "IceBattle", "SwampBattle", "FortressBattle" };

        [MenuItem("Ve Binh/UI/Apply soft map palette")]
        public static void Install()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play Mode before changing scene materials.");
            if (!EditorSceneManager.SaveOpenScenes()) throw new InvalidOperationException("Could not preserve the open scenes.");
            string previous = UnityEngine.SceneManagement.SceneManager.GetActiveScene().path;
            var sprite = Material("SoftMapSprite", "VeBinhCoThach/Soft Map Sprite");
            var ui = Material("SoftMapUI", "VeBinhCoThach/Soft Map UI");
            for (int i = 0; i < Ids.Length; i++)
            {
                var level = AssetDatabase.LoadAssetAtPath<LevelDefinition>("Assets/_Project/ScriptableObjects/Levels/" + Ids[i] + ".asset");
                level.ConfigureMapPalette(sprite, ui); EditorUtility.SetDirty(level);
                var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/" + Scenes[i] + ".unity");
                var map = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<SpriteRenderer>(true)).Single(renderer => renderer.sprite == level.Background);
                map.sharedMaterial = sprite;
                EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            }
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(string.IsNullOrEmpty(previous) ? "Assets/_Project/Scenes/MainMenu.unity" : previous);
            Debug.Log("SOFT_MAP_PALETTE: all four maps; saturation .68, contrast .90, brightness 1.06. Original art and gameplay coordinates preserved.");
        }

        private static Material Material(string name, string shaderName)
        {
            var shader = Shader.Find(shaderName);
            if (shader == null || ShaderUtil.ShaderHasError(shader)) throw new InvalidOperationException("Map palette shader failed: " + shaderName);
            string path = Folder + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null) { material = new Material(shader); AssetDatabase.CreateAsset(material, path); }
            material.shader = shader;
            material.SetFloat("_Saturation", .68f); material.SetFloat("_Contrast", .90f); material.SetFloat("_Brightness", 1.06f);
            EditorUtility.SetDirty(material);
            return material;
        }

        // Measures actual rendered pixels; never changes the source texture or sprite geometry.
        public static double[] Measure(SpriteRenderer map)
        {
            var camera = Camera.main;
            var renderers = UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsInactive.Include);
            var enabled = renderers.Select(renderer => renderer.enabled).ToArray();
            var original = map.sharedMaterial;
            var baseline = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
            var target = camera.targetTexture; var active = RenderTexture.active;
            var rt = new RenderTexture(128, 72, 24); rt.Create();
            var texture = new Texture2D(128, 72, TextureFormat.RGB24, false);
            double[] result = new double[4];
            try
            {
                foreach (var renderer in renderers) renderer.enabled = renderer == map;
                camera.targetTexture = rt;
                for (int pass = 0; pass < 2; pass++)
                {
                    map.sharedMaterial = pass == 0 ? baseline : original;
                    RenderPipeline.SubmitRenderRequest(camera, new UniversalRenderPipeline.SingleCameraRequest { destination = rt });
                    RenderTexture.active = rt; texture.ReadPixels(new Rect(0, 0, 128, 72), 0, 0); texture.Apply();
                    var pixels = texture.GetPixels();
                    double chroma = 0, lightness = 0;
                    foreach (var pixel in pixels)
                    {
                        chroma += Mathf.Max(pixel.r, pixel.g, pixel.b) - Mathf.Min(pixel.r, pixel.g, pixel.b);
                        lightness += .213 * pixel.r + .715 * pixel.g + .072 * pixel.b;
                    }
                    result[pass * 2] = chroma / pixels.Length;
                    result[pass * 2 + 1] = lightness / pixels.Length;
                }
                return result;
            }
            finally
            {
                map.sharedMaterial = original;
                for (int i = 0; i < renderers.Length; i++) renderers[i].enabled = enabled[i];
                camera.targetTexture = target; RenderTexture.active = active;
                rt.Release(); UnityEngine.Object.DestroyImmediate(rt); UnityEngine.Object.DestroyImmediate(texture); UnityEngine.Object.DestroyImmediate(baseline);
            }
        }

        public static void Capture(string name) => ApprovedDesignIntegration.CaptureMapPalette(name);
    }
}
