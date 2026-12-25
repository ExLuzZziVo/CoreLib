#region

using System;
using System.Globalization;
using System.IO;
using CoreLib.CORE.Helpers.ObjectHelpers;
using CoreLib.CORE.Resources;
using SkiaSharp;

#endregion

namespace CoreLib.CORE.Helpers.ImageHelpers
{
    public static class ImageExtensions
    {
        /// <summary>
        /// Resizes the image keeping its initial ratio
        /// </summary>
        /// <param name="img">Image to resize</param>
        /// <param name="stream">Stream where the new image will be saved</param>
        /// <param name="maxWidth">Maximum resize width</param>
        /// <param name="maxHeight">Maximum resize height</param>
        /// <param name="sampling">Resized image sampling options</param>
        /// <param name="quality">Resized image quality</param>
        /// <returns>Size of the new image in bytes</returns>
        /// <exception cref="ArgumentNullException"><paramref name="img"/> or <paramref name="stream"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxWidth"/> or <paramref name="maxHeight"/> is less than 1, or <paramref name="quality"/> is not in the range 0-100</exception>
        public static long Resize(this SKImage img, Stream stream, int maxWidth, int maxHeight,
            SKSamplingOptions sampling = default, byte quality = 100)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            if (!quality.IsInRange((byte)0, (byte)100))
            {
                throw new ArgumentOutOfRangeException(nameof(quality), string.Format(
                    ValidationStrings.DigitRangeValuesError,
                    nameof(quality), 0, 100));
            }

            using (var resizedImage = img.Resize(maxWidth, maxHeight, sampling))
            {
                using (var encoderInfo = SKCodec.Create(img.EncodedData))
                {
                    using (var skData = resizedImage.Encode(encoderInfo.EncodedFormat, quality))
                    {
                        skData.SaveTo(stream);

                        return skData.Size;
                    }
                }
            }
        }

        /// <summary>
        /// Resizes the image keeping its initial ratio
        /// </summary>
        /// <param name="img">Image to resize</param>
        /// <param name="maxWidth">Maximum resize width</param>
        /// <param name="maxHeight">Maximum resize height</param>
        /// <param name="sampling">Resized image sampling options</param>
        /// <returns>Resized image</returns>
        /// <exception cref="ArgumentNullException"><paramref name="img"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="maxWidth"/> or <paramref name="maxHeight"/> is less than 1</exception>
        public static SKImage Resize(this SKImage img, int maxWidth, int maxHeight,
            SKSamplingOptions sampling = default)
        {
            if (img == null)
            {
                throw new ArgumentNullException(nameof(img));
            }

            if (maxWidth < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(maxWidth), string.Format(
                    ValidationStrings.ValueGreaterThanError,
                    nameof(maxWidth), 0));
            }

