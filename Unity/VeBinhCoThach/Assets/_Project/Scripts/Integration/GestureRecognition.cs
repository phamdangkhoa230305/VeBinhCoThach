using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

namespace VeBinhCoThach.Integration
{
    public interface IGestureRecognizer : IDisposable
    {
        IEnumerator Recognize(byte[] png,string requestId,Action<PredictionResponse> success,Action<string> error);
        void Cancel();
    }
    public enum GestureDecision { ServiceError, Rejected, Recognized }
    public static class GesturePredictionPolicy
    {
        public const string InvalidMessage="Ký hiệu không hợp lệ. Vui lòng vẽ lại.";
        public const string ServiceMessage="Chưa thể nhận dạng. Vui lòng thử lại.";
        public static int SpellId(string label)=>label=="meteor"?0:label=="wind"?1:label=="barrier"?2:-1;
        public static string SpellName(int id)=>id==0?"Thiên Thạch":id==1?"Bão Gió":"Kết Giới";
        public static GestureDecision Evaluate(PredictionResponse response,string requestId,string modelVersion,float threshold,out int spell)
        {
            spell=-1;
            if(response==null || !Guid.TryParse(requestId,out var expected) || !Guid.TryParse(response.requestId,out var received) || received!=expected ||
                string.IsNullOrEmpty(modelVersion) || response.modelVersion!=modelVersion ||
                float.IsNaN(response.confidence) || float.IsInfinity(response.confidence) || response.confidence<0 || response.confidence>1 ||
                float.IsNaN(threshold) || threshold<=0 || threshold>1.01f ||
                float.IsNaN(response.confidenceThreshold) || float.IsInfinity(response.confidenceThreshold) ||
                Mathf.Abs(response.confidenceThreshold-threshold)>.00001f || SpellId(response.label)<0)
                return GestureDecision.ServiceError;
            if(!response.accepted || response.confidence<threshold)return GestureDecision.Rejected;
            spell=SpellId(response.label);return GestureDecision.Recognized;
        }
    }
    public sealed class HttpGestureRecognizer : IGestureRecognizer
    {
        private readonly string _baseUrl;
        private UnityWebRequest _request;
        public HttpGestureRecognizer(string baseUrl,bool developmentEndpoint)
        {
            if(!Uri.TryCreate(baseUrl,UriKind.Absolute,out var uri) || !string.IsNullOrEmpty(uri.UserInfo) ||
                !string.IsNullOrEmpty(uri.Query) || !string.IsNullOrEmpty(uri.Fragment) ||
                (uri.Scheme!="https" && !(uri.Scheme=="http" && uri.IsLoopback && developmentEndpoint && (Application.isEditor || Debug.isDebugBuild))))
                throw new ArgumentException("Use HTTPS, or loopback HTTP in a development build.");
            _baseUrl=baseUrl.TrimEnd('/');
        }
        public IEnumerator Recognize(byte[] png,string requestId,Action<PredictionResponse> success,Action<string> error)
        {
            Cancel();
            if(png==null || png.Length==0 || !Guid.TryParse(requestId,out _)){error(GesturePredictionPolicy.ServiceMessage);yield break;}
            var sections=new List<IMultipartFormSection>{new MultipartFormFileSection("image",png,"gesture.png","image/png")};
            var request=UnityWebRequest.Post(_baseUrl+"/predict?request_id="+UnityWebRequest.EscapeURL(requestId),sections);
            _request=request;request.timeout=12;
            try
            {
                yield return request.SendWebRequest();
                if(_request!=request)yield break;
                if(request.result!=UnityWebRequest.Result.Success)
                {error(request.responseCode==503?"Dịch vụ nhận diện chưa sẵn sàng. Vui lòng thử lại.":"Không kết nối được dịch vụ nhận diện. Vui lòng thử lại.");yield break;}
                PredictionResponse response=null;
                try{response=JsonUtility.FromJson<PredictionResponse>(request.downloadHandler.text);}
                catch(ArgumentException){ }
                if(response==null)error(GesturePredictionPolicy.ServiceMessage);else success(response);
            }
            finally{if(_request==request)_request=null;request.Dispose();}
        }
        public void Cancel(){var current=_request;_request=null;if(current!=null){current.Abort();current.Dispose();}}
        public void Dispose()=>Cancel();
    }
}
