#region

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using CoreLib.CORE.Helpers.StringHelpers;
using CoreLib.CORE.Resources;

#endregion

namespace CoreLib.CORE.Helpers.FileHelpers
{
    public static class FileManipulator
    {
        /// <summary>
        /// Clears all content of specified file
        /// </summary>
        /// <param name="path">Path to the file</param>
        /// <exception cref="ArgumentNullException"><paramref name="path"/> is null or empty or whitespace</exception>
        /// <exception cref="FileNotFoundException">The file specified in <paramref name="path"/> was not found</exception>
        public static void ClearFile(string path)
        {
            if (path.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(path));
            }

            if (!File.Exists(path))
            {
                throw new FileNotFoundException(ValidationStrings.FileNotFoundError,
                    path);
            }

            using (var fs = File.Open(path, FileMode.OpenOrCreate))
            {
                fs.SetLength(0);
            }
        }

        /// <summary>
        /// Checks if file has one of the specified extensions
        /// </summary>
        /// <param name="fileName">File name</param>
        /// <param name="ext">List of file extensions</param>
        /// <returns>True if file has on the specified extensions</returns>
        /// <exception cref="ArgumentNullException"><paramref name="fileName"/> is null or empty or whitespace, or <paramref name="ext"/> is null</exception>
        public static bool CheckFileExtension(string fileName, IEnumerable<string> ext)
        {
            if (fileName.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(fileName));
            }

            if (ext == null)
            {
                throw new ArgumentNullException(nameof(ext));
            }

            if (!ext.Any())
            {
                return false;
            }

            return ext.Any(e => fileName.EndsWith(e, StringComparison.OrdinalIgnoreCase));
        }

        /// <summary>
        /// Checks if file is used by another process
        /// </summary>
        /// <param name="fileName">File name</param>
        /// <returns>True if file is used by another process</returns>
        public static bool IsInUse(string fileName)
        {
            return new FileInfo(fileName).IsInUse();
        }

        /// <summary>
        /// Replaces characters in a <see cref="fileName"/> that are not valid on the current system with the character provided by <see cref="replaceWith"/>
        /// </summary>
        /// <param name="fileName">File name</param>
        /// <param name="replaceWith">The string to replace invalid characters with</param>
        /// <returns>File name with replaced characters</returns>
        /// <exception cref="ArgumentNullException"><paramref name="replaceWith"/> is null</exception>
        /// <exception cref="ArgumentException">Throws if the <see cref="replaceWith"/> contains characters that are not valid on the current system</exception>
        public static string ReplaceInvalidCharsInFileName(string fileName, string replaceWith = "")
        {
            if (fileName.IsNullOrEmptyOrWhiteSpace())
            {
                return fileName;
            }

            if (replaceWith == null)
            {
                throw new ArgumentNullException(nameof(replaceWith));
            }

            var invalidChars = Path.GetInvalidFileNameChars();

            if (replaceWith.IndexOfAny(invalidChars) > -1)
            {
                throw new ArgumentException(
                    "The replacement string contains characters that are not valid on the current system.",
                    nameof(replaceWith));
            }

            return string.Join(replaceWith, fileName.Split(invalidChars));
        }

        /// <summary>
        /// Normalizes the specified relative path
        /// </summary>
        /// <param name="path">Path to normalize</param>
        /// <param name="preserveLeadingSlash">True to preserve leading slash. Default value: false</param>
        /// <param name="restrictToBaseDirectory">True to restrict to base directory. Default value: true</param>
        /// <returns>Normalized relative path</returns>
        public static string NormalizeRelativePath(string path, bool preserveLeadingSlash = false,
            bool restrictToBaseDirectory = true)
        {
            if (path.IsNullOrEmptyOrWhiteSpace())
            {
                return string.Empty;
            }

            // Return the original path when it contains no directory separators
            if (path.IndexOf('/') < 0 && path.IndexOf('\\') < 0)
            {
                if (path.Length == 1 &&
                    path[0] == '.')
                {
                    return string.Empty;
                }

                if (path.Length == 2 &&
                    path[0] == '.' &&
                    path[1] == '.' &&
                    restrictToBaseDirectory)
                {
                    return string.Empty;
                }

                return path;
            }

            var hasLeadingSlash = path[0] == '/' || path[0] == '\\';
            var shouldPreserveLeadingSlash = preserveLeadingSlash && hasLeadingSlash;

            var segments = new List<(int Start, int Length)>();
            var segmentStartIndex = 0;

            for (var i = 0; i <= path.Length; i++)
            {
                if (i < path.Length &&
                    path[i] != '/' &&
                    path[i] != '\\')
                {
                    continue;
                }

                var segmentLength = i - segmentStartIndex;

                // Empty or "."
                if (segmentLength == 0 ||
                    (segmentLength == 1 && path[segmentStartIndex] == '.')) { }

                // ".."
                else if (segmentLength == 2 &&
                         path[segmentStartIndex] == '.' &&
                         path[segmentStartIndex + 1] == '.')
                {
                    var shouldAddParent = true;

                    if (segments.Count > 0)
                    {
                        var lastSegment = segments[segments.Count - 1];

                        // Remove the last segment if it is not a parent directory segment
                        if (lastSegment.Length != 2 ||
                            path[lastSegment.Start] != '.' ||
                            path[lastSegment.Start + 1] != '.')
                        {
                            segments.RemoveAt(segments.Count - 1);

                            shouldAddParent = false;
                        }
                    }

                    // Add the current parent directory segment if it cannot be resolved
                    // and navigation above the base directory is allowed
                    if (shouldAddParent &&
                        !restrictToBaseDirectory &&
                        !hasLeadingSlash)
                    {
                        segments.Add((segmentStartIndex, segmentLength));
                    }
                }
                else
                {
                    // Store the current segment's position in the original path
                    segments.Add((segmentStartIndex, segmentLength));
                }

                segmentStartIndex = i + 1;
            }

            var result = new StringBuilder(path.Length);

            if (shouldPreserveLeadingSlash)
            {
                result.Append('/');
            }

            for (var i = 0; i < segments.Count; i++)
            {
                if (i > 0)
                {
                    result.Append('/');
                }

                var segment = segments[i];

                result.Append(path, segment.Start, segment.Length);
            }

            return result.ToString();
        }

        /// <summary>
        /// Gets the absolute path for the specified relative path while ensuring that the resulting path remains within the specified root directory
        /// </summary>
        /// <param name="rootDirectory">The root directory that restricts the resulting path</param>
        /// <param name="relativePath">The relative path to resolve. Leading directory separators are ignored</param>
        /// <returns>The normalized absolute path within the specified root directory</returns>
        /// <exception cref="FormatException"><paramref name="rootDirectory"/> is null or empty or whitespace</exception>
        /// <exception cref="ArgumentNullException"><paramref name="relativePath"/> is null</exception>
        /// <exception cref="UnauthorizedAccessException">The specified path resolves outside the allowed root directory</exception>
        public static string GetSafeFullPath(string rootDirectory, string relativePath)
        {
            if (rootDirectory.IsNullOrEmptyOrWhiteSpace())
            {
                throw new FormatException(string.Format(ValidationStrings.StringFormatError, nameof(rootDirectory)));
            }

            if (relativePath == null)
            {
                throw new ArgumentNullException(nameof(relativePath));
            }

            relativePath = relativePath.TrimStart('/', '\\');

            if (Path.IsPathRooted(relativePath))
            {
                throw new UnauthorizedAccessException("The specified path must be relative.");
            }

            var root = Path.GetFullPath(rootDirectory);

            var fullPath = Path.GetFullPath(Path.Combine(root, relativePath));

#if NETSTANDARD2_0
            var relative = GetRelativePath(root, fullPath);
#else
            var relative = Path.GetRelativePath(root, fullPath);
#endif

            if (relative == ".." ||
                relative.StartsWith(
                    ".." + Path.DirectorySeparatorChar,
                    StringComparison.Ordinal) ||
                relative.StartsWith(
                    ".." + Path.AltDirectorySeparatorChar,
                    StringComparison.Ordinal))
            {
                throw new UnauthorizedAccessException("The specified path is outside the allowed directory.");
            }

            return fullPath;
        }

