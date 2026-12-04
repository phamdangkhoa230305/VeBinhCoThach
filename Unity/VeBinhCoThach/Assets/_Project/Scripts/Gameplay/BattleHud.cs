using UnityEngine;
using UnityEngine.UI;
namespace VeBinhCoThach.Gameplay
{
    public enum BattleLabel { Gold,Castle,Wave,Enemies,Hint,SelectionTitle,SelectionStats,ResultTitle,ResultBody,NextWave,Pause,Speed,Upgrade,Sell,Build }
    public enum BattleControl { NextWave,Pause,Speed,Build,Upgrade,Sell,Retry,Menu,ResultMenu,SaveRetry }
    public sealed class BattleHud : MonoBehaviour
    {
        [SerializeField] private Text[] _labels;
        [SerializeField] private Button[] _buttons;
        [SerializeField] private GameObject _resultPanel;
        [SerializeField] private Text _skillLabel;
        [SerializeField] private Image _skillFill;
        [SerializeField] private GameObject _roster;
        [SerializeField] private Button _archerChoice,_cannonChoice;
        [SerializeField] private Text _cannonChoiceLabel;
        [SerializeField] private Image _portrait;
        [SerializeField] private BattleDockAssets _deploymentArt;
        private BattleDeploymentDock _deploymentDock;
        private BattleDefeatPanel _defeatPanel;
        private BattleVictoryPanel _victoryPanel;
        public void ConfigureDeploymentArt(BattleDockAssets art)=>_deploymentArt=art;
        public BattleDeploymentDock DeploymentDock=>_deploymentDock;
        public void ConfigureRoster(GameObject roster,Button archer,Button cannon,Text cannonLabel,Image portrait)
        { _roster=roster;_archerChoice=archer;_cannonChoice=cannon;_cannonChoiceLabel=cannonLabel;_portrait=portrait; }
        private void ChooseArcher() { _battle.ChooseDefender(DefenderKind.Archer); }
        private void ChooseCannon() { _battle.ChooseDefender(DefenderKind.Cannon); }
        private float _nextSkillRefresh;
        private Button[] _extraChoices;
        private void ExtendRoster()
        {
            if(_battle.Settings.SelectedAnimations==null||_cannonChoice==null)return;
            _extraChoices=new Button[2];
            for(int i=0;i<2;i++){
                var kind=(DefenderKind)(i+2);var button=Instantiate(_cannonChoice,_cannonChoice.transform.parent);button.name="Choose "+DefenderRoster.Id(kind);button.onClick=new Button.ButtonClickedEvent();button.onClick.AddListener(()=>_battle.ChooseDefender(kind));
                var label=button.GetComponentInChildren<Text>();label.resizeTextMinSize=12;label.resizeTextMaxSize=19;_extraChoices[i]=button;
            }
        }
        private BattleSession _battle;
        private Button _continue;
        private Text _bossLabel;
        private GameObject _bossPanel;
        private void Continue() { _battle.ContinueCampaign(); }
        private void CreateCampaignControls()
        {
            _continue=Instantiate(Control(BattleControl.ResultMenu),Control(BattleControl.ResultMenu).transform.parent);
            _continue.name="Next campaign level";_continue.onClick=new Button.ButtonClickedEvent();_continue.onClick.AddListener(Continue);
            _continue.GetComponentInChildren<Text>().text="ẢI TIẾP THEO";
            var panel=new GameObject("Boss status",typeof(RectTransform),typeof(Image));
            var rect=panel.GetComponent<RectTransform>();rect.SetParent(transform.Find("Safe area"),false);
            rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,1);rect.anchoredPosition=new Vector2(0,-140);rect.sizeDelta=new Vector2(500,62);
            panel.GetComponent<Image>().color=new Color(.12f,.05f,.09f,.94f);panel.GetComponent<Image>().raycastTarget=false;
            var child=new GameObject("Boss health",typeof(RectTransform),typeof(Text));var r=child.GetComponent<RectTransform>();r.SetParent(rect,false);r.anchorMin=Vector2.zero;r.anchorMax=Vector2.one;r.offsetMin=new Vector2(8,4);r.offsetMax=new Vector2(-8,-4);
            _bossLabel=child.GetComponent<Text>();_bossLabel.font=_labels[0].font;_bossLabel.fontSize=22;_bossLabel.alignment=TextAnchor.MiddleCenter;_bossLabel.color=new Color(1,.73f,.48f);_bossLabel.raycastTarget=false;
            _bossPanel=panel;panel.SetActive(false);
        }
        private void RefreshBoss()
        {
            EnemyAgent boss=null;foreach(var enemy in _battle.Spawner.ActiveEnemies)if(enemy.Alive&&enemy.Stats.IsBoss){boss=enemy;break;}
            _bossPanel.SetActive(boss!=null);if(boss!=null)_bossLabel.text=boss.Stats.DisplayName.ToUpperInvariant()+"\n"+boss.Health+" / "+boss.MaximumHealth;
        }
        public void ConfigureSkillHud(Text label,Image fill) { _skillLabel=label;_skillFill=fill; }
        private void Update()
        {
            if(_battle==null || Time.unscaledTime<_nextSkillRefresh) return;
            _nextSkillRefresh=Time.unscaledTime+.1f;RefreshSkill();RefreshBoss();
        }
        private void RefreshSkill()
        {
            if(_skillLabel==null || _skillFill==null) return;
            var tower=_battle.SelectedTower;
            _skillLabel.text=tower==null ? _battle.SkillName+" • Tự động"+(_battle.DisplayKind==DefenderKind.Archer?" • Liên xạ trên không":" • Kỹ năng riêng")
                : tower.IsUsingSkill ? tower.SkillName.ToUpperInvariant()+" • ĐANG THI TRIỂN"
                : tower.SkillReady ? tower.SkillName+" • SẴN SÀNG"
                : tower.SkillName+" • "+tower.NormalAttacksTowardSkill+" / "+DefenderTower.NormalAttacksPerSkill+" đòn thường";
            _skillLabel.color=tower!=null && tower.IsUsingSkill ? new Color(1,.85f,.45f) : new Color(.64f,.93f,.78f);
            _skillFill.fillAmount=tower==null?0:tower.IsUsingSkill
                ? Mathf.Clamp01(tower.SkillElapsed/tower.SkillDuration)
                : (float)tower.NormalAttacksTowardSkill/DefenderTower.NormalAttacksPerSkill;
            _skillFill.color=tower!=null && tower.IsUsingSkill ? new Color(1,.79f,.35f) : new Color(.34f,.81f,.61f);
        }
        private Text Label(BattleLabel id)=>_labels[(int)id];
        private Button Control(BattleControl id)=>_buttons[(int)id];
        public void Configure(Text[] labels,Button[] buttons,GameObject result)
        { _labels=labels;_buttons=buttons;_resultPanel=result; }
        public void Bind(BattleSession battle)
        {
            _battle=battle; _battle.Changed+=Refresh;
            if(_deploymentArt==null)ExtendRoster();
            else
            {
                _deploymentDock=gameObject.AddComponent<BattleDeploymentDock>();
                _deploymentDock.Initialize(battle,_deploymentArt,(RectTransform)transform.Find("Safe area"),Label(BattleLabel.Gold),Label(BattleLabel.SelectionTitle),Label(BattleLabel.SelectionStats),_skillLabel,_skillFill,Control(BattleControl.Upgrade),Control(BattleControl.Sell),Control(BattleControl.NextWave));
                transform.Find("Safe area/Bottom command bar").gameObject.SetActive(false);
                if(_roster!=null)_roster.SetActive(false);
            }
            CreateCampaignControls();
            var floating=gameObject.AddComponent<BattleCommandHud>();
            floating.Initialize(battle,(RectTransform)transform.Find("Safe area"),_labels[0].font);
            transform.Find("Safe area/Top bar").gameObject.SetActive(false);
            Control(BattleControl.NextWave).gameObject.SetActive(false);
            Control(BattleControl.NextWave).onClick.AddListener(battle.StartNextWave);
            Control(BattleControl.Pause).onClick.AddListener(battle.TogglePause);
            Control(BattleControl.Speed).onClick.AddListener(battle.ToggleSpeed);
            Control(BattleControl.Build).onClick.AddListener(Build);
            Control(BattleControl.Upgrade).onClick.AddListener(Upgrade);
            Control(BattleControl.Sell).onClick.AddListener(Sell);
            Control(BattleControl.Retry).onClick.AddListener(battle.Retry);
            Control(BattleControl.Menu).onClick.AddListener(battle.BackToMap);
            Control(BattleControl.ResultMenu).onClick.AddListener(battle.BackToMap);
            Control(BattleControl.SaveRetry).onClick.AddListener(battle.SaveVictory);
            _defeatPanel=gameObject.AddComponent<BattleDefeatPanel>();
            _defeatPanel.Initialize(battle,transform,_deploymentArt!=null?_deploymentArt.InterfaceFont:_labels[0].font,
                _deploymentArt!=null&&_deploymentArt.HeadingFont!=null?_deploymentArt.HeadingFont:_labels[0].font);
            if(_deploymentArt!=null)
            {
                _victoryPanel=gameObject.AddComponent<BattleVictoryPanel>();
                _victoryPanel.Initialize(battle,transform,_deploymentArt);
            }
            if(_archerChoice!=null)_archerChoice.onClick.AddListener(ChooseArcher);
            if(_cannonChoice!=null)_cannonChoice.onClick.AddListener(ChooseCannon);
            Refresh();
        }
        private void Build() { _battle.TryBuildSelected(); }
        private void Upgrade() { _battle.TryUpgradeSelected(); }
        private void Sell() { _battle.TrySellSelected(); }
        private void Refresh()
        {
            Label(BattleLabel.Gold).text=(_deploymentDock!=null?"":"VÀNG  ")+_battle.Wallet.Gold;
            Label(BattleLabel.Castle).text="THÀNH  "+_battle.CastleHealth+" / "+_battle.Settings.CastleHealth;
            Label(BattleLabel.Castle).color=_battle.CastleHealth<=5?new Color(1,.48f,.4f):new Color(.94f,.88f,.7f);
            Label(BattleLabel.Wave).text="ĐỢT  "+_battle.Waves.WaveNumber+" / "+_battle.Settings.Waves.Length;
            Label(BattleLabel.Enemies).text="QUÁI  "+_battle.Spawner.ActiveCount;
            Label(BattleLabel.Hint).text=_battle.Paused?"ĐÃ TẠM DỪNG — bấm Tiếp tục để chơi tiếp.":_battle.Message;
            Label(BattleLabel.Pause).text=_battle.Paused?"TIẾP TỤC":"TẠM DỪNG";
            Label(BattleLabel.Speed).text="TỐC ĐỘ ×"+_battle.Speed;
            bool over=_battle.Phase==BattlePhase.Victory || _battle.Phase==BattlePhase.Defeat;
            Control(BattleControl.NextWave).interactable=_battle.Phase==BattlePhase.Preparation && !_battle.Paused;
            Label(BattleLabel.NextWave).text=_battle.Phase==BattlePhase.Fighting?"ĐANG GIAO CHIẾN":"BẮT ĐẦU ĐỢT "+(_battle.Waves.WaveNumber+1);
            Control(BattleControl.Pause).interactable=!over;
            Control(BattleControl.Speed).interactable=!over;
            var tower=_battle.SelectedTower;
            bool empty=tower==null;
            Label(BattleLabel.SelectionTitle).text=_battle.SelectedPad<0?_battle.DefenderName.ToUpperInvariant():empty?"BỆ "+(_battle.SelectedPad+1).ToString("00")+" • "+_battle.DefenderName.ToUpperInvariant():tower.DisplayName.ToUpperInvariant()+" • CẤP "+(tower.Tier+1);
            if(_roster!=null&&_deploymentDock==null)
            {
                _roster.SetActive(empty && !over);
                _archerChoice.gameObject.SetActive(_battle.IsInLoadout(DefenderKind.Archer));
                _cannonChoice.gameObject.SetActive(_battle.IsInLoadout(DefenderKind.Fire));
                _archerChoice.interactable=_battle.CanManage&&_battle.CanDeploy(DefenderKind.Archer);
                _cannonChoice.interactable=_battle.CanManage && _battle.CanDeploy(DefenderKind.Cannon);
                _cannonChoiceLabel.text=_battle.CanDeploy(DefenderKind.Cannon)?"HỎA TINH • "+_battle.Settings.CannonPrice+" VÀNG":"HỎA TINH • VƯỢT ẢI RỪNG";
                _archerChoice.GetComponent<Image>().color=_battle.SelectedKind==DefenderKind.Archer?new Color(.36f,.43f,.27f):new Color(.1f,.22f,.24f);
                _cannonChoice.GetComponent<Image>().color=_battle.SelectedKind==DefenderKind.Cannon?new Color(.36f,.43f,.27f):new Color(.1f,.22f,.24f);
            }
            if(_extraChoices!=null)for(int i=0;i<2;i++){
                var kind=(DefenderKind)(i+2);var b=_extraChoices[i];bool unlocked=_battle.CanDeploy(kind);b.gameObject.SetActive(_battle.IsInLoadout(kind));b.interactable=_battle.CanManage&&unlocked;
                b.GetComponentInChildren<Text>().text=DefenderRoster.Name(kind).ToUpperInvariant()+"\n"+(unlocked?_battle.Price(kind)+" VÀNG":"VƯỢT ẢI "+(i+2));
                b.GetComponent<Image>().color=_battle.SelectedKind==kind?new Color(.36f,.43f,.27f):new Color(.1f,.22f,.24f);
            }
            if(_portrait!=null)
            {
                string clip=DefenderRoster.Id(_battle.DisplayKind)+(_battle.Settings.SelectedAnimations!=null?"_portrait":"_idle");
                foreach(var candidate in _battle.Settings.SelectedAnimations!=null?_battle.Settings.SelectedAnimations.Clips:_battle.Settings.Catalog.Clips)
                    if(candidate.Id==clip){_portrait.sprite=candidate.Frames[0];break;}
            }
            var stats=_battle.PreviewStats;
            Label(BattleLabel.SelectionStats).text="Sát thương "+stats.Damage+"   •   Tầm "+stats.Range.ToString("0.0")+"   •   Nhịp bắn "+stats.AttackPeriod.ToString("0.00")+"s";
            if(_battle.DisplayKind==DefenderKind.Cannon)
                Label(BattleLabel.SelectionStats).text="ST "+stats.Damage+" • Tầm "+stats.Range.ToString("0.0")+" • Nhịp "+stats.AttackPeriod.ToString("0.0")+"s • Nổ "+stats.BlastRadius.ToString("0.00")+" • Xuyên giáp "+Mathf.RoundToInt(stats.ArmorPenetration*100)+"%";
            Control(BattleControl.Build).gameObject.SetActive(empty);
            Control(BattleControl.Upgrade).gameObject.SetActive(!empty);
            Control(BattleControl.Sell).gameObject.SetActive(!empty);
            Control(BattleControl.Build).interactable=_battle.CanManage && _battle.SelectedPad>=0 && _battle.CanDeploy(_battle.SelectedKind) && _battle.Wallet.Gold>=_battle.Price(_battle.SelectedKind);
            Label(BattleLabel.Build).text=("ĐẶT "+_battle.DefenderName.ToUpperInvariant())+"\n"+_battle.Price(_battle.SelectedKind)+" VÀNG";
            bool max=!empty && tower.Tier>=tower.Tiers.Length-1;
            Control(BattleControl.Upgrade).interactable=!empty && !max && _battle.CanManage && _battle.Wallet.Gold>=stats.UpgradeCost;
            Label(BattleLabel.Upgrade).text=_deploymentDock!=null?(max?"Tối đa":"Nâng cấp"):max?"CẤP TỐI ĐA":"NÂNG CẤP\n"+stats.UpgradeCost+" VÀNG";
            Control(BattleControl.Sell).interactable=!empty && _battle.CanManage;
            Label(BattleLabel.Sell).text=_deploymentDock!=null?"Bán":"BÁN QUÂN\n+"+_battle.SelectedSellValue+" VÀNG";
            RefreshSkill();
            if(_deploymentDock!=null)_deploymentDock.Refresh();
            _resultPanel.SetActive(_battle.Phase==BattlePhase.Victory&&_victoryPanel==null);
            _defeatPanel.SetVisible(_battle.Phase==BattlePhase.Defeat);
            if(_victoryPanel!=null)_victoryPanel.SetVisible(_battle.Phase==BattlePhase.Victory);
            if(_battle.Phase==BattlePhase.Victory&&_victoryPanel==null)
            {
                _resultPanel.transform.SetAsLastSibling();
                bool won=_battle.Phase==BattlePhase.Victory;
                Label(BattleLabel.ResultTitle).text=won?"CHIẾN THẮNG":"THÀNH ĐÃ THẤT THỦ";
                Label(BattleLabel.ResultTitle).color=won?new Color(1,.84f,.46f):new Color(1,.57f,.46f);
                Label(BattleLabel.ResultBody).text=won
                    ? _battle.Settings.Level.DisplayName+" đã được bảo vệ!\n\n"+CampaignRules.RewardText(_battle.Settings.CampaignLevel)+"\n\n"+(_battle.ProgressSaved?"Tiến trình đã được lưu trên thiết bị.":_battle.SaveError)
                    : "Quái đã phá hủy thành ở đợt "+_battle.Waves.WaveNumber+".\n\nĐặt quân ở các khúc cua để giữ mục tiêu lâu hơn.\nNâng cấp quân và tận dụng vàng sau mỗi đợt.";
                Control(BattleControl.SaveRetry).gameObject.SetActive(won && !_battle.ProgressSaved);
                bool next=won&&_battle.ProgressSaved&&_battle.Settings.CampaignLevel<CampaignRules.LevelCount;
                _continue.gameObject.SetActive(next);
                var retry=(RectTransform)Control(BattleControl.Retry).transform;var menu=(RectTransform)Control(BattleControl.ResultMenu).transform;var onward=(RectTransform)_continue.transform;
                retry.anchoredPosition=new Vector2(next?-290:-170,-215);menu.anchoredPosition=new Vector2(next?0:170,-215);onward.anchoredPosition=new Vector2(290,-215);
                retry.sizeDelta=menu.sizeDelta=onward.sizeDelta=new Vector2(next?260:300,80);
            }
        }
        private void OnDestroy()
        {
            if(_battle==null) return;
            _battle.Changed-=Refresh;
            if(_continue!=null)_continue.onClick.RemoveListener(Continue);
            if(_archerChoice!=null)_archerChoice.onClick.RemoveListener(ChooseArcher);
            if(_cannonChoice!=null)_cannonChoice.onClick.RemoveListener(ChooseCannon);
            Control(BattleControl.NextWave).onClick.RemoveListener(_battle.StartNextWave);
            Control(BattleControl.Pause).onClick.RemoveListener(_battle.TogglePause);
            Control(BattleControl.Speed).onClick.RemoveListener(_battle.ToggleSpeed);
            Control(BattleControl.Build).onClick.RemoveListener(Build);
            Control(BattleControl.Upgrade).onClick.RemoveListener(Upgrade);
            Control(BattleControl.Sell).onClick.RemoveListener(Sell);
            Control(BattleControl.Retry).onClick.RemoveListener(_battle.Retry);
            Control(BattleControl.Menu).onClick.RemoveListener(_battle.BackToMap);
            Control(BattleControl.ResultMenu).onClick.RemoveListener(_battle.BackToMap);
            Control(BattleControl.SaveRetry).onClick.RemoveListener(_battle.SaveVictory);
        }
    }
}
