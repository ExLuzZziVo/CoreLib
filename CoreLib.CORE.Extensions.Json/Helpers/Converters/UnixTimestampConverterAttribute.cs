#region

using System;
using System.Text.Json.Serialization;

#endregion

namespace CoreLib.CORE.Helpers.Converters
{
    public class UnixTimestampConverterAttribute : JsonConverterAttribute
    {
        private readonly bool _useLocalTime;
        private readonly bool _serializeAsString;

        public UnixTimestampConverterAttribute(bool useLocalTime = false, bool serializeAsString = true)
        {
            _useLocalTime = useLocalTime;
            _serializeAsString = serializeAsString;
        }

        public override JsonConverter CreateConverter(Type typeToConvert)
        {
            if (typeToConvert == typeof(DateTime) || typeToConvert == typeof(DateTime?))
            {
                return new UnixTimestampConverter(_useLocalTime, _serializeAsString);
            }

            throw new NotSupportedException(
                "This converter only supports DateTime, DateTime? types.");
        }
    }
}
