using UnityEngine;
namespace VeBinhCoThach.Gameplay
{
    [RequireComponent(typeof(Camera))]
    public sealed class BattleCameraFit : MonoBehaviour
    {
        private Camera _camera;
        private int _width,_height;
        private void Awake() { _camera=GetComponent<Camera>(); }
        private void LateUpdate()
        {
            if(_width==Screen.width && _height==Screen.height) return;
            _width=Screen.width; _height=Screen.height;
            _camera.orthographicSize=Mathf.Max(9.65f,16.6f/Mathf.Max(.5f,_camera.aspect));
        }
    }
}
