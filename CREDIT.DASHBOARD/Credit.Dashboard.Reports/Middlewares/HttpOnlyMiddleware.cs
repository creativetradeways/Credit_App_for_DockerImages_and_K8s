namespace Credit.Dashboard.Reports.Middlewares
{
    public class HttpOnlyMiddleware
    {
        private readonly RequestDelegate _next;

        public HttpOnlyMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            //if (context.Request.Cookies.TryGetValue("jwt", out var token))
            //{
            //    context.Response.Headers.Append("Authorization", "Bearer " + token);
            //    context.Request.Headers.Append("Authorization", "Bearer " + token);
            //}

            await _next.Invoke(context);
        }
    }

    public static class HttpOnlyMiddlewareExtension
    {
        public static IApplicationBuilder UseHttpOnlyToken(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<HttpOnlyMiddleware>();
        }
    }
}
