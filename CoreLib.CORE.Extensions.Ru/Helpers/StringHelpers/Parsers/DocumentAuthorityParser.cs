#region

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using CoreLib.CORE.Resources;

#endregion

namespace CoreLib.CORE.Helpers.StringHelpers.Parsers
{
    public enum DocumentType : byte
    {
        Custom,
        [Description("паспорт гражданина РФ")] RU_Passport,
        [Description("ВНЖ")] RU_Residence,
        [Description("РВП")] RU_TempResidence
    }

    public static class DocumentAuthorityParser
    {
        /// <summary>
        /// Словарь коррекций
        /// </summary>
        private static readonly Dictionary<string, string> DocumentShortStringsDictionary =
            new Dictionary<string, string>
            {
                { "Гу", "ГУ" },
                { "Уфмс", "УФМС" },
                { "Оуфмс", "ОУФМС" },
                { "Мро", "МРО" },
                { "Мвд", "МВД" },
                { "Умвд", "УМВД" },
                { "Ом", "ОМ" },
                { "Оп", "ОП" },
                { "Пво", "ПВО" },
                { "Опвс", "ОПВС" },
                { "Мо", "МО" },
                { "Ро", "РО" },
                { "Гом", "ГОМ" },
                { "Ровд", "РОВД" },
                { "Рувд", "РУВД" },
                { "Овд", "ОВД" },
                { "Тп", "ТП" },
                { "Пс", "ПС" },
                { "Мп", "МП" },
                { "Рф", "РФ" },
                { "Пвс", "ПВС" },
                { "Овм", "ОВМ" },
                { "Увм", "УВМ" },
                { "Увд", "УВД" },
                { "Говд", "ГОВД" },
                { "Зао", "ЗАО" },
                { "Юзао", "ЮЗАО" },
                { "Сзао", "СЗАО" },
                { "Сао", "САО" },
                { "Юао", "ЮАО" },
                { "Вао", "ВАО" },
                { "Ювао", "ЮВАО" },
                { "Свао", "СВАО" },
                { "Район", "р-н" },
                { "Р-Н", "р-н" },
                { "Района", "р-на" },
                { "Р-На", "р-на" },
                { "Району", "р-ну" },
                { "Р-Ну", "р-ну" },
                { "Районом", "р-ном" },
                { "Р-Ном", "р-ном" },
                { "Районе", "р-не" },
                { "Р-Не", "р-не" },
                { "Область", "обл." },
                { "Области", "обл." },
                { "Областью", "обл." },
                { "Обл.", "обл." },
                { "Край", "край" },
                { "Края", "края" },
                { "Краю", "краю" },
                { "Краем", "краем" },
                { "Крае", "крае" },
                { "Город", "гор." },
                { "Города", "гор." },
                { "Городу", "гор." },
                { "Городом", "гор." },
                { "Городе", "гор." },
                { "Гор.", "гор." },
                { "Республика", "респ." },
                { "Республики", "респ." },
                { "Республике", "респ." },
                { "Республику", "респ." },
                { "Республикой", "респ." },
                { "Респ.", "респ." },
                { "В", "в" },
                { "И", "и" },
                { "По", "по" },
                { "Г.о.", "г. о." },
                { "Г.п.", "г. п." },
                { "Го.", "г. о." },
                { "Гп.", "г. п." },
                { "Го", "г. о." },
                { "Гп", "г. п." },
                { "Кр.", "кр." },
                { "Г.", "г." },
                { "О.", "о." },
                { "П.", "п." },
                { "Пос.", "пос." },
                { "Р.", "р." }
            };

