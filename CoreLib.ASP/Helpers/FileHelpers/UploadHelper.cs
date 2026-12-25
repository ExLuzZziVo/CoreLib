#region

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using CoreLib.ASP.Helpers.CheckHelpers;
using CoreLib.ASP.Resources;
using CoreLib.CORE.Helpers.IntHelpers;
using CoreLib.CORE.Helpers.ObjectHelpers;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

#endregion

namespace CoreLib.ASP.Helpers.FileHelpers
{
    public class UploadHelper
    {
        private readonly ILogger<UploadHelper> _logger;
        private readonly string _rootDirectory;

        public UploadHelper(ILogger<UploadHelper> logger, IWebHostEnvironment environment)
        {
            ArgumentNullException.ThrowIfNull(logger);
            ArgumentNullException.ThrowIfNull(environment);

            _logger = logger;

            _rootDirectory = environment.WebRootPath;
        }

        /// <summary>
        /// Parses an uploaded text file (e.g. csv file) line by line
        /// </summary>
        /// <param name="file">Uploaded file</param>
        /// <param name="encoding">Encoding of the uploaded file</param>
        /// <param name="fileSizeLimit">Maximum size of the uploaded file. Default value: 2MB</param>
        /// <returns>A task that represents the asynchronous parsing of the uploaded file line by line. If the operation is successful, it returns an array of strings</returns>
        /// <exception cref="ArgumentNullException"><paramref name="file"/> or <paramref name="encoding"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="fileSizeLimit"/> is less than 1</exception>
        public async Task<string[]> UploadAndParseTextFileByLine(IFormFile file, Encoding encoding,
            long fileSizeLimit = 2048000)
        {
            ArgumentNullException.ThrowIfNull(file);
            ArgumentNullException.ThrowIfNull(encoding);

            if (fileSizeLimit < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(fileSizeLimit), string.Format(
                    CORE.Resources.ValidationStrings.ValueGreaterThanError,
                    nameof(fileSizeLimit), 0));
            }

            try
            {
                if (!file.Length.IsInRange(1, fileSizeLimit))
                {
                    throw new ValidationException(
                        string.Format(ValidationStrings.UploadFileSizeError,
                            fileSizeLimit.ToFileSize(IntExtensions.SizeUnits.MB)));
                }

                var result = new List<string>();

                await using (var s = file.OpenReadStream())
                {
                    s.Position = 0;

                    using (var sr = new StreamReader(s, encoding))
                    {
                        string line;

                        while ((line = await sr.ReadLineAsync()) is not null)
                        {
                            result.Add(line);
                        }
                    }
                }

                return result.ToArray();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error has occured while uploading and parsing text file.");

                throw;
            }
        }

        /// <summary>
        /// Reads content from uploaded file
        /// </summary>
        /// <param name="file">Uploaded file</param>
        /// <param name="encoding">Encoding of the uploaded file</param>
        /// <param name="fileSizeLimit">Maximum size of the uploaded file. Default value: 2MB</param>
        /// <returns>A task that represents the asynchronous reading the contents of an uploaded file. If the operation is successful, it returns the contents of the uploaded file as a string</returns>
        /// <exception cref="ArgumentNullException"><paramref name="file"/> or <paramref name="encoding"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="fileSizeLimit"/> is less than 1</exception>
        public async Task<string> UploadTextFile(IFormFile file, Encoding encoding, long fileSizeLimit = 2048000)
        {
            ArgumentNullException.ThrowIfNull(file);
            ArgumentNullException.ThrowIfNull(encoding);

            if (fileSizeLimit < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(fileSizeLimit), string.Format(
                    CORE.Resources.ValidationStrings.ValueGreaterThanError,
                    nameof(fileSizeLimit), 0));
            }

