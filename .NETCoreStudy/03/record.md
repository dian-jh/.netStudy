# 依赖注入

依赖注入(DI)是控制反转思想(IOC)的实现方式

依赖注入简化模块的组装过程，降低模块之间的耦合度



代码控制反转的目的
怎样创建xx对象 -> 我要xx对象

两种实现方式：

1.服务定位器(ServiceLocator)

2.依赖注入(Dependency Injection, DI)



DI的几个概念

服务：对象

注册服务

服务容器：负责管理注册的服务

查询服务：创建对象以及关联对象

对象生命周期：Transient(瞬态);Scoped(范围)；Singleton(单例)

```c#
//可以分别指定服务类型和实现类型，这两者可以相同，也可能不同。服务类型可以是类，也可以是接口，建议面向接口编程，更灵活

//.NET控制反转组件取名为DependencyInjection，但它包含ServiceLocator的功能
using Microsoft.Extensions.DependencyInjection;
   static void Main(string[] args)
    {
        ServiceCollection services = new ServiceCollection();
        services.AddScoped<IService, ServiceA>();
       //ServiceProvider就相当于服务定位器
        using(ServiceProvider serviceProvider = services.BuildServiceProvider())
        {
             IService service = serviceProvider.GetService<IService>();
             service.Name = "lihua";
             service.SayHi();
        }
    }

```





**服务的生命周期**：

Transient(瞬态)：每次调用都创建一个新对象

Scoped(范围)：在一个范围内调用的都是同一个对象，出了这个范围拿到的就是新的对象

Singleton(单例)：每次调是用一个对象

使用serviceProvider.CtreateScope()创建Scope

如果一个类实现了IDisposable接口，则离开作用域之后容器会自动调用对象的Dispose方法

不要在长生命周期对象中引用比他断的生命周期的对象，在ASP .NET Core中，这样做默认会抛异常

生命周期的选择：如果类无状态，建议为Singleton；如果类有状态，且有Scope控制，建议为Scoped,因为通常这种Scope控制下的代码都是运行在同一个线程中的，没有并发修改的问题；在使用Transient的时候要谨慎。



IserviceProvicer的服务定位器方法：

T GetService<T>() 如果获取不到对象，则返回null

object GetService(Type serviceType)

T GetRequiredService<T>()如果获取不到对象，则抛异常

object GerRequiredService(Type serviceType)

IEnumerable<T> GetServices<T>() 适用于可能有很多满足条件的服务

IEnumerable<object> GerServices(Type serviceType)





依赖注入是有“**传染性**”的，如果一个类的对象是通过DI创建的，那么这个类的构造函数中声明的所有服务类型的参数都会被DI赋值；但是如果一个对象是程序员手动创建的，那么这个对象就和DI没有关系，它的构造函数中声明的服务类型参数就不会被自动赋值

.NET的DI默认是构造函数注入(Java默认是属性注入 @Autowire)



**DI案例：**

1.创建四个.NET Core类库项目，ConfigServices是配置服务的项目，LogServices是日志服务的项目，MailServices是邮件发送器的项目，然后再创建一个.NET Core控制台项目MailServicesConsole来调用MailServices。MailServices项目引用ConfigServices项目和LogServices项目，而MailServicesConsole项目引用MailServices项目

2.编写类库项目LogServices，创建ILogProvider接口。编写实现类ConsoleLogProvider。编写一个ConsoleLogProviderExtensions定义扩展方法AddConsoleLog，namespace和IServiceCollection一致





# 配置系统

1.传统Web.config配置有缺点

2.为了兼容，仍然可以使用Web.config和ConfigurationManager类，但不推荐

3..NET中的配置系统支持丰富的配置源，包括文件(json、xml、ini等)、注册表、环境变量、命令行、Azure Key Vault等，还可以配置自定义配置源。可以跟踪配置的改变，可以按照优先级覆盖



**JSON文件配置**

1、创建一个json文件，文件名随意，设置”如果较新则赋值“

2、安装包Microsoft.Extensions.Configuration 和 Microsoft.Extensions.Configuration.Json

3、编写代码，先用简单的方式读取配置

```json
//config.json
{
    "name": "zhoudian",
    "age": "18"
}

//Program.cs
ConfigurationBuilder configBuilder = new COnfigurationBuilder();
configBuilder.AddJsonFile("config.json",optional:true, reloadOnChange:true);
IConfigurationRoot configRoot = configBuilder.Build();
string name = configRoot["name"];
```



**绑定读取配置**

1.可以绑定一个类，自动完成配置的读取

2.安装包Microsoft.Extensions.Configuration.Binder

3.Server server = configRoot.GetSection("proxy").Get<Server>()

```c#
//config.json
{
    "proxy": {
        "Address": "zd",
        "port": 80
    }
}

//Program.cs
class Proxy
{
    public string Address{get; set; }
    public int Port {get; set; }
}

ConfigurationBuilder configBuilder = new COnfigurationBuilder();
configBuilder.AddJsonFile("config.json",optional:true, reloadOnChange:true);
IConfigurationRoot configRoot = configBuilder.Build();
Proxy proxy = configRoot.GetSection("proxy").Get<Proxy>();
```



