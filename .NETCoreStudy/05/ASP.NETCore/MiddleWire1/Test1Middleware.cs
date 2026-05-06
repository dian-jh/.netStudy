namespace MiddleWire1;

/// <summary>
/// 检查请求中是否有password=123的查询字符串，而且会把请求报文体
/// 按照JSon格式尝试解析为dynamic类型的对象，并且把dynamic对象放入
/// context.Items中供后续的中间件或者Run使用
/// </summary>
public class Test1Middleware
{
    private readonly RequestDelegate next;
    public Test1Middleware(RequestDelegate next)
    {
        this.next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        string password = context.Request.Query["password"];
        if (password == "123")
        {
            context.Response.WriteAsync("Test1Middleware start <br/>");
            try
            {
                using var reader = new StreamReader(context.Request.Body);
                string body = await reader.ReadToEndAsync();
                dynamic obj = System.Text.Json.JsonSerializer.Deserialize<dynamic>(body);
                context.Items["BodyJson"] = obj;
            }
            catch (Exception ex)
            {
                context.Response.WriteAsync($"Test1Middleware error: {ex.Message} <br/>");
            }
            await next.Invoke(context);
            context.Response.WriteAsync("Test1Middleware end <br/>");
        }
    }
}