            try
            {
                if (!file.Length.IsInRange(1, fileSizeLimit))
                {
                    throw new ValidationException(string.Format(
                        ValidationStrings.UploadFileSizeError,
                        fileSizeLimit.ToFileSize(IntExtensions.SizeUnits.MB)));
                }

                string result;

                await using (var s = file.OpenReadStream())
                {
                    s.Position = 0;

                    using (var sr = new StreamReader(s, encoding))
                    {
                        result = await sr.ReadToEndAsync();
                    }
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error has occured while uploading the text file.");

                throw;
            }
        }

        /// <summary>
        /// Checks and saves the uploaded image to specified path
        /// </summary>
        /// <param name="imageFile">Uploaded image</param>
        /// <param name="saveImageFilePath">Absolute path to save the uploaded image</param>
        /// <param name="imageFileSizeLimit">Maximum size of the uploaded image. Default value: 2MB</param>
        /// <param name="imageMaxDimension">Maximum width or height for an uploaded image, to prevent "decompression bomb". Default value: 16384</param>
        /// <returns>A task that represents the asynchronous checking and saving of the uploaded image. If the operation is successful, it returns <see cref="OkObjectResult"/>, otherwise <see cref="BadRequestObjectResult"/></returns>
        /// <exception cref="ArgumentNullException"><paramref name="imageFile"/> or <paramref name="saveImageFilePath"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="imageFileSizeLimit"/> is less than 1, or <paramref name="imageFile"/> size exceeds the limit</exception>
        /// <exception cref="ArgumentException"><paramref name="saveImageFilePath"/> is an invalid path relative to <see cref="IWebHostEnvironment.WebRootPath"/></exception>
        public async Task<IActionResult> UploadImage(IFormFile imageFile, string saveImageFilePath,
            long imageFileSizeLimit = 2048000, int imageMaxDimension = 16384)
        {
            ArgumentNullException.ThrowIfNull(imageFile);
            ArgumentNullException.ThrowIfNull(saveImageFilePath);

            if (imageFileSizeLimit < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(imageFileSizeLimit), string.Format(
                    CORE.Resources.ValidationStrings.ValueGreaterThanError,
                    nameof(imageFileSizeLimit), 0));
            }

            try
            {
                if (!imageFile.Length.IsInRange(1, imageFileSizeLimit))
                {
                    throw new ArgumentOutOfRangeException(
                        string.Format(ValidationStrings.UploadFileSizeError,
                            imageFileSizeLimit.ToFileSize(IntExtensions.SizeUnits.MB)));
                }

                if (!imageFile.IsImage(imageMaxDimension))
                {
                    throw new FormatException(ValidationStrings.UploadFileFormatError);
                }

                var fullSaveFilePath = Path.GetFullPath(Path.Combine(_rootDirectory, saveImageFilePath.TrimStart('\\', '/')));

                var relativePath = Path.GetRelativePath(_rootDirectory, fullSaveFilePath);

                if (Path.IsPathRooted(relativePath) ||
                    relativePath == ".." ||
                    relativePath.StartsWith(
                        ".." + Path.DirectorySeparatorChar,
                        StringComparison.Ordinal))
                {
                    throw new ArgumentException(
                        ValidationStrings.UploadFilePathError,
                        nameof(saveImageFilePath));
                }

                var fullSaveDirectoryPath = Path.GetDirectoryName(fullSaveFilePath);

                if (!Directory.Exists(fullSaveDirectoryPath))
                {
                    Directory.CreateDirectory(fullSaveDirectoryPath);
                }

                await using (var stream = new FileStream(fullSaveFilePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }
            }
            catch (Exception ex)
            {
                string message;

                if (ex is ArgumentOutOfRangeException or FormatException)
                {
                    message = ex.Message;
                }
                else
                {
                    message = CORE.Resources.ValidationStrings.SomethingWentWrong;
                }

                _logger.LogError(ex, "An error has occured while uploading the image.");

                return new BadRequestObjectResult(message);
            }

            return new OkObjectResult(new { saveImageFilePath });
        }
    }
}
