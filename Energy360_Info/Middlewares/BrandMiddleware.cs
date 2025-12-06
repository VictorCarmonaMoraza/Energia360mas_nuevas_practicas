namespace Energy360_Info.Middlewares
{
    public class BrandMiddleware
    {
        private readonly RequestDelegate _next;

        public BrandMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            if (context.Request.Headers.TryGetValue("X-Brand-Id", out var value))
            {
                context.Items["BrandId"] = int.Parse(value);
            }
            else
            {
                context.Items["BrandId"] = null;
            }

            await _next(context);
        }
    }
}
