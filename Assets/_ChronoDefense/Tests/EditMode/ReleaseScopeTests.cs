// Escopo do teste fechado (Bloco 6): só a Era 1 jogável; os 10 chefes da Era 1 existem.
using ChronoDefense.Core;
using NUnit.Framework;

namespace ChronoDefense.Tests
{
    public class ReleaseScopeTests
    {
        [Test]
        public void OnlyEraOneIsPlayable()
        {
            Assert.AreEqual(1, ReleaseScope.MaxPlayableEra, "voltar para 1 antes do AAB de loja");
            Assert.IsTrue(ReleaseScope.IsLevelPlayable(1));
            Assert.IsTrue(ReleaseScope.IsLevelPlayable(100));
            Assert.IsFalse(ReleaseScope.IsLevelPlayable(101));
            Assert.IsTrue(ReleaseScope.IsChapterPlayable(10));
            Assert.IsFalse(ReleaseScope.IsChapterPlayable(11));
        }
    }
}
