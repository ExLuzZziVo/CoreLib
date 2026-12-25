#region

using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using CoreLib.CORE.Helpers.StringHelpers;
using CoreLib.CORE.Resources;

#endregion

namespace CoreLib.CORE.Extensions.Compression.Helpers.FileHelpers
{
    public static class FileManipulator_Compression
    {
        /// <summary>
        /// Packs specified file to zip archive
        /// </summary>
        /// <param name="filePath">Path to file</param>
        /// <param name="zipPath">Path to new zip archive. If null, it creates zip archive in the directory where the specified file is located</param>
        /// <returns>Path to new zip archive</returns>
        /// <exception cref="ArgumentNullException"><paramref name="filePath"/> is null or empty or whitespace</exception>
        /// <exception cref="FileNotFoundException">The file specified in <paramref name="filePath"/> was not found</exception>
        public static string PackFileToZip(string filePath, string zipPath = null)
        {
            if (filePath.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(filePath));
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException(ValidationStrings.FileNotFoundError,
                    filePath);
            }

            if (zipPath.IsNullOrEmptyOrWhiteSpace())
            {
                zipPath = Path.ChangeExtension(filePath, "zip");
            }

            using (var archive = ZipFile.Open(zipPath,
                       File.Exists(zipPath) ? ZipArchiveMode.Update : ZipArchiveMode.Create))
            {
                archive.CreateEntryFromFileSafely(filePath);
            }

            return zipPath;
        }

        /// <summary>
        /// Packs specified files to zip archive
        /// </summary>
        /// <param name="zipPath">Path to new zip archive. If null, it creates zip archive in the directory where the first specified file is located</param>
        /// <param name="filePaths">Paths to files</param>
        /// <returns>Path to new zip archive</returns>
        /// <exception cref="ArgumentNullException"><paramref name="filePaths"/> is null</exception>
        /// <exception cref="FileNotFoundException">Some files specified in <paramref name="filePaths"/> were not found</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="filePaths"/> is empty</exception>
        /// <exception cref="ArgumentException">Some of the paths specified in <paramref name="filePaths"/> are null or empty or whitespace</exception>
        public static string PackFilesToZip(string zipPath, params string[] filePaths)
        {
            if (filePaths == null)
            {
                throw new ArgumentNullException(nameof(filePaths));
            }

            if (filePaths.Length < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(filePaths), string.Format(
                    ValidationStrings.CollectionMinLengthError,
                    nameof(filePaths), 1));
            }

            foreach (var fp in filePaths)
            {
                if (fp.IsNullOrEmptyOrWhiteSpace())
                {
                    throw new ArgumentException("One of the specified file paths is empty.", nameof(filePaths));
                }

                if (!File.Exists(fp))
                {
                    throw new FileNotFoundException(ValidationStrings.FileNotFoundError,
                        fp);
                }
            }

            if (zipPath.IsNullOrEmptyOrWhiteSpace())
            {
                zipPath = Path.ChangeExtension(filePaths[0], "zip");
            }

            using (var archive = ZipFile.Open(zipPath,
                       File.Exists(zipPath) ? ZipArchiveMode.Update : ZipArchiveMode.Create))
            {
                foreach (var fPath in filePaths)
                {
                    archive.CreateEntryFromFileSafely(fPath);
                }
            }

            return zipPath;
        }

        /// <summary>
        /// Packs specified directory to zip archive
        /// </summary>
        /// <param name="directoryPath">Paths to directory</param>
        /// <param name="zipPath">Path to new zip archive. If null, it creates zip archive in the directory where the specified directory is located</param>
        /// <returns>Path to new zip archive</returns>
        /// <exception cref="ArgumentNullException"><paramref name="directoryPath"/> is null or empty or whitespace</exception>
        /// <exception cref="DirectoryNotFoundException">The directory specified in <paramref name="directoryPath"/> was not found</exception>
        public static string PackDirectoryToZip(string directoryPath, string zipPath = null)
        {
            if (directoryPath.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(directoryPath));
            }

            if (!Directory.Exists(directoryPath))
            {
                throw new DirectoryNotFoundException("The specified path does not exist.");
            }

            if (zipPath.IsNullOrEmptyOrWhiteSpace())
            {
                zipPath = $"{directoryPath.TrimEnd('\\', '/')}.zip";
            }

            using (var archive = ZipFile.Open(zipPath!,
                       File.Exists(zipPath) ? ZipArchiveMode.Update : ZipArchiveMode.Create))
            {
                foreach (var fPath in Directory.GetFiles(directoryPath, "*", SearchOption.AllDirectories))
                {
                    archive.CreateEntryFromFileSafely(fPath, directoryPath);
                }
            }

            return zipPath;
        }

        /// <summary>
        /// Creates a zip archive entry even if the file is busy
        /// </summary>
        /// <param name="archive">Zip archive</param>
        /// <param name="filePath">Path to the target file</param>
        /// <param name="fileRootDirectoryPath">Path to the root directory of the target file. Is used only to pack a directory with subdirectories</param>
        private static void CreateEntryFromFileSafely(this ZipArchive archive, string filePath,
            string fileRootDirectoryPath = null)
        {
            var file = new FileInfo(filePath);
            var entryFullName = file.Name;

            if (!fileRootDirectoryPath.IsNullOrEmptyOrWhiteSpace())
            {
                entryFullName = filePath.Replace(fileRootDirectoryPath, string.Empty).TrimStart('\\', '/');
            }

            if (archive.Mode == ZipArchiveMode.Update &&
                archive.Entries.Any(e =>
                    e.FullName == entryFullName &&
                    e.Length == file.Length &&
                    e.LastWriteTime == file.LastWriteTime))
            {
                return;
            }

            var entry = archive.CreateEntry(entryFullName);
            entry.LastWriteTime = file.LastWriteTime;

            using (var fs = file.Open(FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                using (var es = entry.Open())
                {
                    fs.CopyTo(es);
                }
            }
        }
    }
}
