using System;
using UnityEngine;
using VeBinhCoThach.Audio;
using UnityEngine.SceneManagement;
using VeBinhCoThach.Data;
namespace VeBinhCoThach.Gameplay
{
    public enum BattlePhase { Preparation, Fighting, Victory, Defeat }
    public sealed class BattleSession : MonoBehaviour
    {
        [SerializeField] private BattleSettings _settings;
        [SerializeField] private BattleSpawner _spawner;
        [SerializeField] private WaveDirector _waves;
        [SerializeField] private BattleHud _hud;
        [SerializeField] private BattleSelection _selection;
        private DefenderTower[] _towers;
        private int _loadoutMask=15;
        public int LoadoutMask=>_loadoutMask;
        private CampaignProgress _loadedProgress;
        private Transform _towerRoot;
        private ICampaignStore _progress;
        public event Action Changed;
        public BattleSettings Settings=>_settings;
        public BattleSpawner Spawner=>_spawner;
        public WaveDirector Waves=>_waves;
        public BattleWallet Wallet { get; private set; }
        public BattleRoute[] Routes { get; private set; }
        public BattleRoute Route => Routes[0];
        public DefenderKind SelectedKind { get; private set; }
        public BattlePhase Phase { get; private set; }
        public int CastleHealth { get; private set; }
        public int EnemiesDefeated { get; private set; }
        public int BossesDefeated { get; private set; }
        public int SelectedPad { get; private set; }=-1;
        public bool Paused { get; private set; }
        public bool PlacementArmed { get; private set; }
        public int Speed { get; private set; }=1;
        public bool ProgressSaved { get; private set; }
        public string Message { get; private set; }="Chọn một bệ trống để đặt Cung thủ.";
        public string SaveError { get; private set; }
        public bool CanSimulate=>Phase==BattlePhase.Fighting && !Paused;
        public bool CanManage=>(Phase==BattlePhase.Preparation || Phase==BattlePhase.Fighting) && !Paused;
        public DefenderTower SelectedTower=>_towers!=null && SelectedPad>=0?_towers[SelectedPad]:null;
        public void Configure(BattleSettings settings,BattleSpawner spawner,WaveDirector waves,BattleHud hud,BattleSelection selection)
        { _settings=settings;_spawner=spawner;_waves=waves;_hud=hud;_selection=selection; }
        public void UseProgressStore(ICampaignStore store)
        { _progress=store;_loadedProgress=store.Load();if(Wallet!=null){SelectFirstAvailable();NotifyChanged();} }
        public bool IsInLoadout(DefenderKind kind)=>(int)kind>=0&&(int)kind<4&&(_loadoutMask&(1<<(int)kind))!=0;
        public bool CanDeploy(DefenderKind kind)
        {
            if(!IsInLoadout(kind))return false;
            if(kind==DefenderKind.Archer)return true;
            int index=(int)kind;
            if(_settings.SelectedDefenderPrefabs!=null && index>=0 && index<_settings.SelectedDefenderPrefabs.Length && _settings.SelectedDefenderPrefabs[index]!=null)
                return _loadedProgress!=null && _loadedProgress.highestUnlockedLevel>=index+1;
            return kind==DefenderKind.Cannon && _settings.CannonPrefab!=null && _loadedProgress!=null && _loadedProgress.CannonUnlocked;
        }
        public int Price(DefenderKind kind)=>kind==DefenderKind.Archer?_settings.ArcherPrice:(int)kind==1?_settings.CannonPrice:(int)kind==2?140:160;
        public DefenderTier[] Tiers(DefenderKind kind)=>kind==DefenderKind.Archer?_settings.ArcherTiers:(int)kind==1?_settings.CannonTiers:(int)kind==2?_settings.FrostTiers:_settings.LightningTiers;
        public DefenderKind DisplayKind=>SelectedTower==null?SelectedKind:SelectedTower.Kind;
        public string DefenderName=>DefenderRoster.Name(DisplayKind);
        public string SkillName=>DefenderRoster.Skill(DisplayKind);
        public DefenderTier PreviewStats => SelectedTower==null?Tiers(SelectedKind)[0]:SelectedTower.Stats;
        public bool ChooseDefender(DefenderKind kind)
        {
            if(!CanManage || !CanDeploy(kind)) return false;
            PlacementArmed=false;SelectedKind=kind;NotifyChanged();return true;
        }
        public bool BeginPlacement(DefenderKind kind)
        {
            if(!CanManage||!CanDeploy(kind))return false;
            if(PlacementArmed&&SelectedKind==kind){CancelPlacement();return true;}
            if(Wallet.Gold<Price(kind)){GameAudio.Play(SoundCue.UiDeny);SetMessage("Chưa đủ vàng để đặt "+DefenderRoster.Name(kind)+".");return false;}
            SelectedKind=kind;SelectedPad=-1;PlacementArmed=true;NotifyChanged();return true;
        }
        public void CancelPlacement(){if(!PlacementArmed)return;PlacementArmed=false;SelectedPad=-1;NotifyChanged();}
        public DefenderTower TowerAt(int index)=>_towers!=null&&index>=0&&index<_towers.Length?_towers[index]:null;
        public void PreviewPlacementPad(int index)
        {if(PlacementArmed&&CanManage&&TowerAt(index)==null&&index>=0&&index<_towers.Length)_selection.Show(LevelDefinition.MapToWorld(_settings.Level.Pads[index]),PreviewStats.Range);}
        public void ClearPlacementPreview(){if(PlacementArmed)_selection.Show(null,0);}
        private void Start()
        {
            Application.targetFrameRate=60;
            Wallet=new BattleWallet(_settings.StartingGold); CastleHealth=_settings.CastleHealth;
            Phase=BattlePhase.Preparation; Routes=BattleRoute.FromLevel(_settings.Level);
            _towers=new DefenderTower[_settings.Level.Pads.Length];
            _towerRoot=new GameObject("Defenders").transform;_towerRoot.SetParent(transform,false);
            _progress=_progress??new LocalCampaignStore();_loadedProgress=_progress.Load();
            _loadoutMask=CampaignLoadout.MaskFor(_settings.CampaignLevel);SelectFirstAvailable();
            _spawner.Initialize(this);_waves.Initialize(this);_hud.Bind(this);
            Time.timeScale=1; NotifyChanged();
            if(_settings.SelectedAnimations!=null)SelectedPlayerSpells.Attach(this);
        }
        private void SelectFirstAvailable(){for(int i=0;i<4;i++)if(CanDeploy((DefenderKind)i)){SelectedKind=(DefenderKind)i;return;}}
        public void SelectPad(int index)
        {
            if(!CanManage || index<0 || index>=_towers.Length) return;
            if(PlacementArmed&&_towers[index]!=null){SetMessage("Bệ này đã có quân.");return;}
            SelectedPad=index;
            if(PlacementArmed){if(TryBuildSelected()){SelectedPad=-1;NotifyChanged();}return;}
            Message=_towers[index]==null?"Bệ trống — chọn loại quân rồi đặt để bảo vệ tuyến đường.":SelectedTower.DisplayName+" tự chọn quái gần thành nhất trong tầm.";
            NotifyChanged();
        }
        public bool TryBuildSelected()
        {
            if(!CanManage || SelectedPad<0 || SelectedTower!=null || !CanDeploy(SelectedKind)) return false;
            if(!Wallet.TrySpend(Price(SelectedKind))) { GameAudio.Play(SoundCue.UiDeny);SetMessage("Chưa đủ vàng để đặt quân.");return false; }
            DefenderTower prefab=_settings.SelectedDefenderPrefabs!=null && (int)SelectedKind<_settings.SelectedDefenderPrefabs.Length
                ? _settings.SelectedDefenderPrefabs[(int)SelectedKind] : SelectedKind==DefenderKind.Archer?(DefenderTower)_settings.ArcherPrefab:_settings.CannonPrefab;
            var tower=Instantiate(prefab,LevelDefinition.MapToWorld(_settings.Level.Pads[SelectedPad]),Quaternion.identity,_towerRoot);
            tower.Initialize(this,SelectedPad);_towers[SelectedPad]=tower;
            PlacementArmed=false;
            GameAudio.Play(SoundCue.Build);SetMessage("Đã đặt "+tower.DisplayName+". Chọn bệ khác hoặc bắt đầu đợt quái.");return true;
        }
        public bool TryUpgradeSelected()
        {
            if(!CanManage || SelectedTower==null) return false;
            if(!SelectedTower.TryUpgrade()) { GameAudio.Play(SoundCue.UiDeny);SetMessage("Chưa đủ vàng hoặc quân đã đạt cấp tối đa.");return false; }
            GameAudio.Play(SoundCue.Upgrade);SetMessage("Đã nâng cấp "+SelectedTower.DisplayName+" lên cấp "+(SelectedTower.Tier+1)+".");return true;
        }
        public int SelectedSellValue=>SelectedTower==null?0:Mathf.FloorToInt(SelectedTower.InvestedGold*_settings.SellFraction);
        public bool TrySellSelected()
        {
            if(!CanManage || SelectedTower==null) return false;
            int refund=SelectedSellValue; var tower=SelectedTower;
            _towers[SelectedPad]=null; Destroy(tower.gameObject);Wallet.Credit(refund);
            GameAudio.Play(SoundCue.Sell);SetMessage("Đã bán quân, nhận lại "+refund+" vàng.");return true;
        }
        public void StartNextWave()
        {
            if(Phase!=BattlePhase.Preparation || Paused || !_waves.HasNext) return;
            Phase=BattlePhase.Fighting;_waves.Begin();GameAudio.Play(SoundCue.WaveStart);
            SetMessage(_settings.Waves[_waves.WaveNumber-1].Title);
        }
        public void CompleteWave(int bonus)
        {
            if(Phase!=BattlePhase.Fighting) return;
            Wallet.Credit(bonus);
            if(!_waves.HasNext) End(BattlePhase.Victory);
            else { Phase=BattlePhase.Preparation;SetMessage("Sạch quái! +"+bonus+" vàng. Chuẩn bị cho đợt tiếp theo."); }
        }
        public void EnemyKilled(EnemyAgent enemy)
        { GameAudio.Play(enemy.Stats.IsBoss?SoundCue.BossDeath:SoundCue.EnemyDeath);EnemiesDefeated++;if(enemy.Stats.IsBoss)BossesDefeated++;_spawner.Resolve(enemy);Wallet.Credit(enemy.Stats.Bounty);NotifyChanged(); }
        public void EnemyEscaped(EnemyAgent enemy)
        {
            _spawner.Resolve(enemy);
            var spells=GetComponent<SelectedPlayerSpells>();if(spells!=null&&spells.TryBlock())return;
            GameAudio.Play(SoundCue.CastleHit);CastleHealth=Mathf.Max(0,CastleHealth-enemy.Stats.CastleDamage);
            if(CastleHealth==0) End(BattlePhase.Defeat);else SetMessage("Quái đã lọt vào thành! Hãy củng cố phòng tuyến.");
        }
        private void End(BattlePhase phase)
        {
            Phase=phase;Paused=false;Time.timeScale=1;_spawner.StopRemaining();
            GameAudio.Current?.SetBattleResult(phase==BattlePhase.Victory);
            if(phase==BattlePhase.Victory) SaveVictory();
            NotifyChanged();
        }
        public void SaveVictory()
        {
            if(Phase!=BattlePhase.Victory) return;
            try { var progress=_progress.Load();LocalCampaignStore.ApplyVictory(progress,_settings.CampaignLevel);_progress.Save(progress);_loadedProgress=progress;ProgressSaved=true;SaveError=null; }
            catch(Exception e) when(e is System.IO.IOException || e is UnauthorizedAccessException || e is NotSupportedException)
            {ProgressSaved=false;SaveError="Chưa lưu được tiến trình. Bấm Lưu lại để thử lại.";Debug.LogWarning("Campaign save failed: "+e.GetType().Name);}
            NotifyChanged();
        }
        public void TogglePause()
        {
            if(Phase==BattlePhase.Victory || Phase==BattlePhase.Defeat) return;
            Paused=!Paused;Time.timeScale=Paused?0:Speed;GameAudio.Current?.SetBattlePaused(Paused);NotifyChanged();
        }
        public void ToggleSpeed() { Speed=Speed==1?2:1;Time.timeScale=Paused?0:Speed;NotifyChanged(); }
        public EnemyAgent FindTarget(Vector3 origin,float range)=>_spawner.FindTarget(origin,range);
        public void FireArrow(DefenderTower source,EnemyAgent target,int damage,float facing)=>_spawner.Fire(source,target,damage,facing);
        public void ReturnEnemy(EnemyAgent enemy)=>_spawner.Return(enemy);
        public void ReturnArrow(ArrowProjectile arrow)=>_spawner.Return(arrow);
        public void SetMessage(string message) { Message=message;NotifyChanged(); }
        public void NotifyChanged()
        {
            if(_towers!=null)_selection.Show(SelectedPad<0?null:(Vector3?)LevelDefinition.MapToWorld(_settings.Level.Pads[SelectedPad]),PreviewStats.Range);
            Changed?.Invoke();
        }
        public void Retry() { Time.timeScale=1;SceneManager.LoadScene(CampaignRules.SceneName(_settings.CampaignLevel)); }
        public bool ContinueCampaign()
        {
            if(Phase!=BattlePhase.Victory || !ProgressSaved || _settings.CampaignLevel>=CampaignRules.LevelCount)return false;
            Time.timeScale=1;CampaignLoadout.Open(_settings.CampaignLevel+1);return true;
        }
        public void BackToMap() { Time.timeScale=1;SceneManager.LoadScene("LevelSelect"); }
        private void OnDestroy() { Time.timeScale=1; }
    }
}