            if (maxHeight < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(maxHeight), string.Format(
                    ValidationStrings.ValueGreaterThanError,
                    nameof(maxHeight), 0));
            }

            var ratioX = (double)maxWidth / img.Width;
            var ratioY = (double)maxHeight / img.Height;
            var ratio = Math.Min(ratioX, ratioY);

            var newWidth = (int)(img.Width * ratio);
            var newHeight = (int)(img.Height * ratio);

            var imageInfo = new SKImageInfo(newWidth, newHeight);

            using (var surface = SKSurface.Create(imageInfo))
            {
                using (var canvas = surface.Canvas)
                {
                    canvas.Clear(SKColors.Transparent);

                    canvas.DrawImage(
                        img,
                        new SKRect(0, 0, newWidth, newHeight),
                        sampling);
                }

                return surface.Snapshot();
            }
        }

        /// <summary>
        /// Resizes the image keeping its initial ratio
        /// </summary>
        /// <param name="img">Image to resize</param>
        /// <param name="stream">Stream where the new image will be saved</param>
        /// <param name="scale">Scale</param>
        /// <param name="sampling">Resized image sampling options</param>
        /// <param name="quality">Resized image quality</param>
        /// <returns>Size of the new image in bytes</returns>
        /// <exception cref="ArgumentNullException"><paramref name="img"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="scale"/> is less or equals 0, or <paramref name="quality"/> is not in the range 0-100</exception>
        public static long Resize(this SKImage img, Stream stream, double scale,
            SKSamplingOptions sampling = default, byte quality = 100)
        {
            if (scale <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(scale), string.Format(
                    ValidationStrings.ValueGreaterThanError,
                    nameof(scale), 0));
            }

            return img.Resize(stream, (int)(img.Width * scale), (int)(img.Height * scale), sampling, quality);
        }

        /// <summary>
        /// Resizes the image keeping its initial ratio
        /// </summary>
        /// <param name="img">Image to resize</param>
        /// <param name="scale">Scale</param>
        /// <param name="sampling">Resized image sampling options</param>
        /// <returns>Resized image</returns>
        /// <exception cref="ArgumentNullException"><paramref name="img"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="scale"/> is less or equals 0</exception>
        public static SKImage Resize(this SKImage img, double scale,
            SKSamplingOptions sampling = default)
        {
            if (scale <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(scale), string.Format(
                    ValidationStrings.ValueGreaterThanError,
                    nameof(scale), 0));
            }

            return img.Resize((int)(img.Width * scale), (int)(img.Height * scale), sampling);
        }

        /// <summary>
        /// Changes quality of the image
        /// </summary>
        /// <param name="img">Image to change quality</param>
        /// <param name="stream">Stream where the new image will be saved</param>
        /// <param name="quality">Quality</param>
        /// <returns>Size of the new image in bytes</returns>
        /// <exception cref="ArgumentNullException"><paramref name="img"/> or <paramref name="stream"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="quality"/> is not in the range 0-100</exception>
        public static long ChangeQuality(this SKImage img, Stream stream, byte quality)
        {
            if (img == null)
            {
                throw new ArgumentNullException(nameof(img));
            }

            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            if (!quality.IsInRange((byte)0, (byte)100))
            {
                throw new ArgumentOutOfRangeException(nameof(quality), string.Format(
                    ValidationStrings.DigitRangeValuesError,
                    nameof(quality), 0, 100));
            }

            using (var encoderInfo = SKCodec.Create(img.EncodedData))
            {
                using (var skData = img.Encode(encoderInfo.EncodedFormat, quality))
                {
                    skData.SaveTo(stream);

                    return skData.Size;
                }
            }
        }

        /// <summary>
        /// Changes quality of the image
        /// </summary>
        /// <param name="img">Image to change quality</param>
        /// <param name="quality">Quality</param>
        /// <returns>Image with changed quality</returns>
        /// <exception cref="ArgumentNullException"><paramref name="img"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="quality"/> is not in the range 0-100</exception>
        public static SKImage ChangeQuality(this SKImage img, byte quality)
        {
            if (img == null)
            {
                throw new ArgumentNullException(nameof(img));
            }

            if (!quality.IsInRange((byte)0, (byte)100))
            {
                throw new ArgumentOutOfRangeException(nameof(quality), string.Format(
                    ValidationStrings.DigitRangeValuesError,
                    nameof(quality), 0, 100));
            }

            using (var encoderInfo = SKCodec.Create(img.EncodedData))
            {
                using (var skData = img.Encode(encoderInfo.EncodedFormat, quality))
                {
                    return SKImage.FromEncodedData(skData);
                }
            }
        }

        /// <summary>
        /// Crops the image to circle
        /// </summary>
        /// <param name="img">Image to crop</param>
        /// <param name="background">Color of background of the cropped image</param>
        /// <param name="x">X-position of cropping circle center</param>
        /// <param name="y">Y-position of cropping circle center</param>
        /// <param name="radius">Radius of cropping circle</param>
        /// <returns>Cropped image</returns>
        /// <exception cref="ArgumentNullException"><paramref name="img"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="x"/> is less than 0 or greater than the image width, <paramref name="y"/> is less than 0 or greater than the image height, or crop with <paramref name="radius"/> extends beyond the image boundaries</exception>
        public static SKImage CropToCircle(this SKImage img, SKColor background, float x, float y, float radius)
        {
            if (img == null)
            {
                throw new ArgumentNullException(nameof(img));
            }

            if (!x.IsInRange(0, img.Width))
            {
                throw new ArgumentOutOfRangeException(nameof(x), string.Format(
                    ValidationStrings.DigitRangeValuesError,
                    nameof(x), 0, img.Width));
            }

            if (!y.IsInRange(0, img.Height))
            {
                throw new ArgumentOutOfRangeException(nameof(y), string.Format(
                    ValidationStrings.DigitRangeValuesError,
                    nameof(y), 0, img.Height));
            }

            if (radius < 1 ||
                radius + x > img.Width ||
                x - radius < 0 ||
                radius + y > img.Height ||
                y - radius < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(radius), string.Format(CultureInfo.InvariantCulture,
                    ValidationStrings.DigitRangeValuesError,
                    nameof(radius), 1, Math.Min(Math.Min(x, img.Width - x), Math.Min(y, img.Height - y))));
            }

            var newImageSize = (int)Math.Round(radius) * 2;

            using (var newImage = new SKBitmap(newImageSize, newImageSize))
            {
                using (var canvas = new SKCanvas(newImage))
                {
                    canvas.Clear(background);

                    using (var pathBuilder = new SKPathBuilder())
                    {
                        pathBuilder.AddCircle(radius, radius, radius);

                        using (var path = pathBuilder.Snapshot())
                        {
                            canvas.ClipPath(path);

                            canvas.DrawImage(img, SKRect.Create(x - radius, y - radius, newImageSize, newImageSize),
                                SKRect.Create(newImageSize, newImageSize), SKSamplingOptions.Default);
                        }
                    }
                }

                return SKImage.FromBitmap(newImage);
            }
        }

        /// <summary>
        /// Cuts the image
        /// </summary>
        /// <param name="img">Image to cut</param>
        /// <param name="rectangleWidth">Width of the rectangle area to cut</param>
        /// <param name="rectangleHeight">Height of the rectangle area to cut</param>
        /// <param name="rectangleXPosition">X-position of top-left corner of the rectangle. Default value is 0</param>
        /// <param name="rectangleYPosition">Y-position of top-left corner of the rectangle. Default value is 0</param>
        /// <returns>Cut image</returns>
        /// <exception cref="ArgumentNullException"><paramref name="img"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="rectangleXPosition"/> is less than 0 or greater than the image width, <paramref name="rectangleYPosition"/> is less than 0 or greater than the image height, or cut with <paramref name="rectangleWidth"/> and <paramref name="rectangleHeight"/> extends beyond the image boundaries</exception>
        public static SKImage Cut(this SKImage img, int rectangleWidth, int rectangleHeight, int rectangleXPosition = 0,
            int rectangleYPosition = 0)
        {
            if (img == null)
            {
                throw new ArgumentNullException(nameof(img));
            }

            if (!rectangleXPosition.IsInRange(0, img.Width))
            {
                throw new ArgumentOutOfRangeException(nameof(rectangleXPosition), string.Format(
                    ValidationStrings.DigitRangeValuesError,
                    nameof(rectangleXPosition), 0, img.Width));
            }

            if (!rectangleYPosition.IsInRange(0, img.Height))
            {
                throw new ArgumentOutOfRangeException(nameof(rectangleYPosition), string.Format(
                    ValidationStrings.DigitRangeValuesError,
                    nameof(rectangleYPosition), 0, img.Height));
            }

            if (!rectangleWidth.IsInRange(1, img.Width - rectangleXPosition))
            {
                throw new ArgumentOutOfRangeException(nameof(rectangleWidth), string.Format(
                    ValidationStrings.DigitRangeValuesError,
                    nameof(rectangleWidth), 0, img.Width - rectangleXPosition));
            }

            if (!rectangleHeight.IsInRange(1, img.Height - rectangleYPosition))
            {
                throw new ArgumentOutOfRangeException(nameof(rectangleHeight), string.Format(
                    ValidationStrings.DigitRangeValuesError,
                    nameof(rectangleHeight), 0, img.Height - rectangleYPosition));
            }

            using (var bmpImage = new SKBitmap(rectangleWidth, rectangleHeight))
            {
                using (var canvas = new SKCanvas(bmpImage))
                {
                    canvas.DrawImage(img,
                        SKRect.Create(rectangleXPosition, rectangleYPosition, rectangleWidth, rectangleHeight),
                        SKRect.Create(0, 0, rectangleWidth, rectangleHeight), SKSamplingOptions.Default);
                }

                return SKImage.FromBitmap(bmpImage);
            }
        }
    }
}
