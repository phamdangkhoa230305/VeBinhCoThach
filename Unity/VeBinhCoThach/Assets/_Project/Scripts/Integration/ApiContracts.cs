using System;

namespace VeBinhCoThach.Integration
{
    [Serializable] public sealed class HealthResponse
    { public string status; public string serviceVersion; public bool modelReady; public string modelVersion; }
    [Serializable] public sealed class PredictionResponse
    { public string requestId; public string label; public float confidence; public bool accepted; public string modelVersion; public float confidenceThreshold; }
    [Serializable] public sealed class ProgressResponse
    { public int revision; public string[] completedLevels; public string[] unlockedHeroes; public string[] ownedRelics; public string[] unlockedLevels; }
    [Serializable] public sealed class ProgressWrite
    { public string requestId; public int expectedRevision; public string[] completedLevels; }
}
