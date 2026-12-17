using UninstallTools.Lists;

namespace VR.MassPackagePurger.Integration.Tests.Core.Lists
{
    /// <summary>
    /// Filters (all conditions must match) and uninstall lists (excludes win, then any include), plus the list file:
    /// these decide which apps a saved list selects for bulk removal.
    /// </summary>
    public class UninstallListTests
    {
        private string folder = string.Empty;

        [SetUp]
        public void CreateFolder()
        {
            this.folder = Path.Combine(Path.GetTempPath(), "MppLists_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(this.folder);
        }

        [TearDown]
        public void DeleteFolder()
        {
            Directory.Delete(this.folder, true);
        }

        [Test]
        public void FilterNeedsEveryDecidedCondition()
        {
            var both = new Filter("f", false, Condition("Photo", "DisplayName"), Condition("Fabrikam", "Publisher"));
            var oneWrong = new Filter("f", false, Condition("Photo", "DisplayName"), Condition("Northwind", "Publisher"));
            var undecidedIgnored = new Filter("f", false, Condition("Photo", "DisplayName"), Condition("x", "AboutUrl"));

            Assert.Multiple(() =>
            {
                Assert.That(both.TestEntry(FilterConditionTests.App()), Is.True);
                Assert.That(oneWrong.TestEntry(FilterConditionTests.App()), Is.False);
                Assert.That(undecidedIgnored.TestEntry(FilterConditionTests.App()), Is.True);
            });
        }

        [Test]
        public void FilterWithNothingToDecideIsUndecided()
        {
            Assert.Multiple(() =>
            {
                Assert.That(new Filter("f", false).TestEntry(FilterConditionTests.App()), Is.Null);
                Assert.That(new Filter("f", false, Condition("x", "AboutUrl")).TestEntry(FilterConditionTests.App()), Is.Null);
                Assert.That(new Filter("f", false, Condition("Photo", "DisplayName")) { Enabled = false }.TestEntry(FilterConditionTests.App()), Is.Null);
                Assert.That(new Filter("f", false, Condition("Photo", "DisplayName")).TestEntry(null), Is.Null);
            });
        }

        [TestCase("")]
        [TestCase("two\nlines")]
        public void TextFilterRejectsEmptyAndMultiLine(string text)
        {
            Assert.Throws<ArgumentException>(() => _ = new Filter("f", text));
        }

        [Test]
        public void ExcludeWinsOverInclude()
        {
            var list = new UninstallList([Include("Contoso"), Exclude("Photo")]);

            Assert.That(list.TestEntry(FilterConditionTests.App()), Is.False);
        }

        [Test]
        public void AnyIncludeSelects()
        {
            var list = new UninstallList([Include("Northwind"), Include("Photo")]);

            Assert.Multiple(() =>
            {
                Assert.That(list.TestEntry(FilterConditionTests.App()), Is.True);
                Assert.That(list.TestEntry(FilterConditionTests.App("Tailspin Toys")), Is.False);
            });
        }

        [Test]
        public void OnlyExcludesMeanEverythingElseIsSelected()
        {
            var list = new UninstallList([Exclude("Photo")]);

            Assert.Multiple(() =>
            {
                Assert.That(list.TestEntry(FilterConditionTests.App()), Is.False);
                Assert.That(list.TestEntry(FilterConditionTests.App("Tailspin Toys")), Is.True);
            });
        }

        [Test]
        public void EmptyOrDisabledListSelectsNothing()
        {
            Assert.Multiple(() =>
            {
                Assert.That(new UninstallList().TestEntry(FilterConditionTests.App()), Is.Null);
                Assert.That(new UninstallList([Include("Photo")]) { Enabled = false }.TestEntry(FilterConditionTests.App()), Is.Null);
            });
        }

        [Test]
        public void SavedListReadsBackTheSame()
        {
            var path = Path.Combine(this.folder, "list.bcul");
            var list = new UninstallList([Include("Photo"), Exclude("Beta")]);
            list.Filters[1].ComparisonEntries[0].InvertResults = true;

            list.SaveToFile(path);
            var read = UninstallList.ReadFromFile(path);

            Assert.Multiple(() =>
            {
                Assert.That(read.Filters.Select(filter => filter.Exclude), Is.EqualTo((bool[])[false, true]));
                Assert.That(read.Filters[0].ComparisonEntries[0].FilterText, Is.EqualTo("Photo"));
                Assert.That(read.Filters[0].ComparisonEntries[0].ComparisonMethod, Is.EqualTo(ComparisonMethod.Contains));
                Assert.That(read.Filters[0].ComparisonEntries[0].TargetPropertyId, Is.EqualTo("DisplayName"));
                Assert.That(read.Filters[1].ComparisonEntries[0].InvertResults, Is.True);
                // The inverted exclude ("not Beta") hits this app, so the list leaves it out.
                Assert.That(read.TestEntry(FilterConditionTests.App()), Is.False);
            });
        }

        [Test]
        public void ListWithLeadingJunkBeforeTheXmlIsStillRead()
        {
            var path = Path.Combine(this.folder, "list.bcul");
            new UninstallList([Include("Photo")]).SaveToFile(path);
            var text = File.ReadAllText(path);
            File.WriteAllText(path, "\u200B  \r\n" + text);

            Assert.That(UninstallList.ReadFromFile(path).Filters, Has.Count.EqualTo(1));
        }

        [TestCase("", typeof(InvalidDataException))]
        [TestCase("<Other />", typeof(InvalidDataException))]
        [TestCase("<UninstallList><broken", typeof(InvalidDataException))]
        public void BadFilesAreRejected(string contents, Type error)
        {
            var path = Path.Combine(this.folder, "list.bcul");
            File.WriteAllText(path, contents);

            Assert.Throws(error, () => UninstallList.ReadFromFile(path));
        }

        [Test]
        public void DoctypeIsRefused()
        {
            // DTDs are prohibited, so a list file can't pull in external entities.
            var path = Path.Combine(this.folder, "list.bcul");
            File.WriteAllText(path, "<!DOCTYPE UninstallList [<!ENTITY x SYSTEM \"file:///C:/Windows/win.ini\">]><UninstallList>&x;</UninstallList>");

            Assert.Throws<InvalidDataException>(() => UninstallList.ReadFromFile(path));
        }

        private static FilterCondition Condition(string text, string target)
        {
            return new FilterCondition(text, ComparisonMethod.Contains, target);
        }

        private static Filter Include(string text)
        {
            return new Filter(text, false, Condition(text, "DisplayName"));
        }

        private static Filter Exclude(string text)
        {
            return new Filter(text, true, Condition(text, "DisplayName"));
        }
    }
}
