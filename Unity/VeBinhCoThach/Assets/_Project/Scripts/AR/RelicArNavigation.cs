using UnityEngine;
using UnityEngine.SceneManagement;

namespace VeBinhCoThach.AR
{
    public static class RelicArNavigation
    {
        public static int RequestedRelic { get; private set; } = -1;
        private static bool _returnToRelics;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void Reset() { RequestedRelic=-1; _returnToRelics=false; }
        public static void Open(int index) { RequestedRelic=index; _returnToRelics=false; SceneManager.LoadScene("RelicAR"); }
        public static void ReturnToCollection(int index) { RequestedRelic=index; _returnToRelics=true; SceneManager.LoadScene("CastleHub"); }
        public static bool ConsumeReturn(out int index)
        {
            index=RequestedRelic;
            bool result=_returnToRelics; _returnToRelics=false;
            return result;
        }
    }
}
