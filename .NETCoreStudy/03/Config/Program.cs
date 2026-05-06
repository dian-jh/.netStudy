// See https://aka.ms/new-console-template for more information
using Config;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

class Program
{
    static void Main(string[] args)
    {
        ConfigurationBuilder configBuilder = new ConfigurationBuilder();

        //configBuilder.Add(new FXConfigSource() { Path = "web.config" });
        configBuilder.AddFXConfig();

        ServiceCollection services = new ServiceCollection();
        services.AddScoped<TestWebConfig>();

        IConfigurationRoot configRoot = configBuilder.Build();

        services.AddOptions().Configure<WebConfig>(e => configRoot.Bind(e));

        using (var sp = services.BuildServiceProvider())
        {
            var c = sp.GetRequiredService<TestWebConfig>();
            c.Test();
        }
    }


  

}