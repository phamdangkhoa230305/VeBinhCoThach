using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using VeBinhCoThach.Audio;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Editor
{
    public static class CastleHubSetup
    {
        private const string Root = "Assets/_Project/";
        public const string AssetsPath = Root + "ScriptableObjects/CastleUiAssets.asset";
        public const string ScenePath = Root + "Scenes/CastleHub.unity";

        [MenuItem("Ve Binh/UI/Install approved castle hub")]
        public static void Install()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Stop Play Mode before editing the menu scenes.");
            if (!EditorSceneManager.SaveOpenScenes())
                throw new InvalidOperationException("Could not save the open scenes.");
            ImportArtwork();
            var assets = AssetDatabase.LoadAssetAtPath<CastleUiAssets>(AssetsPath);
            if (assets == null)
            {
                assets = ScriptableObject.CreateInstance<CastleUiAssets>();
                AssetDatabase.CreateAsset(assets, AssetsPath);
            }
            assets.InterfaceFont = AssetDatabase.LoadAssetAtPath<Font>(Root + "Art/Fonts/Campaign/Lora-SemiBold.ttf");
            assets.Maps = Enumerable.Range(1, 4)
                .Select(level => AssetDatabase.LoadAssetAtPath<BattleSettings>(Root + "ScriptableObjects/Gameplay/" + CampaignRules.SceneName(level) + ".asset"))
                .ToArray();
            assets.HallBackground = Art("hall-background");
            assets.CollectionBackground = Art("collection-background");
            assets.HallTitle = Art("title-hall");
            assets.HeroesTitle = Art("title-heroes");
            assets.RelicsTitle = Art("title-relics");
            assets.HomeHeroes = Art("home-heroes");
            assets.HomeRelics = Art("home-relics");
            assets.CollectionList = Art("collection-list");
            assets.HeroDisplay = Art("hero-display");
            assets.HeroInfo = Art("hero-info");
            assets.RelicInfo = Art("relic-info");
            assets.World = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "Art/giao-dien/chon-ai/assets/the-gioi-bon-vung.png");
            assets.RegionNormal = Art("region-normal");
            assets.RegionSelected = Art("region-selected");
            assets.MissionPanel = Art("mission-panel");
            assets.CastleLabel = Art("castle-label");
            assets.PrimaryButton = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "Art/MenuPlates/start.png");
            ValidateAssets(assets);
            EditorUtility.SetDirty(assets);
            AssetDatabase.SaveAssets();
            UpdateMainMenu();
            UpdateCampaign(assets);
            CreateCastle(assets);
            var scenes = EditorBuildSettings.scenes.Where(scene => scene.path != ScenePath).ToList();
            int campaign = scenes.FindIndex(scene => scene.path.EndsWith("/LevelSelect.unity"));
            scenes.Insert(campaign + 1, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
            EditorSceneManager.OpenScene(Root + "Scenes/MainMenu.unity");
            Validate();
            Debug.Log("CASTLE_HUB_INSTALLED: current menu, campaign selection, framed hero/relic collections and return-to-hall navigation.");
        }

        private static Sprite Art(string name) =>
            AssetDatabase.LoadAssetAtPath<Sprite>(Root + "Art/CastleHub/" + name + ".png");

        private static void ImportArtwork()
        {
            foreach (string path in Directory.GetFiles(Root + "Art/CastleHub", "*.png"))
            {
                string assetPath = path.Replace('\\', '/');
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
                var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.filterMode = FilterMode.Bilinear;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.maxTextureSize = assetPath.Contains("title-") ? 4096 : 2048;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.SaveAndReimport();
            }
        }

        private static void ApplyBounds(RectTransform target, Rect bounds)
        {
            target.anchorMin = target.anchorMax = target.pivot = Vector2.one * .5f;
            target.anchoredPosition = new Vector2(bounds.center.x - 800, 450 - bounds.center.y) * 1.2f;
            target.sizeDelta = bounds.size * 1.2f;
        }

        private static void UpdateMainMenu()
        {
            var scene = EditorSceneManager.OpenScene(Root + "Scenes/MainMenu.unity");
            var canvas = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Canvas>(true)).Single(canvas => canvas.isRootCanvas);
            var root = canvas.transform;
            foreach (string name in new[] { "Nhân vật", "Cổ vật", "NHÂN VẬT", "CỔ VẬT" })
            {
                var previous = root.Find(name);
                if (previous != null)
                    UnityEngine.Object.DestroyImmediate(previous.gameObject);
            }
            var images = root.GetComponentsInChildren<Image>(true);
            var background = images.First(image => image.sprite != null && image.sprite.name == "lau-dai-trang-chu");
            ApplyBounds(background.rectTransform, new Rect(0, 0, 1600, 900));
            background.preserveAspect = false;
            var title = images.First(image => image.sprite != null &&
                (image.sprite.name.Contains("logo-ve-binh") || image.sprite.name == "menu-title"));
            title.sprite = Art("menu-title");
            title.color = Color.white;
            ApplyBounds(title.rectTransform, new Rect(535, 234, 530, 265));
            title.preserveAspect = true;
            MenuButton(root.Find("BẮT ĐẦU").GetComponent<Button>(), new Rect(625, 512, 350, 69), true);
            MenuButton(root.Find("Cách chơi").GetComponent<Button>(), new Rect(625, 597, 168, 54), false);
            MenuButton(root.Find("Cài đặt").GetComponent<Button>(), new Rect(807, 597, 168, 54), false);
            var guide = root.Find("CÁCH CHƠI");
            if (guide != null)
            {
                var body = guide.GetComponentsInChildren<Text>(true).FirstOrDefault(text => text.text.Contains("1."));
                if (body != null)
                    body.text = "1. Bấm Bắt đầu, chọn ải và chuẩn bị đội hình.\n2. Chọn bệ trống để đặt tướng, nâng cấp hoặc bán tướng.\n3. Tướng tự đánh và dùng kỹ năng khi sẵn sàng.\n4. Dùng Thiên Thạch, Bão Gió và Kết Giới khi cần.\n5. Thắng ải để mở tướng, khu vực và cổ vật.\n6. Bấm lâu đài trên bản đồ để xem Nhân vật và Cổ vật.";
            }
            var story = AssetDatabase.LoadAssetAtPath<MenuStoryContent>(MainMenuStorySetup.ContentPath);
            if (story != null) MainMenuStorySetup.ApplyToOpenMenu(story);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static void MenuButton(Button button, Rect bounds, bool primary)
        {
            ApplyBounds((RectTransform)button.transform, bounds);
            var artwork = button.transform.Find("Approved button artwork").GetComponent<Image>();
            artwork.rectTransform.sizeDelta = new Vector2(bounds.width + 18, bounds.height + 20) * 1.2f;
            artwork.rectTransform.anchoredPosition = new Vector2(0, -3.6f);
            var label = button.GetComponentInChildren<Text>();
            label.rectTransform.anchorMin = Vector2.zero;
            label.rectTransform.anchorMax = Vector2.one;
            label.rectTransform.offsetMin = new Vector2(primary ? 0 : 50.4f, 0);
            label.rectTransform.offsetMax = Vector2.zero;
            label.fontSize = primary ? 25 : 20;
            label.fontStyle = FontStyle.Normal;
            label.alignment = TextAnchor.MiddleCenter;
            foreach (var effect in label.GetComponents<Shadow>())
                UnityEngine.Object.DestroyImmediate(effect);
        }

        private static void UpdateCampaign(CastleUiAssets assets)
        {
            var scene = EditorSceneManager.OpenScene(Root + "Scenes/LevelSelect.unity");
            var canvases = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Canvas>(true)).Where(canvas => canvas.isRootCanvas).ToArray();
            foreach (var canvas in canvases)
                UnityEngine.Object.DestroyImmediate(canvas.gameObject);
            var root = CreateCanvas("Campaign map UI");
            root.AddComponent<CampaignMapScreen>().Configure(assets);
            EnsureEvents(scene);
            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }

        private static GameObject CreateCanvas(string name)
        {
            var root = new GameObject(name, typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            root.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = root.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1600, 900);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
            return root;
        }

        private static void CreateCastle(CastleUiAssets assets)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Main Camera", typeof(Camera), typeof(AudioListener), typeof(UniversalAdditionalCameraData));
            camera.tag = "MainCamera";
            camera.transform.position = new Vector3(0, 0, -10);
            var view = camera.GetComponent<Camera>();
            view.orthographic = true;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = new Color(.02f, .05f, .08f);
            CreateCanvas("Castle hub UI").AddComponent<CastleHubScreen>().Configure(assets);
            EnsureEvents(scene);
            var audio = new GameObject("Audio scene entry");
            audio.AddComponent<AudioSceneEntry>().Configure(AssetDatabase.LoadAssetAtPath<GameAudioCatalog>(AudioSettingsSetup.CatalogPath));
            audio.AddComponent<AudioSettingsAccess>();
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        private static void EnsureEvents(Scene scene)
        {
            if (scene.GetRootGameObjects().Any(root => root.GetComponentInChildren<EventSystem>(true) != null))
                return;
            var events = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
            events.GetComponent<InputSystemUIInputModule>().AssignDefaultActions();
        }

        private static void ValidateAssets(CastleUiAssets assets)
        {
            if (assets.InterfaceFont == null || assets.Maps == null || assets.Maps.Length != 4 || assets.Maps.Any(map => map == null))
                throw new InvalidOperationException("Missing map or font configuration for castle UI.");
            foreach (var field in typeof(CastleUiAssets).GetFields(BindingFlags.Public | BindingFlags.Instance).Where(field => field.FieldType == typeof(Sprite)))
                if ((Sprite)field.GetValue(assets) == null)
                    throw new InvalidOperationException("Missing approved artwork: " + field.Name);
        }

        public static void Validate()
        {
            ValidateAssets(AssetDatabase.LoadAssetAtPath<CastleUiAssets>(AssetsPath));
            if (!EditorBuildSettings.scenes.Any(scene => scene.enabled && scene.path == ScenePath))
                throw new InvalidOperationException("CastleHub scene is missing from the build.");
        }
    }
}
