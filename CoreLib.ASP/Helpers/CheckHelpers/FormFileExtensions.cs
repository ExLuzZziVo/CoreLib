#region

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CoreLib.CORE.Helpers.ObjectHelpers;
using Microsoft.AspNetCore.Http;
using SkiaSharp;

#endregion

namespace CoreLib.ASP.Helpers.CheckHelpers
{
    public static class FormFileExtensions
    {
        private const int ImageHeaderSize = 12;

        private static readonly Dictionary<string, byte[][]> ImageSignatures = new()
        {
            ["image/jpeg"] = [
                [0xFF, 0xD8, 0xFF]
            ],
            ["image/png"]  = [
                [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]
            ],
            ["image/gif"]  = [
                [0x47, 0x49, 0x46, 0x38]
            ],
            ["image/webp"] = [
                [0x52, 0x49, 0x46, 0x46]
            ],
            ["image/avif"] =
            [
                [0x00, 0x00, 0x00, 0x1C, 0x66, 0x74, 0x79, 0x70, 0x61, 0x76, 0x69, 0x66],
                [0x00, 0x00, 0x00, 0x20, 0x66, 0x74, 0x79, 0x70, 0x61, 0x76, 0x69, 0x66]
            ]
        };

        /// <summary>
        /// Validates if the uploaded file is an image
        /// </summary>
        /// <param name="postedFile">Uploaded file</param>
        /// <param name="imageMaxDimension">Maximum width or height for an uploaded image, to prevent "decompression bomb". Default value: 16384</param>
        /// <returns>True if uploaded file is an image</returns>
        /// <exception cref="ArgumentNullException"><paramref name="postedFile"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="imageMaxDimension"/> is not in the range 1-<see cref="short.MaxValue"/></exception>
        public static bool IsImage(this IFormFile postedFile, int imageMaxDimension = 16384)
        {
            ArgumentNullException.ThrowIfNull(postedFile);

            if (!imageMaxDimension.IsInRange(1, short.MaxValue))
            {
                throw new ArgumentOutOfRangeException(
                    string.Format(CORE.Resources.ValidationStrings.DigitRangeValuesError,
                        nameof(imageMaxDimension), 1, short.MaxValue));
            }

            if (!Path.GetExtension(postedFile.FileName).Equals(".jpg", StringComparison.CurrentCultureIgnoreCase) &&
                !Path.GetExtension(postedFile.FileName).Equals(".png", StringComparison.CurrentCultureIgnoreCase) &&
                !Path.GetExtension(postedFile.FileName).Equals(".gif", StringComparison.CurrentCultureIgnoreCase) &&
                !Path.GetExtension(postedFile.FileName).Equals(".jpeg", StringComparison.CurrentCultureIgnoreCase) &&
                !Path.GetExtension(postedFile.FileName).Equals(".webp", StringComparison.CurrentCultureIgnoreCase) &&
                !Path.GetExtension(postedFile.FileName).Equals(".avif", StringComparison.CurrentCultureIgnoreCase))
            {
                return false;
            }

            var normalizedMimeType = postedFile.ContentType.ToLowerInvariant();

            normalizedMimeType = normalizedMimeType switch
            {
                "image/jpg" or "image/pjpeg" => "image/jpeg",
                "image/x-png" => "image/png",
                _ => normalizedMimeType
            };

            if (!ImageSignatures.TryGetValue(normalizedMimeType, out var signatures))
            {
                return false;
            }

            try
            {
                using (var s = postedFile.OpenReadStream())
                {
                    if (!s.CanRead)
                    {
                        return false;
                    }

                    if (postedFile.Length < ImageHeaderSize)
                    {
                        return false;
                    }

                    var buffer = new byte[ImageHeaderSize];

                    s.ReadExactly(buffer, 0, ImageHeaderSize);

                    if (!signatures.Any(sig => buffer.Take(sig.Length).SequenceEqual(sig)))
                    {
                        return false;
                    }

                    if (normalizedMimeType == "image/webp")
                    {
                        return buffer[8] == 0x57 &&
                               buffer[9] == 0x45 &&
                               buffer[10] == 0x42 &&
                               buffer[11] == 0x50;
                    }

                    s.Position = 0;

                    using (var codec = SKCodec.Create(s))
                    {
                        if (codec == null ||
                            !codec.Info.Width.IsInRange(1, imageMaxDimension) ||
                            !codec.Info.Height.IsInRange(1, imageMaxDimension))
                        {
                            return false;
                        }
                    }
                }
            }
            catch
            {
                return false;
            }

            return true;
        }
    }
}
