using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Audio
{
    [RequireComponent(typeof(AudioSceneEntry))]
    public sealed class AudioSettingsAccess:MonoBehaviour
    {
        private IEnumerator Start()
        {
            yield return null;if(UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="MainMenu")yield break;
            if(UnityEngine.Object.FindFirstObjectByType<BattleCommandHud>()!=null)yield break;
            if(UnityEngine.Object.FindFirstObjectByType<CampaignMapScreen>()!=null)yield break;
            if(UnityEngine.Object.FindFirstObjectByType<CastleHubScreen>()!=null)yield break;
            if(UnityEngine.Object.FindFirstObjectByType<HeroSelectionScreen>()!=null)yield break;
            if(UnityEngine.Object.FindFirstObjectByType<VeBinhCoThach.AR.RelicArScreen>()!=null)yield break;
            var canvas=UnityEngine.Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).FirstOrDefault(c=>c.gameObject.scene==gameObject.scene&&c.isRootCanvas);if(canvas==null||GameAudio.Current==null)yield break;
            var hud=UnityEngine.Object.FindFirstObjectByType<BattleHud>();Transform parent=hud==null?canvas.transform:hud.transform.Find("Safe area/Top bar");if(parent==null)parent=canvas.transform;
            if(hud==null){var safe=canvas.GetComponentInChildren<BattleSafeArea>();if(safe==null){var area=new GameObject("Settings safe area",typeof(RectTransform),typeof(BattleSafeArea));var safeRect=(RectTransform)area.transform;safeRect.SetParent(canvas.transform,false);safeRect.anchorMin=Vector2.zero;safeRect.anchorMax=Vector2.one;safeRect.offsetMin=safeRect.offsetMax=Vector2.zero;safe=area.GetComponent<BattleSafeArea>();}parent=safe.transform;}
            var root=new GameObject("Open audio settings",typeof(RectTransform),typeof(Image),typeof(Button));var rect=root.GetComponent<RectTransform>();rect.SetParent(parent,false);
            if(parent.GetComponent<HorizontalLayoutGroup>()!=null){var element=root.AddComponent<LayoutElement>();element.minWidth=60;element.preferredWidth=68;element.flexibleWidth=0;}
            else{rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(1,1);rect.anchoredPosition=new Vector2(-18,UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="HeroSelect"?-100:-15);rect.sizeDelta=new Vector2(42,42);}
            root.GetComponent<Image>().color=new Color(.1f,.21f,.24f,.96f);var border=root.AddComponent<Outline>();border.effectColor=new Color(.63f,.57f,.4f);border.effectDistance=new Vector2(1,-1);root.GetComponent<Button>().onClick.AddListener(GameAudio.ShowSettings);
            var label=new GameObject("Label",typeof(RectTransform),typeof(Text));var r=label.GetComponent<RectTransform>();r.SetParent(rect,false);r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=r.offsetMax=Vector2.zero;var text=label.GetComponent<Text>();text.font=GameAudio.Current.Catalog.InterfaceFont;text.text="⚙";text.fontSize=26;text.color=new Color(.9f,.81f,.61f);text.alignment=TextAnchor.MiddleCenter;text.raycastTarget=false;root.AddComponent<UiAudioFeedback>();
        }
    }
}
