#region

using System;

#endregion

namespace CoreLib.ASP.Types
{
    /// <summary>
    /// Google ReCaptcha response
    /// </summary>
    public class GoogleReCaptchaResponse
    {
        public bool Success { get; init; }

        public DateTime Challenge_TS { get; init; }

        public string HostName { get; init; }

        public string Apk_Package_Name { get; init; }

        public float? Score { get; init; }

        public string Action { get; init; }
    }
}
