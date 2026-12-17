using Klocman.Tools;

namespace VR.MassPackagePurger.Integration.Tests.Core
{
    /// <summary>
    /// KlocTools string helpers used for app names (version stripping feeds leftover matching) and the search box.
    /// </summary>
    public class StringToolsTests
    {
        [TestCase("Some App 2.4.1", "Some App")]
        [TestCase("Some App v2.4", "Some App")]
        [TestCase("Some App (x64)", "Some App")]
        [TestCase("Some App Helper", "Some App")]
        [TestCase("Some App 2.4 (64-bit) Application", "Some App")]
        [TestCase("7-Zip 23.01 (x64)", "7-Zip")]
        [TestCase("App (x)", "App (x)")]
        [TestCase("  ", "")]
        [TestCase(null, "")]
        public void StripStringFromVersionNumber(string? input, string expected)
        {
            Assert.That(StringTools.StripStringFromVersionNumber(input), Is.EqualTo(expected));
        }

        [TestCase("Contoso Photo Studio", "photo contoso", true)]
        [TestCase("Contoso Photo Studio", "photo north", false)]
        [TestCase("Café Studio", "cafe", true)]
        public void StringContainsFilter(string input, string filter, bool expected)
        {
            Assert.That(StringTools.StringContainsFilter(input, filter), Is.EqualTo(expected));
        }

        [Test]
        public void GetUniqueName()
        {
            Assert.Multiple(() =>
            {
                Assert.That(StringTools.GetUniqueName(" List ", ["Other"]), Is.EqualTo("List"));
                Assert.That(StringTools.GetUniqueName("List", ["list", "List (1)"]), Is.EqualTo("List (2)"));
                Assert.That(StringTools.GetUniqueName("List", null!), Is.EqualTo("List"));
            });
        }

        [TestCase("Progress: 45%", 45)]
        [TestCase("nothing here", -1)]
        public void TryExtractPercentage(string text, int expected)
        {
            Assert.That(StringTools.TryExtractPercentage(text), Is.EqualTo(expected));
        }

        [Test]
        public void ReplaceNonCharacters()
        {
            Assert.That(StringTools.ReplaceNonCharacters("a\uFFFEb\uFDD0c😀", '?'), Is.EqualTo("a?b?c😀"));
        }

        [Test]
        public void CompareSimilarityIsADistance()
        {
            Assert.Multiple(() =>
            {
                Assert.That(StringTools.CompareSimilarity("Contoso", "Contoso"), Is.Zero);
                Assert.That(StringTools.CompareSimilarity("Contoso", "Contoso2"), Is.LessThan(StringTools.CompareSimilarity("Contoso", "Northwind")));
            });
        }
    }
}
