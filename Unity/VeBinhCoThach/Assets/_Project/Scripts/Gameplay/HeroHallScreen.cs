using System;
using UnityEngine;
using UnityEngine.UI;

namespace VeBinhCoThach.Gameplay
{
    /// <summary>The approved hall: live arena, rank-specific skill details and a bottom roster.</summary>
    public sealed class HeroHallScreen : MonoBehaviour
    {
        private CastleUi _ui;
        private CastleUiAssets _assets;
        private Action<int> _onSelect;
        private HeroSkillArena _arena;
        private Text _name,_role,_skill,_caption,_playLabel;
        private readonly Text[] _labels=new Text[4],_values=new Text[4];
        private readonly Image[] _heroCards=new Image[4],_rankCards=new Image[3];
        private int _hero,_stars=1;
        public int SelectedHero=>_hero;
        public int Stars=>_stars;
        public HeroSkillArena Arena=>_arena;
        private Font Body=>_assets.CampaignBodyFont!=null?_assets.CampaignBodyFont:_assets.InterfaceFont;
        private Font Heading=>_assets.CampaignHeadingFont!=null?_assets.CampaignHeadingFont:Body;
        private static readonly Color Panel=new(.075f,.17f,.21f,.96f),Edge=new(.58f,.56f,.39f),Cream=new(.98f,.9f,.74f);
        private static readonly string[] Roles={"Tầm xa · Mục tiêu đơn","Sát thương vùng · Xuyên giáp","Khống chế · Đóng băng","Đa mục tiêu · Sét phân nhánh"};

        internal void Build(CastleUi ui,CastleUiAssets assets,Action<int> onSelect)
        {
            _ui=ui;_assets=assets;_onSelect=onSelect;
            _ui.Picture(transform,"Hall shade",null,new Rect(0,0,1600,900),false).color=new Color(.025f,.065f,.085f,.72f);
            Label(transform,"Hero hall title","Sảnh Vệ Binh",new Rect(180,34,1240,70),48,Cream,true,true);
            Rule(transform,38,120,1524);
            var arena=PanelAt("Hero arena",new Rect(38,146,966,552));
            var backdrop=_ui.Picture(arena,"Arena hall background",assets.CollectionBackground,new Rect(8,8,950,536),false);
            backdrop.color=new Color(.32f,.43f,.45f,.65f);
            var raw=CastleUi.Rect(arena,"Live skill render",new Rect(8,8,950,472)).gameObject.AddComponent<RawImage>();
            raw.raycastTarget=false;
            _caption=Label(arena,"Hero arena caption","",new Rect(20,480,926,60),36,Cream,true,true);
            _arena=gameObject.AddComponent<HeroSkillArena>();_arena.Configure(assets.Maps[0],raw);
            var info=PanelAt("Hero skill information",new Rect(1026,146,536,552));
            _name=Label(info,"Hall hero name","",new Rect(30,25,476,52),38,Cream,true);
            _role=Label(info,"Hall hero role","",new Rect(30,80,476,34),20,CastleUi.Muted);
            _skill=Label(info,"Hall skill name","",new Rect(30,135,476,65),32,Cream,true);
            Rule(info,30,216,476);
            for(int i=0;i<3;i++)
            {
                int stars=i+1;
                var button=Button(info,"Hall stars "+stars,new Rect(30+i*163,237,150,47),false,()=>SelectStars(stars));
                _rankCards[i]=button.GetComponent<Image>();
                var star=BattleCommandHud.Icon(button.transform,"Rank stars",new Rect(18,12,114,23),BattleHudShape.Shape.Stars);star.SetStars(stars);
            }
            for(int i=0;i<4;i++)
            {
                _labels[i]=Label(info,"Skill stat label "+i,"",new Rect(30,304+i*39,200,34),21,CastleUi.Muted);
                _values[i]=Label(info,"Skill stat value "+i,"",new Rect(231,304+i*39,275,34),22,Cream);
                _values[i].alignment=TextAnchor.MiddleRight;
                if(i<3)Rule(info,30,340+i*39,476,.12f);
            }
            var play=Button(info,"View hero skill",new Rect(30,478,476,51),true,ToggleSkill);
            _playLabel=Label(play.transform,"View hero skill label","Xem kỹ năng",new Rect(0,0,476,51),25,new Color(.08f,.18f,.21f),false,true);
            var roster=PanelAt("Hall bottom roster",new Rect(38,722,1524,136));
            for(int i=0;i<4;i++)
            {
                int hero=i;var bounds=new Rect(12+i*375,12,368,112);
                var button=Button(roster,"Hall choose hero "+i,bounds,false,()=>SelectHero(hero));_heroCards[i]=button.GetComponent<Image>();
                var portrait=_ui.Picture(button.transform,"Hall roster portrait",null,new Rect(12,8,100,96));
                portrait.gameObject.AddComponent<RosterIdleImage>().Configure(assets.Maps[0].SelectedAnimations.Clip(DefenderRoster.Id((DefenderKind)i)+"_idle"));
                Label(button.transform,"Hall roster name",DefenderRoster.Name((DefenderKind)i),new Rect(124,18,230,76),23,Cream);
            }
        }

