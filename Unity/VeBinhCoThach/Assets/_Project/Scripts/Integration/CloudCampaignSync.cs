using System;
using System.Collections;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using VeBinhCoThach.Data;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Integration
{
    [Serializable] public sealed class CloudStatusResponse
    {
        public string provider;
        public bool configured, connected;
        public int pending;
        public string lastSuccess, lastError;
    }

    public sealed class CloudCampaignSync : MonoBehaviour
    {
        public static CloudCampaignSync Current { get; private set; }
        public static event Action ProgressRestored;
        public string Status { get; private set; } = "Chưa kết nối cloud.";
        private ProjectCatalog _catalog;
        private string _baseUrl, _token;
        private UnityWebRequest _request;
        private bool _success;
        private string _response;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatic() { Current = null; ProgressRestored = null; }

        public static void Ensure(ProjectCatalog catalog)
        {
            if (Current != null || catalog == null) return;
            var host = new GameObject("Campaign cloud sync");
            var sync = host.AddComponent<CloudCampaignSync>();
            sync._catalog = catalog;
        }
        private void Awake()
        {
            if (Current != null && Current != this) { Destroy(gameObject); return; }
            Current = this;
            DontDestroyOnLoad(gameObject);
        }
        private IEnumerator Start()
        {
            if (_catalog == null) yield break;
            // Apply the same HTTPS/development-loopback policy as model requests.
            try { using (var policy = new HttpGestureRecognizer(_catalog.ApiBaseUrl, _catalog.DevelopmentEndpoint)) { } }
            catch (ArgumentException) { Status = "Chưa cấu hình địa chỉ cloud hợp lệ."; yield break; }
            _baseUrl = _catalog.ApiBaseUrl.TrimEnd('/');
            while (true)
            {
                yield return SyncOnce();
                yield return new WaitForSecondsRealtime(30);
            }
        }
        private IEnumerator SyncOnce()
        {
            yield return Send("GET", "/cloud/status", false);
            var cloud = Parse<CloudStatusResponse>(_response);
            if (!_success || cloud == null || cloud.provider != "adafruit-io" || !cloud.configured)
            { Status = "Chưa kết nối Adafruit IO; tiến trình vẫn lưu trên máy."; yield break; }
            if (_token == null)
            {
                try { _token = InstallationToken(); }
                catch (IOException) { Status = "Chưa lưu được cấu hình đồng bộ."; yield break; }
                catch (UnauthorizedAccessException) { Status = "Chưa lưu được cấu hình đồng bộ."; yield break; }
            }
            yield return Send("GET", "/progress", true);
            var remote = Parse<ProgressResponse>(_response);
            if (!_success || !CampaignCloudMerge.Valid(remote))
            { Status = "Chưa đọc được tiến trình cloud; sẽ thử lại."; yield break; }
            var store = new LocalCampaignStore();
            CampaignProgress local;
            try
            {
                local = store.Load();
                if (CampaignCloudMerge.Restore(local, remote)) { store.Save(local); ProgressRestored?.Invoke(); }
            }
            catch (IOException) { Status = "Chưa khôi phục được bản lưu trên máy."; yield break; }
            catch (UnauthorizedAccessException) { Status = "Chưa khôi phục được bản lưu trên máy."; yield break; }
            var levels = CampaignCloudMerge.CompletedLevels(local);
            // Save an initial empty profile too, so a newly connected installation gets a feed.
            if (levels.Length > remote.completedLevels.Length || remote.revision == 0)
            {
                var body = new ProgressWrite { requestId = Guid.NewGuid().ToString(), expectedRevision = remote.revision, completedLevels = levels };
                yield return Send("PUT", "/progress", true, JsonUtility.ToJson(body));
                if (!_success) { Status = "Tiến trình đã lưu trên máy; đang chờ đồng bộ."; yield break; }
            }
            Status = cloud.connected && cloud.pending == 0 ? "Đã kết nối Adafruit IO." : "Đang đồng bộ với Adafruit IO.";
        }
        private IEnumerator Send(string method, string path, bool authenticated, string body = null)
        {
            _success = false; _response = null;
            using (var request = new UnityWebRequest(_baseUrl + path, method))
            {
                _request = request;
                request.downloadHandler = new DownloadHandlerBuffer(); request.timeout = 15;
                if (authenticated) request.SetRequestHeader("Authorization", "Bearer " + _token);
                if (body != null)
                {
                    request.uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(body));
                    request.SetRequestHeader("Content-Type", "application/json");
                }
                yield return request.SendWebRequest();
                _success = request.result == UnityWebRequest.Result.Success;
                if (_success) _response = request.downloadHandler.text;
                _request = null;
            }
        }
        private static T Parse<T>(string json) where T : class
        {
            if (string.IsNullOrEmpty(json)) return null;
            try { return JsonUtility.FromJson<T>(json); }
            catch (ArgumentException) { return null; }
        }
        private static string InstallationToken()
        {
            string path = Path.Combine(Path.GetDirectoryName(LocalCampaignStore.DefaultPath), "cloud-installation.token");
            if (File.Exists(path))
            {
                string token = File.ReadAllText(path).Trim();
                if (token.Length == 64 && Array.TrueForAll(token.ToCharArray(), Uri.IsHexDigit)) return token;
                // Preserve an existing identity instead of silently switching profiles.
                throw new IOException("Invalid cloud installation identity.");
            }
            var bytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create()) rng.GetBytes(bytes);
            string created = BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllText(path, created);
            return created;
        }
        private void OnDestroy()
        {
            _request?.Abort();
            if (Current == this) Current = null;
        }
    }
}
