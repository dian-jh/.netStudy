using MarkdownSharp;

namespace MarkDownMiddleware;

public class MarkDownMiddleware1
{
    private readonly RequestDelegate next;
    private readonly IWebHostEnvironment hostEn;
    public MarkDownMiddleware1(RequestDelegate next, IWebHostEnvironment hostEnv)
    {
        this.next = next;
        this.hostEn = hostEnv;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        string path = context.Request.Path.ToString();
        var file = hostEn.WebRootFileProvider.GetFileInfo(path);
        if (!file.Exists)
        {
            await next.Invoke(context);
            return;
        }
        using var stream = file.CreateReadStream();
        Ude.CharsetDetector cdet = new Ude.CharsetDetector();
        cdet.Feed(stream);
        cdet.DataEnd();
        string charset = cdet.Charset ?? "utf-8";
        stream.Position = 0;
        using StreamReader reader = new StreamReader(stream, System.Text.Encoding.GetEncoding(charset));
        string mdText = await reader.ReadToEndAsync();

        Markdown md = new Markdown();
        string html = md.Transform(mdText);
        context.Response.ContentType = "text/html; charset=utf-8";
        await context.Response.WriteAsync(html);
    }
}
