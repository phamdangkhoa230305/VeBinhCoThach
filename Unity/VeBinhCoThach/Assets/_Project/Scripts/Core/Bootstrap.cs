using UnityEngine;
using UnityEngine.SceneManagement;

namespace VeBinhCoThach.Core
{
    public sealed class Bootstrap : MonoBehaviour
    {
        private void Start()
        {
            Application.targetFrameRate=60;
            QualitySettings.vSyncCount=0;
            Screen.orientation=ScreenOrientation.LandscapeLeft;
            SceneManager.LoadScene("MainMenu");
        }
    }
}
