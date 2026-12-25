#region

using System;
using System.IO;

#endregion

namespace CoreLib.CORE.Helpers.FileHelpers
{
    public static class FileExtensions
    {
        /// <summary>
        /// Checks if provided file is used by another process
        /// </summary>
        /// <param name="file">Target file</param>
        /// <returns>True if provided file is used by another process</returns>
        /// <exception cref="ArgumentNullException"><paramref name="file"/> is null</exception>
        public static bool IsInUse(this FileInfo file)
        {
            if (file == null)
            {
                throw new ArgumentNullException(nameof(file));
            }

            if (!file.Exists)
            {
                return false;
            }

            try
            {
                using (file.Open(FileMode.Open, FileAccess.Read, FileShare.None)) { }

                return false;
            }
            catch
            {
                return true;
            }
        }
    }
}
