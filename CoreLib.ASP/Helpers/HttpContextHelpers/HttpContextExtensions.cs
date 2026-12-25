#region

using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.Extensions.DependencyInjection;

#endregion

namespace CoreLib.ASP.Helpers.HttpContextHelpers
{
    public static class HttpContextExtensions
    {
        /// <summary>
        /// Creates a new instance of <see cref="ViewDataDictionary"/>
        /// </summary>
        /// <param name="httpContext">The <see cref="HttpContext"/></param>
        /// <param name="model">The model</param>
        /// <typeparam name="TModel">The type of <paramref name="model"/></typeparam>
        /// <returns>New instance of <see cref="ViewDataDictionary"/></returns>
        /// <exception cref="ArgumentNullException"><paramref name="httpContext"/> is null</exception>

        // https://gist.github.com/DavidRogersDev/4e9725ecc55fc72bdaaac1c147a22b4e
        public static ViewDataDictionary<TModel> CreateViewDataDictionary<TModel>(this HttpContext httpContext,
            TModel model)
        {
            ArgumentNullException.ThrowIfNull(httpContext);

            var modelMetadataProvider = httpContext.RequestServices.GetRequiredService<IModelMetadataProvider>();

            return new ViewDataDictionary<TModel>(modelMetadataProvider, new ModelStateDictionary())
            {
                Model = model
            };
        }
    }
}
