using UnityEngine;
namespace VeBinhCoThach.Gameplay
{
    public sealed class BattleSafeArea : MonoBehaviour
    {
        private RectTransform _rect;
        private Rect _last;
        private void Awake() { _rect=(RectTransform)transform; }
        private void Update()
        {
            if(Screen.safeArea==_last || Screen.width==0 || Screen.height==0) return;
            _last=Screen.safeArea;
            _rect.anchorMin=new Vector2(_last.xMin/Screen.width,_last.yMin/Screen.height);
            _rect.anchorMax=new Vector2(_last.xMax/Screen.width,_last.yMax/Screen.height);
            _rect.offsetMin=_rect.offsetMax=Vector2.zero;
        }
    }
}
