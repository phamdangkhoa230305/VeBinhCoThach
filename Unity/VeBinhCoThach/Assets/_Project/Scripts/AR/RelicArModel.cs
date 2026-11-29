using System;
using UnityEngine;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.AR
{
    public enum RelicArMode { Starting, Scanning, PermissionDenied, Unsupported, InstallRequired, EditorUnavailable, ConfigurationError }

    public static class RelicArInfo
    {
        public const int Count = 4;
        private static readonly string[] Ids = { "forest-wind-seal", "siege-ember-core", "frost-blossom", "thunder-citadel-heart" };
        private static readonly string[] Names = { "Ấn Phong Lâm", "Lõi Hỏa Thành", "Tinh Hoa Băng", "Tâm Lôi Cổ" };
        public static string Id(int index) => Ids[index];
        public static string Name(int index) => Names[index];
        public static Color Tint(int index) => index switch
        {
            0 => new Color(.55f,.86f,.64f), 1 => new Color(1,.64f,.29f),
            2 => new Color(.50f,.83f,1), _ => new Color(.79f,.65f,1)
        };
    }

    // Owns only presentation state. Campaign ownership is read, never granted or saved here.
    public sealed class RelicArModel
    {
        private readonly bool[] _owned = new bool[RelicArInfo.Count];
        public event Action Changed;
        public int Selected { get; private set; } = -1;
        public RelicArMode Mode { get; private set; } = RelicArMode.Starting;
        public bool Tracked { get; private set; }
        public bool Suspended { get; private set; }
        public int OwnedCount { get; private set; }
        public bool CanDisplay => Selected >= 0 && Owns(Selected) && Tracked && !Suspended && Mode == RelicArMode.Scanning;
        public bool Owns(int index) => index >= 0 && index < _owned.Length && _owned[index];

        public RelicArModel(CampaignProgress progress, int requested = -1)
        {
            if (progress == null) throw new ArgumentNullException(nameof(progress));
            for (int i=0;i<_owned.Length;i++) { _owned[i]=progress.OwnsRelic(i); if (_owned[i]) OwnedCount++; }
            if (Owns(requested)) Selected=requested;
            else for (int i=0;i<_owned.Length;i++) if (_owned[i]) { Selected=i; break; }
        }

        public bool Select(int index)
        {
            if (!Owns(index)) return false;
            if (Selected != index) { Selected=index; Changed?.Invoke(); }
            return true;
        }
        public void SetMode(RelicArMode value) { if (Mode==value) return; Mode=value; if(value!=RelicArMode.Scanning) Tracked=false; Changed?.Invoke(); }
        public void SetTracked(bool value) { if(Tracked==value) return; Tracked=value; Changed?.Invoke(); }
        public void SetSuspended(bool value) { if(Suspended==value) return; Suspended=value; if(value) Tracked=false; Changed?.Invoke(); }
        public string Status
        {
            get
            {
                if(OwnedCount==0) return "Chưa có cổ vật. Vượt một ải để mở phần thưởng AR.";
                if(Suspended) return "AR tạm dừng khi ứng dụng ở nền.";
                return Mode switch
                {
                    RelicArMode.PermissionDenied => "Chưa có quyền camera. Cho phép trong cài đặt ứng dụng rồi thử lại.",
                    RelicArMode.Unsupported => "Thiết bị chưa hỗ trợ ARCore. Bạn vẫn xem được cổ vật trong kho.",
                    RelicArMode.InstallRequired => "Cần cài hoặc cập nhật Google Play Services for AR rồi thử lại.",
                    RelicArMode.EditorUnavailable => "Editor không có camera AR thật. Hãy dùng APK trên điện thoại hỗ trợ ARCore.",
                    RelicArMode.ConfigurationError => "Chưa thể mở AR. Vui lòng trở về kho cổ vật.",
                    RelicArMode.Starting => "Đang chuẩn bị camera và theo dõi thẻ…",
                    _ => Tracked ? "Đã nhận thẻ • Di chuyển nhẹ để ngắm cổ vật." : "Đưa toàn bộ thẻ lâu đài vào khung hình để tìm lại cổ vật."
                };
            }
        }
    }
}
