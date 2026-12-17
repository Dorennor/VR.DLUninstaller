using UninstallTools;
using UninstallTools.Lists;

namespace VR.MassPackagePurger.Integration.Tests.Core.Lists
{
    /// <summary>
    /// One filter condition against one app: comparison methods, target property, inversion, undecidable cases. Uninstall
    /// lists select what gets removed in bulk, so these rules are pinned before the code moves.
    /// </summary>
    public class FilterConditionTests
    {
        [TestCase(ComparisonMethod.Equals, "contoso photo studio", true)]
        [TestCase(ComparisonMethod.Equals, "Contoso Photo", false)]
        [TestCase(ComparisonMethod.Contains, "PHOTO", true)]
        [TestCase(ComparisonMethod.Contains, "photo studio pro", false)]
        [TestCase(ComparisonMethod.StartsWith, "contoso", true)]
        [TestCase(ComparisonMethod.StartsWith, "photo", false)]
        [TestCase(ComparisonMethod.EndsWith, "STUDIO", true)]
        [TestCase(ComparisonMethod.EndsWith, "contoso", false)]
        [TestCase(ComparisonMethod.Any, "nothing studio", true)]
        [TestCase(ComparisonMethod.Any, "nothing else", false)]
        [TestCase(ComparisonMethod.Regex, "^Contoso\\s+Photo", true)]
        [TestCase(ComparisonMethod.Regex, "^contoso", false)]
        public void MethodsOnTheDisplayName(ComparisonMethod method, string text, bool expected)
        {
            var condition = new FilterCondition(text, method, "DisplayName");

            Assert.That(condition.TestEntry(App()), Is.EqualTo(expected));
        }

        [Test]
        public void AllPropertiesMatchesAnyTextProperty()
        {
            var condition = new FilterCondition("Fabrikam", ComparisonMethod.Equals, null);

            Assert.That(condition.TestEntry(App()), Is.True);
        }

        [Test]
        public void AllPropertiesSkipsYesNoAndEnumProperties()
        {
            // Bool and enum properties (Is64Bit, UninstallerKind...) are only matched when chosen as the target.
            var condition = new FilterCondition("False", ComparisonMethod.Equals, null);
            var byProperty = new FilterCondition("False", ComparisonMethod.Equals, "IsProtected");

            Assert.Multiple(() =>
            {
                Assert.That(condition.TestEntry(App()), Is.False);
                Assert.That(byProperty.TestEntry(App()), Is.True);
            });
        }

        [Test]
        public void UnknownTargetFallsBackToAllProperties()
        {
            var condition = new FilterCondition("Fabrikam", ComparisonMethod.Equals, "NoSuchProperty");

            Assert.Multiple(() =>
            {
                Assert.That(condition.TargetPropertyId, Is.Empty);
                Assert.That(condition.TestEntry(App()), Is.True);
            });
        }

        [Test]
        public void TargetNameIgnoresCase()
        {
            Assert.That(new FilterCondition("x", ComparisonMethod.Any, "publisher").TargetPropertyId, Is.EqualTo("Publisher"));
        }

        [Test]
        public void EmptyTargetValueCannotBeDecided()
        {
            var condition = new FilterCondition("anything", ComparisonMethod.Contains, "AboutUrl");

            Assert.That(condition.TestEntry(App()), Is.Null);
        }

        [Test]
        public void InvalidRegexCannotBeDecided()
        {
            var condition = new FilterCondition("([", ComparisonMethod.Regex, "DisplayName");

            Assert.That(condition.TestEntry(App()), Is.Null);
        }

        [TestCase("Photo", false)]
        [TestCase("Nothing", true)]
        public void InvertFlipsTheResult(string text, bool expected)
        {
            var condition = new FilterCondition(text, ComparisonMethod.Contains, "DisplayName") { InvertResults = true };

            Assert.That(condition.TestEntry(App()), Is.EqualTo(expected));
        }

        [Test]
        public void InvertDoesNotTouchUndecided()
        {
            var condition = new FilterCondition("x", ComparisonMethod.Contains, "AboutUrl") { InvertResults = true };

            Assert.That(condition.TestEntry(App()), Is.Null);
        }

        [Test]
        public void DisabledCannotBeDecided()
        {
            var condition = new FilterCondition("Photo", ComparisonMethod.Contains, "DisplayName") { Enabled = false };

            Assert.That(condition.TestEntry(App()), Is.Null);
        }

        [Test]
        public void CloneKeepsTextMethodAndTarget()
        {
            var condition = new FilterCondition("Photo", ComparisonMethod.EndsWith, "Publisher");

            var clone = (FilterCondition)condition.Clone();

            Assert.Multiple(() =>
            {
                Assert.That(clone.FilterText, Is.EqualTo("Photo"));
                Assert.That(clone.ComparisonMethod, Is.EqualTo(ComparisonMethod.EndsWith));
                Assert.That(clone.TargetPropertyId, Is.EqualTo("Publisher"));
            });
        }

        internal static ApplicationUninstallerEntry App(string name = "Contoso Photo Studio", string publisher = "Fabrikam")
        {
            return new ApplicationUninstallerEntry
            {
                RawDisplayName = name,
                Publisher = publisher,
                DisplayVersion = "2.4.1",
                InstallLocation = @"C:\Program Files\Contoso",
            };
        }
    }
}
