using UnityEngine;
using UnityEngine.UI;
using VeBinhCoThach.AR;

namespace VeBinhCoThach.Gameplay
{
    public sealed class BattleVictoryPanel : MonoBehaviour
    {
        private BattleResultFrame _frame;
        private BattleSession _battle;
        private Text _wave,_saveStatus,_completion;
        private RectTransform _flag;
        public bool IsOpen=>_frame!=null&&_frame.IsOpen;
        public RectTransform Card=>_frame.Card;
        public Text StageLabel {get;private set;}
        public Image HeroPortrait {get;private set;}
        public Image RelicPortrait {get;private set;}
        public Text HeroName {get;private set;}
        public Text RelicName {get;private set;}
        public Button NextButton {get;private set;}
        public Button RetryButton {get;private set;}
        public Button ExitButton {get;private set;}
        public Button SaveRetryButton {get;private set;}

        public void Initialize(BattleSession battle,Transform parent,BattleDockAssets art)
        {
            _battle=battle;int level=battle.Settings.CampaignLevel;bool final=level==CampaignRules.LevelCount;
            Font heading=art.HeadingFont!=null?art.HeadingFont:art.InterfaceFont;
            _frame=new BattleResultFrame(battle,parent,art.InterfaceFont,heading,true,684);
            StageLabel=BattleDockUi.Text(Card,"Victory stage",new Rect(30,207,520,52),("Ải "+level+" · "+battle.Settings.Level.DisplayName).Normalize(System.Text.NormalizationForm.FormC),heading,29,BattleResultFrame.Cream,TextAnchor.MiddleCenter);
            var waveGroup=BattleDockUi.Rect(Card,"Victory wave group",new Rect(0,267,580,36));
            _wave=BattleDockUi.Text(waveGroup,"Victory wave",new Rect(0,0,200,36),"",art.InterfaceFont,21,new Color(.74f,.81f,.74f),TextAnchor.MiddleLeft);
            _flag=BattleCommandHud.Icon(waveGroup,"Victory wave flag",new Rect(0,6,21,23),BattleHudShape.Shape.Flag).rectTransform;
            Rule(324);Rule(514);
            BattleDockUi.Text(Card,"Reward heading",new Rect(34,338,512,36),"PHẦN THƯỞNG",art.InterfaceFont,22,new Color(.84f,.75f,.53f),TextAnchor.MiddleCenter);
            if(!final)
            {
                HeroPortrait=BattleDockUi.Image(Card,"Unlocked hero portrait",new Rect(116,392,80,80),art.Portraits[level]);HeroPortrait.preserveAspect=true;
                HeroName=BattleDockUi.Text(Card,"Unlocked hero name",new Rect(34,479,244,37),DefenderRoster.Name((DefenderKind)level),art.InterfaceFont,24,BattleResultFrame.Cream,TextAnchor.MiddleCenter);
            }
            float relicX=final?248:382;
            var relicFrame=BattleCommandHud.Plate(Card,"Circular relic frame",new Rect(relicX,390,84,84));
            relicFrame.Radius=42;relicFrame.Border=BattleResultFrame.Gold;relicFrame.Gradient=true;
            relicFrame.color=new Color(.23f,.38f,.31f);relicFrame.BottomColor=new Color(.09f,.19f,.23f);
            relicFrame.gameObject.AddComponent<Mask>().showMaskGraphic=true;
            var clip=battle.Settings.SelectedAnimations.Clip("relic_"+RelicArInfo.Id(level-1));
            RelicPortrait=BattleDockUi.Image(relicFrame.transform,"Relic portrait",new Rect(0,0,84,84),clip.Frames[0]);RelicPortrait.preserveAspect=true;
            RelicName=BattleDockUi.Text(Card,"Reward relic name",new Rect(final?168:302,479,244,37),RelicArInfo.Name(level-1),art.InterfaceFont,24,BattleResultFrame.Cream,TextAnchor.MiddleCenter);
            _saveStatus=BattleDockUi.Text(Card,"Victory save error",new Rect(34,261,512,52),"",art.InterfaceFont,18,new Color(1,.76f,.60f),TextAnchor.MiddleCenter);
            _saveStatus.gameObject.SetActive(false);
            NextButton=_frame.ActionButton("Next campaign level","Ải tiếp theo",new Rect(34,537,512,60),true,()=>battle.ContinueCampaign(),26);
            SaveRetryButton=_frame.ActionButton("Retry saving victory","Lưu lại tiến trình",new Rect(34,537,512,60),true,battle.SaveVictory,25);
            _completion=BattleDockUi.Text(Card,"Campaign completed",new Rect(34,537,512,60),"Đã hoàn thành 4 ải",heading,25,BattleResultFrame.Cream,TextAnchor.MiddleCenter);
            _completion.gameObject.SetActive(false);
            RetryButton=_frame.ActionButton("Retry victorious battle","Chơi lại",new Rect(34,616,246,45),false,battle.Retry,23);
            ExitButton=_frame.ActionButton("Back from victory","Thoát",new Rect(300,616,246,45),false,battle.BackToMap,23);
        }

        private void Rule(float y)
        {
            var line=BattleCommandHud.Plate(Card,"Reward divider "+y,new Rect(34,y,512,1));
            line.Radius=0;line.Stroke=0;line.color=new Color(.76f,.67f,.44f,.28f);
        }

        public void SetVisible(bool visible)
        {
            bool wasOpen=IsOpen;
            if(visible)
            {
                bool saved=_battle.ProgressSaved,final=_battle.Settings.CampaignLevel==CampaignRules.LevelCount;
                NextButton.gameObject.SetActive(saved&&!final);SaveRetryButton.gameObject.SetActive(!saved);
                _completion.gameObject.SetActive(saved&&final);
                _wave.gameObject.SetActive(saved);_flag.gameObject.SetActive(saved);_saveStatus.gameObject.SetActive(!saved);
                _saveStatus.text=_battle.SaveError??"Chưa lưu được tiến trình. Hãy thử lưu lại.";
                _wave.text=_battle.Waves.WaveNumber+" / "+_battle.Settings.Waves.Length+" đợt";
                float width=_wave.preferredWidth,start=(580-width-33)*.5f;
                _wave.rectTransform.anchoredPosition=new Vector2(start+33,0);_wave.rectTransform.sizeDelta=new Vector2(width+1,36);
                _flag.anchoredPosition=new Vector2(start,-6);
                var primary=saved?(final?null:NextButton):SaveRetryButton;
                RetryButton.navigation=new Navigation{mode=Navigation.Mode.Explicit,selectOnRight=ExitButton,selectOnUp=primary};
                ExitButton.navigation=new Navigation{mode=Navigation.Mode.Explicit,selectOnLeft=RetryButton,selectOnUp=primary};
            }
            _frame.SetVisible(visible);
            if(visible&&!wasOpen){if(!_battle.ProgressSaved)SaveRetryButton.Select();else if(NextButton.gameObject.activeSelf)NextButton.Select();else RetryButton.Select();}
        }
        private void LateUpdate(){if(IsOpen)_frame.Fit();}
        private void OnDestroy(){_frame?.Dispose();}
    }
}
