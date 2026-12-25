#region

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using CoreLib.ASP.Resources;
using CoreLib.ASP.Types;
using CoreLib.CORE.Helpers.ObjectHelpers;
using CoreLib.CORE.Helpers.StringHelpers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

#endregion

namespace CoreLib.ASP.Helpers.CheckHelpers
{
    public class CheckGoogleReCaptchaHelper : ICheckGoogleReCaptchaHelper
    {
        private static readonly JsonSerializerOptions ResponseJsonSerializerOptions = new JsonSerializerOptions
            { PropertyNameCaseInsensitive = true };
        private readonly HttpClient _httpClient;

        [ActivatorUtilitiesConstructor]
        public CheckGoogleReCaptchaHelper(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public Task<bool> CheckV2Async(string reCaptchaResponse, string reCaptchaSecret)
        {
            return CheckAsync(reCaptchaResponse, reCaptchaSecret);
        }

        public Task<bool> CheckV3Async(string reCaptchaResponse, string reCaptchaSecret, string actionName,
            float requiredScore)
        {
            return CheckAsync(reCaptchaResponse, reCaptchaSecret, actionName, requiredScore);
        }

        public void Dispose()
        {
            _httpClient?.Dispose();
        }

        /// <summary>
        /// Asynchronously validates Google's Recaptcha
        /// </summary>
        /// <param name="filterContext">Action/Page filter execution context</param>
        /// <param name="invisibleV2">The flag indicating the use of invisible ReCaptchaV2. Default value: false</param>
        /// <param name="requiredScore">Required ReCaptchaV3 score to pass the validation. Default value: null</param>
        /// <param name="actionName">RecaptchaV3 action name</param>
        /// <returns>A task that represents the asynchronous validation of ReCaptcha. If validation was failed, it adds a model error to <see cref="filterContext"/> model state</returns>
        /// <exception cref="ArgumentNullException"><paramref name="filterContext"/> is null, or when ReCaptchaV3 is used, and <paramref name="requiredScore"/> is null or empty or whitespace</exception>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="requiredScore"/> is not in the range 0.1-1</exception>
        /// <exception cref="InvalidOperationException">The request content is not of a form content type</exception>
        /// <remarks>
        /// The form sent to the server must contain the key 'g-recaptcha-response' or 'g-recaptcha-response-v3'. Also, the application configuration file must contain the values 'GoogleReCaptchaV2', 'GoogleReCaptchaV2Invisible' or 'GoogleReCaptchaV3' with a secret key
        /// </remarks>
        public static async Task CheckGoogleReCaptchaAsync(ActionContext filterContext, bool invisibleV2 = false,
            float? requiredScore = null, string actionName = null)
        {
            ArgumentNullException.ThrowIfNull(filterContext);

            if (!filterContext.HttpContext.Request.HasFormContentType)
            {
                throw new InvalidOperationException("CAPTCHA verification is supported only for form content type.");
            }

            var reCaptchaResponse = string.Empty;
            var reCaptchaV3 = false;

            if (filterContext.HttpContext.Request.Form.ContainsKey("g-recaptcha-response"))
            {
                reCaptchaResponse = filterContext.HttpContext.Request.Form["g-recaptcha-response"];
                reCaptchaV3 = false;
            }
            else if (filterContext.HttpContext.Request.Form.ContainsKey("g-recaptcha-response-v3"))
            {
                if (requiredScore == null)
                {
                    throw new ArgumentNullException(nameof(requiredScore));
                }

                reCaptchaResponse = filterContext.HttpContext.Request.Form["g-recaptcha-response-v3"];
                reCaptchaV3 = true;
            }

            if (reCaptchaResponse.IsNullOrEmptyOrWhiteSpace())
            {
                AddReCaptchaValidationError(filterContext);

                return;
            }

            var configuration = filterContext.HttpContext.RequestServices.GetRequiredService<IConfiguration>();

            var reCaptchaSecret =
                configuration.GetValue<string>(
                    $"GoogleReCaptchaV{(reCaptchaV3 ? "3" : invisibleV2 ? "2Invisible" : "2")}:SecretKey");

            var checkGoogleReCaptchaHelper =
                filterContext.HttpContext.RequestServices.GetRequiredService<ICheckGoogleReCaptchaHelper>();

            if (reCaptchaV3)
            {
                if (!await checkGoogleReCaptchaHelper.CheckV3Async(reCaptchaResponse, reCaptchaSecret, actionName,
                        requiredScore.Value))
                {
                    AddReCaptchaValidationError(filterContext);
                }
            }
            else
            {
                if (!await checkGoogleReCaptchaHelper.CheckV2Async(reCaptchaResponse, reCaptchaSecret))
                {
                    AddReCaptchaValidationError(filterContext);
                }
            }
        }

        /// <summary>
        /// Adds a model error to <see cref="filterContext"/> model state
        /// </summary>
        /// <param name="filterContext">Action/Page filter execution context</param>
        private static void AddReCaptchaValidationError(ActionContext filterContext)
        {
            filterContext.ModelState.AddModelError(string.Empty,
                ValidationStrings.CaptchaValidationError);
        }

        /// <summary>
        /// Asynchronously validates Google's Recaptcha
        /// </summary>
        /// <param name="reCaptchaResponse">ReCaptcha response</param>
        /// <param name="reCaptchaSecret">ReCaptcha secret key</param>
        /// <param name="actionName">RecaptchaV3 action name. Default value: null</param>
        /// <param name="requiredScore">Required ReCaptchaV3 score to pass the validation. Default value: null</param>
        /// <returns>A task that represents the asynchronous validation of ReCaptcha. If the validation is passed, the result of the task will be true</returns>
        private async Task<bool> CheckAsync(string reCaptchaResponse, string reCaptchaSecret,
            string actionName = null, float? requiredScore = null)
        {
            if (reCaptchaSecret.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(reCaptchaSecret));
            }

            if (requiredScore != null && !requiredScore.Value.IsInRange(0.1f, 1f))
            {
                throw new ArgumentOutOfRangeException(nameof(requiredScore), string.Format(CultureInfo.InvariantCulture,
                    CORE.Resources.ValidationStrings.DigitRangeValuesError,
                    nameof(requiredScore), 0.1, 1));
            }

            if (reCaptchaResponse.IsNullOrEmptyOrWhiteSpace())
            {
                return false;
            }

            string jsonResponse;

            var requestParameters = new Dictionary<string, string>(2)
            {
                {"secret", reCaptchaSecret},
                {"response", reCaptchaResponse}
            };

            using (var requestContent = new FormUrlEncodedContent(requestParameters))
            {
                using (var response = await _httpClient
                           .PostAsync("https://www.google.com/recaptcha/api/siteverify", requestContent))
                {
                    if (!response.IsSuccessStatusCode)
                    {
                        return false;
                    }

                    jsonResponse = await response.Content.ReadAsStringAsync();
                }
            }

            var reCaptchaResponseResult = JsonSerializer.Deserialize<GoogleReCaptchaResponse>(jsonResponse, ResponseJsonSerializerOptions);

            if (requiredScore != null)
            {
                if (!reCaptchaResponseResult.Success)
                {
                    return false;
                }

                if (!actionName.IsNullOrEmptyOrWhiteSpace() && actionName != reCaptchaResponseResult.Action)
                {
                    return false;
                }

                return !(reCaptchaResponseResult.Score + 0.01 < requiredScore);
            }

            return reCaptchaResponseResult.Success;
        }
    }
}
