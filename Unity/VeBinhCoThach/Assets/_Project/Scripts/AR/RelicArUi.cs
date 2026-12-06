using System;
using UnityEngine;
using UnityEngine.UI;
using VeBinhCoThach.Audio;
using VeBinhCoThach.Gameplay;
using VeBinhCoThach.Core;

namespace VeBinhCoThach.AR
{
    // Approved "Ấn chú" layout. Gallery artwork never implies a tracked AR pose.
    internal sealed class RelicArUi : IDisposable
    {
        private readonly CastleUi _ui;
        private readonly RelicArScreen _screen;
        private readonly Font _body,_heading;
        private readonly Text _status,_title;
        private readonly Button _scan;
        private readonly Button[] _choices=new Button[RelicArInfo.Count];
        private readonly BattleHudShape[] _cards=new BattleHudShape[RelicArInfo.Count];
        private readonly Text[] _locks=new Text[RelicArInfo.Count];
        private readonly GameObject _backdrop,_reticle,_gallery;
        private readonly AnimatedGalleryItem _portrait;
        private int _selected=-1;
        private static readonly Color Panel=new(.075f,.17f,.21f,.96f);
        private static readonly Color Cream=new(1,.94f,.81f);
        private static readonly Color Edge=new(.78f,.67f,.43f);

        public RelicArUi(RelicArScreen screen,Font font)
        {
            _screen=screen;
            _body=screen.Assets.CampaignBodyFont!=null?screen.Assets.CampaignBodyFont:font;
            _heading=screen.Assets.CampaignHeadingFont!=null?screen.Assets.CampaignHeadingFont:_body;
            _ui=new CastleUi(screen.transform,_body);
            var stage=_ui.Stage;
            // Cover the whole camera area, including ultrawide sides, only in fallback mode.
            var background=_ui.Picture(screen.transform,"AR hall backdrop",screen.Assets.CollectionBackground,new Rect(0,0,1600,900),false);
            background.rectTransform.anchorMin=Vector2.zero;background.rectTransform.anchorMax=Vector2.one;
            background.rectTransform.offsetMin=background.rectTransform.offsetMax=Vector2.zero;
            background.transform.SetAsFirstSibling();_backdrop=background.gameObject;
            var shade=_ui.Picture(background.transform,"AR hall shade",null,new Rect(0,0,1600,900),false);
            shade.rectTransform.anchorMin=Vector2.zero;shade.rectTransform.anchorMax=Vector2.one;
            shade.rectTransform.offsetMin=shade.rectTransform.offsetMax=Vector2.zero;
            shade.color=new Color(.02f,.055f,.075f,.82f);

            var back=Control(stage,"Return from relic AR",new Rect(30,26,54,54),screen.Return);
            Label(back.transform,"AR back arrow","←",new Rect(0,0,54,54),32,CastleUi.Gold,TextAnchor.MiddleCenter);
            var settings=Control(stage,"Open audio settings",new Rect(1516,26,54,54),GameAudio.ShowSettings);
            BattleCommandHud.Icon(settings.transform,"Settings gear",new Rect(12,12,30,30),BattleHudShape.Shape.Gear);
            var heading=Plate(stage,"AR heading",new Rect(575,28,450,86),Panel,Edge,7);
            Label(heading.transform,"AR heading label","Cổ vật AR",new Rect(12,0,426,86),38,Cream,TextAnchor.MiddleCenter,true);

            var ornament=CastleUi.Rect(stage,"AR display ornament",new Rect(590,139,420,420));
            var halo=BattleCommandHud.Icon(ornament,"AR gold halo",new Rect(0,0,420,420),BattleHudShape.Shape.Ring);
            halo.color=new Color(Edge.r,Edge.g,Edge.b,.32f);halo.Border=Color.clear;halo.Stroke=1;
            BattleCommandHud.Icon(ornament,"AR halo top diamond",new Rect(202,1,16,16),BattleHudShape.Shape.Diamond);
            BattleCommandHud.Icon(ornament,"AR halo bottom diamond",new Rect(202,403,16,16),BattleHudShape.Shape.Diamond);
            var plinth=BattleCommandHud.Icon(ornament,"AR display plinth",new Rect(30,383,360,57),BattleHudShape.Shape.EllipseRing);
            plinth.color=new Color(Edge.r,Edge.g,Edge.b,.75f);plinth.Stroke=1.4f;
            _gallery=CastleUi.Rect(ornament,"AR gallery fallback",new Rect(32,20,356,356)).gameObject;
            var portrait=_ui.Picture(_gallery.transform,"AR selected relic portrait",null,new Rect(0,0,356,356));
            _portrait=portrait.gameObject.AddComponent<AnimatedGalleryItem>();

            _reticle=CastleUi.Rect(stage,"Marker scan reticle",new Rect(605,175,390,330)).gameObject;
            ScanCorners(_reticle.transform,390,330,CastleUi.Gold);
            _title=Label(stage,"AR relic title","Cổ vật AR",new Rect(260,566,1080,60),42,Cream,TextAnchor.MiddleCenter,true);
            var status=Plate(stage,"AR status panel",new Rect(280,620,1040,59),new Color(.035f,.09f,.12f,.84f),Color.clear,10);
            status.Stroke=0;
            _status=Label(status.transform,"AR status","",new Rect(20,4,1000,51),21,new Color(.88f,.94f,.93f),TextAnchor.MiddleCenter);
            Rule(stage,665,689,113);Rule(stage,822,689,113);
            BattleCommandHud.Icon(stage,"AR caption jewel",new Rect(795,684,10,10),BattleHudShape.Shape.Diamond);

            var dock=Plate(stage,"AR relic dock",new Rect(145,704,1310,106),new Color(.12f,.23f,.27f,.96f),Edge,12);
            for(int i=0;i<RelicArInfo.Count;i++)
            {
                int index=i;
                var b=_ui.Button(dock.transform,"Select AR relic "+i,new Rect(14+i*322,13,316,80),()=>screen.SelectRelic(index));_choices[i]=b;
                _cards[i]=Plate(b.transform,"AR relic card "+i,new Rect(0,0,316,80),Panel,new Color(.38f,.51f,.52f,.7f),9);
                _cards[i].raycastTarget=true;b.targetGraphic=_cards[i];
                var image=_ui.Picture(b.transform,"AR relic icon "+i,null,new Rect(10,5,74,70));
                image.gameObject.AddComponent<AnimatedGalleryItem>().Configure(Clip(i));
                Label(b.transform,"AR choice name "+i,RelicArInfo.Name(i),new Rect(92,9,212,55),23,Cream,TextAnchor.MiddleLeft);
                _locks[i]=Label(b.transform,"AR choice unlock "+i,"",new Rect(92,53,212,23),16,CastleUi.Muted,TextAnchor.MiddleLeft);
            }
            // Same gold primary finish as the hero hall; centred below the relic list.
            _scan=_ui.Button(stage,"Retry relic AR",new Rect(690,828,220,53),screen.Restart);
            var shadow=Plate(_scan.transform,"AR scan button shadow",new Rect(0,4,220,53),new Color(.48f,.40f,.24f),Color.clear,8);
            shadow.Stroke=0;
            var plate=Plate(_scan.transform,"AR scan button plate",new Rect(0,0,220,53),new Color(.95f,.87f,.65f),new Color(.96f,.87f,.62f),7);
            plate.Gradient=true;plate.BottomColor=new Color(.72f,.60f,.37f);plate.raycastTarget=true;_scan.targetGraphic=plate;
            var scan=CastleUi.Rect(_scan.transform,"AR scan icon",new Rect(64,17,20,20));ScanCorners(scan,20,20,new Color(.08f,.18f,.21f),5,1.5f);
            Label(_scan.transform,"Retry label","Quét",new Rect(96,0,83,53),25,new Color(.08f,.18f,.21f),TextAnchor.MiddleLeft);
        }

