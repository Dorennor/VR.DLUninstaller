using System.Text.Json;
using System.Xml.Serialization;

using UninstallTools;

namespace VR.MassPackagePurger.Integration.Tests.Core
{
    /// <summary>
    /// Export of the app list (XML for BCU's own format, JSON for the console): fields, invalid XML characters, and that
    /// the app objects themselves are not changed by the export.
    /// </summary>
    public class ApplicationEntrySerializerTests
    {
        [Test]
        public void XmlExportRemovesInvalidCharactersWithoutTouchingTheApp()
        {
            var app = new ApplicationUninstallerEntry { RawDisplayName = "Bad\u0001Name", Publisher = "Contoso" };

            var xml = ApplicationEntrySerializer.SerializeApplicationEntriesToXml([app]);
            var read = (ApplicationEntrySerializer)new XmlSerializer(typeof(ApplicationEntrySerializer)).Deserialize(new StringReader(xml))!;

            Assert.Multiple(() =>
            {
                // Checked by character: a culture-aware substring search ignores control characters and always "finds" them.
                Assert.That(xml.Contains('\u0001', StringComparison.Ordinal), Is.False);
                Assert.That(read.Items, Has.Count.EqualTo(1));
                Assert.That(read.Items[0].Publisher, Is.EqualTo("Contoso"));
                Assert.That(read.Items[0].RawDisplayName, Is.EqualTo("BadName"));
                Assert.That(app.RawDisplayName, Is.EqualTo("Bad\u0001Name"), "the app in the list keeps its value");
            });
        }

        [Test]
        public void NothingToExportIsAnEmptyList()
        {
            var xml = ApplicationEntrySerializer.SerializeApplicationEntriesToXml(null!);

            Assert.That(((ApplicationEntrySerializer)new XmlSerializer(typeof(ApplicationEntrySerializer)).Deserialize(new StringReader(xml))!).Items, Is.Empty);
        }

        [Test]
        public void JsonExportFields()
        {
            var app = new ApplicationUninstallerEntry
            {
                RawDisplayName = "Contoso Studio",
                Publisher = "Contoso",
                DisplayVersion = "2.4.1",
                InstallDate = new DateTime(2026, 3, 5),
                BundleProviderKey = new Guid("12345678-90ab-cdef-1234-567890abcdef"),
            };

            using var document = JsonDocument.Parse(ApplicationEntrySerializer.SerializeApplicationEntriesToJson([app]));
            var entry = document.RootElement[0];

            Assert.Multiple(() =>
            {
                Assert.That(entry.GetProperty("DisplayName").GetString(), Is.EqualTo("Contoso Studio"));
                Assert.That(entry.GetProperty("DisplayVersion").GetString(), Is.EqualTo("2.4.1"));
                Assert.That(entry.GetProperty("InstallDate").GetString(), Is.EqualTo("2026-03-05"));
                Assert.That(entry.GetProperty("BundleProviderKey").GetString(), Is.EqualTo("12345678-90ab-cdef-1234-567890abcdef"));
                Assert.That(entry.GetProperty("UninstallerKind").GetString(), Is.EqualTo(app.UninstallerKind.ToString()));
            });
        }

        [Test]
        public void JsonExportLeavesUnknownDateAndProductCodeEmpty()
        {
            using var document = JsonDocument.Parse(ApplicationEntrySerializer.SerializeApplicationEntriesToJson([new ApplicationUninstallerEntry()]));
            var entry = document.RootElement[0];

            Assert.Multiple(() =>
            {
                Assert.That(entry.GetProperty("InstallDate").ValueKind, Is.EqualTo(JsonValueKind.Null));
                Assert.That(entry.GetProperty("BundleProviderKey").ValueKind, Is.EqualTo(JsonValueKind.Null));
            });
        }
    }
}
