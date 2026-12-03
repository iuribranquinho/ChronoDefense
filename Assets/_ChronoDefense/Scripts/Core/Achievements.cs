// Conquistas da Era 1 (estudo do menu do BTD6: metas opcionais com prêmio). O progresso é lido do perfil;
// o jogador resgata o prêmio na tela de Conquistas do menu.
using System;

namespace ChronoDefense.Core
{
    public sealed class Achievement
    {
        public readonly string Id;
        public readonly string Title;
        public readonly string Description;
        public readonly int Goal;
        public readonly int Gold;
        public readonly int Gems;
        readonly Func<ProfileData, int> _progress;

        public Achievement(string id, string title, string description, int goal, int gold, int gems, Func<ProfileData, int> progress)
        {
            Id = id;
            Title = title;
            Description = description;
            Goal = goal;
            Gold = gold;
            Gems = gems;
            _progress = progress;
        }

        public int Progress(ProfileData d) => d == null ? 0 : Math.Min(Goal, _progress(d));
    }

    public static class Achievements
    {
        static int Stars(ProfileData d)
        {
            int sum = 0;
            foreach (StarEntry s in d.Stars) sum += s.Stars;
            return sum;
        }

        static int Perfect(ProfileData d)
        {
            int n = 0;
            foreach (StarEntry s in d.Stars) if (s.Stars >= 3) n++;
            return n;
        }

        public static readonly Achievement[] All =
        {
            new Achievement("primeira_vitoria", "Primeira caçada", "Vença uma fase", 1, 50, 0, d => d.Wins),
            new Achievement("perfeito", "Sem deixar passar", "Faça 3 estrelas numa fase", 1, 50, 0, Perfect),
            new Achievement("estrelas_10", "Contador de estrelas", "Junte 10 estrelas", 10, 100, 0, Stars),
            new Achievement("fases_10", "Vale percorrido", "Vença 10 fases diferentes", 10, 150, 0, d => d.WonLevels.Count),
            new Achievement("chefe_1", "Caçador de gigantes", "Derrote um chefe", 1, 200, 0, d => d.BossWins),
            new Achievement("estrelas_30", "Mestre da Pré-História", "Junte 30 estrelas", 30, 0, 5, Stars),
            new Achievement("perfeito_5", "Defesa impecável", "Faça 3 estrelas em 5 fases", 5, 150, 0, Perfect),
            new Achievement("bau_7", "Visita diária", "Abra o baú 7 vezes", 7, 100, 0, d => d.ChestsOpened),
            new Achievement("nivel_5", "Aprendiz do tempo", "Chegue ao nível 5", 5, 100, 0, d => d.Level),
            new Achievement("nivel_10", "Guardião do tempo", "Chegue ao nível 10", 10, 0, 5, d => d.Level),
        };
    }
}
