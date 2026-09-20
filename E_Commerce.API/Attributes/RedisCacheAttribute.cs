using E_Commerce.Application.Contracts;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;

namespace E_Commerce.API.Attributes
{
    public class RedisCacheAttribute : ActionFilterAttribute
    {
        private readonly int _durationInSeconds;

        public RedisCacheAttribute(int durationInSeconds = 60)
        {
            _durationInSeconds = durationInSeconds;
        }
        public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            var cachService = context.HttpContext.RequestServices.GetService<ICacheService>();
            var cacheKey = CreateCacheKey(context.HttpContext.Request);
            var data = await cachService.GetDataAsync(cacheKey, context.HttpContext.RequestAborted);
            if (!string.IsNullOrEmpty(data))
            {
                context.Result = new ContentResult
                {
                    Content = data,
                    ContentType = "application/json",
                    StatusCode = StatusCodes.Status200OK
                };
                return;
            }


            var executedContext = await next.Invoke();
            if (executedContext.Result is OkObjectResult { Value: not null } ok)
            {
                await cachService.SetDataAsync(cacheKey, ok.Value, TimeSpan.FromSeconds(60), context.HttpContext.RequestAborted);
            }
        }

        private static string CreateCacheKey(HttpRequest request)
        {
            var keyBuilder = new StringBuilder();
            keyBuilder.Append(request.Path);
            if (request.Query.Any())
            {
                keyBuilder.Append("?");
                foreach (var (k, v) in request.Query.OrderBy(x => x.Key))
                {
                    keyBuilder.Append(k).Append("=").Append(v).Append("&");
                }
            }
            return keyBuilder.ToString();
        }

    }
}
