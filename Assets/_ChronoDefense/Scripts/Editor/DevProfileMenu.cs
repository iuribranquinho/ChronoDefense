// Atalhos de teste do perfil (07/12). Só existem no editor: nada disso entra no jogo publicado.
// O perfil fica salvo neste PC (PlayerPrefs, chave PlayerProfile.Key); no celular cada aparelho tem o seu.
using ChronoDefense.Core;
using ChronoDefense.Data;
using UnityEditor;
using UnityEngine;

namespace ChronoDefense.Editor
{
    public static class DevProfileMenu
    {
        const int Amount = 50000;

        [MenuItem("Tools/Chrono/Teste ▸ Perfil com 50 mil de tudo", false, 300)]
        static void GiveEverything()
        {
            ProfileData d = PlayerProfile.Data;   // carrega do disco se ainda não estiver na memória
            d.Gold = Amount;                      // Ouro do Tempo
            d.Gems = Amount;
            for (int i = 0; i < d.PowerStock.Length; i++) d.PowerStock[i] = Mathf.Max(d.PowerStock[i], 50);
            PlayerProfile.Save();
            Debug.Log($"[Teste] Perfil: {Amount} de Ouro do Tempo, {Amount} Gemas e 50 de cada poder.");
        }

        [MenuItem("Tools/Chrono/Teste ▸ Apagar perfil (começar do zero)", false, 301)]
        static void ResetProfile()
        {
            if (!EditorUtility.DisplayDialog("Apagar perfil", "Apaga moedas, estrelas, heróis e progresso deste PC. Continuar?", "Apagar", "Cancelar")) return;
            PlayerProfile.ResetAll();
            Debug.Log("[Teste] Perfil apagado.");
        }
    }
}
