using UnityEngine;
using UnityEngine.UI;

namespace VeBinhCoThach.Gameplay
{
    public sealed class BattleDefeatPanel : MonoBehaviour
    {
        private BattleResultFrame _frame;
        private BattleSession _battle;
        private RectTransform _flag;
        public bool IsOpen=>_frame!=null&&_frame.IsOpen;
        public RectTransform Card=>_frame.Card;
        public Text StageLabel {get;private set;}
        public Text WaveLabel {get;private set;}
        public Button RetryButton {get;private set;}
        public Button ExitButton {get;private set;}

        public void Initialize(BattleSession battle,Transform parent,Font bodyFont,Font headingFont)
        {
            _battle=battle;_frame=new BattleResultFrame(battle,parent,bodyFont,headingFont,false,466);
            StageLabel=BattleDockUi.Text(Card,"Defeat stage",new Rect(30,233,520,60),"",headingFont,31,BattleResultFrame.Cream,TextAnchor.MiddleCenter);
            var waveGroup=BattleDockUi.Rect(Card,"Defeat wave group",new Rect(0,300,580,39));
            WaveLabel=BattleDockUi.Text(waveGroup,"Defeat wave",new Rect(0,0,200,39),"",bodyFont,23,new Color(.85f,.84f,.70f),TextAnchor.MiddleLeft);
            _flag=BattleCommandHud.Icon(waveGroup,"Defeat wave flag",new Rect(0,7,23,25),BattleHudShape.Shape.Flag).rectTransform;
            RetryButton=_frame.ActionButton("Retry defeated battle","Chơi lại",new Rect(34,370,246,69),true,battle.Retry);
            ExitButton=_frame.ActionButton("Back from defeat","Thoát",new Rect(300,370,246,69),false,battle.BackToMap);
            RetryButton.navigation=new Navigation{mode=Navigation.Mode.Explicit,selectOnRight=ExitButton};
            ExitButton.navigation=new Navigation{mode=Navigation.Mode.Explicit,selectOnLeft=RetryButton};
        }

        public void SetVisible(bool visible)
        {
            bool wasOpen=IsOpen;
            if(visible&&!wasOpen)
            {
                StageLabel.text=("Ải "+_battle.Settings.CampaignLevel+" · "+_battle.Settings.Level.DisplayName).Normalize(System.Text.NormalizationForm.FormC);
                WaveLabel.text="Đợt  "+_battle.Waves.WaveNumber+" / "+_battle.Settings.Waves.Length;
                float width=WaveLabel.preferredWidth,start=(580-width-35)*.5f;
                WaveLabel.rectTransform.anchoredPosition=new Vector2(start+35,0);WaveLabel.rectTransform.sizeDelta=new Vector2(width+1,39);
                _flag.anchoredPosition=new Vector2(start,-7);
            }
            _frame.SetVisible(visible);if(visible&&!wasOpen)RetryButton.Select();
        }
        private void LateUpdate(){if(IsOpen)_frame.Fit();}
        private void OnDestroy(){_frame?.Dispose();}
    }
}
