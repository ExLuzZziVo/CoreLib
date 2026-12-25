#region

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Runtime.Serialization.Formatters.Binary;
using System.Threading.Tasks;
using CoreLib.CORE.Helpers.AssemblyHelpers;
using CoreLib.CORE.Helpers.StringHelpers;

#endregion

namespace CoreLib.CORE.Helpers.ObjectHelpers
{
    public static class ObjectExtensions
    {
        /// <summary>
        /// Sets property value by its name
        /// </summary>
        /// <param name="obj">Target object</param>
        /// <param name="propertyName">Property name</param>
        /// <param name="value">Property value</param>
        /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null, or <paramref name="propertyName"/> is null or empty or whitespace</exception>
        /// <exception cref="FormatException">The format of <paramref name="propertyName"/> is invalid</exception>
        /// <exception cref="ArgumentOutOfRangeException">Property with name <paramref name="propertyName"/> doesn't exist</exception>
        public static void SetPropertyValueByName(this object obj, string propertyName, object value)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj));
            }

            if (propertyName.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(propertyName));
            }

            var type = obj.GetType();

            if (propertyName.Contains("."))
            {
                var array = propertyName.Split('.');

                if (array.Length < 2)
                {
                    throw new FormatException("The property name has an invalid format.");
                }

                var propertyInfo = type.GetProperty(array[0]);

                if (propertyInfo == null)
                {
                    throw new ArgumentOutOfRangeException(nameof(propertyName),
                        $"The property with name '{array[0]}' does not exist in object '{type.FullName}'");
                }

                var propertyObject = propertyInfo.GetValue(obj, null);

                propertyObject.SetPropertyValueByName(string.Join(".", array.Skip(1).ToArray()), value);
            }
            else
            {
                var propertyInfo = type.GetProperty(propertyName);

                if (propertyInfo == null)
                {
                    throw new ArgumentOutOfRangeException(propertyName,
                        $"There is no property with name '{propertyName}' in object '{type.FullName}'");
                }

                propertyInfo.SetValue(obj, value, null);
            }
        }

        /// <summary>
        /// Gets property value by its name
        /// </summary>
        /// <param name="obj">Target object</param>
        /// <param name="propertyName">Property name</param>
        /// <returns>Property value</returns>
        /// <exception cref="ArgumentNullException"><paramref name="obj"/> is null, or <paramref name="propertyName"/> is null or empty or whitespace</exception>
        /// <exception cref="FormatException">The format of <paramref name="propertyName"/> is invalid</exception>
        /// <exception cref="ArgumentOutOfRangeException">Property with name <paramref name="propertyName"/> doesn't exist</exception>
        public static object GetPropertyValueByName(this object obj, string propertyName)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(nameof(obj));
            }

            if (propertyName.IsNullOrEmptyOrWhiteSpace())
            {
                throw new ArgumentNullException(nameof(propertyName));
            }

            if (propertyName == ".")
            {
                return obj;
            }

            var type = obj.GetType();

            if (propertyName.Contains("."))
            {
                var array = propertyName.Split('.');

                if (array.Length < 2)
                {
                    throw new FormatException("The property name has an invalid format.");
                }

                var propertyInfo = type.GetProperty(array[0]);

                if (propertyInfo == null)
                {
                    throw new ArgumentOutOfRangeException(nameof(propertyName),
                        $"The property with name '{array[0]}' does not exist in object '{type.FullName}'");
                }

                var propertyObject = propertyInfo.GetValue(obj, null);

                return propertyObject.GetPropertyValueByName(string.Join(".", array.Skip(1).ToArray()));
            }
            else
            {
                var propertyDescriptor = type.GetProperty(propertyName);

                if (propertyDescriptor == null)
                {
                    throw new ArgumentOutOfRangeException(nameof(propertyName),
                        $"The property with name '{propertyName}' does not exist in object '{type.FullName}'");
                }

                return propertyDescriptor.GetValue(obj);
            }
        }

        /// <summary>
        /// Gets property value by its name
        /// </summary>
        /// <param name="obj">Target object</param>
        /// <param name="propertyName">Property name</param>
        /// <returns>Property value</returns>
        public static T GetPropertyValueByName<T>(this object obj, string propertyName)
        {
            return (T)obj.GetPropertyValueByName(propertyName);
        }

        /// <summary>
        /// Gets property value by its name
        /// </summary>
        /// <param name="obj">Target object</param>
        /// <param name="propertyName">Property name</param>
        /// <param name="value">When this method returns, contains the value associated with the specified <paramref name="propertyName"/>, if it was found. Otherwise, the default value for the type of the value parameter</param>
        /// <returns>True if <paramref name="obj"/> contains a property with the specified name and type</returns>
        public static bool TryGetPropertyValueByName<T>(this object obj, string propertyName, out T value)
        {
            try
            {
                value = obj.GetPropertyValueByName<T>(propertyName);

                return true;
            }
            catch
            {
                value = default;

                return false;
            }
        }

        /// <summary>
        /// Gets a <see cref="DescriptionAttribute"/> value from provided property
        /// </summary>
        /// <param name="propertyInfo">Property info</param>
        /// <returns>Description attribute value from provided property</returns>
        /// <exception cref="ArgumentNullException"><paramref name="propertyInfo"/> is null</exception>
        public static string GetPropertyDescription(this PropertyInfo propertyInfo)
        {
            if (propertyInfo == null)
            {
                throw new ArgumentNullException(nameof(propertyInfo));
            }

            var descriptionAttr = propertyInfo.GetCustomAttribute<DescriptionAttribute>();

            if (descriptionAttr == null ||
                descriptionAttr.Description.IsNullOrEmptyOrWhiteSpace())
            {
                return propertyInfo.Name;
            }

            return descriptionAttr.Description;
        }

        /// <summary>
        /// Gets a <see cref="DisplayAttribute"/> value from provided property using <see cref="CultureInfo.CurrentCulture"/>
        /// </summary>
        /// <param name="propertyInfo">Property info</param>
        /// <returns>Display attribute value from provided property</returns>
        public static string GetPropertyDisplayName(this PropertyInfo propertyInfo)
        {
            return GetPropertyDisplayName(propertyInfo, CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Gets a <see cref="DisplayAttribute"/> value from provided property using <see cref="CultureInfo"/>
        /// </summary>
        /// <param name="propertyInfo">Property info</param>
        /// <param name="cultureInfo">Culture info</param>
        /// <returns>Display attribute value from provided property</returns>
        /// <exception cref="ArgumentNullException"><paramref name="propertyInfo"/> is null</exception>
        public static string GetPropertyDisplayName(this PropertyInfo propertyInfo, CultureInfo cultureInfo)
        {
            if (propertyInfo == null)
            {
                throw new ArgumentNullException(nameof(propertyInfo));
            }

            cultureInfo ??= CultureInfo.CurrentCulture;

            var displayAttr = propertyInfo.GetCustomAttribute<DisplayAttribute>();

            if (displayAttr == null)
            {
                return propertyInfo.Name;
            }

            if (!displayAttr.Name.IsNullOrEmptyOrWhiteSpace())
            {
                var resourceManager =
                    displayAttr.ResourceType
                        ?.GetProperty(@"ResourceManager",
                            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic)
                        ?.GetValue(null, null) as ResourceManager;

                if (resourceManager != null)
                {
                    return resourceManager.GetString(displayAttr.Name!, cultureInfo);
                }
            }

            return displayAttr.GetName() ?? propertyInfo.Name;
        }

        /// <summary>
        /// Changes type of object
        /// </summary>
        /// <param name="obj">Target object</param>
        /// <typeparam name="T">Target type</typeparam>
        /// <returns>Target object of the specified type</returns>
        public static T ChangeType<T>(this object obj)
        {
            return (T)Convert.ChangeType(obj, typeof(T));
        }

        /// <summary>
        /// Checks if the first object is greater than the second
        /// </summary>
        /// <param name="value">First object</param>
        /// <param name="other">Second object</param>
        /// <typeparam name="T">Object type that implements the <see cref="IComparable"/> interface</typeparam>
        /// <returns>True if the first object is greater than the second</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> is null</exception>
        public static bool IsGreaterThan<T>(this T value, T other) where T : IComparable
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            return value.CompareTo(other) > 0;
        }

        /// <summary>
        /// Checks if the first object is less than the second
        /// </summary>
        /// <param name="value">First object</param>
        /// <param name="other">Second object</param>
        /// <typeparam name="T">Object type that implements the <see cref="IComparable"/> interface</typeparam>
        /// <returns>True if the first object is less than the second</returns>
        /// <exception cref="ArgumentNullException"><paramref name="value"/> is null</exception>
        public static bool IsLessThan<T>(this T value, T other) where T : IComparable
        {
            if (value == null)
            {
                throw new ArgumentNullException(nameof(value));
            }

            return value.CompareTo(other) < 0;
        }

        /// <summary>
        /// Converts provided string to target structure
        /// </summary>
        /// <param name="input">A string containing an object to convert</param>
        /// <param name="parsedValue">Object reference for conversion result. If conversion failed the result object will have a default value</param>
        /// <typeparam name="T">Structure</typeparam>
        /// <returns>True if provided value was converted successfully</returns>
        public static bool TryParse<T>(this string input, out T parsedValue) where T : struct
        {
            parsedValue = default;

            try
            {
                var converter = TypeDescriptor.GetConverter(typeof(T));
                var value = converter.ConvertFromString(input);

                if (value == null)
                {
                    return false;
                }

                parsedValue = (T)value;

                return true;
            }
            catch (NotSupportedException)
            {
                return false;
            }
        }

        /// <summary>
        /// Creates a deep copy of an object asynchronously
        /// </summary>
        /// <param name="source">Source object</param>
        /// <param name="destination">Destination object</param>
        /// <returns>A task that represents the asynchronous deep copy of an object operation</returns>
        public static Task CopyToAsync<T>(this T source, T destination)
        {
            return Task.Run(() => CopyTo(source, destination));
        }

        /// <summary>
        /// Creates a deep copy of an object
        /// </summary>
        /// <param name="source">Source object</param>
        /// <param name="destination">Destination object</param>
        /// <exception cref="ArgumentNullException"><paramref name="source"/> or <paramref name="destination"/> is null</exception>
        public static void CopyTo<T>(this T source, T destination)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            if (destination == null)
            {
                throw new ArgumentNullException(nameof(destination));
            }

            var typeDest = destination.GetType();
            var typeSrc = source.GetType();

            var results = from srcProp in typeSrc.GetProperties()
                let targetProperty = typeDest.GetProperty(srcProp.Name)
                where srcProp.CanRead && targetProperty?.GetSetMethod(true) != null &&
                      !targetProperty.GetSetMethod(true).IsPrivate &&
                      (targetProperty.GetSetMethod().Attributes & MethodAttributes.Static) == 0 &&
                      targetProperty.PropertyType.IsAssignableFrom(srcProp.PropertyType)
                select new { sourceProperty = srcProp, targetProperty };

            foreach (var props in results)
            {
                props.targetProperty.SetValue(destination, props.sourceProperty.GetValue(source, null), null);
            }
        }

        /// <summary>
        /// Checks if specified value is in provided range
        /// </summary>
        /// <param name="value">Value to check</param>
        /// <param name="value1">Range start value</param>
        /// <param name="value2">Range end value</param>
        /// <typeparam name="T">A type that implements the <see cref="IComparable{T}"/> interface</typeparam>
        /// <returns>True if specified value is in provided range</returns>
        public static bool IsInRange<T>(this T value, T value1, T value2) where T : IComparable<T>
        {
            if (Comparer<T>.Default.Compare(value2, value1) < 0)
            {
                return value.IsInRange(value2, value1);
            }

            return Comparer<T>.Default.Compare(value, value1) >= 0 && Comparer<T>.Default.Compare(value, value2) <= 0;
        }

