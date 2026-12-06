using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using VeBinhCoThach.Core;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Editor
{
    public static class MainMenuStorySetup
    {
        private const string Art = "Assets/_Project/Art/MainMenuStory/";
        public const string ContentPath = "Assets/_Project/ScriptableObjects/MenuStoryContent.asset";
        [MenuItem("Ve Binh/UI/Install approved story and exit menu")]
        public static void Install()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) throw new InvalidOperationException("Stop Play Mode before changing the menu scene.");
            if (!EditorSceneManager.SaveOpenScenes()) throw new InvalidOperationException("Could not preserve the open scenes.");
            foreach (string path in Directory.GetFiles(Art, "*.png"))
            {
                string assetPath = path.Replace('\\', '/');
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
                var importer = (TextureImporter)AssetImporter.GetAtPath(assetPath);
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.npotScale = TextureImporterNPOTScale.None;
                importer.maxTextureSize = 4096;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.SaveAndReimport();
            }
            var content = AssetDatabase.LoadAssetAtPath<MenuStoryContent>(ContentPath);
            if (content == null) { content = ScriptableObject.CreateInstance<MenuStoryContent>(); AssetDatabase.CreateAsset(content, ContentPath); }
            content.CastleAssets = AssetDatabase.LoadAssetAtPath<CastleUiAssets>(CastleHubSetup.AssetsPath);
            content.GuideArt = AssetDatabase.LoadAssetAtPath<BattleDockAssets>("Assets/_Project/ScriptableObjects/Gameplay/BattleDockArt.asset");
            // Nested Rect values require Unity's version tag before their browser-style fields.
            string layoutJson = File.ReadAllText(Art + "layout-source.json")
                .Replace("\"x\":", "\"serializedVersion\":\"2\",\"x\":");
            content.Layout = JsonUtility.FromJson<MenuStoryLayout>(layoutJson);
            if (content.CastleAssets == null || content.Layout.chapters.Length != 4 || content.Layout.tabs.Length != 4 || content.Layout.reader.width < 800 || content.Layout.menu.start.width <= 0)
                throw new InvalidOperationException("Story menu requires the approved four maps and four chapters.");
            content.Backdrop = Sprite("modal-backdrop"); content.ReaderFrame = Sprite("reader-frame");
            content.ReaderClose = Sprite("reader-close"); content.LandShade = Sprite("land-shade");
            content.SelectedChapter = Sprite("chapter-selected"); content.NormalChapter = Sprite("chapter-normal");
            content.QuitFrame = Sprite("quit-frame"); content.QuitCancel = Sprite("quit-cancel");
            content.QuitConfirm = Sprite("quit-confirm"); content.PowerIcon = Sprite("power-icon");
            for (int i = 0; i < 4; i++)
            {
                content.Layout.chapters[i].TitleArt = Sprite("story-title-" + i);
                content.Layout.chapters[i].RegionArt = Sprite("region-title-" + i);
            }
            foreach (var field in typeof(MenuStoryContent).GetFields().Where(field => field.FieldType == typeof(UnityEngine.Sprite)))
                if (field.GetValue(content) == null) throw new InvalidOperationException("Missing story artwork: " + field.Name);
            EditorUtility.SetDirty(content); AssetDatabase.SaveAssets();
            var scene = EditorSceneManager.OpenScene("Assets/_Project/Scenes/MainMenu.unity");
            ApplyToOpenMenu(content);
            EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene);
            Debug.Log("APPROVED_MENU_INSTALLED: four story chapters, four matching secondary buttons, confirmed native application exit, compact castle hall.");
        }

        private static Sprite Sprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(Art + name + ".png") ?? throw new InvalidOperationException("Missing " + name);

        public static void ApplyToOpenMenu(MenuStoryContent content)
        {
            var canvas = UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include).Single(canvas => canvas.isRootCanvas && canvas.gameObject.scene.name == "MainMenu");
            var root = canvas.transform;
            var guide = root.Find("Cách chơi").GetComponent<Button>();
            var settings = root.Find("Cài đặt").GetComponent<Button>();
            var story = ExtraButton(root, guide, "Cốt truyện");
            var exit = ExtraButton(root, guide, "Thoát");
            var layout = content.Layout.menu;
            Button(guide, layout.guide, Sprite("guide-button"));
            Button(settings, layout.settings, Sprite("settings-button"));
            Button(story, layout.story, Sprite("story-button"));
            Button(exit, layout.exit, Sprite("exit-button"));
            Bounds((RectTransform)root.Find("BẮT ĐẦU"), layout.start);
            var title = root.GetComponentsInChildren<Image>(true).First(image => image.sprite != null && image.sprite.name == "menu-title");
            Bounds(title.rectTransform, layout.logo);
            var panels = canvas.GetComponent<MainMenuPanels>();
            if (panels == null) panels = canvas.gameObject.AddComponent<MainMenuPanels>();
            panels.Configure(content, story, exit);
            ApplyGuide(panels);
        }

        public static void ApplyGuide(MainMenuPanels panels)
        {
            var root = panels.transform;
            var guide = root.Find("Cách chơi").GetComponent<Button>();
            var guideCard = (RectTransform)root.Find("CÁCH CHƠI");
            var closeGuide = guideCard.Find("ĐÓNG").GetComponent<Button>();
            foreach (var link in guide.GetComponents<PanelLink>().Concat(closeGuide.GetComponents<PanelLink>()))
                UnityEngine.Object.DestroyImmediate(link);
            var guideBody = guideCard.GetComponentsInChildren<Text>(true).Single(text => text.text.StartsWith("1.", StringComparison.Ordinal));
            guideBody.text = "1. Bấm Bắt đầu, chọn ải và chuẩn bị đội hình.\n"
                + "2. Chạm chân dung tướng rồi chạm bệ trống để đặt.\n"
                + "3. Chạm tướng trên bệ để nâng cấp, bán hoặc xem hồi chiêu.\n"
                + "4. Tướng tự dùng kỹ năng sau ba đòn đánh thường.\n"
                + "5. Nút Kích hoạt mở vùng vẽ. Vẽ đúng ký hiệu để tự tung phép.\n"
                + "6. Thắng ải để mở tướng, khu vực và cổ vật.";
            panels.ConfigureGuide(guide, closeGuide, guideCard);
            panels.ApplyMenuPresentation();
            EditorUtility.SetDirty(panels);
        }

        private static Button ExtraButton(Transform root, Button template, string name)
        {
            var existing = root.Find(name);
            if (existing != null) return existing.GetComponent<Button>();
            var button = UnityEngine.Object.Instantiate(template, root);
            button.name = name;
            // The controller emblem belongs only to the guide, not buttons cloned from it.
            var copiedBadge=button.transform.Find("Approved button artwork/Menu icon badge");
            if(copiedBadge!=null)UnityEngine.Object.DestroyImmediate(copiedBadge.gameObject);
            foreach (var link in button.GetComponents<PanelLink>()) UnityEngine.Object.DestroyImmediate(link);
            button.onClick = new Button.ButtonClickedEvent();
            button.GetComponentInChildren<Text>().text = name;
            return button;
        }

        private static void Bounds(RectTransform rect, Rect bounds)
        {
            rect.anchorMin = rect.anchorMax = rect.pivot = Vector2.one * .5f;
            rect.anchoredPosition = new Vector2(bounds.center.x - 800, 450 - bounds.center.y) * 1.2f;
            rect.sizeDelta = bounds.size * 1.2f;
        }

        private static void Button(Button button, Rect bounds, Sprite sprite)
        {
            Bounds((RectTransform)button.transform, bounds);
            var art = button.transform.Find("Approved button artwork").GetComponent<Image>();
            art.sprite = sprite; art.color = Color.white;
            art.rectTransform.anchoredPosition = Vector2.zero;
            art.rectTransform.sizeDelta = (bounds.size + Vector2.one * 20) * 1.2f;
            button.targetGraphic = art;
            var label = button.GetComponentInChildren<Text>();
            label.text = button.name; label.fontSize = 20; label.fontStyle = FontStyle.Normal;
            label.alignment = TextAnchor.MiddleCenter;
        }
    }
}
