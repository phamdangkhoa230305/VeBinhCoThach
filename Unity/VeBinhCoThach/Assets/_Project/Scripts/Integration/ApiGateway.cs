using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

namespace VeBinhCoThach.Integration
{
    public sealed class ApiGateway
    {
        private readonly string _baseUrl;
        public ApiGateway(string baseUrl)
        {
            if(!Uri.TryCreate(baseUrl,UriKind.Absolute,out var uri)||(uri.Scheme!="http"&&uri.Scheme!="https"))throw new ArgumentException("Use an explicit HTTP(S) API endpoint.",nameof(baseUrl));
            _baseUrl=baseUrl.TrimEnd('/');
        }
        public IEnumerator CheckHealth(Action<HealthResponse> onSuccess,Action<string> onError)
        {
            using(var request=UnityWebRequest.Get(_baseUrl+"/health"))
            {
                request.timeout=8;yield return request.SendWebRequest();
                if(request.result!=UnityWebRequest.Result.Success){onError?.Invoke(request.error);yield break;}
                onSuccess?.Invoke(JsonUtility.FromJson<HealthResponse>(request.downloadHandler.text));
            }
        }
    }
}
