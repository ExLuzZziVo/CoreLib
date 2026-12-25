#region

using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

#endregion

namespace CoreLib.ASP.Filters
{
    /// <summary>
    /// An action filter attribute that deletes the file after downloading
    /// </summary>
    public class DeleteFileAfterDownloadActionFilterAttribute : ActionFilterAttribute
    {
        public override async Task OnResultExecutionAsync(ResultExecutingContext context,
            ResultExecutionDelegate next)
        {
            var executedContext = await next();

            if (executedContext.Result is PhysicalFileResult filePathResult)
            {
                await executedContext.HttpContext.Response.Body.FlushAsync();
                File.Delete(filePathResult.FileName);
            }
        }
    }
}
