#region

using System;
using CoreLib.CORE.Helpers.ObjectHelpers;
using CoreLib.CORE.Resources;

#endregion

namespace CoreLib.CORE.Types
{
    /// <summary>
    /// Geographical coordinates
    /// </summary>
    public class GeoCoordinate
    {
        /// <summary>
        /// Geographical coordinates
        /// </summary>
        /// <param name="latitude">Latitude</param>
        /// <param name="longitude">Longitude</param>
        /// <exception cref="ArgumentOutOfRangeException"><paramref name="latitude"/> is not in the range -90-90, or <paramref name="longitude"/> is not in the range -180-180</exception>
        public GeoCoordinate(double latitude, double longitude)
        {
            if (!latitude.IsInRange(-90, 90))
            {
                throw new ArgumentOutOfRangeException(nameof(latitude), string.Format(
                    ValidationStrings.DigitRangeValuesError,
                    nameof(latitude), -90, 90));
            }

            if (!longitude.IsInRange(-180, 180))
            {
                throw new ArgumentOutOfRangeException(nameof(longitude), string.Format(
                    ValidationStrings.DigitRangeValuesError,
                    nameof(longitude), -180, 180));
            }

            Latitude = latitude;
            Longitude = longitude;
        }

        /// <summary>
        /// Latitude
        /// </summary>
        public double Latitude { get; }

        /// <summary>
        /// Longitude
        /// </summary>
        public double Longitude { get; }
    }
}