        /// <summary>
        /// Словарь сокращений
        /// </summary>
        private static readonly Dictionary<string, string> DocumentLongStringsDictionary =
            new Dictionary<string, string>
            {
                { "Городской Округ", "г. о." },
                { "Городского Округа", "г. о." },
                { "Городскому Округу", "г. о." },
                { "Городским Округом", "г. о." },
                { "Городском Округе", "г. о." },
                { "Округ", "округ" },
                { "Округа", "округа" },
                { "Округу", "округу" },
                { "Округом", "округом" },
                { "Округе", "округе" },
                { "Городское Поселение", "г. п." },
                { "Городского Поселения", "г. п." },
                { "Городскому Поселению", "г. п." },
                { "Городским Поселением", "г. п." },
                { "Городском Поселении", "г. п." },
                { "Поселение", "поселение" },
                { "Поселения", "поселения" },
                { "Поселению", "поселению" },
                { "Поселением", "поселением" },
                { "Поселении", "поселении" },
                { "Московской обл.", "МО" },
                { "Отделением Милиции", "ОМ" },
                { "Отделом Милиции", "ОМ" },
                { "Отдел Милиции", "ОМ" },
                { "Городским Отделением Милиции", "ГОМ" },
                { "Городским Отделом Милиции", "ГОМ" },
                { "Городской Отдел Милиции", "ГОМ" },
                { "Мр ОУФМС", "МРО УФМС" },
                { "Отделом Внутренних Дел", "ОВД" },
                { "Паспортным Столом", "ПС" },
                { "Межрайонным Отделом", "МРО" },
                { "Территориальным Пунктом", "ТП" },
                { "Миграционным Пунктом", "МП" }
            };

        /// <summary>
        /// Форматирует название органа, выдавшего ДУЛ
        /// </summary>
        /// <param name="source">Название органа, выдавшего ДУЛ, которое нужно отформатировать</param>
        /// <returns>Отформатированное название органа, выдавшего ДУЛ</returns>
        public static string FormatDocumentAuthority(string source)
        {
            if (source.IsNullOrEmptyOrWhiteSpace())
            {
                return string.Empty;
            }

            var builder = new StringBuilder(source.FormatText().ToUpperAllFirstChars());

            var currentIndex = 0;

            while (currentIndex < builder.Length)
            {
                var wordStartIndex = currentIndex;

                while (currentIndex < builder.Length && builder[currentIndex] != ' ')
                {
                    currentIndex++;
                }

                var wordLength = currentIndex - wordStartIndex;

                if (wordLength > 0)
                {
                    var valueStartIndex = wordStartIndex;

                    if (builder[wordStartIndex] is '\"' or '\'' or '«')
                    {
                        valueStartIndex++;

                        builder[valueStartIndex] = char.ToUpperInvariant(builder[valueStartIndex]);
                    }

                    var valueLength = wordLength - (valueStartIndex - wordStartIndex);

                    foreach (var e in DocumentShortStringsDictionary)
                    {
                        if (e.Key.Length != valueLength)
                        {
                            continue;
                        }

                        var isMatched = true;

                        for (var i = 0; i < valueLength; i++)
                        {
                            if (builder[valueStartIndex + i] != e.Key[i])
                            {
                                isMatched = false;

                                break;
                            }
                        }

                        if (!isMatched)
                        {
                            continue;
                        }

                        builder.Remove(valueStartIndex, valueLength).Insert(valueStartIndex, e.Value);

                        currentIndex += e.Value.Length - valueLength;

                        break;
                    }
                }

                if (currentIndex < builder.Length)
                {
                    currentIndex++;
                }
            }

            foreach (var e in DocumentLongStringsDictionary)
            {
                builder.Replace(e.Key, e.Value);
            }

            return builder.ToString().TrimWholeString();
        }

        /// <summary>
        /// Форматирует номер ДУЛ по его типу
        /// </summary>
        /// <param name="number">Номер ДУЛ</param>
        /// <param name="documentType">ТИП ДУЛ</param>
        /// <returns>Отформатированный номер ДУЛ</returns>
        /// <exception cref="ArgumentNullException">Возникает, если номер ДУЛ не указан</exception>
        /// <exception cref="FormatException">Возникает, если номер ДУЛ имеет некорректное число символов, не считая пробелы</exception>
        public static string DocumentNumberSeparator(string number, DocumentType documentType)
        {
            if (number.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(number));
            }

            if (documentType is DocumentType.RU_Passport or DocumentType.RU_Residence)
            {
                var builder = new StringBuilder(number);

                builder.Replace(" ", string.Empty);

                if (documentType == DocumentType.RU_Passport)
                {
                    if (builder.Length != 10)
                    {
                        throw new FormatException(string.Format(ValidationStrings.StringFormatError, nameof(number)));
                    }

                    builder.Insert(4, " ");
                }
                else
                {
                    if (builder.Length != 9)
                    {
                        throw new FormatException(string.Format(ValidationStrings.StringFormatError, nameof(number)));
                    }

                    builder.Insert(2, " ");
                }

                return builder.ToString();
            }

            return number;
        }
    }
}
