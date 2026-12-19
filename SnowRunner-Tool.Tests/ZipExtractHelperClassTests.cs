using System;
using System.IO;
using System.IO.Compression;

namespace SnowRunner_Tool.Tests
{
    public class ZipExtractHelperClassTests : IDisposable
    {
        private readonly string _tempDir;

        public ZipExtractHelperClassTests()
        {
            _tempDir = Path.Combine(Path.GetTempPath(), "SRT-ZipTests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_tempDir);
        }

        public void Dispose()
        {
            try
            {
                if (Directory.Exists(_tempDir))
                {
                    Directory.Delete(_tempDir, recursive: true);
                }
            }
            catch
            {
                // Best-effort cleanup for temp fixtures.
            }
        }

        private string CreateZip(params string[] entryNames)
        {
            string zipPath = Path.Combine(_tempDir, Guid.NewGuid().ToString("N") + ".zip");
            using (ZipArchive archive = ZipFile.Open(zipPath, ZipArchiveMode.Create))
            {
                foreach (string name in entryNames)
                {
                    ZipArchiveEntry entry = archive.CreateEntry(name);
                    if (!name.EndsWith("/"))
                    {
                        using (StreamWriter writer = new StreamWriter(entry.Open()))
                        {
                            writer.Write("content of " + name);
                        }
                    }
                }
            }
            return zipPath;
        }

        [Fact]
        public void ZipFileExtractToDirectory_ExtractsRegularEntries()
        {
            string zip = CreateZip("CompleteSave.cfg", "sub/", "sub/file.txt");
            string target = Path.Combine(_tempDir, "out");

            ZipExtractHelperClass.ZipFileExtractToDirectory(zip, target);

            Assert.True(File.Exists(Path.Combine(target, "CompleteSave.cfg")));
            Assert.True(File.Exists(Path.Combine(target, "sub", "file.txt")));
        }

        [Fact]
        public void ZipFileExtractToDirectory_RejectsPathTraversal()
        {
            string zip = CreateZip("../evil.txt");
            string target = Path.Combine(_tempDir, "out");

            Assert.Throws<IOException>(() => ZipExtractHelperClass.ZipFileExtractToDirectory(zip, target));
            Assert.False(File.Exists(Path.Combine(_tempDir, "evil.txt")));
        }

        [Theory]
        [InlineData("../x.txt")]
        [InlineData("..\\x.txt")]
        [InlineData("a/../../x.txt")]
        public void GetSafeExtractPath_RejectsEscapingEntries(string entryName)
        {
            Assert.Throws<IOException>(() => ZipExtractHelperClass.GetSafeExtractPath(_tempDir, entryName));
        }

        [Fact]
        public void GetSafeExtractPath_RejectsSiblingDirectoryWithSamePrefix()
        {
            string target = Path.Combine(_tempDir, "out");
            Assert.Throws<IOException>(() => ZipExtractHelperClass.GetSafeExtractPath(target, "../out-evil/x.txt"));
        }

        [Fact]
        public void GetSafeExtractPath_ReturnsPathInsideTarget()
        {
            string result = ZipExtractHelperClass.GetSafeExtractPath(_tempDir, "a/b.txt");
            Assert.Equal(Path.GetFullPath(Path.Combine(_tempDir, "a", "b.txt")), result);
        }
    }
}
