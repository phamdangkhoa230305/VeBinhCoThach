using System.IO;
using System.Text;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace VeBinhCoThach.Tests
{
    public sealed class BattleInterfaceFontTests
    {
        [Test]public void BundledFontContainsVietnameseDiacriticsAndHudSymbols()
        {
            const string path="Assets/_Project/Art/Fonts/DejaVuSans.ttf";
            var font=AssetDatabase.LoadAssetAtPath<Font>(path);Assert.That(font,Is.Not.Null);
            Assert.That(File.ReadAllText(path+".meta"),Does.Contain("includeFontData: 1"),"Android must use the bundled font rather than a system-font fallback.");
            var characters=new StringBuilder("ĂăÂâĐđÊêÔôƠơƯư×◈◆•0123456789/Ải Rừng Cổ Thạch Thung Lũng Băng Đầm Lầy U Ám Pháo Đài Hắc Ám Cài đặt Chơi tiếp Nhạc nền Hiệu ứng Thoát trận");
            for(int code=0x1ea0;code<=0x1ef9;code++)characters.Append((char)code);
            string glyphs=characters.ToString().Normalize(NormalizationForm.FormC);font.RequestCharactersInTexture(glyphs,28,FontStyle.Normal);
            foreach(char ch in glyphs)Assert.That(font.HasCharacter(ch),Is.True,"The bundled font lacks U+"+((int)ch).ToString("X4"));
        }
    }
}
