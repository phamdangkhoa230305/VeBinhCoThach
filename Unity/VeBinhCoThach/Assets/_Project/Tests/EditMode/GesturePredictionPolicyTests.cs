using System;
using NUnit.Framework;
using VeBinhCoThach.Integration;

namespace VeBinhCoThach.Tests
{
    public sealed class GesturePredictionPolicyTests
    {
        private const string Version="gesture-quickdraw-zigzag-3class-v1";
        private string _request;
        private PredictionResponse _response;
        [SetUp] public void Setup()
        {_request=Guid.NewGuid().ToString();_response=new PredictionResponse{requestId=_request,label="meteor",confidence=.95f,accepted=true,modelVersion=Version,confidenceThreshold=.55f};}
        [TestCase("meteor",0)][TestCase("wind",1)][TestCase("barrier",2)]
        public void MapsOnlyThreeApprovedLabels(string label,int expected)
        {_response.label=label;Assert.That(GesturePredictionPolicy.Evaluate(_response,_request,Version,.55f,out int id),Is.EqualTo(GestureDecision.Recognized));Assert.That(id,Is.EqualTo(expected));}
        [Test] public void LowConfidenceDoesNotAuthorizeCast()
        {_response.confidence=.54f;Assert.That(GesturePredictionPolicy.Evaluate(_response,_request,Version,.55f,out int id),Is.EqualTo(GestureDecision.Rejected));Assert.That(id,Is.EqualTo(-1));}
        [Test] public void ServerRejectionDoesNotAuthorizeCast()
        {_response.accepted=false;Assert.That(GesturePredictionPolicy.Evaluate(_response,_request,Version,.55f,out _),Is.EqualTo(GestureDecision.Rejected));}
        [Test] public void WrongRequestOrModelIsNotReused()
        {
            _response.requestId=Guid.NewGuid().ToString();AssertError();_response.requestId=_request;
            _response.modelVersion="old-four-class";AssertError();
        }
        [TestCase(float.NaN)][TestCase(float.PositiveInfinity)][TestCase(-.1f)][TestCase(1.1f)]
        public void CorruptConfidenceFailsClosed(float value){_response.confidence=value;AssertError();}
        [TestCase("invalid")][TestCase("")][TestCase(null)]
        public void UnknownLabelFailsClosed(string label){_response.label=label;AssertError();}
        [Test] public void MissingOrChangedThresholdFailsClosed()
        {_response.confidenceThreshold=0;AssertError();_response.confidenceThreshold=.2f;AssertError();}
        [Test] public void MissingResponseFailsClosed(){_response=null;AssertError();}
        [TestCase(null)][TestCase("")][TestCase("<html>Service is starting</html>")]
        [TestCase("{\"status\":\"starting\"}")][TestCase("{\"modelReady\":true}")]
        public void HostedLoadingPageNeverCountsAsModelReadiness(string response)
        {Assert.That(HttpGestureRecognizer.ReadinessConfirmed(response),Is.False);}
        [Test] public void HostedReadinessRequiresExplicitReadyResponse()
        {Assert.That(HttpGestureRecognizer.ReadinessConfirmed("{\"status\":\"ready\"}"),Is.True);}
        [Test] public void EndpointDoesNotAllowCredentialsOrPublicPlainHttp()
        {
            Assert.Throws<ArgumentException>(()=>new HttpGestureRecognizer("http://example.com",true));
            Assert.Throws<ArgumentException>(()=>new HttpGestureRecognizer("https://user:secret@example.com",false));
            Assert.Throws<ArgumentException>(()=>new HttpGestureRecognizer("http://127.0.0.1:18801",false));
            using(var service=new HttpGestureRecognizer("http://127.0.0.1:18801",true)){}
        }
        private void AssertError()
        {Assert.That(GesturePredictionPolicy.Evaluate(_response,_request,Version,.55f,out int id),Is.EqualTo(GestureDecision.ServiceError));Assert.That(id,Is.EqualTo(-1));}
    }
}
