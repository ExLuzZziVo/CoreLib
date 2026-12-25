#region

using System;
using System.Collections.Generic;

#endregion

namespace CoreLib.STANDALONE.Types.ObservableDictionary
{
    /// <summary>
    /// Observable key-value pair implementation for <see cref="ObservableDictionary{TKey,TValue}"/>
    /// </summary>
    public class ObservableKeyValuePair<TKey, TValue> : ViewModelBase
    {
        public ObservableKeyValuePair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }

        public ObservableKeyValuePair(KeyValuePair<TKey, TValue> keyValuePair)
        {
            Key = keyValuePair.Key;
            Value = keyValuePair.Value;
        }

        public TKey Key
        {
            get => GetValue<TKey>();
            set => SetValue(value);
        }

        public TValue Value
        {
            get => GetValue<TValue>();
            set => SetValue(value);
        }

        public override string ToString()
        {
            return $"[{Key?.ToString()},{Value?.ToString()}]";
        }

        public override bool Equals(object obj)
        {
            if (obj is ObservableKeyValuePair<TKey, TValue> keyValuePair)
            {
                return ((Key == null && keyValuePair.Key == null) || (Key != null && Key.Equals(keyValuePair.Key))) &&
                       ((Value == null && keyValuePair.Value == null) || (Value != null && Value.Equals(keyValuePair.Value)));
            }

            return false;
        }

        public override int GetHashCode()
        {
#if NETSTANDARD2_1_OR_GREATER || NETCOREAPP2_1_OR_GREATER
            return HashCode.Combine(Key, Value);
#else
            return (Key, Value).GetHashCode();
#endif
        }
    }
}
