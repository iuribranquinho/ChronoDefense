// Importação dos áudios de Resources/Audio (Bloco 4, 03/12): músicas em streaming Vorbis (pouca memória),
// efeitos curtos descomprimidos na carga em ADPCM (tocam sem atraso e sem custo de CPU). Tudo mono.
using UnityEditor;
using UnityEngine;

namespace ChronoDefense.Editor
{
    public sealed class AudioImportRules : AssetPostprocessor
    {
        public const string Folder = "Assets/_ChronoDefense/Resources/Audio";

        void OnPreprocessAudio()
        {
            string path = assetPath.Replace('\\', '/');
            if (!path.StartsWith(Folder)) return;
            var ai = (AudioImporter)assetImporter;
            ai.forceToMono = true;
            bool music = System.IO.Path.GetFileName(path).StartsWith("MUS_");
            AudioImporterSampleSettings s = ai.defaultSampleSettings;
            if (music)
            {
                s.loadType = AudioClipLoadType.Streaming;
                s.compressionFormat = AudioCompressionFormat.Vorbis;
                s.quality = 0.5f;
            }
            else
            {
                s.loadType = AudioClipLoadType.DecompressOnLoad;
                s.compressionFormat = AudioCompressionFormat.ADPCM;
            }
            ai.defaultSampleSettings = s;
        }
    }
}