#if NETSTANDARD2_0
        /// <summary>
        /// Calculates the relative path from the specified base path to the target path
        /// </summary>
        /// <param name="relativeTo">The source path the output should be relative to</param>
        /// <param name="path">The destination path</param>
        /// <returns>
        /// The relative path or the absolute target path if the paths have different roots
        /// </returns>
        /// <exception cref="ArgumentNullException"><paramref name="relativeTo"/> or <paramref name="path"/> is null</exception>
        public static string GetRelativePath(string relativeTo, string path)
        {
            if (relativeTo == null)
            {
                throw new ArgumentNullException(nameof(relativeTo));
            }

            if (path == null)
            {
                throw new ArgumentNullException(nameof(path));
            }

            var relativeToFullPath = Path.GetFullPath(relativeTo);
            var pathFullPath = Path.GetFullPath(path);

            var root = Path.GetPathRoot(relativeToFullPath);
            var pathRoot = Path.GetPathRoot(pathFullPath);

            // Heuristic
            var comparisonType = Path.DirectorySeparatorChar == '\\'
                ? StringComparison.OrdinalIgnoreCase
                : StringComparison.Ordinal;

            //

            if (!string.Equals(root, pathRoot, comparisonType))
            {
                return pathFullPath;
            }

            char[] directorySeparatorChars = ['\\', '/'];

            var relativeToSegments = relativeToFullPath
                .Substring(root.Length)
                .Split(directorySeparatorChars, StringSplitOptions.RemoveEmptyEntries);

            var pathSegments = pathFullPath
                .Substring(pathRoot.Length)
                .Split(directorySeparatorChars, StringSplitOptions.RemoveEmptyEntries);

            // Finds common segments
            var commonSegments = 0;

            while (commonSegments < relativeToSegments.Length &&
                   commonSegments < pathSegments.Length &&
                   string.Equals(
                       relativeToSegments[commonSegments],
                       pathSegments[commonSegments],
                       comparisonType))
            {
                commonSegments++;
            }

            //

            var result = new StringBuilder();

            for (var i = commonSegments; i < relativeToSegments.Length; i++)
            {
                if (result.Length > 0)
                {
                    result.Append(Path.DirectorySeparatorChar);
                }

                result.Append("..");
            }

            for (var i = commonSegments; i < pathSegments.Length; i++)
            {
                if (result.Length > 0)
                {
                    result.Append(Path.DirectorySeparatorChar);
                }

                result.Append(pathSegments[i]);
            }

            return result.Length == 0
                ? "."
                : result.ToString();
        }
#endif
    }
}
