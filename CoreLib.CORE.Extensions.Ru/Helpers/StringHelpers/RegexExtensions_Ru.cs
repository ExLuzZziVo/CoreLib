#region

using System;
using System.Text.RegularExpressions;

#endregion

namespace CoreLib.CORE.Helpers.StringHelpers
{
    public static partial class RegexExtensions_Ru
    {
        /// <summary>
        /// ИНН физ. лица/ИП
        /// </summary>
        public const string PhysicalVatinPattern = @"^[0-9]{12}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для ИНН физ. лица/ИП
        /// </summary>
        public static Regex PhysicalVatinRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return PhysicalVatinRegex();
#else
                return PhysicalVatinRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(PhysicalVatinPattern, RegexOptions.None, 1000)]
        private static partial Regex PhysicalVatinRegex();
#else
        private static readonly System.Lazy<Regex> PhysicalVatinRegex = new System.Lazy<Regex>(() => new Regex(PhysicalVatinPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// ИНН юр. лица
        /// </summary>
        public const string EntityVatinPattern = @"^[0-9]{10}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для ИНН юр. лица
        /// </summary>
        public static Regex EntityVatinRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return EntityVatinRegex();
#else
                return EntityVatinRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(EntityVatinPattern, RegexOptions.None, 1000)]
        private static partial Regex EntityVatinRegex();
#else
        private static readonly System.Lazy<Regex> EntityVatinRegex = new System.Lazy<Regex>(() => new Regex(EntityVatinPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// ИНН
        /// </summary>
        public const string VatinPattern = EntityVatinPattern + "|" + PhysicalVatinPattern;

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для ИНН
        /// </summary>
        public static Regex VatinRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return VatinRegex();
#else
                return VatinRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(VatinPattern, RegexOptions.None, 1000)]
        private static partial Regex VatinRegex();
#else
        private static readonly System.Lazy<Regex> VatinRegex = new System.Lazy<Regex>(() => new Regex(VatinPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// КПП
        /// </summary>
        public const string KPPPattern = @"^[0-9]{9}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для КПП
        /// </summary>
        public static Regex KPPRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return KPPRegex();
#else
                return KPPRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(KPPPattern, RegexOptions.None, 1000)]
        private static partial Regex KPPRegex();
#else
        private static readonly System.Lazy<Regex> KPPRegex = new System.Lazy<Regex>(() => new Regex(KPPPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// БИК
        /// </summary>
        public const string BIKPattern = @"^[0-9]{9}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для БИК
        /// </summary>
        public static Regex BIKRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BIKRegex();
#else
                return BIKRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BIKPattern, RegexOptions.None, 1000)]
        private static partial Regex BIKRegex();
#else
        private static readonly System.Lazy<Regex> BIKRegex = new System.Lazy<Regex>(() => new Regex(BIKPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// ОГРН ЮЛ
        /// </summary>
        public const string OGRNULPattern = @"^[0-9]{13}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для ОГРН ЮЛ
        /// </summary>
        public static Regex OGRNULRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return OGRNULRegex();
#else
                return OGRNULRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(OGRNULPattern, RegexOptions.None, 1000)]
        private static partial Regex OGRNULRegex();
#else
        private static readonly System.Lazy<Regex> OGRNULRegex = new System.Lazy<Regex>(() => new Regex(OGRNULPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// ОГРНИП
        /// </summary>
        public const string OGRNIPPattern = @"^[0-9]{15}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для ОГРНИП
        /// </summary>
        public static Regex OGRNIPRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return OGRNIPRegex();
#else
                return OGRNIPRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(OGRNIPPattern, RegexOptions.None, 1000)]
        private static partial Regex OGRNIPRegex();
#else
        private static readonly System.Lazy<Regex> OGRNIPRegex = new System.Lazy<Regex>(() => new Regex(OGRNIPPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// ОГРН
        /// </summary>
        public const string OGRNPattern = OGRNULPattern + "|" + OGRNIPPattern;

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для ОГРН
        /// </summary>
        public static Regex OGRNRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return OGRNRegex();
#else
                return OGRNRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(OGRNPattern, RegexOptions.None, 1000)]
        private static partial Regex OGRNRegex();
#else
        private static readonly System.Lazy<Regex> OGRNRegex = new System.Lazy<Regex>(() => new Regex(OGRNPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// ОКПО
        /// </summary>
        public const string OKPOPattern = @"^[0-9]{8}$|^[0-9]{10}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для ОКПО
        /// </summary>
        public static Regex OKPORegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return OKPORegex();
#else
                return OKPORegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(OKPOPattern, RegexOptions.None, 1000)]
        private static partial Regex OKPORegex();
#else
        private static readonly System.Lazy<Regex> OKPORegex = new System.Lazy<Regex>(() => new Regex(OKPOPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// ОКАТО
        /// </summary>
        public const string OKATOPattern = @"^[0-9]{2,11}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для ОКАТО
        /// </summary>
        public static Regex OKATORegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return OKATORegex();
#else
                return OKATORegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(OKATOPattern, RegexOptions.None, 1000)]
        private static partial Regex OKATORegex();
#else
        private static readonly System.Lazy<Regex> OKATORegex = new System.Lazy<Regex>(() => new Regex(OKATOPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// ОКТМО
        /// </summary>
        public const string OKTMOPattern = @"^[0-9]{8}$|^[0-9]{11}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для ОКТМО
        /// </summary>
        public static Regex OKTMORegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return OKTMORegex();
#else
                return OKTMORegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(OKTMOPattern, RegexOptions.None, 1000)]
        private static partial Regex OKTMORegex();
#else
        private static readonly System.Lazy<Regex> OKTMORegex = new System.Lazy<Regex>(() => new Regex(OKTMOPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// ОКВЭД
        /// </summary>
        public const string OKVEDPattern =
            @"^(?:(([0-9]{2}((\.[0-9]{1,3})){0,2})))((?:(?:;)(([0-9]{2}((\.[0-9]{1,3})){0,2})))){0,20}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для ОКВЭД
        /// </summary>
        public static Regex OKVEDRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return OKVEDRegex();
#else
                return OKVEDRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(OKVEDPattern, RegexOptions.None, 1000)]
        private static partial Regex OKVEDRegex();
#else
        private static readonly System.Lazy<Regex> OKVEDRegex = new System.Lazy<Regex>(() => new Regex(OKVEDPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// Расчетный/Корреспондентский счет
        /// </summary>
        public const string BankAccountPattern = @"^[0-9]{20}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для расчетного/корреспондентского счета
        /// </summary>
        public static Regex BankAccountRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BankAccountRegex();
#else
                return BankAccountRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BankAccountPattern, RegexOptions.None, 1000)]
        private static partial Regex BankAccountRegex();
#else
        private static readonly System.Lazy<Regex> BankAccountRegex = new System.Lazy<Regex>(() => new Regex(BankAccountPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// КБК
        /// </summary>
        public const string KBKPattern = @"^[0-9]{20}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для КБК
        /// </summary>
        public static Regex KBKRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return KBKRegex();
#else
                return KBKRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(KBKPattern, RegexOptions.None, 1000)]
        private static partial Regex KBKRegex();
#else
        private static readonly System.Lazy<Regex> KBKRegex = new System.Lazy<Regex>(() => new Regex(KBKPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// Код маркировки меховых изделий
        /// </summary>
        public const string BarcodeFurPattern = @"^[A-Z]{2}-[0-9]{6}-[A-Z]{10}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для кода маркировки меховых изделий
        /// </summary>
        public static Regex BarcodeFurRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BarcodeFurRegex();
#else
                return BarcodeFurRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BarcodeFurPattern, RegexOptions.None, 1000)]
        private static partial Regex BarcodeFurRegex();
#else
        private static readonly System.Lazy<Regex> BarcodeFurRegex = new System.Lazy<Regex>(() => new Regex(BarcodeFurPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// ЕГАИС-2.0
        /// </summary>
        public const string BarcodeEgais20Pattern = @"^[0-9A-Z]{68}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для ЕГАИС-2.0
        /// </summary>
        public static Regex BarcodeEgais20RegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BarcodeEgais20Regex();
#else
                return BarcodeEgais20Regex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BarcodeEgais20Pattern, RegexOptions.None, 1000)]
        private static partial Regex BarcodeEgais20Regex();
#else
        private static readonly System.Lazy<Regex> BarcodeEgais20Regex = new System.Lazy<Regex>(() => new Regex(BarcodeEgais20Pattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// ЕГАИС-3.0
        /// </summary>
        public const string BarcodeEgais30Pattern = @"^[0-9A-Z]{150}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для ЕГАИС-3.0
        /// </summary>
        public static Regex BarcodeEgais30RegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return BarcodeEgais30Regex();
#else
                return BarcodeEgais30Regex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(BarcodeEgais30Pattern, RegexOptions.None, 1000)]
        private static partial Regex BarcodeEgais30Regex();
#else
        private static readonly System.Lazy<Regex> BarcodeEgais30Regex = new System.Lazy<Regex>(() => new Regex(BarcodeEgais30Pattern, RegexOptions.Compiled, TimeSpan.FromSeconds(1)));
#endif

        /// <summary>
        /// Российский номер телефона
        /// </summary>
        public const string RussianPhoneNumberPattern = @"^\+7-?\(?[0-9]{3}\)?-? *[0-9]{3}-? *-?[0-9]{2} *-?[0-9]{2}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для российского номера телефона
        /// </summary>
        public static Regex RussianPhoneNumberRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return RussianPhoneNumberRegex();
#else
                return RussianPhoneNumberRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(RussianPhoneNumberPattern, RegexOptions.None, 1000)]
        private static partial Regex RussianPhoneNumberRegex();
#else
        private static readonly System.Lazy<Regex> RussianPhoneNumberRegex = new System.Lazy<Regex>(() => new Regex(RussianPhoneNumberPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// Url-адрес, включая кириллицу
        /// </summary>
        public const string UrlPattern =
            @"^(http:\/\/www\.|https:\/\/www\.|http:\/\/|https:\/\/)?(((?<!\/|^)[\-\.]{1})?([a-zа-я0-9]+))*\.[a-zа-я]{2,5}(:[0-9]{1,5})?(\/.*)?$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для URL-адреса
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
        private static readonly System.Lazy<Regex> UrlRegex = new System.Lazy<Regex>(() => new Regex(UrlPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// Номер российского паспорта
        /// </summary>
        public const string RussianPassportPattern = @"^[0-9]{4}\s[0-9]{6}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для номера российского паспорта
        /// </summary>
        public static Regex RussianPassportRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return RussianPassportRegex();
#else
                return RussianPassportRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(RussianPassportPattern, RegexOptions.None, 1000)]
        private static partial Regex RussianPassportRegex();
#else
        private static readonly System.Lazy<Regex> RussianPassportRegex = new System.Lazy<Regex>(() => new Regex(RussianPassportPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// Номер российского загранпаспорта
        /// </summary>
        public const string RussianTravelPassportPattern = @"^[0-9]{2}\s[0-9]{7}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для номера российского загранпаспорта
        /// </summary>
        public static Regex RussianTravelPassportRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return RussianTravelPassportRegex();
#else
                return RussianTravelPassportRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(RussianTravelPassportPattern, RegexOptions.None, 1000)]
        private static partial Regex RussianTravelPassportRegex();
#else
        private static readonly System.Lazy<Regex> RussianTravelPassportRegex = new System.Lazy<Regex>(() => new Regex(RussianTravelPassportPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// Номер российского ВНЖ
        /// </summary>
        public const string RussianResidencePermitPattern = @"^[0-9]{2}\s[0-9]{7}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для номера российского ВНЖ
        /// </summary>
        public static Regex RussianResidencePermitRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return RussianResidencePermitRegex();
#else
                return RussianResidencePermitRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(RussianResidencePermitPattern, RegexOptions.None, 1000)]
        private static partial Regex RussianResidencePermitRegex();
#else
        private static readonly System.Lazy<Regex> RussianResidencePermitRegex = new System.Lazy<Regex>(() => new Regex(RussianResidencePermitPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// Сильный пароль:
        /// <list type="bullet">
        /// <item>
        /// Минимум 8 символов
        /// </item>
        /// <item>
        /// Минимум 1 заглавная буква
        /// </item>
        /// <item>
        /// Минимум 1 маленькая буква
        /// </item>
        /// <item>
        /// Минимум 1 цифра
        /// </item>
        /// <item>
        /// Минимум 1 спецсимвол: #?!@$%^&amp;*-
        /// </item>
        /// </list>
        /// </summary>
        public const string StrongPasswordPattern =
            @"^(?=.*?[A-ZА-Я])(?=.*?[a-zа-я])(?=.*?[0-9])(?=.*?[#?!@$%^&*-]).{8,}$";

        /// <summary>
        /// Предварительно скомпилированное регулярное выражение для сильного пароля
        /// </summary>
        public static Regex StrongPasswordRegexInstance
        {
            get
            {
#if NET7_0_OR_GREATER
                return StrongPasswordRegex();
#else
                return StrongPasswordRegex.Value;
#endif
            }
        }

#if NET7_0_OR_GREATER
        [GeneratedRegex(StrongPasswordPattern, RegexOptions.None, 1000)]
        private static partial Regex StrongPasswordRegex();
#else
        private static readonly System.Lazy<Regex> StrongPasswordRegex = new System.Lazy<Regex>(() => new Regex(StrongPasswordPattern, RegexOptions.Compiled));
#endif

        /// <summary>
        /// Проверяет, является ли значение строки российским номером телефона
        /// </summary>
        /// <param name="source">Строка для проверки</param>
        /// <returns>Истину, если значение строки является российским номером телефона</returns>
        public static bool IsRussianPhoneNumber(this string source)
        {
            return !source.IsNullOrEmptyOrWhiteSpace() &&
                   RussianPhoneNumberRegexInstance.IsMatch(source);
        }
    }
}
