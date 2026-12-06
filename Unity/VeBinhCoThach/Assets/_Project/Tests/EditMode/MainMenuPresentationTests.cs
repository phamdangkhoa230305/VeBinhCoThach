using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;
using VeBinhCoThach.Gameplay;

namespace VeBinhCoThach.Tests
{
    public sealed class MainMenuPresentationTests
    {
        [Test] public void SavedMainMenuAlreadyContainsTheGuideControllerWithoutEnteringPlay()
        {
            const string path="Assets/_Project/Scenes/MainMenu.unity";
            var scene=SceneManager.GetSceneByPath(path);
            bool opened=!scene.isLoaded;
            if(opened)scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Additive);
            try
            {
                int controllers=0;
                foreach(var root in scene.GetRootGameObjects())
                    foreach(var icon in root.GetComponentsInChildren<BattleHudShape>(true))
                        if(icon.Kind==BattleHudShape.Shape.Gamepad && icon.transform.IsChildOf(root.transform))
                        {
                            var button=icon.GetComponentInParent<UnityEngine.UI.Button>();
                            if(button!=null && button.name=="Cách chơi")controllers++;
                        }
                Assert.That(controllers,Is.EqualTo(1),"The saved scene must match the approved menu before Start runs.");
            }
            finally {if(opened)EditorSceneManager.CloseScene(scene,true);}
        }
    }
}
