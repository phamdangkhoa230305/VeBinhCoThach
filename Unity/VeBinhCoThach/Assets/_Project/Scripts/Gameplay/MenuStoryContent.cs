using System;
using UnityEngine;

namespace VeBinhCoThach.Gameplay
{
    [Serializable]
    public sealed class StoryChapter
    {
        public string kicker, title, lead, body, quote, region, note, ally;
        public Rect kickerBounds, titleBounds, leadBounds, bodyBounds, quoteBounds;
        public Rect regionBounds, noteBounds, allyBounds;
        public Sprite TitleArt, RegionArt;
    }

    [Serializable]
    public sealed class MenuStoryBounds
    {
        public Rect logo, start, story, guide, settings, exit;
    }

    [Serializable]
    public sealed class MenuStoryLayout
    {
        public MenuStoryBounds menu;
        public Rect reader, close, next, counter, land, quit, quitCancel, quitConfirm;
        public Rect[] tabs;
        public string[] tabLabels;
        public StoryChapter[] chapters;
    }

    [CreateAssetMenu(menuName = "Ve Binh/Menu Story Content")]
    public sealed class MenuStoryContent : ScriptableObject
    {
        public CastleUiAssets CastleAssets;
        public BattleDockAssets GuideArt;
        public MenuStoryLayout Layout;
        public Sprite Backdrop, ReaderFrame, ReaderClose, LandShade;
        public Sprite SelectedChapter, NormalChapter;
        public Sprite QuitFrame, QuitCancel, QuitConfirm, PowerIcon;
    }
}
