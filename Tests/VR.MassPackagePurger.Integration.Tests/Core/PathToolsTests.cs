using Klocman.Tools;

namespace VR.MassPackagePurger.Integration.Tests.Core
{
    /// <summary>
    /// KlocTools path helpers the leftover scanners and uninstallers lean on. "Is this inside that folder" decides what
    /// may be deleted with an app, so its edge cases are pinned first.
    /// </summary>
    public class PathToolsTests
    {
        [TestCase(@"C:\Program Files\Contoso", @"C:\Program Files\Contoso\bin\app.exe", true)]
        [TestCase(@"C:\Program Files\Contoso\", @"c:\program files\contoso\Data", true)]
        [TestCase(@"C:\Program Files\Contoso", @"C:\Program Files\Contoso Two\app.exe", false)]
        [TestCase(@"C:\Program Files\Contoso", @"C:\Program Files\Contoso", false)]
        [TestCase(@"C:\Program Files\Contoso", @"C:\Program Files", false)]
        [TestCase(@"""C:\Program Files\Contoso""", @"C:\Program Files\Contoso\x", true)]
        public void InsideBasePath(string basePath, string subPath, bool expected)
        {
            Assert.That(PathTools.SubPathIsInsideBasePath(basePath, subPath, true, false), Is.EqualTo(expected));
        }

        [Test]
        public void ExactMatchOnlyWhenAsked()
        {
            Assert.That(PathTools.SubPathIsInsideBasePath(@"C:\Contoso", @"C:\Contoso\", true, true), Is.True);
        }

        [Test]
        public void DotDotIsResolvedForFileSystemPaths()
        {
            Assert.Multiple(() =>
            {
                Assert.That(PathTools.SubPathIsInsideBasePath(@"C:\Contoso", @"C:\Contoso\..\Windows", true, false), Is.False);
                Assert.That(PathTools.SubPathIsInsideBasePath(@"C:\Contoso", @"C:\Contoso\..\Windows", false, false), Is.True, "registry-style paths are compared as text");
            });
        }

        [TestCase(@"HKEY_LOCAL_MACHINE\SOFTWARE\Contoso", @"HKEY_LOCAL_MACHINE\SOFTWARE\Contoso\Settings", true)]
        [TestCase(@"HKEY_LOCAL_MACHINE\SOFTWARE\Contoso", @"HKEY_LOCAL_MACHINE\SOFTWARE\ContosoX", false)]
        public void RegistryPaths(string basePath, string subPath, bool expected)
        {
            Assert.That(PathTools.SubPathIsInsideBasePath(basePath, subPath, false, false), Is.EqualTo(expected));
        }

        [TestCase(null, @"C:\x")]
        [TestCase(@"C:\x", null)]
        [TestCase("", @"C:\x")]
        [TestCase(@"""  """, @"C:\x")]
        public void MissingPathsAreNeverInside(string? basePath, string? subPath)
        {
            Assert.That(PathTools.SubPathIsInsideBasePath(basePath, subPath, true, true), Is.False);
        }

        [TestCase(@"C:\Program Files\Contoso", @"c:\program files\contoso\", true)]
        [TestCase(@"""C:\Program Files\Contoso""", @"C:\Program Files\Contoso", true)]
        [TestCase(@"C:\Program Files\Contoso", @"C:\Program Files\Contoso2", false)]
        [TestCase("", "")]
        public void PathsEqual(string path1, string path2, bool expected = false)
        {
            Assert.That(PathTools.PathsEqual(path1, path2), Is.EqualTo(expected));
        }

        [TestCase(@"""C:\Program Files\Contoso\uninst.exe""", @"C:\Program Files\Contoso")]
        [TestCase(@"C:\Contoso\", @"C:")]
        [TestCase("uninst.exe", "")]
        public void GetDirectory(string path, string expected)
        {
            Assert.That(PathTools.GetDirectory(path), Is.EqualTo(expected));
        }

        [TestCase(@"C:\Program Files\Contoso\uninst.exe", "uninst.exe")]
        [TestCase(@"C:\Program Files\Contoso\", "Contoso")]
        [TestCase("uninst.exe", "")]
        public void GetName(string path, string expected)
        {
            Assert.That(PathTools.GetName(path), Is.EqualTo(expected));
        }

        [TestCase(@"C:\Program Files\Contoso\bin", 0, false, @"C:\")]
        [TestCase(@"C:\Program Files\Contoso\bin", 1, false, @"C:\Program Files\")]
        [TestCase(@"C:\Program Files\Contoso\bin\app.exe", 5, true, @"C:\Program Files\Contoso\bin\")]
        [TestCase("", 3, false, "")]
        public void GetPathUpToLevel(string path, int level, bool containsFileName, string expected)
        {
            Assert.That(PathTools.GetPathUpToLevel(path, level, containsFileName), Is.EqualTo(expected));
        }

        [TestCase(@"C:\Contoso\", @"\Data\", @"C:\Contoso\Data")]
        [TestCase(@"C:\Contoso", @"D:\Other", @"D:\Other")]
        [TestCase(@"C:\Contoso", "", @"C:\Contoso")]
        [TestCase("", "Data", "Data")]
        public void GenerousCombine(string path1, string path2, string expected)
        {
            Assert.That(PathTools.GenerousCombine(path1, path2), Is.EqualTo(expected));
        }

        [TestCase("a<b>c:d", "a_b_c_d")]
        [TestCase("name...", "name_")]
        [TestCase("ok name.txt", "ok name.txt")]
        public void SanitizeFileName(string name, string expected)
        {
            Assert.That(PathTools.SanitizeFileName(name), Is.EqualTo(expected));
        }

        [Test]
        public void PathToNormalCase()
        {
            Assert.That(PathTools.PathToNormalCase(@"C:\PROGRAM FILES\contoso"), Is.EqualTo(@"C:\Program files\Contoso\"));
        }
    }
}
