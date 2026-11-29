using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using VeBinhCoThach.Audio;

namespace VeBinhCoThach.Editor
{
    public static class CampaignMusicSetup
    {
        private const string AssetFolder = "Assets/_Project/Audio/Music/Campaign";

        // The order follows CampaignRules: menu, Forest, Ice, Swamp, Fortress.
        private static readonly (string Title, string Key)[] Tracks =
        {
            ("Portal at Twilight", "01-menu"),
            ("Moonlit Portal", "02-forest"),
            ("Winter's Resolve", "03-ice"),
            ("Swamp Defense", "04-swamp"),
            ("Portal Defense", "05-fortress")
        };

        [MenuItem("Ve Binh/Audio/Import selected campaign music...")]
        private static void SelectFolder()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            string folder = EditorUtility.OpenFolderPanel("Folder containing the five exported WAV or MP3 tracks", "", "");
            if (!string.IsNullOrEmpty(folder)) Import(folder);
        }

        public static void ImportInbox()
        {
            string inbox = Path.GetFullPath(Path.Combine(Application.dataPath, "../../../.cache/campaign-music-inbox"));
            Import(inbox);
        }

        public static void Import(string sourceFolder)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Stop Play Mode before importing the soundtrack.");

            var catalog = AssetDatabase.LoadAssetAtPath<GameAudioCatalog>(AudioSettingsSetup.CatalogPath);
            if (catalog == null) throw new InvalidOperationException("The game audio catalog was not found.");

            string[] files = Directory.GetFiles(sourceFolder);
            string[] sources = Tracks.Select(track => ResolveFile(files, track.Title, track.Key)).ToArray();
            Directory.CreateDirectory(AssetFolder);
            AssetDatabase.Refresh();

            var clips = new AudioClip[Tracks.Length];
            for (int i = 0; i < Tracks.Length; i++)
                clips[i] = ImportTrack(sources[i], Tracks[i].Key);

            catalog.ConfigureCampaignMusic(clips[0], clips.Skip(1).ToArray());
            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssets();
            Debug.Log("Campaign soundtrack installed: title menu and four distinct battle tracks.");
        }

        private static string ResolveFile(string[] files, string title, string key)
        {
            foreach (string extension in new[] { ".wav", ".mp3" })
            {
                var matches = files.Where(path =>
                    string.Equals(Path.GetExtension(path), extension, StringComparison.OrdinalIgnoreCase) &&
                    (Normalize(Path.GetFileNameWithoutExtension(path)) == Normalize(title) ||
                     Normalize(Path.GetFileNameWithoutExtension(path)) == Normalize(key))).ToArray();
                if (matches.Length == 1) return matches[0];
                if (matches.Length > 1) throw new InvalidOperationException("More than one export matched: " + title);
            }
            throw new FileNotFoundException($"Missing {title}. Use its song title or {key} as the WAV/MP3 filename.");
        }

        private static string Normalize(string value) => new string(value.Where(char.IsLetterOrDigit).ToArray()).ToLowerInvariant();

        private static AudioClip ImportTrack(string source, string key)
        {
            string assetPath = $"{AssetFolder}/{key}{Path.GetExtension(source).ToLowerInvariant()}";
            if (!string.Equals(Path.GetFullPath(source), Path.GetFullPath(assetPath), StringComparison.OrdinalIgnoreCase))
                File.Copy(source, assetPath, overwrite: true);

            AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceSynchronousImport);
            var importer = AssetImporter.GetAtPath(assetPath) as AudioImporter;
            if (importer == null) throw new InvalidOperationException("Unity could not import " + source);

            var sampleSettings = importer.defaultSampleSettings;
            sampleSettings.loadType = AudioClipLoadType.Streaming;
            sampleSettings.compressionFormat = AudioCompressionFormat.Vorbis;
            sampleSettings.quality = .6f;
            sampleSettings.sampleRateSetting = AudioSampleRateSetting.PreserveSampleRate;
            sampleSettings.preloadAudioData = false;
            importer.defaultSampleSettings = sampleSettings;
            importer.forceToMono = false;
            importer.loadInBackground = true;
            importer.SaveAndReimport();

            var clip = AssetDatabase.LoadAssetAtPath<AudioClip>(assetPath);
            if (clip == null || clip.length <= 0) throw new InvalidOperationException("Invalid or empty audio: " + source);
            return clip;
        }
    }
}
