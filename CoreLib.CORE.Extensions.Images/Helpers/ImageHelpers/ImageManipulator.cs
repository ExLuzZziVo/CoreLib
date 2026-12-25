#region

using System;
using System.Globalization;
using System.IO;
using CoreLib.CORE.Helpers.ObjectHelpers;
using CoreLib.CORE.Helpers.StringHelpers;
using CoreLib.CORE.Resources;
using SkiaSharp;

#endregion

namespace CoreLib.CORE.Helpers.ImageHelpers
{
    public static class ImageManipulator
    {
        /// <summary>
        /// Gets width and height of the image
        /// </summary>
        /// <param name="pathToImage">Path to the image</param>
        /// <returns>Width and Height of image</returns>
        /// <exception cref="ArgumentNullException"><paramref name="pathToImage"/> is null or empty or whitespace</exception>
        /// <exception cref="FileNotFoundException">The file specified in <paramref name="pathToImage"/> was not found</exception>
        /// <exception cref="NotSupportedException">The file specified in <paramref name="pathToImage"/> is not a supported image</exception>
        public static (int width, int height) GetImageWidthAndHeight(string pathToImage)
        {
            if (pathToImage.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(pathToImage));
            }

            if (!File.Exists(pathToImage))
            {
                throw new FileNotFoundException(ValidationStrings.FileNotFoundError,
                    pathToImage);
            }

            using (var codec = SKCodec.Create(pathToImage))
            {
                if (codec == null)
                {
                    throw new NotSupportedException("The specified file is not a supported image.");
                }

                return (codec.Info.Width, codec.Info.Height);
            }
        }

        /// <summary>
        /// Resizes the image keeping its initial ratio
        /// </summary>
        /// <param name="pathToImage">Path to the image</param>
        /// <param name="maxWidth">Maximum resize width</param>
        /// <param name="maxHeight">Maximum resize height</param>
        /// <param name="sampling">Resized image sampling options</param>
        /// <param name="pathToNewImage">The path to save the transformed image. If null, the target image will be replaced. Default value: null</param>
        /// <exception cref="ArgumentNullException"><paramref name="pathToImage"/> is null or empty or whitespace</exception>
        /// <exception cref="FileNotFoundException">The file specified in <paramref name="pathToImage"/> was not found</exception>
        /// <exception cref="NotSupportedException">The file specified in <paramref name="pathToImage"/> is not a supported image</exception>
        public static void ResizeImage(string pathToImage, int maxWidth, int maxHeight,
            SKSamplingOptions sampling = default, string pathToNewImage = null)
        {
            using (var image = ReadImageFile(pathToImage))
            {
                var outputImagePath = pathToNewImage.IsNullOrEmptyOrWhiteSpace() ? pathToImage : pathToNewImage;

                using (var fs = File.Create(outputImagePath!))
                {
                    image.Resize(fs, maxWidth, maxHeight, sampling, 60);
                }
            }
        }

        /// <summary>
        /// Resizes the image keeping its initial ratio
        /// </summary>
        /// <param name="pathToImage">Path to the image</param>
        /// <param name="scale">Scale</param>
        /// <param name="sampling">Resized image sampling options</param>
        /// <param name="pathToNewImage">The path to save the transformed image. If null, the target image will be replaced. Default value: null</param>
        /// <exception cref="ArgumentNullException"><paramref name="pathToImage"/> is null or empty or whitespace</exception>
        /// <exception cref="FileNotFoundException">The file specified in <paramref name="pathToImage"/> was not found</exception>
        /// <exception cref="NotSupportedException">The file specified in <paramref name="pathToImage"/> is not a supported image</exception>
        public static void ResizeImage(string pathToImage, double scale,
            SKSamplingOptions sampling = default, string pathToNewImage = null)
        {
            using (var image = ReadImageFile(pathToImage))
            {
                var outputImagePath = pathToNewImage.IsNullOrEmptyOrWhiteSpace() ? pathToImage : pathToNewImage;

                using (var fs = File.Create(outputImagePath!))
                {
                    // Encoding quality?
                    image.Resize(fs, scale, sampling, 60);
                }
            }
        }