        private VeBinhCoThach.Data.SpriteClipDefinition Clip(int index)=>_screen.Assets.Maps[0].SelectedAnimations.Clip("relic_"+RelicArInfo.Id(index));
        private Button Control(Transform parent,string name,Rect bounds,Action action)
        {var b=_ui.Button(parent,name,bounds,action);b.targetGraphic=BattleCommandHud.Plate(b.transform,name+" plate",new Rect(0,0,bounds.width,bounds.height));b.targetGraphic.raycastTarget=true;return b;}
        private static BattleHudShape Plate(Transform parent,string name,Rect bounds,Color fill,Color border,float radius)
        {var plate=BattleCommandHud.Plate(parent,name,bounds);plate.color=fill;plate.Border=border;plate.Radius=radius;return plate;}
        private Text Label(Transform parent,string name,string value,Rect bounds,int size,Color color,TextAnchor align,bool heading=false)
        {var label=_ui.Label(parent,name,value,bounds,size,color,align);label.font=heading?_heading:_body;return label;}
        private void Rule(Transform parent,float x,float y,float width)
        {_ui.Picture(parent,"AR caption rule",null,new Rect(x,y,width,1),false).color=new Color(Edge.r,Edge.g,Edge.b,.6f);}
        private void ScanCorners(Transform parent,float width,float height,Color color,float length=30,float stroke=2)
        {
            for(int i=0;i<4;i++)
            {
                bool right=(i&1)!=0,bottom=(i&2)!=0;
                float x=right?width-stroke:0,y=bottom?height-stroke:0;
                _ui.Picture(parent,"Scan corner horizontal "+i,null,new Rect(right?width-length:0,y,length,stroke),false).color=color;
                _ui.Picture(parent,"Scan corner vertical "+i,null,new Rect(x,bottom?height-length:0,stroke,length),false).color=color;
            }
        }

        public void Refresh(RelicArModel model)
        {
            bool scanning=model.Mode==RelicArMode.Scanning && !model.Suspended;
            _backdrop.SetActive(!scanning);
            _gallery.SetActive(!scanning && model.Selected>=0 && model.Mode!=RelicArMode.Starting);
            _reticle.SetActive(scanning && !model.Tracked && model.OwnedCount>0);
            _title.text=model.Selected<0?"Cổ vật AR":RelicArInfo.Name(model.Selected);
            _status.text=model.Mode==RelicArMode.EditorUnavailable && !model.Suspended && model.OwnedCount>0
                ?"Xem trước trên Editor · Quét thẻ bằng điện thoại hỗ trợ ARCore."
                :scanning&&!model.Tracked?"Đưa thẻ trước camera để hiển thị cổ vật":model.Status;
            if(model.Selected!=_selected && model.Selected>=0){_selected=model.Selected;_portrait.Configure(Clip(_selected));}
            _scan.interactable=model.OwnedCount>0 && !model.Suspended && model.Mode!=RelicArMode.Starting;
            for(int i=0;i<RelicArInfo.Count;i++)
            {
                bool owned=model.Owns(i),selected=i==model.Selected;_choices[i].interactable=owned;
                _locks[i].text=owned?"":"Khóa · Ải "+(i+1).ToString("00");
                _cards[i].color=selected?new Color(.20f,.34f,.32f):Panel;
                _cards[i].Border=selected?CastleUi.Gold:new Color(.38f,.51f,.52f,.7f);
                _cards[i].SetVerticesDirty();
            }
        }
        public void Fit()=>_ui.Fit();
        public void Dispose()=>_ui.Dispose();
    }
}
