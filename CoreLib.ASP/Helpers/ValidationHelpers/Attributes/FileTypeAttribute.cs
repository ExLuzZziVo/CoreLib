#region

using System;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Linq;
using CoreLib.ASP.Resources;
using CoreLib.CORE.Helpers.StringHelpers;
using Microsoft.AspNetCore.Http;

#endregion

namespace CoreLib.ASP.Helpers.ValidationHelpers.Attributes
{
    /// <summary>
    /// This validation attribute is used to validate the MIME type of the <see cref="IFormFile"/>
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class FileTypeAttribute : ValidationAttribute
    {
        /// <summary>
        /// This validation attribute is used to validate the MIME type of the <see cref="IFormFile"/>
        /// </summary>
        /// <param name="allowedFileTypes">The allowed MIME types</param>
        /// <exception cref="ArgumentNullException"><paramref name="allowedFileTypes"/> is null</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="allowedFileTypes"/> is empty</exception>
        public FileTypeAttribute(params string[] allowedFileTypes) :
            base(ValidationStrings.FileFormatError)
        {
            ArgumentNullException.ThrowIfNull(allowedFileTypes);

            if (allowedFileTypes.Length < 1)
            {
                throw new ArgumentOutOfRangeException(nameof(allowedFileTypes), string.Format(
                    CORE.Resources.ValidationStrings.CollectionMinLengthError,
                    nameof(allowedFileTypes), 1));
            }

            AllowedFileTypes = allowedFileTypes;
        }

        /// <summary>
        /// The allowed MIME types
        /// </summary>
        public string[] AllowedFileTypes { get; }

        public override string FormatErrorMessage(string name)
        {
            return string.Format(CultureInfo.CurrentCulture, ErrorMessageString, name);
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            ArgumentNullException.ThrowIfNull(validationContext);

            if (value == null)
            {
                return ValidationResult.Success;
            }

            if (value is IFormFile file)
            {
                if (file.Length == 0 || file.ContentType.IsNullOrEmptyOrWhiteSpace())
                {
                    return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
                }

                return AllowedFileTypes.Any(ft =>
                    string.Equals(ft, file.ContentType, StringComparison.InvariantCultureIgnoreCase))
                    ? ValidationResult.Success
                    : new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
            }
            else
            {
                throw new NotSupportedException(
                    "This validation attribute doesn't support the specified property type");
            }
        }
    }
}