        /// <summary>
        /// Changes quality of the image
        /// </summary>
        /// <param name="pathToImage">Path to the image</param>
        /// <param name="quality">Quality</param>
        /// <param name="pathToNewImage">The path to save the transformed image. If null, the target image will be replaced. Default value: null</param>
        /// <exception cref="ArgumentNullException"><paramref name="pathToImage"/> is null or empty or whitespace</exception>
        /// <exception cref="FileNotFoundException">The file specified in <paramref name="pathToImage"/> was not found</exception>
        /// <exception cref="NotSupportedException">The file specified in <paramref name="pathToImage"/> is not a supported image</exception>
        public static void ChangeImageQuality(string pathToImage, byte quality, string pathToNewImage = null)
        {
            using (var image = ReadImageFile(pathToImage))
            {
                var outputImagePath = pathToNewImage.IsNullOrEmptyOrWhiteSpace() ? pathToImage : pathToNewImage;

                using (var fs = File.Create(outputImagePath!))
                {
                    image.ChangeQuality(fs, quality);
                }
            }
        }

        /// <summary>
        /// Crops the image to circle
        /// </summary>
        /// <param name="pathToImage">Path to the image</param>
        /// <param name="background">Color of background of the cropped image</param>
        /// <param name="x">X-position of cropping circle center</param>
        /// <param name="y">Y-position of cropping circle center</param>
        /// <param name="radius">Radius of cropping circle</param>
        /// <param name="pathToNewImage">The path to save the transformed image. If null, the target image will be replaced. Default value: null</param>
        /// <exception cref="ArgumentNullException"><paramref name="pathToImage"/> is null or empty or whitespace</exception>
        /// <exception cref="FileNotFoundException">The file specified in <paramref name="pathToImage"/> was not found</exception>
        /// <exception cref="NotSupportedException">The file specified in <paramref name="pathToImage"/> is not a supported image</exception>
        public static void CropImageToCircle(string pathToImage, SKColor background, float x, float y,
            float radius, string pathToNewImage = null)
        {
            using (var image = ReadImageFile(pathToImage))
            {
                using (var encoderInfo = SKCodec.Create(image.EncodedData))
                {
                    if (encoderInfo == null)
                    {
                        throw new NotSupportedException("The specified file is not a supported image.");
                    }

                    using (var croppedImage = image.CropToCircle(background, x, y, radius))
                    {
                        // Encoding quality?
                        using (var imageToSaveData = croppedImage.Encode(encoderInfo.EncodedFormat, 60))
                        {
                            var outputImagePath = pathToNewImage.IsNullOrEmptyOrWhiteSpace()
                                ? pathToImage
                                : pathToNewImage;

                            using (var fs = File.Create(outputImagePath!))
                            {
                                imageToSaveData.SaveTo(fs);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Cuts the image
        /// </summary>
        /// <param name="pathToImage">Path to the image</param>
        /// <param name="rectangleWidth">Width of the rectangle area to cut</param>
        /// <param name="rectangleHeight">Height of the rectangle area to cut</param>
        /// <param name="rectangleXPosition">X-position of top-left corner of the rectangle. Default value is 0</param>
        /// <param name="rectangleYPosition">Y-position of top-left corner of the rectangle. Default value is 0</param>
        /// <param name="pathToNewImage">The path to save the transformed image. If null, the target image will be replaced. Default value: null</param>
        /// <exception cref="ArgumentNullException"><paramref name="pathToImage"/> is null or empty or whitespace</exception>
        /// <exception cref="FileNotFoundException">The file specified in <paramref name="pathToImage"/> was not found</exception>
        /// <exception cref="NotSupportedException">The file specified in <paramref name="pathToImage"/> is not a supported image</exception>
        public static void CutImage(string pathToImage, int rectangleWidth, int rectangleHeight,
            int rectangleXPosition = 0,
            int rectangleYPosition = 0, string pathToNewImage = null)
        {
            using (var image = ReadImageFile(pathToImage))
            {
                using (var encoderInfo = SKCodec.Create(image.EncodedData))
                {
                    if (encoderInfo == null)
                    {
                        throw new NotSupportedException("The specified file is not a supported image.");
                    }

                    using (var cutImage = image.Cut(rectangleWidth, rectangleHeight, rectangleXPosition,
                               rectangleYPosition))
                    {
                        // Encoding quality?
                        using (var imageToSaveData = cutImage.Encode(encoderInfo.EncodedFormat, 60))
                        {
                            var outputImagePath = pathToNewImage.IsNullOrEmptyOrWhiteSpace()
                                ? pathToImage
                                : pathToNewImage;

                            using (var fs = File.Create(outputImagePath!))
                            {
                                imageToSaveData.SaveTo(fs);
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Changes the quality and size of the target image until it is less than or equal to the specified file size
        /// </summary>
        /// <param name="targetFileSize">Target file size in bytes</param>
        /// <param name="pathToImage">Path to the image</param>
        /// <param name="pathToNewImage">The path to save the transformed image. If null, the target image will be replaced. Default value: null</param>
        /// <param name="qualityStep">Quality reduction step. Default value: 20</param>
        /// <param name="scaleStep">Scaling down step. Default value: 0.15</param>
        /// <param name="sampling">Resized image sampling options</param>
        /// <param name="imageFormat">The image format to which the encoding will be performed. If a null value is specified, the original format is used. Default value: null</param>
        /// <exception cref="ArgumentNullException"><paramref name="pathToImage"/> is null or empty or whitespace</exception>
        /// <exception cref="FileNotFoundException">The file specified in <paramref name="pathToImage"/> was not found</exception>
        /// <exception cref="NotSupportedException">The file specified in <paramref name="pathToImage"/> is not a supported image</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="targetFileSize"/> is less than 1, or <paramref name="qualityStep"/> is not in the range 1-100, or <paramref name="scaleStep"/> is not in the range 0.01-1</exception>
        public static ReduceImageSizeResult ReduceImageFileSize(long targetFileSize, string pathToImage,
            string pathToNewImage = null,
            byte qualityStep = 20, double scaleStep = 0.15, SKSamplingOptions sampling = default, SKEncodedImageFormat? imageFormat = null)
        {
            if (targetFileSize < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(targetFileSize), string.Format(
                    ValidationStrings.ValueGreaterThanError,
                    nameof(targetFileSize), 0));
            }

            if (!qualityStep.IsInRange((byte)1, (byte)100))
            {
                throw new ArgumentOutOfRangeException(nameof(qualityStep), string.Format(
                    ValidationStrings.DigitRangeValuesError,
                    nameof(qualityStep), 1, 100));
            }

            if (!scaleStep.IsInRange(0.01, 1))
            {
                throw new ArgumentOutOfRangeException(nameof(scaleStep), string.Format(CultureInfo.InvariantCulture,
                    ValidationStrings.DigitRangeValuesError,
                    nameof(scaleStep), 0.01, 1));
            }

            byte quality = 100;
            var scale = 1 - scaleStep;

            var image = ReadImageFile(pathToImage);

            var imageWidth = image.Width;
            var imageHeight = image.Height;
            var imageEncodedData = image.EncodedData;

            try
            {
                SKEncodedImageFormat encodedImageFormat;

                if (imageFormat != null)
                {
                    encodedImageFormat = imageFormat.Value;
                }
                else
                {
                    using (var encoderInfo = SKCodec.Create(image.EncodedData))
                    {
                        if (encoderInfo == null)
                        {
                            throw new NotSupportedException("The specified file is not a supported image.");
                        }

                        encodedImageFormat = encoderInfo.EncodedFormat;
                    }
                }

                while (imageEncodedData.Size > targetFileSize)
                {
                    imageEncodedData.Dispose();

                    if (quality <= 60 ||
                        encodedImageFormat == SKEncodedImageFormat.Png ||
                        encodedImageFormat == SKEncodedImageFormat.Bmp ||
                        encodedImageFormat == SKEncodedImageFormat.Gif)
                    {
                        imageWidth = Convert.ToInt32(Math.Round(imageWidth * scale, 0,
                            MidpointRounding.AwayFromZero));

                        imageHeight = Convert.ToInt32(Math.Round(imageHeight * scale, 0,
                            MidpointRounding.AwayFromZero));

                        if (imageWidth <= 1 || imageHeight <= 1)
                        {
                            imageWidth = Math.Max(1, imageWidth);
                            imageHeight = Math.Max(1, imageHeight);
                        }

                        var resizedImage = image.Resize(imageWidth, imageHeight, sampling);

                        image.Dispose();
                        image = resizedImage;
                    }
                    else
                    {
                        if (qualityStep >= quality)
                        {
                            quality = 0;
                        }
                        else
                        {
                            quality -= qualityStep;
                        }
                    }

                    imageEncodedData = image.Encode(encodedImageFormat, quality);

                    if (quality == 0 || imageWidth <= 1 || imageHeight <= 1 ||
                        imageEncodedData.Size <= targetFileSize)
                    {
                        break;
                    }
                }

                var outputImagePath = pathToNewImage.IsNullOrEmptyOrWhiteSpace() ? pathToImage : pathToNewImage;

                using (var fs = File.Create(outputImagePath!))
                {
                    imageEncodedData.SaveTo(fs);
                }

                return new ReduceImageSizeResult(imageEncodedData.Size, image.Width, image.Height);
            }
            finally
            {
                if (imageEncodedData != null &&
                    imageEncodedData.Handle != IntPtr.Zero)
                {
                    imageEncodedData.Dispose();
                }

                if (image.Handle != IntPtr.Zero)
                {
                    image.Dispose();
                }
            }
        }

        /// <summary>
        /// Checks if a byte array is an image
        /// </summary>
        /// <param name="data">Data to check</param>
        /// <param name="imageMaxDimension">Maximum width or height for an image, to prevent "decompression bomb". Default value: 16384</param>
        /// <returns>True if the provided data is an image</returns>
        /// <exception cref="ArgumentNullException"><paramref name="data"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="imageMaxDimension"/> is not in the range 1-<see cref="short.MaxValue"/></exception>
        public static bool IsImage(this byte[] data, int imageMaxDimension = 16384)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            if (data.Length == 0)
            {
                return false;
            }

            using (var stream = new MemoryStream(data))
            {
                return IsImage(stream, imageMaxDimension);
            }
        }

        /// <summary>
        /// Checks if the specified file is an image
        /// </summary>
        /// <param name="pathToImage">Path to the image</param>
        /// <param name="imageMaxDimension">Maximum width or height for an image, to prevent "decompression bomb". Default value: 16384</param>
        /// <returns>True if the provided file is an image</returns>
        /// <exception cref="ArgumentNullException"><paramref name="pathToImage"/> is null or empty or whitespace</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="imageMaxDimension"/> is not in the range 1-<see cref="short.MaxValue"/></exception>
        /// <exception cref="FileNotFoundException">The file specified in <paramref name="pathToImage"/> was not found</exception>
        public static bool IsImage(string pathToImage, int imageMaxDimension = 16384)
        {
            if (pathToImage.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(pathToImage));
            }

            using (var stream = File.OpenRead(pathToImage))
            {
                return IsImage(stream, imageMaxDimension);
            }
        }

        /// <summary>
        /// Checks if the stream contains an image
        /// </summary>
        /// <param name="stream">Stream to check</param>
        /// <param name="imageMaxDimension">Maximum width or height for an image, to prevent "decompression bomb". Default value: 16384</param>
        /// <returns>True if the provided stream contains an image</returns>
        /// <exception cref="ArgumentNullException"><paramref name="stream"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="imageMaxDimension"/> is not in the range 1-<see cref="short.MaxValue"/></exception>
        public static bool IsImage(Stream stream, int imageMaxDimension = 16384)
        {
            if (stream == null)
            {
                throw new ArgumentNullException(nameof(stream));
            }

            try
            {
                using (var codec = SKCodec.Create(stream))
                {
                    if (codec == null ||
                        !codec.Info.Width.IsInRange(1, imageMaxDimension) ||
                        !codec.Info.Height.IsInRange(1, imageMaxDimension))
                    {
                        return false;
                    }
                }
            }
            catch
            {
                return false;
            }
            finally
            {
                stream.Position = 0;
            }

            return true;
        }

        /// <summary>
        /// Adds a watermark to the top-left corner of the target image
        /// </summary>
        /// <param name="pathToImage">Path to the image</param>
        /// <param name="pathToWatermark">The path to the watermark image. It will be scaled to 16% of the target image's width or height (whichever is greater)</param>
        /// <param name="pathToNewImage">The path to save the transformed image. If null, the target image will be replaced. Default value: null</param>
        /// <exception cref="ArgumentNullException"><paramref name="pathToImage"/> or <paramref name="pathToWatermark"/> is null or empty or whitespace</exception>
        /// <exception cref="FileNotFoundException">The file specified in <paramref name="pathToImage"/> or in <paramref name="pathToWatermark"/> was not found</exception>
        /// <exception cref="NotSupportedException">The file specified in <paramref name="pathToImage"/> or in <paramref name="pathToWatermark"/> is not a supported image</exception>
        public static void AddWatermarkToImage(string pathToImage, string pathToWatermark, string pathToNewImage = null)
        {
            if (pathToImage.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(pathToImage));
            }

            if (!File.Exists(pathToImage))
            {
                throw new FileNotFoundException(ValidationStrings.FileNotFoundError,
                    pathToImage);
            }

            if (pathToWatermark.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(pathToWatermark));
            }

            if (!File.Exists(pathToWatermark))
            {
                throw new FileNotFoundException(ValidationStrings.FileNotFoundError,
                    pathToWatermark);
            }

            using (var rfs = File.OpenRead(pathToImage))
            {
				using (var encoderInfo = SKCodec.Create(rfs))
				{
					if (encoderInfo == null)
					{
						throw new NotSupportedException("The specified file is not a supported image.");
					}

                    rfs.Position = 0;

					using (var image = SKBitmap.Decode(rfs))
					{
						if (image == null)
						{
							throw new NotSupportedException("The specified file is not a supported image.");
						}

						using (var watermarkImage = SKBitmap.Decode(pathToWatermark))
                        {
                            if (watermarkImage == null)
                            {
                                throw new NotSupportedException("The specified file is not a supported image.");
                            }

                            using (var canvas = new SKCanvas(image))
                            {
                                var watermarkAspectRatio = (double)watermarkImage.Info.Width / watermarkImage.Info.Height;

                                var watermarkHeight =
                                    Convert.ToInt32(Math.Round(
                                        (image.Height > image.Width ? image.Height : image.Width) * 0.16,
                                        0,
                                        MidpointRounding.AwayFromZero));

                                var watermarkWidth = Convert.ToInt32(Math.Round(watermarkHeight * watermarkAspectRatio, 0,
                                    MidpointRounding.AwayFromZero));

                                var watermarkRect = SKRect.Create(0, 0, watermarkWidth, watermarkHeight);

                                canvas.DrawBitmap(watermarkImage, watermarkRect, SKSamplingOptions.Default);
                            }

                            // Encoding quality?
                            using (var resultImage = image.Encode(encoderInfo.EncodedFormat, 80))
                            {
                                var outputImagePath = pathToNewImage.IsNullOrEmptyOrWhiteSpace()
                                    ? pathToImage
                                    : pathToNewImage;

                                using (var fs = File.Create(outputImagePath!))
                                {
                                    resultImage.SaveTo(fs);
                                }
                            }
                        }
                    }
                }
            }
        }

        private static SKImage ReadImageFile(string pathToImage)
        {
            if (pathToImage.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(pathToImage));
            }

            if (!File.Exists(pathToImage))
            {
                throw new FileNotFoundException(ValidationStrings.FileNotFoundError,
                    pathToImage);
            }

            SKImage image;

            using (var fs = File.OpenRead(pathToImage))
            {
                image = SKImage.FromEncodedData(fs);

                if (image == null)
                {
                    throw new NotSupportedException("The specified file is not a supported image.");
                }
            }

            return image;
        }

        public readonly struct ReduceImageSizeResult
        {
            internal ReduceImageSizeResult(long size, int width, int height)
            {
                Size = size;
                Width = width;
                Height = height;
            }

            public long Size { get; }

            public int Width { get; }

            public int Height { get; }
        }
    }
}
