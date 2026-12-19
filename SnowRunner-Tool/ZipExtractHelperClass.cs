using System;
using System.IO.Compression;
using System.IO;

namespace SnowRunner_Tool
{
    public class ZipExtractHelperClass
    {
        public static void ZipFileExtractToDirectory(string zipPath, string extractPath)
        {
            using (ZipArchive archive = ZipFile.OpenRead(zipPath))
            {
                foreach (ZipArchiveEntry entry in archive.Entries)
                {
                    string completeFileName = GetSafeExtractPath(extractPath, entry.FullName);

                    // Directory entries (e.g. "folder/") have an empty Name
                    if (string.IsNullOrEmpty(entry.Name))
                    {
                        Directory.CreateDirectory(completeFileName);
                        continue;
                    }

                    string directory = Path.GetDirectoryName(completeFileName);
                    if (!Directory.Exists(directory))
                    {
                        Directory.CreateDirectory(directory);
                    }
                    entry.ExtractToFile(completeFileName, true);
                }
            }
        }

        /// <summary>
        /// Resolves the full destination path of a zip entry and makes sure it stays
        /// inside the target directory (protection against "Zip Slip" path traversal).
        /// </summary>
        /// <exception cref="IOException">The entry would be extracted outside of <paramref name="extractPath"/>.</exception>
        public static string GetSafeExtractPath(string extractPath, string entryName)
        {
            string baseDir = Path.GetFullPath(extractPath);
            if (!baseDir.EndsWith(Path.DirectorySeparatorChar.ToString(), StringComparison.Ordinal))
            {
                baseDir += Path.DirectorySeparatorChar;
            }

            string destination = Path.GetFullPath(Path.Combine(baseDir, entryName));
            if (!destination.StartsWith(baseDir, StringComparison.OrdinalIgnoreCase))
            {
                throw new IOException($"Zip entry '{entryName}' would be extracted outside of the target directory.");
            }
            return destination;
        }
    }
}
