using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using VeBinhCoThach.Data;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Editor
{
    public static class ArcherSkillSetup
    {
        private const string Root="Assets/_Project/";
        [MenuItem("Ve Binh/Gameplay/Configure archer skill")]
        public static void Apply()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode)
                throw new System.InvalidOperationException("Stop Play Mode before configuring skill.");
            var settings=AssetDatabase.LoadAssetAtPath<BattleSettings>(Root+"ScriptableObjects/Gameplay/ForestBattle.asset");
            Undo.RecordObject(settings,"Configure archer skill");
            if(settings.ArcherSkill==null) settings.ArcherSkill=new ArcherSkillSettings();
            settings.ArcherSkill.Animation=settings.Catalog.Clips.Single(c=>c.Id=="archer_skill");
            settings.ArcherSkill.ArrowVfx=settings.Catalog.Clips.Single(c=>c.Id=="archer_vfx");
            EditorUtility.SetDirty(settings);AssetDatabase.SaveAssets();
            var scene=EditorSceneManager.OpenScene(Root+"Scenes/ForestBattle.unity");
            var hud=Object.FindFirstObjectByType<BattleHud>();
            ConfigureHud(hud);
            EditorSceneManager.MarkSceneDirty(scene);EditorSceneManager.SaveScene(scene);
            Debug.Log("VE_BINH_ARCHER_SKILL_CONFIGURED: approved clips preserved.");
        }
        internal static void ConfigureHud(BattleHud hud)
        {
            var details=hud.transform.GetComponentsInChildren<Transform>(true).Single(t=>t.name=="Selected defender");
            var texts=details.GetComponentsInChildren<Text>();
            var title=texts.Single(t=>t.text=="CUNG THỦ GIÓ");
            var stats=texts.Single(t=>t!=title && t.name!="Archer skill status");
            SetHeight(title.gameObject,30);SetHeight(stats.gameObject,29);
            var labelTransform=details.Find("Archer skill status");
            Text label;
            if(labelTransform==null)
            {
                var obj=new GameObject("Archer skill status",typeof(RectTransform),typeof(Text),typeof(LayoutElement));
                Undo.RegisterCreatedObjectUndo(obj,"Add skill status");obj.transform.SetParent(details,false);
                label=obj.GetComponent<Text>();
            }
            else label=labelTransform.GetComponent<Text>();
            label.font=stats.font;label.fontSize=20;label.alignment=TextAnchor.MiddleCenter;
            label.color=new Color(.64f,.93f,.78f);label.raycastTarget=false;
            label.text="Liên Xạ Truy Phong • Tự động • 3 tên gió";
            SetHeight(label.gameObject,29);
            var track=details.Find("Archer skill cooldown");
            if(track==null)
            {
                var obj=new GameObject("Archer skill cooldown",typeof(RectTransform),typeof(Image),typeof(LayoutElement));
                Undo.RegisterCreatedObjectUndo(obj,"Add skill cooldown");obj.transform.SetParent(details,false);track=obj.transform;
            }
            track.GetComponent<Image>().color=new Color(.055f,.12f,.14f);track.GetComponent<Image>().raycastTarget=false;
            SetHeight(track.gameObject,7);
            var fill=track.Find("Fill");
            if(fill==null)
            {
                var obj=new GameObject("Fill",typeof(RectTransform),typeof(Image));obj.transform.SetParent(track,false);fill=obj.transform;
            }
            var rect=(RectTransform)fill;rect.anchorMin=Vector2.zero;rect.anchorMax=Vector2.one;rect.offsetMin=rect.offsetMax=Vector2.zero;
            var image=fill.GetComponent<Image>();
            // Filled Image requires a sprite; reuse the existing built-in UI sprite.
            image.sprite=UnityEditor.AssetDatabase.GetBuiltinExtraResource<Sprite>("UI/Skin/UISprite.psd");
            image.type=Image.Type.Filled;image.fillMethod=Image.FillMethod.Horizontal;image.fillOrigin=0;image.fillAmount=0;
            image.color=new Color(.34f,.81f,.61f);image.raycastTarget=false;
            Undo.RecordObject(hud,"Wire skill HUD");hud.ConfigureSkillHud(label,image);EditorUtility.SetDirty(hud);

        }
        private static void SetHeight(GameObject obj,float height)
        {
            var layout=obj.GetComponent<LayoutElement>()??obj.AddComponent<LayoutElement>();
            layout.minHeight=height;layout.preferredHeight=height;layout.flexibleHeight=0;
        }
    }
}
