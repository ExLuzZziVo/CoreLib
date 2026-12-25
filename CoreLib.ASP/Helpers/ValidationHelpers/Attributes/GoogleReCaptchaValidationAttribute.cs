#region

using System;
using System.ComponentModel.DataAnnotations;
using CoreLib.ASP.Helpers.CheckHelpers;
using CoreLib.ASP.Resources;
using CoreLib.CORE.Helpers.StringHelpers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

#endregion

namespace CoreLib.ASP.Helpers.ValidationHelpers.Attributes
{
    /// <summary>
    /// Google ReCaptchaV2 validation attribute
    /// </summary>
    public class GoogleReCaptchaV2ValidationAttribute : ValidationAttribute
    {
        private readonly bool _invisible;

        /// <summary>
        /// Google ReCaptchaV2 validation attribute
        /// </summary>
        /// <param name="invisible">The flag indicating the use of invisible ReCaptchaV2. Default value: false</param>
        public GoogleReCaptchaV2ValidationAttribute(bool invisible = false)
        {
            _invisible = invisible;
        }

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var errorResult = new Lazy<ValidationResult>(() =>
                new ValidationResult(ValidationStrings.CaptchaValidationError,
                    [validationContext.MemberName]));

            var reCaptchaResponse = value?.ToString();

            if (reCaptchaResponse.IsNullOrEmptyOrWhiteSpace())
            {
                return errorResult.Value;
            }

            var configuration = validationContext.GetRequiredService<IConfiguration>();
            var checkGoogleReCaptchaHelper = validationContext.GetRequiredService<ICheckGoogleReCaptchaHelper>();

            var reCaptchaSecret =
                configuration.GetValue<string>(
                    $"GoogleReCaptchaV2{(_invisible ? "Invisible" : string.Empty)}:SecretKey");

            return !checkGoogleReCaptchaHelper.CheckV2Async(reCaptchaResponse, reCaptchaSecret).GetAwaiter().GetResult()
                ? errorResult.Value
                : ValidationResult.Success;
        }
    }
}
