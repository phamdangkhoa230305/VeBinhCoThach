using System;
using UnityEngine;
using UnityEngine.UI;
using VeBinhCoThach.Gameplay;
using VeBinhCoThach.Core;

namespace VeBinhCoThach.AR
{
    internal sealed class RelicArUi : IDisposable
    {
        private readonly CastleUi _ui;
        private readonly RelicArScreen _screen;
        private readonly Text _status,_title,_detail;
        private readonly Button _retry;
        private readonly Button[] _choices=new Button[4];
        private readonly Image[] _cards=new Image[4];
        private readonly Text[] _locks=new Text[4];
        private readonly GameObject _reticle;
        public RelicArUi(RelicArScreen screen,Font font)
        {
            _screen=screen;_ui=new CastleUi(screen.transform,font);
            var stage=_ui.Stage;
            var top=_ui.Card(stage,"AR heading",new Rect(35,26,1530,112),new Color(.035f,.09f,.12f,.88f),false);
            _ui.Label(top.transform,"AR eyebrow","KHO CỔ VẬT  /  THỰC TẾ TĂNG CƯỜNG",new Rect(285,14,960,22),13,CastleUi.Gold,TextAnchor.MiddleCenter);
            _title=_ui.Label(top.transform,"AR relic title","Cổ vật AR",new Rect(285,39,960,55),32,CastleUi.Cream,TextAnchor.MiddleCenter);
            var back=_ui.Button(top.transform,"Return from relic AR",new Rect(20,26,224,58),screen.Return);
            back.targetGraphic=_ui.Card(back.transform,"Return frame",new Rect(0,0,224,58),new Color(.08f,.19f,.23f),false);
            _ui.Label(back.transform,"Return label","Trở về kho",new Rect(0,0,224,58),20,CastleUi.Cream,TextAnchor.MiddleCenter);
            var status=_ui.Card(stage,"AR status panel",new Rect(285,154,1030,100),new Color(.035f,.09f,.12f,.88f),false);
            _status=_ui.Label(status.transform,"AR status","",new Rect(24,16,982,67),20,CastleUi.Cream,TextAnchor.MiddleCenter);
            _reticle=CastleUi.Rect(stage,"Marker scan reticle",new Rect(570,282,460,275)).gameObject;
            for(int i=0;i<4;i++)
            {
                bool right=(i&1)!=0,bottom=(i&2)!=0;
                var point=new Vector2(right?460:0,bottom?275:0);
                _ui.Picture(_reticle.transform,"Scan corner horizontal "+i,null,new Rect(point.x-(right?35:0),point.y,35,3),false).color=CastleUi.Gold;
                _ui.Picture(_reticle.transform,"Scan corner vertical "+i,null,new Rect(point.x,point.y-(bottom?35:0),3,35),false).color=CastleUi.Gold;
            }
            _detail=_ui.Label(stage,"AR marker instructions","Dùng thẻ lâu đài • bản in rộng 20 cm • đủ sáng, tránh lóa",new Rect(350,588,900,40),17,CastleUi.Cream,TextAnchor.MiddleCenter);
            var retry=_ui.Button(stage,"Retry relic AR",new Rect(1345,171,190,65),screen.Restart);
            retry.targetGraphic=_ui.Card(retry.transform,"Retry frame",new Rect(0,0,190,65),new Color(.08f,.19f,.23f),false);
            _ui.Label(retry.transform,"Retry label","Thử lại",new Rect(0,0,190,65),19,CastleUi.Cream,TextAnchor.MiddleCenter);_retry=retry;
            for(int i=0;i<4;i++)
            {
                int index=i;
                var bounds=new Rect(110+i*350,674,330,174);
                var b=_ui.Button(stage,"Select AR relic "+i,bounds,()=>screen.SelectRelic(index));_choices[i]=b;
                _cards[i]=_ui.Card(b.transform,"AR relic card "+i,new Rect(0,0,330,174),new Color(.055f,.14f,.18f,.94f),false);
                b.targetGraphic=_cards[i];
                var image=_ui.Picture(b.transform,"AR relic icon "+i,null,new Rect(8,25,114,117));
                image.gameObject.AddComponent<AnimatedGalleryItem>().Configure(screen.Assets.Maps[0].SelectedAnimations.Clip("relic_"+RelicArInfo.Id(i)));
                _ui.Label(b.transform,"AR choice name "+i,RelicArInfo.Name(i),new Rect(126,46,193,45),21,CastleUi.Cream,TextAnchor.MiddleLeft);
                _locks[i]=_ui.Label(b.transform,"AR choice unlock "+i,"",new Rect(126,99,192,48),15,CastleUi.Muted,TextAnchor.UpperLeft);
            }
        }
        public void Refresh(RelicArModel model)
        {
            _title.text=model.Selected<0?"Cổ vật AR":RelicArInfo.Name(model.Selected);
            _status.text=model.Status;
            bool scan=model.Mode==RelicArMode.Scanning && !model.Tracked && !model.Suspended && model.OwnedCount>0;
            _reticle.SetActive(scan);
            _detail.text=model.OwnedCount==0?"Vượt ải để nhận cổ vật; AR không thay đổi tiến trình của bạn.":
                model.Mode==RelicArMode.EditorUnavailable?"Bản xem Editor chưa chứng minh tracking thật. Cài APK để quét thẻ.":
                "Dùng thẻ lâu đài • bản in rộng 20 cm • đủ sáng, tránh lóa";
            _retry.interactable=model.OwnedCount>0 && !model.Suspended && model.Mode!=RelicArMode.Starting;
            for(int i=0;i<4;i++)
            {
                bool owned=model.Owns(i);_choices[i].interactable=owned;
                _locks[i].text=owned?(i==model.Selected?"Đang chọn":"Đã sở hữu"):"Khóa • vượt ải "+(i+1);
                _ui.PaintCard(_cards[i],owned?RelicArInfo.Tint(i):new Color(.3f,.35f,.37f),i==model.Selected);
            }
        }
        public void Fit()=>_ui.Fit();
        public void Dispose()=>_ui.Dispose();
    }
}
