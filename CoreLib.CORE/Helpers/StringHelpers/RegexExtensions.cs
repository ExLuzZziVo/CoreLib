#region

using System;
using System.Globalization;
using System.Text.RegularExpressions;

#endregion

namespace CoreLib.CORE.Helpers.StringHelpers
{
    public static partial class RegexExtensions
    {
        /// <summary>
        /// Positive integer with random spaces
        /// </summary>
        public const string PositiveNumberWithSpacesPattern = @"^[0-9\s]+$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for a positive integer with random spaces
        /// </summary>
        public static Regex PositiveNumberWithSpacesRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return PositiveNumberWithSpacesRegex();
#else
                return PositiveNumberWithSpacesRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(PositiveNumberWithSpacesPattern, RegexOptions.None, 1000)]
        private static partial Regex PositiveNumberWithSpacesRegex();
#else
        private static readonly System.Lazy<Regex> PositiveNumberWithSpacesRegex = new System.Lazy<Regex>(() => new Regex(PositiveNumberWithSpacesPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// Positive and negative integers
        /// </summary>
        public const string PositiveAndNegativeNumberPattern = @"^-?[0-9]+$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for positive and negative integers
        /// </summary>
        public static Regex PositiveAndNegativeNumberRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return PositiveAndNegativeNumberRegex();
#else
                return PositiveAndNegativeNumberRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(PositiveAndNegativeNumberPattern, RegexOptions.None, 1000)]
        private static partial Regex PositiveAndNegativeNumberRegex();
#else
        private static readonly System.Lazy<Regex> PositiveAndNegativeNumberRegex = new System.Lazy<Regex>(() => new Regex(PositiveAndNegativeNumberPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// Positive integers
        /// </summary>
        public const string PositiveNumberPattern = @"^[0-9]+$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for positive integers
        /// </summary>
        public static Regex PositiveNumberRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return PositiveNumberRegex();
#else
                return PositiveNumberRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(PositiveNumberPattern, RegexOptions.None, 1000)]
        private static partial Regex PositiveNumberRegex();
#else
        private static readonly System.Lazy<Regex> PositiveNumberRegex = new System.Lazy<Regex>(() => new Regex(PositiveNumberPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// ASCII symbols
        /// </summary>
        public const string ASCIIPattern = @"^[\x00-\x7F]*$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for ASCII symbols
        /// </summary>
        public static Regex ASCIIRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return ASCIIRegex();
#else
                return ASCIIRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(ASCIIPattern, RegexOptions.None, 1000)]
        private static partial Regex ASCIIRegex();
#else
        private static readonly System.Lazy<Regex> ASCIIRegex = new System.Lazy<Regex>(() => new Regex(ASCIIPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// HEX
        /// </summary>
        public const string HexPattern = @"(?!00)([a-fA-F0-9]{2})*";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for HEX
        /// </summary>
        public static Regex HexRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return HexRegex();
#else
                return HexRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(HexPattern, RegexOptions.None, 1000)]
        private static partial Regex HexRegex();
#else
        private static readonly System.Lazy<Regex> HexRegex = new System.Lazy<Regex>(() => new Regex(HexPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// GTIN
        /// </summary>
        public const string GTINPattern = @"^(([0-9]{8})|([0-9]{12,14}))$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for GTIN
        /// </summary>
        public static Regex GTINRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return GTINRegex();
#else
                return GTINRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(GTINPattern, RegexOptions.None, 1000)]
        private static partial Regex GTINRegex();
#else
        private static readonly System.Lazy<Regex> GTINRegex = new System.Lazy<Regex>(() => new Regex(GTINPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// EAN8
        /// </summary>
        public const string BarcodeEAN8Pattern = @"^[0-9]{8}$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for EAN8
        /// </summary>
        public static Regex BarcodeEAN8RegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BarcodeEAN8Regex();
#else
                return BarcodeEAN8Regex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BarcodeEAN8Pattern, RegexOptions.None, 1000)]
        private static partial Regex BarcodeEAN8Regex();
#else
        private static readonly System.Lazy<Regex> BarcodeEAN8Regex = new System.Lazy<Regex>(() => new Regex(BarcodeEAN8Pattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// EAN13
        /// </summary>
        public const string BarcodeEAN13Pattern = @"^[0-9]{13}$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for EAN13
        /// </summary>
        public static Regex BarcodeEAN13RegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BarcodeEAN13Regex();
#else
                return BarcodeEAN13Regex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BarcodeEAN13Pattern, RegexOptions.None, 1000)]
        private static partial Regex BarcodeEAN13Regex();
#else
        private static readonly System.Lazy<Regex> BarcodeEAN13Regex = new System.Lazy<Regex>(() => new Regex(BarcodeEAN13Pattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// UPCA
        /// </summary>
        public const string BarcodeUPCAPattern = @"^[0-9]{12}$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for UPCA
        /// </summary>
        public static Regex BarcodeUPCARegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BarcodeUPCARegex();
#else
                return BarcodeUPCARegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BarcodeUPCAPattern, RegexOptions.None, 1000)]
        private static partial Regex BarcodeUPCARegex();
#else
        private static readonly System.Lazy<Regex> BarcodeUPCARegex = new System.Lazy<Regex>(() => new Regex(BarcodeUPCAPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// UPCE
        /// </summary>
        public const string BarcodeUPCEPattern = @"^[0-9]{6}$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for UPCE
        /// </summary>
        public static Regex BarcodeUPCERegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BarcodeUPCERegex();
#else
                return BarcodeUPCERegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BarcodeUPCEPattern, RegexOptions.None, 1000)]
        private static partial Regex BarcodeUPCERegex();
#else
        private static readonly System.Lazy<Regex> BarcodeUPCERegex = new System.Lazy<Regex>(() => new Regex(BarcodeUPCEPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// ITF
        /// </summary>
        public const string BarcodeITFPattern = @"^[0-9]{6}$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for ITF
        /// </summary>
        public static Regex BarcodeITFRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BarcodeITFRegex();
#else
                return BarcodeITFRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BarcodeITFPattern, RegexOptions.None, 1000)]
        private static partial Regex BarcodeITFRegex();
#else
        private static readonly System.Lazy<Regex> BarcodeITFRegex = new System.Lazy<Regex>(() => new Regex(BarcodeITFPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// ITF14
        /// </summary>
        public const string BarcodeITF14Pattern = @"^[0-9]{14}$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for ITF14
        /// </summary>
        public static Regex BarcodeITF14RegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BarcodeITF14Regex();
#else
                return BarcodeITF14Regex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BarcodeITF14Pattern, RegexOptions.None, 1000)]
        private static partial Regex BarcodeITF14Regex();
#else
        private static readonly System.Lazy<Regex> BarcodeITF14Regex = new System.Lazy<Regex>(() => new Regex(BarcodeITF14Pattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// CODE39
        /// </summary>
        public const string BarcodeCODE39Pattern = @"^([*]?)(?:[0-9A-Z/.,%$+\s-]+)*(\1)$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for CODE39
        /// </summary>
        public static Regex BarcodeCODE39RegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BarcodeCODE39Regex();
#else
                return BarcodeCODE39Regex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BarcodeCODE39Pattern, RegexOptions.None, 1000)]
        private static partial Regex BarcodeCODE39Regex();
#else
        private static readonly System.Lazy<Regex> BarcodeCODE39Regex = new System.Lazy<Regex>(() => new Regex(BarcodeCODE39Pattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// CODE93
        /// </summary>
        public const string BarcodeCODE93Pattern =
            @"^[*](?:[0-9A-Z/.,%$+\s-]|(\(\$\)[A-Z])|(\(%\)[A-Z])|(\(\+\)[A-Z])|(\(/\)[A-CF-JLZ])+)*[*]$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for CODE93
        /// </summary>
        public static Regex BarcodeCODE93RegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BarcodeCODE93Regex();
#else
                return BarcodeCODE93Regex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BarcodeCODE93Pattern, RegexOptions.None, 1000)]
        private static partial Regex BarcodeCODE93Regex();
#else
        private static readonly System.Lazy<Regex> BarcodeCODE93Regex = new System.Lazy<Regex>(() => new Regex(BarcodeCODE93Pattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// CODE128
        /// </summary>
        public const string BarcodeCODE128Pattern = ASCIIPattern;

        /// <summary>
        /// A precompiled <see cref="Regex"/> for CODE128
        /// </summary>
        public static Regex BarcodeCODE128RegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BarcodeCODE128Regex();
#else
                return BarcodeCODE128Regex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BarcodeCODE128Pattern, RegexOptions.None, 1000)]
        private static partial Regex BarcodeCODE128Regex();
#else
        private static readonly System.Lazy<Regex> BarcodeCODE128Regex = new System.Lazy<Regex>(() => new Regex(BarcodeCODE128Pattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// CODABAR
        /// </summary>
        public const string BarcodeCODABARPattern = @"^[0-9A-D/.$+:-]*$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for CODABAR
        /// </summary>
        public static Regex BarcodeCODABARRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BarcodeCODABARRegex();
#else
                return BarcodeCODABARRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BarcodeCODABARPattern, RegexOptions.None, 1000)]
        private static partial Regex BarcodeCODABARRegex();
#else
        private static readonly System.Lazy<Regex> BarcodeCODABARRegex = new System.Lazy<Regex>(() => new Regex(BarcodeCODABARPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// GS1-128
        /// </summary>
        public const string BarcodeGS1_128Pattern = @"^(\([0-9]{2,4}\)[A-Za-z0-9]+)*$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for GS1-128
        /// </summary>
        public static Regex BarcodeGS1_128RegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BarcodeGS1_128Regex();
#else
                return BarcodeGS1_128Regex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BarcodeGS1_128Pattern, RegexOptions.None, 1000)]
        private static partial Regex BarcodeGS1_128Regex();
#else
        private static readonly System.Lazy<Regex> BarcodeGS1_128Regex = new System.Lazy<Regex>(() => new Regex(BarcodeGS1_128Pattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// PDF417
        /// </summary>
        public const string BarcodePDF417Pattern = @"^[\x00-\xFF]*$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for PDF417
        /// </summary>
        public static Regex BarcodePDF417RegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BarcodePDF417Regex();
#else
                return BarcodePDF417Regex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BarcodePDF417Pattern, RegexOptions.None, 1000)]
        private static partial Regex BarcodePDF417Regex();
#else
        private static readonly System.Lazy<Regex> BarcodePDF417Regex = new System.Lazy<Regex>(() => new Regex(BarcodePDF417Pattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// CODE39 EXTENDED
        /// </summary>
        public const string BarcodeCODE39_EXTENDEDPattern = ASCIIPattern;

        /// <summary>
        /// A precompiled <see cref="Regex"/> for CODE39 EXTENDED
        /// </summary>
        public static Regex BarcodeCODE39_EXTENDEDRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BarcodeCODE39_EXTENDEDRegex();
#else
                return BarcodeCODE39_EXTENDEDRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BarcodeCODE39_EXTENDEDPattern, RegexOptions.None, 1000)]
        private static partial Regex BarcodeCODE39_EXTENDEDRegex();
#else
        private static readonly System.Lazy<Regex> BarcodeCODE39_EXTENDEDRegex = new System.Lazy<Regex>(() => new Regex(BarcodeCODE39_EXTENDEDPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// IP-address
        /// </summary>
        public const string IpAddressPattern =
            @"^(0[0-7]{10,11}|0(x|X)[0-9a-fA-F]{8}|(\b4[0-9]{8}[0-5]\b|\b[1-3]?[0-9]{8}[0-9]?\b)|((2[0-5][0-5]|1[0-9]{2}|[1-9][0-9]?)|(0(x|X)[0-9a-fA-F]{2})|(0[0-7]{3}))(\.((2[0-5][0-5]|1[0-9]{2}|[0-9][0-9]?)|(0(x|X)[0-9a-fA-F]{2})|(0[0-7]{3}))){3})$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for IP-address
        /// </summary>
        public static Regex IpAddressRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return IpAddressRegex();
#else
                return IpAddressRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(IpAddressPattern, RegexOptions.None, 1000)]
        private static partial Regex IpAddressRegex();
#else
        private static readonly System.Lazy<Regex> IpAddressRegex = new System.Lazy<Regex>(() => new Regex(IpAddressPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        //  https://stackoverflow.com/questions/32368008/regular-expression-that-matches-all-valid-format-ipv6-addresses
        /// <summary>
        /// IPv6-address
        /// </summary>
        public const string IpV6AddressPattern =
            @"(?:^|(?<=\s))(([0-9a-fA-F]{1,4}:){7,7}[0-9a-fA-F]{1,4}|([0-9a-fA-F]{1,4}:){6,6}((25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])\.){3,3}(25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])|([0-9a-fA-F]{1,4}:){1,7}:|([0-9a-fA-F]{1,4}:){1,6}:[0-9a-fA-F]{1,4}|([0-9a-fA-F]{1,4}:){1,5}(:[0-9a-fA-F]{1,4}){1,2}|([0-9a-fA-F]{1,4}:){1,4}(:[0-9a-fA-F]{1,4}){1,3}|([0-9a-fA-F]{1,4}:){1,3}(:[0-9a-fA-F]{1,4}){1,4}|([0-9a-fA-F]{1,4}:){1,2}(:[0-9a-fA-F]{1,4}){1,5}(?::((25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])\.){3,3}(25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9]))?|[0-9a-fA-F]{1,4}:((:[0-9a-fA-F]{1,4}){1,6})|:((:[0-9a-fA-F]{1,4}){1,7}|:)(?::((25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])\.){3,3}(25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9]))?|fe80:(:[0-9a-fA-F]{0,4}){0,4}%[0-9a-zA-Z]{1,}|::(ffff(:0{1,4}){0,1}:){0,1}((25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])\.){3,3}(25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])|([0-9a-fA-F]{1,4}:){1,4}:((25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9])\.){3,3}(25[0-5]|(2[0-4]|1{0,1}[0-9]){0,1}[0-9]))(?=\s|$)";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for IPv6-address
        /// </summary>
        public static Regex IpV6AddressRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return IpV6AddressRegex();
#else
                return IpV6AddressRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(IpV6AddressPattern, RegexOptions.None, 1000)]
        private static partial Regex IpV6AddressRegex();
#else
        private static readonly System.Lazy<Regex> IpV6AddressRegex = new System.Lazy<Regex>(() => new Regex(IpV6AddressPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// IP-address with port
        /// </summary>
        public const string IpAddressWithPortPattern =
            @"^(0[0-7]{10,11}|0(x|X)[0-9a-fA-F]{8}|(\b4[0-9]{8}[0-5]\b|\b[1-3]?[0-9]{8}[0-9]?\b)|((2[0-5][0-5]|1[0-9]{2}|[1-9][0-9]?)|(0(x|X)[0-9a-fA-F]{2})|(0[0-7]{3}))(\.((2[0-5][0-5]|1[0-9]{2}|[0-9][0-9]?)|(0(x|X)[0-9a-fA-F]{2})|(0[0-7]{3}))){3}):([1-9][0-9]{0,3}|[1-5][0-9]{4}|6[0-4][0-9]{3}|65[0-4][0-9]{2}|655[0-2][0-9]|6553[0-5])$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for IP-address with port
        /// </summary>
        public static Regex IpAddressWithPortRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return IpAddressWithPortRegex();
#else
                return IpAddressWithPortRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(IpAddressWithPortPattern, RegexOptions.None, 1000)]
        private static partial Regex IpAddressWithPortRegex();
#else
        private static readonly System.Lazy<Regex> IpAddressWithPortRegex = new System.Lazy<Regex>(() => new Regex(IpAddressWithPortPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        public const string EmailAddressCorePattern =
            @"(?:[a-z0-9!#$%&'*+/=?^_`{|}~-]+(?:\.[a-z0-9!#$%&'*+/=?^_`{|}~-]+)*@(?:[a-z0-9](?:[a-z0-9-]*[a-z0-9])?\.)+[a-z0-9](?:[a-z0-9-]*[a-z0-9])?)";

        /// <summary>
        /// Email address
        /// </summary>
        public const string EmailAddressPattern = "^" + EmailAddressCorePattern + "$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for Email address
        /// </summary>
        public static Regex EmailAddressRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return EmailAddressRegex();
#else
                return EmailAddressRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(EmailAddressPattern, RegexOptions.IgnoreCase, 1000)]
        private static partial Regex EmailAddressRegex();
#else
        private static readonly System.Lazy<Regex> EmailAddressRegex = new System.Lazy<Regex>(() => new Regex(EmailAddressPattern, RegexOptions.Compiled | RegexOptions.IgnoreCase));
#endif

        // ToDo Punycode?: ^(http:\/\/www\.|https:\/\/www\.|http:\/\/|https:\/\/)?(((?!-))(xn--|_{1,1})?[a-z0-9-]{0,61}[a-z0-9]{1,1}\.)+(xn--)?([a-z0-9][a-z0-9\-]{0,60}|[a-z0-9-]{1,30}\.[a-z]{2,})(\/.*)?$
        /// <summary>
        /// Url
        /// </summary>
        public const string UrlPattern =
            @"^(http:\/\/www\.|https:\/\/www\.|http:\/\/|https:\/\/)?[a-z0-9]+([\-\.]{1}[a-z0-9]+)*\.[a-z]{2,5}(:[0-9]{1,5})?(\/.*)?$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for Url
        /// </summary>
        public static Regex UrlRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return UrlRegex();
#else
                return UrlRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(UrlPattern, RegexOptions.None, 1000)]
        private static partial Regex UrlRegex();
#else
        private static readonly System.Lazy<Regex> UrlRegex = new System.Lazy<Regex>(() => new Regex(UrlPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// Base64
        /// </summary>
        public const string Base64Pattern = @"^(?:[A-Za-z0-9+/]{4})*(?:[A-Za-z0-9+/]{3}=|[A-Za-z0-9+/]{2}==)?$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for Base64
        /// </summary>
        public static Regex Base64RegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return Base64Regex();
#else
                return Base64Regex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(Base64Pattern, RegexOptions.None, 1000)]
        private static partial Regex Base64Regex();
#else
        private static readonly System.Lazy<Regex> Base64Regex = new System.Lazy<Regex>(() => new Regex(Base64Pattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// Positive and negative fractional numbers
        /// </summary>
        public static readonly string PositiveAndNegativeFractionalNumberPattern =
            $"^-?[0-9{Regex.Escape(CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator)}]+$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for positive and negative fractional numbers
        /// </summary>
        public static Regex PositiveAndNegativeFractionalNumberRegexInstance => PositiveAndNegativeFractionalNumberRegex.Value;

        private static readonly System.Lazy<Regex> PositiveAndNegativeFractionalNumberRegex = new System.Lazy<Regex>(() => new Regex(PositiveAndNegativeFractionalNumberPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));

        /// <summary>
        /// Positive negative fractional numbers
        /// </summary>
        public static readonly string PositiveFractionalNumberPattern =
            $"^[0-9{Regex.Escape(CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator)}]+$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for positive negative fractional numbers
        /// </summary>
        public static Regex PositiveFractionalNumberRegexInstance => PositiveFractionalNumberRegex.Value;

        private static readonly System.Lazy<Regex> PositiveFractionalNumberRegex = new System.Lazy<Regex>(() => new Regex(PositiveFractionalNumberPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));

        /// <summary>
        /// Positive and negative percents
        /// </summary>
        public static readonly string PositiveAndNegativePercentPattern =
            $"^-?[0-9{Regex.Escape(CultureInfo.CurrentCulture.NumberFormat.PercentDecimalSeparator)}]+$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for positive and negative percents
        /// </summary>
        public static Regex PositiveAndNegativePercentRegexInstance => PositiveAndNegativePercentRegex.Value;

        private static readonly System.Lazy<Regex> PositiveAndNegativePercentRegex = new System.Lazy<Regex>(() => new Regex(PositiveAndNegativePercentPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));

        /// <summary>
        /// Positive percents
        /// </summary>
        public static readonly string PositivePercentPattern =
            $"^[0-9{Regex.Escape(CultureInfo.CurrentCulture.NumberFormat.PercentDecimalSeparator)}]+$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for positive percents
        /// </summary>
        public static Regex PositivePercentRegexInstance => PositivePercentRegex.Value;

        private static readonly System.Lazy<Regex> PositivePercentRegex = new System.Lazy<Regex>(() => new Regex(PositivePercentPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));

        /// <summary>
        /// Positive and negative decimals
        /// </summary>
        public static readonly string PositiveAndNegativeMoneyPattern =
            $"^-?[0-9{Regex.Escape(CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator)}]+$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for positive and negative decimals
        /// </summary>
        public static Regex PositiveAndNegativeMoneyRegexInstance => PositiveAndNegativeMoneyRegex.Value;

        private static readonly System.Lazy<Regex> PositiveAndNegativeMoneyRegex = new System.Lazy<Regex>(() => new Regex(PositiveAndNegativeMoneyPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));

        /// <summary>
        /// Positive decimals
        /// </summary>
        public static readonly string PositiveMoneyPattern =
            $"^[0-9{Regex.Escape(CultureInfo.CurrentCulture.NumberFormat.CurrencyDecimalSeparator)}]+$";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for positive decimals
        /// </summary>
        public static Regex PositiveMoneyRegexInstance => PositiveMoneyRegex.Value;

        private static readonly System.Lazy<Regex> PositiveMoneyRegex = new System.Lazy<Regex>(() => new Regex(PositiveMoneyPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));

        /// <summary>
        /// HTML tags
        /// </summary>
        private const string HtmlTagsPattern = @"<.*?>|&nbsp;";

        /// <summary>
        /// A precompiled <see cref="Regex"/> for HTML tags
        /// </summary>
        /// <remarks>
        /// For internal usage
        /// </remarks>
        internal static Regex HtmlTagsRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return HtmlTagsRegex();
#else
                return HtmlTagsRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(HtmlTagsPattern, RegexOptions.None, 2000)]
        private static partial Regex HtmlTagsRegex();
#else
        private static readonly System.Lazy<Regex> HtmlTagsRegex = new System.Lazy<Regex>(() => new Regex(HtmlTagsPattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// Checks if provided string is email address
        /// </summary>
        /// <param name="source">Target string</param>
        /// <returns>True if provided string is email address</returns>
        public static bool IsEmailAddress(this string source)
        {
            return !source.IsNullOrEmptyOrWhiteSpace() &&
                   EmailAddressRegexInstance.IsMatch(source);
        }
    }
}