#if !NET5_0_OR_GREATER

        // https://stackoverflow.com/a/24343727/48700
        /// <summary>
        /// Hex string lookup table
        /// </summary>
        private static readonly Lazy<uint[]> HexStringTable = new Lazy<uint[]>(() =>
        {
            var result = new uint[256];

            for (var i = 0; i < 256; i++)
            {
                var s = i.ToString("X2");
                result[i] = s[0] + ((uint)s[1] << 16);
            }

            return result;
        });

        /// <summary>
        /// Converts a byte array to a hex string
        /// </summary>
        /// <param name="data">Byte array that will be converted to a hex string</param>
        /// <returns>Hex representation of the provided byte array</returns>
        /// <exception cref="ArgumentNullException"><paramref name="data"/> is null</exception>
        public static string ToHexString(this byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            if (data.Length == 0)
            {
                return string.Empty;
            }

            var result = new char[data.Length * 2];

            for (var i = 0; i < data.Length; i++)
            {
                var val = HexStringTable.Value[data[i]];
                result[2 * i] = (char)val;
                result[2 * i + 1] = (char)(val >> 16);
            }

            return new string(result);
        }

#endif

        // https://stackoverflow.com/questions/124411/
        /// <summary>
        /// Checks if specified type is nullable
        /// </summary>
        /// <param name="type">Type to check</param>
        /// <returns>True if specified type is nullable</returns>
        /// <exception cref="ArgumentNullException"><paramref name="type"/> is null</exception>
        public static bool IsNullable(this Type type)
        {
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            return type.IsGenericType && type.GetGenericTypeDefinition() == typeof(Nullable<>);
        }

        // https://stackoverflow.com/questions/124411/
        /// <summary>
        /// Checks if specified type is numeric
        /// </summary>
        /// <param name="type">Type to check</param>
        /// <returns>True if specified type is numeric</returns>
        /// <exception cref="ArgumentNullException"><paramref name="type"/> is null</exception>
        public static bool IsNumeric(this Type type)
        {
            if (type == null)
            {
                throw new ArgumentNullException(nameof(type));
            }

            var nullableType = Nullable.GetUnderlyingType(type);

            if (nullableType != null)
            {
                return nullableType.IsNumeric();
            }

            return Type.GetTypeCode(type) switch
            {
                TypeCode.SByte or
                    TypeCode.Byte or
                    TypeCode.Int16 or
                    TypeCode.Int32 or
                    TypeCode.Int64 or
                    TypeCode.UInt16 or
                    TypeCode.UInt32 or
                    TypeCode.UInt64 or
                    TypeCode.Decimal or
                    TypeCode.Double or
                    TypeCode.Single => true,
                _ => false
            };
        }

        /// <summary>
        /// Checks if specified nullable struct value equals null or the default value
        /// </summary>
        /// <param name="target">Nullable struct value</param>
        /// <typeparam name="T">A struct type</typeparam>
        /// <returns>True if <see cref="target"/> equals null or the default value of <see cref="T"/></returns>
        public static bool IsNullOrDefault<T>(this T? target) where T : struct
        {
            return !target.HasValue || EqualityComparer<T?>.Default.Equals(target, default(T));
        }
    }
}
