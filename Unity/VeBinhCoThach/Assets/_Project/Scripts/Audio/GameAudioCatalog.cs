using System;
using UnityEngine;
using VeBinhCoThach.Gameplay;
namespace VeBinhCoThach.Audio
{
    public enum SoundCue { UiClick,UiDeny,UiBack,Build,Upgrade,Sell,ArrowShot,ArrowHit,ArcherSkill,FireShot,FireCharge,FireHit,FrostShot,FrostHit,FrostSkill,LightningShot,LightningHit,LightningCharge,LightningBolt,EnemyDeath,BossArrival,BossDeath,CastleHit,WaveStart,Meteor,MeteorHit,Wind,Barrier,BarrierBlock,Victory,Defeat }
    [Serializable] public sealed class SoundDefinition
    {
        public SoundCue Cue;public AudioClip Clip;[Range(0,1)]public float Gain=.6f;public float MinimumInterval=.05f;public int Priority=2;public bool Combat=true;
    }
    [CreateAssetMenu(menuName="Ve Binh/Audio catalog")]
    public sealed class GameAudioCatalog : ScriptableObject
    {
        public AudioClip MenuMusic,BattleMusic;
        [SerializeField] private AudioClip _campaignMenuMusic;
        [SerializeField] private AudioClip[] _campaignBattleMusic;
        public SoundDefinition[] Effects;
        public Font InterfaceFont;
        public Font HeadingFont;

        public AudioClip MusicForLevel(int level)
        {
            if (level < 1 || level > CampaignRules.LevelCount)
                return _campaignMenuMusic != null ? _campaignMenuMusic : MenuMusic;

            int index = level - 1;
            if (_campaignBattleMusic == null || index >= _campaignBattleMusic.Length)
                return BattleMusic;

            var track = _campaignBattleMusic[index];
            return track != null ? track : BattleMusic;
        }

        public void ConfigureCampaignMusic(AudioClip menu, AudioClip[] battleTracks)
        {
            if (menu == null || battleTracks == null || battleTracks.Length != CampaignRules.LevelCount)
                throw new ArgumentException("Provide a menu track and one track for every campaign level.");
            foreach (var track in battleTracks)
                if (track == null) throw new ArgumentException("A campaign track is missing.", nameof(battleTracks));

            _campaignMenuMusic = menu;
            _campaignBattleMusic = (AudioClip[])battleTracks.Clone();
        }

        public SoundDefinition Find(SoundCue cue){foreach(var sound in Effects)if(sound.Cue==cue)return sound;return null;}
    }
}
