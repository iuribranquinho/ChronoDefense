// Loja preparada, sem cobrar nada ainda (decisão de 27/11). GDD §13: cosméticos, passe e Side Stories, sem caixas
// aleatórias. 07/12: Gemas também liberam herói na hora e sobem o herói na partida (até o 10); o passe dá bônus de
// XP e de prêmio (StoreRules). Herói de graça no resgate continua: pagar só adianta. Itens com preço em Gemas ou Ouro do Tempo; compras com dinheiro real
// passam por IStoreBackend, que hoje é o NullStore ("em breve"). Para ligar a Unity IAP depois, basta implementar
// IStoreBackend e trocar ShopCatalog.Backend.
namespace ChronoDefense.Core
{
    public enum ShopItemKind { Cosmetic, EraPass, SideStory, GemPack }

    public sealed class ShopItem
    {
        public readonly string Id;
        public readonly string Name;
        public readonly string Description;
        public readonly ShopItemKind Kind;
        public readonly int PriceGems;      // 0 = não se compra com gemas
        public readonly int PriceGold;      // 0 = não se compra com ouro
        public readonly string RealPrice;   // vazio = não é vendido por dinheiro

        public ShopItem(string id, string name, string description, ShopItemKind kind, int priceGems, int priceGold, string realPrice)
        {
            Id = id;
            Name = name;
            Description = description;
            Kind = kind;
            PriceGems = priceGems;
            PriceGold = priceGold;
            RealPrice = realPrice ?? "";
        }
    }

    public interface IStoreBackend
    {
        bool Available { get; }
        /// <summary>Inicia a compra com dinheiro real; devolve false se não for possível agora.</summary>
        bool Purchase(ShopItem item);
    }

    public sealed class NullStore : IStoreBackend
    {
        public bool Available => false;
        public bool Purchase(ShopItem item) => false;
    }

    public static class ShopCatalog
    {
        public static IStoreBackend Backend = new NullStore();

        /// <summary>
        /// false = nenhum item da loja tem efeito ainda (skins, molduras e a side story não existem no jogo): todos
        /// aparecem como "em breve" e nada é cobrado. Ligar quando cada item funcionar de verdade (QA 03/12, S2).
        /// </summary>
        public static readonly bool CosmeticsReady = false;

        public static readonly ShopItem[] Items =
        {
            new ShopItem("skin_krog_cacador_noturno", "Krog, Caçador Noturno", "Skin do Krog com pele de lobo e tochas azuis", ShopItemKind.Cosmetic, 40, 0, ""),
            new ShopItem("moldura_ambar", "Moldura de Âmbar", "Moldura dourada para as pedras de fase", ShopItemKind.Cosmetic, 0, 600, ""),
            new ShopItem("vitoria_fogueira", "Vitória na Fogueira", "Animação de vitória com dança em volta do fogo", ShopItemKind.Cosmetic, 25, 0, ""),
            new ShopItem("passe_era_1", "Passe da Era 1", "60 dias: +20% de XP dos heróis, prêmios +10% a +25% (Fácil→Impossível), skins e molduras", ShopItemKind.EraPass, 0, 0, "R$ 29,90"),
            new ShopItem("side_story_mamutes", "Side Story: A Grande Migração", "10 fases extras na tundra", ShopItemKind.SideStory, 120, 0, ""),
            new ShopItem("gemas_100", "100 Gemas", "Heróis, níveis na partida e cosméticos", ShopItemKind.GemPack, 0, 0, "R$ 9,90"),
            new ShopItem("gemas_330", "330 Gemas", "+10% de bônus · um herói e um treino", ShopItemKind.GemPack, 0, 0, "R$ 29,90"),
            new ShopItem("gemas_700", "700 Gemas", "+17% de bônus", ShopItemKind.GemPack, 0, 0, "R$ 59,90"),
            new ShopItem("gemas_1500", "1.500 Gemas", "+25% de bônus", ShopItemKind.GemPack, 0, 0, "R$ 119,90"),
        };

        public static bool Owns(string id) => PlayerProfile.Data.OwnedItems.Contains(id);

        /// <summary>Compra com moeda do jogo (cosméticos). Dinheiro real: só quando Backend.Available.</summary>
        public static bool TryBuyWithCurrency(ShopItem item, bool useGems)
        {
            if (item == null || Owns(item.Id)) return false;
            int price = useGems ? item.PriceGems : item.PriceGold;
            if (price <= 0) return false;
            bool paid = useGems ? PlayerProfile.TrySpendGems(price) : PlayerProfile.TrySpendGold(price);
            if (!paid) return false;
            PlayerProfile.Data.OwnedItems.Add(item.Id);
            PlayerProfile.Save();
            return true;
        }
    }
}
