// Catálogo de inimigos de uma fase, numa ordem única usada pela simulação (PoolId) e pelo LevelRenderer (arte).
// Inclui os filhos das camadas (EnemyDataSO.Child), estilo BTD6: o pai morre e solta inimigos menores.
// Só roda no carregamento (aloca uma lista).
using System.Collections.Generic;

namespace ChronoDefense.Data
{
    public static class EnemyCatalog
    {
        public const int MaxLayerDepth = 6;

        public static EnemyDataSO[] Collect(LevelDataSO level)
        {
            var list = new List<EnemyDataSO>();
            if (level == null) return list.ToArray();
            if (level.Waves != null)
                foreach (var w in level.Waves)
                    if (w != null && w.Groups != null)
                        foreach (var g in w.Groups) Add(list, g.Enemy, 0);
            if (level.Boss != null)
            {
                Add(list, level.Boss, 0);
                if (level.Boss.Phases != null)
                    foreach (var p in level.Boss.Phases) Add(list, p.SummonType, 0);
            }
            return list.ToArray();
        }

        static void Add(List<EnemyDataSO> list, EnemyDataSO e, int depth)
        {
            if (e == null || depth > MaxLayerDepth) return;
            if (!list.Contains(e)) list.Add(e);
            if (e.Child != null && e.ChildCount > 0) Add(list, e.Child, depth + 1);
        }

        /// <summary>True se as camadas voltam para um inimigo já visto (dado errado: o pai viraria ele mesmo para sempre).</summary>
        public static bool HasLayerCycle(EnemyDataSO e)
        {
            EnemyDataSO cur = e != null ? e.Child : null;
            for (int depth = 0; cur != null && depth <= MaxLayerDepth; depth++)
            {
                if (cur == e) return true;
                cur = cur.ChildCount > 0 ? cur.Child : null;
            }
            return cur != null;   // passou do limite de profundidade: trata como ciclo
        }

        /// <summary>Quantos inimigos um spawn vira no total, contando todas as camadas (dimensiona o pool).</summary>
        public static int UnitsPerSpawn(EnemyDataSO e, int depth = 0)
        {
            if (e == null) return 0;
            if (depth > MaxLayerDepth || e.Child == null || e.ChildCount <= 0) return 1;
            return 1 + e.ChildCount * UnitsPerSpawn(e.Child, depth + 1);
        }

        /// <summary>Vidas que o spawn custa se tudo vazar (pai + filhos), como o RBE do BTD6.</summary>
        public static int LeakWeightTotal(EnemyDataSO e, int depth = 0)
        {
            if (e == null) return 0;
            int own = e.LeakWeight;
            if (depth > MaxLayerDepth || e.Child == null || e.ChildCount <= 0) return own;
            return own + e.ChildCount * LeakWeightTotal(e.Child, depth + 1);
        }
    }
}