**选项方式读取配置**

推荐使用选项方式读取，和DI结合更好，且更好的利用了"reloadonchange"机制

对于这方面的内容，我建议是看官方文档或问ai

IOptionsSnapshop等等

```c#
//Program.cs
ConfigurationBuilder configBuilder = new COnfigurationBuilder();
configBuilder.AddJsonFile("config.json",optional:true, reloadOnChange:true);
IConfigurationRoot configRoot = configBuilder.Build();

ServiceCollection services = new ServiceCollection();
services.AddScoped<TestController>();
//!!!
services.AddOptions().Configure<Config>(e=>configRoot.Bind(e));

//随时改读配置
using(var sp = services.BuildServiceProvider())
{
    while(true)
    {
        var c = sp.GetRequiredService<TestController>();
        c.Test();
        var c2 = sp.GetRequiredService<Test2>();
        c2.Test();
    }
}
```





**命令行方式配置**

这个我认为了解下就行，真正要用的时候再去学习

**环境变量配置**

**扁平化配置：**

对于环境变量、命令行等简单的键值对结构，如果想要进行复杂结构的配置，需要进行扁平化处理，对于配置的名字需要采用层级配置。例如：a：b：c。对于数组这样的配置：a：b：c：0、a：b：c：1、a：b：c：2

 

**开发自己的配置提供者**

开发自定义配置提供者的步骤

1. 开发一个直接或者间接实现IConfigurationProvider接口的类，xxxConfigurationProvider，一般继承自ConfigurationProvider。如果是从文件读取，可以继承自FileConfigurationProvider。重写Load方法，把“扁平化数据”设置到Data属性即可。
2. 再开发一个实现了IConfigurationSource接口的类XXXConfigurationSource。如果是从文件读取，可以继承自FileConfigurationSource。在Build方法中返回上面的ConfigurationProvider对象。
3. 然后使用即可，congfigurationBuilder.Add(new ConfigurationSource())即可。为了简化使用，一般提供一个IConfigurationBuilder的扩展方法。

```c#
//最小稳定模板
// Source
class FXConfigSource : FileConfigurationSource
{
    public override IConfigurationProvider Build(IConfigurationBuilder builder)
        => new FXConfigProvider(this);
}

// Provider
class FXConfigProvider : FileConfigurationProvider
{
    public FXConfigProvider(FileConfigurationSource source) : base(source) { }

    public override void Load(Stream stream)
    {
        var data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        // 解析 XML，填充 data["a:b:c"] = "value"
        Data = data;
    }
}


//program
var builder = new ConfigurationBuilder()
    .Add(new FXConfigSource { Path = "web.config" });

var config = builder.Build();

services.Configure<WebConfig>(config);

```





项目需求：

1. 网站用集群部署，如果用本地配置文件，每次修改都要挨个修改。有Nacos等开源的配置中心以及云服务平台的配置服务，但是项目对于配置的要求没有非常复杂，因此决定在关系数据库中报错





# .NET日志系统

基本概念

1. 日志级别：Trace<Debug< Information < Warning < Error < Critical
2. 日志提供者(LoggingProvider) ： 把日志输出到哪里。控制台、文件、数据库等
3. .NET的日志非常灵活，对于业务代码只要注入日志对象记录日志即可，具体哪些日志输出到哪里、什么样的格式、是否输出等都有配置或者初始化代码决定。





输出到控制台

1. NuGet：Microsoft.Extensions.Logging、Microsoft.Extensions.Logging.Console
2. DI注入：services.AddLogging(logBuilder => {logBuilder.AddConsole();})
3. 需要记录日志的代码，注入ILogger<T>即可，T一般就用当前类，这个类的名字会输出到日志，方便定位错误。然后调用LogInformation()、LogError等方法输出不同级别的日志，还支持输出异常对象





不过日志一般都在文本文件里面





**NLog**

项目根目录下建nlog.config，

Ilogger->Nlog->多个Target，也就是把日志信息给到NLog，NLog根据规则来决定把日志输出到哪一个或哪几个target



日志分类、过滤

1. 为什么要日志分类？不同级别或者不同模块的日志记录到不同地方
2. 为什么要日志过滤？项目不同阶段(如刚上线和稳定后)需要记录的日志不同。严重错误可以调用短信Provider等等
3. 搞一个新的类。放到SystemServices这个命名空间下，然后输出一些日志。然后调用很多次日志执行的代码。nlog.config如备注所改





**结构化日志和集中日志服务**

Serilog支持结构化日志且用起来简单一点，NLog没有Serilog简单，比较麻烦

安装包：Serilog.AspNetCore

```c#
Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .Enrich.FromLogContext()
    .WriteTo.Console(new JsonFormatter())
    .CreateLogger();
builder.AddSerilog();

//----------------------------------------------------

//要记录的结构化数据通过占位符来输出：
User user = new User{Name="zd", Email="xx.@163.com"}
logger.LogDebug("注册一个用户{@person}", user);
```



同样可以输出到文件、数据库、MongoDB等

集中化的日志服务
