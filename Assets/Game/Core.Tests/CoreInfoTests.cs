using NUnit.Framework;

namespace Vqsv.Core.Tests
{
    public class CoreInfoTests
    {
        [Test]
        public void CoPhienBan()
        {
            Assert.That(CoreInfo.PhienBan, Is.Not.Empty);
        }
    }
}