        private RectTransform PanelAt(string name,Rect bounds)
        {
            var panel=_ui.Card(transform,name,bounds,Panel,false);_ui.PaintCard(panel,Panel,true);
            // A restrained double gold keyline follows the selected preview.
            var edge=CastleUi.Rect(panel.transform,name+" inner border",new Rect(0,0,bounds.width,bounds.height)).gameObject.AddComponent<CampaignPanelBorder>();
            edge.color=Edge;edge.raycastTarget=false;
            return panel.rectTransform;
        }
        private Text Label(Transform parent,string name,string value,Rect bounds,int size,Color color,bool heading=false,bool centre=false)
        {
            var text=_ui.Label(parent,name,value,bounds,size,color,centre?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft);
            text.font=heading?Heading:Body;return text;
        }
        private void Rule(Transform parent,float x,float y,float width,float alpha=.35f)
        {_ui.Picture(parent,"Hall divider",null,new Rect(x,y,width,1),false).color=new Color(Edge.r,Edge.g,Edge.b,alpha);}
        private Button Button(Transform parent,string name,Rect bounds,bool primary,Action action)
        {
            var button=_ui.Button(parent,name,bounds,action);var image=button.GetComponent<Image>();
            if(primary)
            {
                var plate=BattleCommandHud.Plate(button.transform,"Gold button",new Rect(0,0,bounds.width,bounds.height));
                plate.Gradient=true;plate.color=new Color(.95f,.87f,.65f);plate.BottomColor=new Color(.72f,.60f,.37f);plate.Border=new Color(.96f,.87f,.62f);plate.Radius=7;plate.raycastTarget=true;button.targetGraphic=plate;
            }
            else _ui.PaintCard(image,Panel,false);
            return button;
        }
        public bool SelectHero(int hero)
        {
            if(hero<0||hero>3)return false;_hero=hero;
            _arena.Select(_hero,_stars);Refresh();_onSelect?.Invoke(hero);return true;
        }
        public bool SelectStars(int stars)
        {if(stars<1||stars>3)return false;_stars=stars;_arena.Select(_hero,_stars);Refresh();return true;}
        public void ToggleSkill(){if(_arena.Playing)_arena.StopSkill();else _arena.PlaySkill();RefreshPlayLabel();}
        private void Refresh()
        {
            var kind=(DefenderKind)_hero;_name.text=_caption.text=DefenderRoster.Name(kind);_role.text=Roles[_hero];_skill.text=DefenderRoster.Skill(kind);
            var tier=(_hero==0?_assets.Maps[0].ArcherTiers:_hero==1?_assets.Maps[0].CannonTiers:_hero==2?_assets.Maps[0].FrostTiers:_assets.Maps[0].LightningTiers)[_stars-1];
            string Number(float value)=>value.ToString("0.##",System.Globalization.CultureInfo.GetCultureInfo("vi-VN"));
            string damage=(_hero==0?Mathf.RoundToInt(tier.Damage*_assets.Maps[0].ArcherSkill.DamageMultiplier):_hero==1?Mathf.RoundToInt(tier.Damage*SelectedCombatEffects.FireSkillDamageMultiplier):_hero==2?tier.Damage*SelectedCombatEffects.FrostSkillDamageMultiplier:tier.Damage*LightningBranchEffect.SkillDamageMultiplier).ToString();
            string[] labels,values;
            if(_hero==0)
            {int count=_assets.Maps[0].ArcherSkill.ReleaseTimes.Length;labels=new[]{"Sát thương","Loạt bắn","Tầm đánh","Mục tiêu"};values=new[]{damage+" / mũi tên",count+" mũi · tối đa "+(int.Parse(damage)*count),Number(tier.Range),"Địch trong tầm"};}
            else if(_hero==1)
            {labels=new[]{"Sát thương","Bán kính nổ","Tầm đánh","Xuyên giáp"};values=new[]{damage+" / địch",Number(tier.BlastRadius*SelectedCombatEffects.FireSkillRadiusMultiplier),Number(tier.Range),"100%"};}
            else if(_hero==2)
            {labels=new[]{"Sát thương","Phạm vi","Đóng băng","Mục tiêu"};values=new[]{damage+" / địch","Bán kính "+Number(tier.Range),"1,5 giây","Mọi địch trong vùng"};}
            else
            {labels=new[]{"Sát thương","Phạm vi","Số lần đánh","Mục tiêu"};values=new[]{damage+" / địch","Bán kính "+Number(tier.Range),"1 lần / địch","Mọi địch trong vùng"};}
            for(int i=0;i<4;i++){_labels[i].text=labels[i];_values[i].text=values[i];_ui.PaintCard(_heroCards[i],Panel,i==_hero);}
            for(int i=0;i<3;i++)_ui.PaintCard(_rankCards[i],Panel,i+1==_stars);
            RefreshPlayLabel();
        }
        private void RefreshPlayLabel(){string label=_arena.Playing?"Dừng xem":"Xem kỹ năng";if(_playLabel.text!=label)_playLabel.text=label;}
        private void Update()=>RefreshPlayLabel();
    }
}
