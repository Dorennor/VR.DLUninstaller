using System.Linq;

using Klocman.Tools;

using UninstallTools;
using UninstallTools.Junk.Confidence;

namespace VR.MassPackagePurger.Integration.Tests.Core
{
    /// <summary>
    /// How BCU decides that a folder or key name belongs to an app (the base of every leftover's confidence). A wrong
    /// match here means deleting someone else's files, so the rules are pinned before the code moves.
    /// </summary>
    public class LeftoverConfidenceTests
    {
        [Test]
        public void SameNameIsAPerfectMatch()
        {
            var app = CreateApp("Notepad++", "Notepad++ Team");

            Assert.That(ConfidenceGenerators.MatchStringToProductName(app, "Notepad++"), Is.Zero);
        }

        [Test]
        public void UnderscoresAndCaseDoNotMatter()
        {
            var app = CreateApp("Some App Pro", "Contoso");

            Assert.That(ConfidenceGenerators.MatchStringToProductName(app, "SOME_APP_PRO"), Is.Zero);
        }

        [Test]
        public void VersionInTheDisplayNameIsIgnored()
        {
            var app = CreateApp("Some App Pro 2.4.1", "Contoso");

            Assert.That(ConfidenceGenerators.MatchStringToProductName(app, "Some App Pro"), Is.Zero);
        }

        [Test]
        public void ShortNamesNeverMatch()
        {
            var app = CreateApp("7-Zip", "Igor Pavlov");

            Assert.That(ConfidenceGenerators.MatchStringToProductName(app, "7z"), Is.EqualTo(-1));
        }

        [Test]
        public void PublisherPrefixIsTrimmedFromTheProductName()
        {
            var app = CreateApp("Contoso Photo Studio", "Contoso");

            Assert.That(ConfidenceGenerators.MatchStringToProductName(app, "Photo Studio"), Is.Zero);
        }

        [Test]
        public void ContainedNameIsADodgyMatch()
        {
            var app = CreateApp("Visual Studio Code", "Microsoft Corporation");

            Assert.That(ConfidenceGenerators.MatchStringToProductName(app, "Visual Studio Code Insiders"), Is.EqualTo(2));
        }

        [Test]
        public void UnrelatedNamesDoNotMatch()
        {
            var app = CreateApp("Firefox", "Mozilla");

            Assert.That(ConfidenceGenerators.MatchStringToProductName(app, "Discord"), Is.EqualTo(-1));
        }

        [Test]
        public void PerfectMatchGivesPositiveConfidence()
        {
            var app = CreateApp("Notepad++", "Notepad++ Team");

            var records = ConfidenceGenerators.GenerateConfidence("Notepad++", app).ToList();

            Assert.Multiple(() =>
            {
                Assert.That(records, Does.Contain(ConfidenceRecords.ProductNamePerfectMatch));
                Assert.That(records.Sum(record => record.Change), Is.GreaterThan(0));
            });
        }

        [Test]
        public void NoMatchGivesNoConfidenceAtAll()
        {
            var app = CreateApp("Firefox", "Mozilla");

            Assert.That(ConfidenceGenerators.GenerateConfidence("Discord", app), Is.Empty);
        }

        [Test]
        public void DeeperItemsGetLessConfidence()
        {
            var app = CreateApp("Notepad++", "Don Ho");

            var top = ConfidenceGenerators.GenerateConfidence("Notepad++", null, 0, app).Sum(record => record.Change);
            var deeper = ConfidenceGenerators.GenerateConfidence("Notepad++", @"C:\Data\Stuff", 2, app).Sum(record => record.Change);

            Assert.That(deeper, Is.LessThan(top));
        }

        [Test]
        public void CompanyFolderNameIsNotTheApp()
        {
            var app = CreateApp("Adobe AIR", "Adobe Systems Incorporated");

            Assert.Multiple(() =>
            {
                Assert.That(ConfidenceGenerators.ItemNameEqualsCompanyName(app, "Adobe"), Is.True);
                Assert.That(ConfidenceGenerators.ItemNameEqualsCompanyName(app, "AIR"), Is.False);
            });
        }

        [TestCase("same text", "same text", 0)]
        [TestCase("abcdef", "abcxef", 1)]
        [TestCase("", "abc", 3)]
        public void Sift4Distance(string first, string second, int expected)
        {
            Assert.That(Sift4.SimplestDistance(first, second, 1), Is.EqualTo(expected));
        }

        private static ApplicationUninstallerEntry CreateApp(string name, string publisher)
        {
            return new ApplicationUninstallerEntry { RawDisplayName = name, Publisher = publisher };
        }
    }
}
