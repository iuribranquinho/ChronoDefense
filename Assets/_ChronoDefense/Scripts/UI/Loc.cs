// Idiomas do jogo: Português (padrão) e Inglês (Bloco 3, 03/12). Tabela simples em vez do pacote Localization:
// os textos continuam escritos em português no código e passam por Loc.Tr/Loc.TrAll na hora de ir para a tela.
//  - Tr(texto): troca o texto inteiro se ele estiver na tabela. Zero-GC (consulta a um Dictionary) — pode ir no HUD
//    de combate, inclusive em formatos do TMP ("Onda {0}/{1}" → "Wave {0}/{1}").
//  - TrAll(texto): igual, e se não achar o texto inteiro troca os pedaços conhecidos com espaço ("Prêmio: +",
//    " Ouro do Tempo"). ALOCA: só para montar telas/cartões, nunca no laço de combate.
// A escolha fica em PlayerPrefs (não faz parte do progresso salvo) e vale ao recarregar a cena (Configurações faz isso).
using System;
using System.Collections.Generic;
using UnityEngine;

namespace ChronoDefense.UI
{
    public static partial class Loc
    {
        public const string PrefKey = "ChronoDefense.Language";   // 0 = português, 1 = inglês
        static int _lang = -1;                                    // -1 = ainda não lido do PlayerPrefs
        static Dictionary<string, string> _en;
        static string[] _fragments;                               // chaves com espaço, da maior para a menor

        public static bool English
        {
            get
            {
                if (_lang < 0) _lang = PlayerPrefs.GetInt(PrefKey, 0) == 1 ? 1 : 0;
                return _lang == 1;
            }
        }

        public static void SetEnglish(bool english)
        {
            _lang = english ? 1 : 0;
            PlayerPrefs.SetInt(PrefKey, _lang);
            PlayerPrefs.Save();
        }

        /// <summary>Texto inteiro traduzido, ou o próprio texto. Zero-GC.</summary>
        public static string Tr(string pt)
        {
            if (pt == null || pt.Length == 0 || !English) return pt;
            EnsureTable();
            return _en.TryGetValue(pt, out string en) ? en : pt;
        }

        /// <summary>Como Tr, e senão troca os pedaços conhecidos. Aloca: usar só ao montar telas.</summary>
        public static string TrAll(string pt)
        {
            if (pt == null || pt.Length == 0 || !English) return pt;
            EnsureTable();
            if (_en.TryGetValue(pt, out string en)) return en;
            string s = pt;
            for (int i = 0; i < _fragments.Length; i++)
            {
                string k = _fragments[i];
                if (s.IndexOf(k, StringComparison.Ordinal) >= 0) s = s.Replace(k, _en[k]);
            }
            return s;
        }

        static void EnsureTable()
        {
            if (_en != null) return;
            var map = new Dictionary<string, string>(Pairs.Length / 2, StringComparer.Ordinal);
            var frags = new List<string>();
            for (int i = 0; i + 1 < Pairs.Length; i += 2)
            {
                string k = Pairs[i];
                map[k] = Pairs[i + 1];
                // pedaços só com espaço/quebra (frases ou pontas): palavra solta não é trocada no meio de outra
                if (k.Length >= 5 && (k.IndexOf(' ') >= 0 || k.IndexOf('\n') >= 0) && !frags.Contains(k)) frags.Add(k);
            }
            frags.Sort((a, b) => b.Length.CompareTo(a.Length));
            _fragments = frags.ToArray();
            _en = map;
        }
    }
}
