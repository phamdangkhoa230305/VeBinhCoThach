using System;

namespace VeBinhCoThach.Integration
{
    [Serializable] public sealed class PredictionResponse
    { public string requestId; public string label; public float confidence; public bool accepted; public string modelVersion; public float confidenceThreshold; }
}
