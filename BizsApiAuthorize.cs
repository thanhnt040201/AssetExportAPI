using BizsWeb;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;


    //[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
    //public class ApiKeyAuthAttribute : System.Attribute, IAuthorizationFilter
    public class BizsApiAuthorize : System.Attribute, IAsyncActionFilter
    {
        public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Bỏ qua nếu có AllowAnonymous
            var endpoint = context.HttpContext.GetEndpoint();
            var allowAnonymous = endpoint?.Metadata?.GetMetadata<AllowAnonymousAttribute>();

            if (allowAnonymous != null)
            {
                await next();
                return;
            }
            // Kiểm tra header "Authorization"
            if (!context.HttpContext.Request.Headers.TryGetValue("Authorization", out var authHeader))
            {
                context.Result = new JsonResult(new
                {
                    status = 401,
                    message = "An error occurred. Check your input"
                })
                { StatusCode = StatusCodes.Status401Unauthorized };
                return;
            }

            // Format kỳ vọng: "ApiKey your-api-key"
            var expectedPrefix = "ApiKey ";
            if (!authHeader.ToString().StartsWith(expectedPrefix, System.StringComparison.OrdinalIgnoreCase))
            {
                //context.Result = new UnauthorizedResult();
                //return;
                context.Result = new JsonResult(new
                {
                    status = 401,
                    message = "An error occurred. Check your input"
                })
                { StatusCode = StatusCodes.Status401Unauthorized };
                return;
            }

            var extractedKey = authHeader.ToString().Substring(expectedPrefix.Length).Trim();

            //var configuredKey = "123456"; // Lấy từ config nếu cần
            var configuredKey = BizsConfiguration.Value["HUBAPI-KEY"].ToString();

            if (!configuredKey.Equals(extractedKey))
            {
                //context.Result = new UnauthorizedResult();
                //return;
                context.Result = new JsonResult(new
                {
                    status = 401,
                    message = "An error occurred. Check your input"
                })
                { StatusCode = StatusCodes.Status401Unauthorized };
                return;
            }

            await next();
        }
    }

