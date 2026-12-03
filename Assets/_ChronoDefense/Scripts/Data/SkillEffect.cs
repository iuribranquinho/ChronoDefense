using System;

namespace ChronoDefense.Data
{
    /// <summary>
    /// GDD §10.3 — efeito de habilidade/on-hit. Blittable: copiado para NativeArray no carregamento
    /// e interpretado pelo SkillSystem em Burst. Habilidades são dados, não classes.
    /// </summary>
    [Serializable]
    public struct SkillEffect
    {
        public EffectType Type;
        public DamageType DamageType;
        public float Magnitude;
        public float Duration;
        public float TickInterval;
        /// <summary>Multiplicador contra chefes (ex.: Confuse → 0 vira Slow, Knockback → 0,25).</summary>
        public float BossMultiplier;
        /// <summary>Filtro de alvo (ex.: Execute só em Undead|Shadow). None = todos.</summary>
        public EnemyTraits RequiresTraits;
        /// <summary>Quantos inimigos no máximo, os mais adiantados no caminho (Gara: 5). 0 = todos no raio.</summary>
        public int MaxTargets;
        /// <summary>1 = vale para o mapa inteiro, não só para o raio da habilidade (Hammur-Abi: "toda a onda").</summary>
        public byte WholeMap;
    }

    /// <summary>GDD §10.4 — modificador Add/Mul aplicado por um tier de upgrade.</summary>
    [Serializable]
    public struct StatModifier
    {
        public StatId Stat;
        public ModifierOp Op;
        public float Value;
    }
}
