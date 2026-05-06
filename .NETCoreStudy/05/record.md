# ASP .NET Core

**什么是ASP .NET CORE**

1. ASP .NET CORE是.NET中做web开发的框架
2. ASP .NET CORE MVC
3. ASP .NET CORE web API：前后端分离、多端开发
4. ASP .NET CORE MVC其实包含Web API
5. 侧重Web API
6. 需要有HTML、JavaScript的基础，需要了解Http协议





## ASP .NET Core MVC

**项目结构**

1. 控制器由Controller类实现，视图一般是扩展名为cshtml的文件，而模型则是只有属性的普通c#类
2. 控制器类的名字一般以Controller结尾，并且被放到Controllers文件夹下。控制器的名字为控制器的类名去掉Controller
3. 视图一般被放到Views文件夹下的控制器名字的文件夹下
4. 视图->浏览器端提交的请求->模型->控制器->处理->模型->视图。渲染：Render



 

## ASP .NET Core WebAPI

结构化的Http接口





**什么是REST**

Web API两种风格：面向过程(RPC)、面向REST(REST)

RPC：“控制器/操作方法”的形式把服务器端的代码当成方法去调用。把HTTP当成传输数据的通道，不关心HTTP谓词。通过QueryString、请求报文体给服务器传递数据。状态码。比如：/Persons/GetAll、Persons/GetById?id=8



REST:按照HTTP的语义来使用HTTP协议

1. URL用于资源的定位：/user/888、/user/888/orders
2. HTTP谓词：GET、POST、PUT、DELETE、PATCH(局部更新)
3. 什么是幂等；DELETE、PUT、GET是幂等的，POST不幂等
4. GET的响应可以被缓存
5. 服务器端要通过状态码来反应资源获取的结果：404、403(没有权限)、201(新增成功)



Resutful中如何传递参数

HTTP传递参数的三种方式

URL：适合定位；长度限制

QueryString：灵活；长度限制

请求报文体：灵活；长度不限制；不支持GET、DELETE



ASP .NET Core如何返回错误码

HTTP的状态码并不适合用来表示业务层面的错误码，他是一个用来表示技术层面信息的状态码。新增用户的操作中，如果服务器端要求Json格式，客户端提交XML，服务器返回400是没有问题的，但是如果用户名格式错误或者用户名重复，存在200派和400派



**实际建议：**

1. 使用RPC风格：USers/AddNew、USers/GetAll、Users/DeleteById
2. 对于可以缓存的操作，使用GET请求；对于幂等的更新操作，使用PUT请求；对于幂等的删除操作，使用DELETE请求；对于其他操作，统一使用POST请求
3. 参数：保存、更新类的请求使用POST、PUT请求，把全部参数都放到请求报文体中；对于GET和DELETE请求，把参数放到QueryString中。推荐尽量使用URL做资源定位
4. 对于业务错误，服务器端返回合适的4xx状态码，不知道改选择哪个状态码就用400；同时，在报文体中通过code参数提供业务错误码业绩错误消息
5. 如果请求的处理执行成功，服务器端返回值为200的Http状态码，如果有需要返回给客户端的数据，则服务器端把这些数据都放到响应报文体中。



返回值类型：建议使用ActionResult<T>



Action方法参数





**依赖注入的使用**

一种是构造方法调用，还有一种方法是在请求的参数里面调用，但是在调用的前面要加上"[FromServices]"标注

一般只有调用频率不高并且资源的创建比较消耗资源的服务才用第二种方法

只有Action方法才能用[FromServices]，普通的类默认不支持



**开发模块化的服务注册框架**

比较复杂的系统都是分层/分项目开发的





### **缓存**

cache；

缓存命中率

缓存不一致

多级缓存(浏览器->网关服务器->web服务器->数据库服务器)



客户端响应缓存

cache-control

RFC7324是HTTP协议中对缓存进行控制的规范，其中重要的是cache-control这个响应报文头。服务器如果返回cache-control:max-age=60，则表示服务器指示浏览器端“可以缓存这个响应内容60秒”

我们只要给需要进行缓存控制的控制器的操作方法添加ResponseCacheAttribute这个Attribute，ASP.NET Core会自动添加cache-control报文头





服务器端响应缓存

app.MapControllers()之前加上app.UseResponseCaching()。确保app.UseCors()写到app.UseResponseCaching()之前

如果ASP.NET Core中安装了“响应缓存中间件”，那么ASP.NET Core不仅会继续根据[ResponseCache]设置来生成cache-control响应报文头来设置客户端缓存，而且服务器端也会按照[ResponseCache]的设置来对响应进行服务器端响应

“响应缓存中间件”的好处：对于来自不同客户端的相同请求或者不支持客户端响应的客户端，能降低服务器端的压力

服务器端响应缓存很鸡肋

无法解决恶意请求给服务器带来的压力

服务器端响应缓存还有很多限制，包括但不限于：响应状态码200的GET或者HEAD请求才可能被缓存；报文头中不能含有Authorization、Set-Cookie等

可以采用内存缓存、分布式缓存解决





**内存缓存**

1. 把缓存数据放到应用程序的内存。内存缓存中保存的是一系列的键值对，就像Dictionary类型一样。
2. 内存缓存的数据保存在当前与运行的网站程序的内存中，是和进程相关的。因为在Web服务器中，多个不同网站时运行在不同的进程中的，因此不同网站的呢次缓存时不会相互干扰的，而且网站重启后，内缓存中的所有数据也就被清空了。

用法：

启用：builder.Services.AddMemoryCache()

注入IMEmoryCache接口，查看接口的方法：TryGetValue、Remove、Set、GetOrCreate、GetOrCreateAsync

具体如何运用请自行查找相关资料

```c#
//用GetOrCreateAsync来示例
private readonly ImemoryCache memCache;

public async Task<Book[]> GetBooks()
{
    logger.LogInformation("开始执行GetBooks");
    var items = await memCache.GetOrCreateAsync("AllBooks", async(e)=>
                                                {
                                                    logger.LogInformation("从数据库中读取数据");
                                                    return await dbCtx.Books.ToArrayAsync();
                                                });
    logger.LogInformation("把数据返回给调用者");
    return items;
}
```



**缓存的过期时间策略**

解决缓存不一致

在数据改变的时候调用Remove或者Set来删除或者修改缓存(优点：及时)；过期时间(只要过期时间比较短，缓存数据不一致的清空也不会持续很长时间)

**两种过期时间策略**：**绝对过期时间**：从缓存那一刻开始多少时间内缓存有效、**滑动过期时间**：在缓存没过期之前，只要一访问就延长一段时间

两种过期时间混用：

把绝对过期时间设定的比滑动过期时间长，这样缓存项的内容会在绝对过期时间内随着访问被滑动续期，但是一旦超过了绝对过期时间，缓存项就会被删除

> 注：Remove在多线程的状态下也无法解决缓存不一致的问题，可以使用延迟双删或者其他方法，具体请查找相关资料(我也忘了)





**缓存穿透**

把“查不到”也当成一个数据存入缓存中

**缓存雪崩**

缓存项集中过期引起缓存雪崩

解决方法：在基础过期时间之上，再加一个随机的过期时间









**分布式缓存**

由于节点数量太大，造成数据库压力特别大采用分布式缓存，除非必要，不用分布式缓存，而用内存缓存

引入一台/多台缓存服务器，多台Web服务器共用一个缓存服务器，也就是把各自的web服务器的内存缓存都提取出来，引入一个缓存服务器，都存到缓存服务器中

常用的分布式缓存服务器有redis、Memcached等

.NET Core提供了统一的分布式缓存服务器的操作接口IDistributedCache，用法和内存缓存类似

分布式缓存和内存缓存的区别：缓存值的类型为byte[]，需要我们进行类型转换，也提供了一些按照string类型存取缓存值的扩展方法



 一般使用redis做缓存服务器，虽然redis做缓存服务器比Memcached性能差，但是高可用、高集群等特点，还有就是有微软官方的包：Microsoft.Extensions.Caching.StackExchangeRedis

如何使用和配置redis服务器请自行查找相关资料 



这个分布式缓存没有缓存穿透的问题，但是会有缓存雪崩的问题

除非必要不用分布式缓存，因为分布式缓存一般是在另一台服务器上面，通过网络进行缓存读取，不如本地内存缓存性能高





### 与配置系统的集成

ASP.NET Core默认添加的配置提供者

1. 加载现有的IConfiguraion
2. 加载项目根目录下的appsettings.json
3. 加载项目根目录下的asssettings.{Environment}
4. 当程序运行在开发环境下，程序会加载“用户机密”配置
5. 加载环境变量中的配置
6. 加载命令行中的配置



运行环境：ASP.NET Core会从环境变量中读取名字为ASPNETCORE_ENVIRONMENT的值。推荐值：Development、Staging(测试环境)、Production(生产环境)





**防止机密配置外泄**(比较重要)

USER SECRETS

把不方便放到appsettings.json中的机密信息放到一个不在项目中的json文件中

在项目上右键，选择**管理用户机密**

在项目配置会出现类似：  <UserSecretsId>5dfa4892-e0ac-4f3f-b31d-5ddeeeb105b9</UserSecretsId>

就可以读取本地c盘中的secret.json文件夹



但是这个是给开发人员使用的，不适合在生产环境中使用

而且这个文件中仍然是**明文存储**，并且电脑重装之后，这个文件就消失了





### 分层项目中EFCORE的用法

这个自行查资料



### 异常Filter

什么是Filter：

1. 切面编程机制，在ASP.NET Core特定的位置执行我们自定义的代码
2. ASP.NET Core中的Filter的五种类型：Authorizationfilter、Resourcefilter、Actionfilter、Exceptionfilter、Resultfilter
3. 所有筛选器一般都有同步和异步两个版本，比如IActionFilter、IAsyncActionFilter接口



exception filter

当系统中出现未经处理的异常的时候，异常筛选器就会执行

当系统中出现未处理异常的时候，我们需要统一给客户端返回如下格式的响应报文：{“code":"500", "message":”异常信息"}

```c#
public class MyExceptionFilter : IAsyncExceptionFilter
{
    private readonly IWebHostEnvironment hostEnv;
    
    public Task OnExceptionAsync(ExceptionContext context)
    {
        //context.Exception代表异常信息对象 
        //如果给context.ExceptionHandled赋值为true，则其他ExceptionFilter不会再执行
        //context.Result的值会被输出给客户端
        string msg;
        if(hostEnv.IsDevolopment())
        {
            msg = context.Exception.ToString();
        }
        else
        {
            msg = "服务器端发生未处理异常";
        }
        
        ObjectResult objResult = new ObjectResult(new {code=500, message=msg});
        context.Result = objResult;
        context.ExceptionHandled = true;
    }
}
```





**ActionFilter**

可以在每个action执行之前和执行之后执行自定义代码的机制

1. IAsyncActionFilter接口
2. 多个ActionFilter链式执行

```c#
//
public class MyActionFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingCOntext context, ActionExecutionDelegate next)
    {
        COnsole.WriteLine("MyActionFilter前代码");
        ActionExecutedContext result = await next();//action
        if(result.Exception != null)
        {
            COnsole.WriteLine("MyActionFilter：发生异常了");
        }
        else
        {
            COnsole.WriteLine("MyActionFilter：执行成功");
        }
    }
}
```



**利用actionfilter自动启用事务的Filter**



**请求限流器的actionfilter**

避免大量的请求消耗服务器资源，要求“一秒钟内只允许最多一个来自同一个IP地址的请求”

```c#
public class RateLimitFilter : IAsyncActionFilter
{
    private readonly IMemoryCache memCache;
    public Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutingDelegate next)
    {
        string ip = context.HttpContext.Connection.RemoteIPAddress.ToString();
        string cacheKey = &"lastvisittick_{ip}";
        long? lastVisit = memCache.Get<long?>(CacheKey);
        if(lastVisit == null || Environment.TickCount64 - lastVisit > 1000)
        {
            memCache.Set(cacheKey, Environment.TickCount64, TimeSpan.fromSeconds(10));
            
            await next();
        }
        else
        {
            ObjectResult result = new ObjectResult("访问太频繁"){StatusCode=429};
            context.Result = result;
        }
    }
}
```





### 中间件

> 中间件是ASP.NET Core的核心组件，MVC框架、响应缓存、身份验证、CORS、Swagger等都是内置中间件。

中间件的三个概念：

Map、Use和Run。Map用来定义一个管道可以处理哪些请求，Use和Run用来定义管道，一个管道由若干个Use和一个Run组成，每个USe引入一个中间件，而Run是用来执行最终的核心应用逻辑。



**中间件类：**

1. 如果中间件的代码比较复杂，或者我们需要重复使用一个中间件的话，我们最好把中间件的代码放到一个单独的“中间件类”中
2. 中间件类是一个普通的.NET类，它不需要继承任何父类或者实现任何接口，但是这个类需要有一个构造方法，构造方法至少要有一个RequestDelegate类型的参数，这个参数用来指向下一个中间件。这个类还需要定义一个HttpContext类型的参数，方法的返回值必须是Task类型。中间件类的构造方法和Invoke方法还可以定义其他参数，其他参数的值会通过依赖注入自动赋值





案例：模仿Web API中间件



案例：MarkDown中间件



**Filter与Middleware的区别**

Filter是web api框架提供的功能

Middleware是.net core里面提供的功能

中间件是ASP.NET Core这个基础提供的功能，而Filter是ASP.NET Core MVC种提供的功能，ASP.NET Core MVC是由MVC中间件提供的框架，而Filter属于MVC中间件提供的功能

区别：

1. 中间件可以处理所有的请求，而Filter只能处理对控制器的请求；中间件运行在一个更底层、更抽象的级别，因此在中间件中无法处理MVC中间件特有的概念
2. 中间件和Filter可以完成很多相似的功能。“未处理异常中间件”和“未处理异常Filter”；"请求限流中间件"和"请求限流Filter"的区别
3. 优先选择使用中间件；但是如果这个组件只针对MVC或者需要调用一些MVC相关的类的时候，我们就只能选择Filter





## ASP .NET Core 高级

### Identity框架

1. 标识(Identity)框架：采用基于角色的访问控制(Role-Based Access Control, 简称RBAC)策略，内置了对用户、角色等表的管理以及相关的接口，支持外部登录、2FA等
2. 标识框架使用EFCore对数据库进行操作，因此标识框架几乎支持所有数据库

Identity框架使用

自行查询如何使用





### JWT(Json Web Token)

Session的缺点

1. 对于分布式集群环境，Session数据保存在服务器内存中就不合适了，应该放到一个中心状态服务器上。ASP.NETCore支持Session采用Redis、Memcached
2. 中心状态服务器有性能问题

JWT

1. JWT把登录信息(也称作令牌)保存到客户端
2. 为了防止客户端的数据造假，保存在客户端的令牌经过了签名处理，而签名的密钥只有服务器端才知道，每次服务器端收到客户端提交过来的令牌的时候都要检查一下签名
3. 基于JWT如何实现"登录"



JWT由头部**Header**(签名算法等等)、负载**Payload**(用户信息，几乎以明文形式保存)和签名**Signature**(用Header+Payload+密钥加起来算一个签名)三部分组成

**JWT的优点：**

1. 状态保存在客户端而非服务器端，天然适合分布式系统
2. 签名保证了客户端无法数据造假
3. 性能更高，不需要和中心状态服务器通信，纯内存计算





JWT的基本使用：自行查询

**ASP.NET Core对于JWT的封装**

```c#
//appsettings.json
"JWT":{
    "SecKey": "ahodfnhaofbposdghjanghafdasdfasdg",
    "ExpireSeconds": 3600
}

//JWTSettings.cs
public string SecKey {get; set;}
public int ExpireSeconds {get; set;}

//program.cs
builder.Services.Configure<JWTSettings>(builder.Configuration.GetSection("JWT"));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticatioinScheme)
    .AddJwtBearer(opt=>{
        var jwtSettings = builder.Configuration.GetSection("JWT").Get<JWTSettings>();
        byte[] keyBytes = Encoding.UTF8.GetBytes(jwtSettings.Seckey);
        var secKey = new SymmetricSecurityKey(keyBytes);
        opt.TokenValidationParameters = new()
        {
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = secKey
        };
    });
```





JWT的缺点：

到期前，令牌无法被提前撤回。什么情况下需要撤回？用户被删除了、禁用了；令牌被盗用了；单设备登录

需要JWT撤回的场景用Session更合适

如果需要在JWT中实现，思路：用redis保存状态，或者用refresh_token+access_token机制等





### 托管服务

托管服务实现IHostedService接口，一般编写从BackgroundService继承的类

```c#
//DI注册之后，就会在服务启动的时候在后台直接运行此代码
public class HostedService1 : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Console.WriteLine("HostedService1启动");
        await Task.Delay(3000);
        string txt = await File.ReadAllTexdtAsync("...");
        Console.WriteLine("文件读取完成")；
        await Task.Delay(3000);
        Console.WriteLine(txt)
    }
}
```



托管服务是以单例的生命周期注册到依赖注入容器中的。因此不能注入声明周期为范围或者瞬态的服务。比如注入EFCore的上下文的话，程序就会报错

可以通过构造方法注入一个IServiceScopeFactory服务，它可以用来创建一个IServiceScope对象，这样我们就可以通过IServiceScope来创建短生命周期的服务了。记得在Dispose中释放IServiceScope



案例：数据的定时导出





### FluentValidation的基本使用

FluentValidation：用类似于EFCore中Fluent API的方式进行校验规则的配置，也就是我们可以把对模型类的校验放到单独的校验类中





FluentValidation中注入服务





### SignalR

WebSocket

1. WebSocket基于TCP协议，支持二进制通信，双工通信
2. 性能和并发能力更强
3. WebSocket独立于HTTP协议，不过我们一般仍然把WebSocket服务器端部署到Web服务器上，因为可以借助HTTP协议完成初始的握手，并且共享HTTP服务的端口

SignalR是.NET Core平台下对WebSocket的封装

Hub(集线器)，数据交换中心





**SignalR分布式部署**



**SignalR身份认证**

经过认证的用户才能发送消息



**SignalR向部分客户端发消息**

比如像聊天室里面的私聊

客户端筛选的三个参数：ConnectionId、组和用户Id

Hub的Groups属性为IGroupManager属性，可以对组成员进行管理。查看类型的成员

Hub的Clients属性为IHubCallerClients类型，可以对连接到当前集线器的客户端进行筛选。查看类型的成员

IClientProxy类型。无法知道具体有哪些客户端调用SendAsync()方法向筛选的客户端发送消息





**外部向SignalR的Hub发送消息**

场景：管理员通过加群请求之后广播“欢迎**加入”。我们可以在Hub中写方法完成"加群"，从而自然实现消息广播。但是Hub中最好只做消息的发布，不要做数据库等耗时操作。所以，SignalR中客户端给服务器端消息传递的默认超时时间为30秒

可以在MVC控制器、托管服务等外部向客户端推送消息

可以通过注入IHubContext<T Hub> 来获取对集线器进行操作的服务





案例：导入英汉词典

英汉词典导入到数据库，后台往数据库插入过程中，由于数据量特别大，前端显示导入了多少条数据了，也就是后台向前端显示进度

实现思路，使用EFCore进行批量插入词典数据，词典一般是csv格式文件，如何处理这个文件自行查资料，可能有比较好的导入csv文件的框架，自行查找

写一个Hub类，在Hub类中写一个Import方法用来异步调用执行数据库批量插入的类(因为在Hub类中不能执行耗时操作，所以异步调用，而不是写到Hub类中)，在批量插入的方法参数中要引入SignalR的ConnectionId

批量插入，每一批插入100条，每一百条告诉前端一次。





### 程序的发布

k8s+docker(最推荐，但最难)、Linux+nginx









# DDD

软件架构设计的坑："迷信大公司"、"迷信流行技术"

在技术选型的时候，一定要找最合适的技术，而不是迷信大公司和流行技术，而是要结合公司、行业和项目进行设计

这也给我了一个警醒，在做项目和做简历的时候，重点想的是我要解决什么问题，如何解决的难题，而不是说我会什么技术



什么是微服务

微服务的优缺点：

优点：耦合性低，易于开发和维护；可以用不同技术栈；可以单独扩容；互相隔离，影响小；部署周期短

缺点：对运维能力要求高；运行效率会降低；技术要求高，需要处理事务最终一致性等问题



**在使用微服务前一点要先记住，避免使用微服务，除非有充足的理由**





**什么是DDD**

1. DDD(Domain-driven design,模型驱动设计)是一个很好的应用于微服务架构的方法论
2. 在项目的全生命周期内，所有岗位的人员都基于对业务的相同的理解来开展工作。所有人员站在用户的角度、业务的角度去思考问题，而不是站在技术的角度去思考问题
3. DDD概念诞生于2004，兴起于2014(微服务元年)，DDD比微服务早十年



DDD之难

1. DDD晦涩难懂，难以落地。因为DDD是方法论，不是行动指南
2. "盐少许，油少许"，每个人对DDD的理解和落地都不同，而且没有绝对的对错
3. 如果只学习DDD概念而没有了解如何应用的话，会感觉没有落地；而如果过早关注落地的话，会导致理解片面





### DDD之领域与领域模型

1、领域：一个组织做的事情。子领域

2、领域的划分：

核心域：解决项目的核心问题，和组织业务紧密相关

支撑域：解决项目的非核心问题，则具有组织特性，但不具有通用性

通用域：解决通用问题，没有组织特性

3、领域的不同分类决定了公司的研发重点



领域模型：

1. 对于领域内的对象进行建模，从而抽象出来的模型。
2. 我们的项目应该开始于创建领域模型，而不是考虑如何设计数据库和编写代码。对于领域模型，我们可以一直用业务语言去描述和构建系统，而不是使用技术人员的语言





### DDD之通用语言、界限上下文

通用语言：

1. "我想要商品可以被删除"->"我想要把删除的还原回来"->"Windows回收站都能"
2. 通用语言：一个拥有确切含义的、没有二义性的语言
3. 例如：客户要求新增一个删除功能，但是客户认为的删除是可以撤回的，也就是"软删除"，但是"我"理解的是直接从数据库删除，无法撤回，虽然都是说的删除，但是引发了二义性

界限上下文：

通用语言离不开特定的语义环境， 只有确定了通用语言所在的边界，才能没有歧义的描述一个业务对象





### DDD之实体、值对象

实体：

1. "标识符"用来唯一定位一个对象，在数据库中我们一般用表的主键来实现”标识符“。主键和标识符的思考角度不同
2. 实体：拥有唯一的标识符，标识符的值不会改变，而对象的其他状态则会经理各种变化。标识符用来跟踪对象状态变化，一个实体的ui想无论怎样变化，我们都能通过标识符定位这个对象
3. 实体一般的表现形式就是EFCore中的实体类

值对象：

1. 值对象：没有标识符的对象，也有多个属性，依附于某个实体对象而存在。比如"商家"的地理位置、衣服的RGB颜色
2. 定义为值对象和普通属性的区别：体现整体关系



很多数值类型的属性其实都隐含了单位的，比如金额是元还是美元？这时使用值对象就能很好的解决单位的问题







### DDD之聚合、聚合根

聚合(Aggregate)：

1. 目的：高内聚，低耦合。有关系的实体紧密协作，而关系很弱的实体被隔离
2. 把关系紧密的实体放到一个聚合中，每个聚合中有一个实体作为**聚合根**(Aggregate Root), 所有对于聚合内对象的访问都通过聚合根来进行，外部对象持有对聚合根的引用
3. 聚合根不仅仅是实体，还是所在聚合的管理者

聚合的意义：

1. 为什么聚合可以实现"高内聚，低耦合"
2. 聚合体现的是现实世界中整体和部分的关系，比如订单与订单明细。整体封装了对部分的操作，部分与整体有相同的声明周期。部分不会单独与外部系统单独交互，与外部系统的交互都由整体来负责

聚合划分的原则：

1. 尽量把聚合设计的小一点，一个聚合只包含一个聚合根实体和密不可分的实体，实体中只包含最小数量的属性
2. 小聚合有助于进行微服务的拆分







聚合与DbContext的关系：

如果一个微服务中有多个聚合根，那么是每个聚合根的实体放到一个单独的上下文中，还是把所有实体放到同一个上下文中？各自的优缺点是什么？

应该是后者，也就是把所有实体放到同一个上下文中。他们之间的关系仍然比它们和其他微服务中的实体关系更紧密，而且我们还会再应用服务中进行跨聚合的组合操作。进行联合查询的时候可以获得更好的性能，也能更容易实现强一致性的事务





### DDD之领域服务与应用服务

概念：

1. 聚合中的实体中没有业务逻辑代码，只有对象的创建、对象的初始化、状态管理等个体相关的代码
2. 对于**聚合内**的业务逻辑，我们编写**领域服务**(Domain Service)，而对于**跨聚合协作**以及**聚合与外部系统协作**的逻辑，我们编写**应用服务**(Application Service)
3. 应用服务协调多个领域服务、外部系统来完成一个用例





职责的划分：

1. 领域模型与外部系统不会发生直接的交互，即领域服务不会涉及数据库操作
2. 业务逻辑放到领域服务，而与外部系统的交互由应用服务来负责
3. 领域服务不是必须的，在一些简单的业务处理中(比如增删改查)是没有领域知识(也就是业务逻辑)的，这种情况下应用服务可以完成所有操作，不需要引入领域服务。这样可以避免过度涉及。



"仓储(Repository)"和"工作单元"(Unit Of Work)

1. 仓储负责按照要求从数据库中读取数据以及把领域服务修改的数据保存回数据库
2. 聚合内的数据操作是关系非常紧密的，我们要保证事务的强一致性，而聚合间的协作是关系不紧密的，因为我们只要保证事务的最终一致性即可
3. 聚合内的若干相关联的操作组成一个"工作单元"，这些工作单元要么全部成功，要么全部失败





### DDD之领域事件、集成事件

什么是事件：

1. 当发生某事件的时候，执行某个动作
2. 当有人回复了用户的提问的时候，系统就向提问者的邮箱发送通知邮件

**领域事件**：在同一个微服务内的聚合之间的事件传递。使用进程内的通信机制完成

**集成事件**：跨微服务的事件传递。使用事件总线(EventBus)实现





### 充血模型与贫血模型

贫血模型：一个类中只有属性或者成员变量，没有方法

充血模型：一个类中既有属性、成员变量，也有方法



**实现充血模型的需求**

1. 属性是只读的，只能在构造函数里面赋值和类内部赋值
2. 定义有参数的构造方法
3. 有的成员变量没有对应属性，但是这些成员变量需要映射为数据库中的列，也就是我们需要把私有成员变量映射到数据库中的列
4. 有的属性是只读的，也就是它的值是从数据库中读取出来的， 但是我们不能修改属性值
5. 有的属性不需要映射到数据库列，仅在运行时被使用





### 用MediaR实现领域事件

用法：

1. Program.cs中调用AddMediatR()
2. 定义一个在消息的发布者和处理者之间进行数据传递的类，这个类需要实现INotification接口。一般用record类型
3. 消息的处理者要实现NotificationHandler<TNotification>接口，其中的泛型参数TNotification代表此消息处理者要处理的消息类型
4. 在需要发布消息的类中注入IMediator类型的服务，然后调用Publish方法来发布消息。Send()方法是用来发布一对一消息的，而Publish()方法是用来发布一对多消息的







### RabbitMQ

集成事件是服务器间的通信，所以必须借助于第三方服务器作为事件总线。常用的消息中间件有Redistribution、RabbitMQ、Kafka、ActiveMQ等

RabbitMQ基本概念：

1. 信道(Channel)：信道是消息的生产者、消费者和服务器进行通信的虚拟连接。TCP连接的建立时非常消耗资源的，所以RabbitMQ在TCP连接的基础上构建了虚拟的信道。我们尽量重复使用TCP连接，而信道则是可以用完了就关闭
2. 队列(Queue)：用来进行消息收发的地方，生产者吧消息放到队列中，消费者从队列中获取数据
3. 交换机(exchange)：把消息路由到一个或者多个队列中



RabbitMQ等消息中间件的消息发布和消费的过程是异步的，也就是消息发布者将消息放入消息中间件就返回了，并不会等待消息的消费过程，因此集成事件不仅能降低微服务之间的耦合度，也还能够起到削峰填谷的作用，避免一个微服务中的突发请求导致其他微服务雪崩的情况出现，而且消息中间件的失败重发机制可以提高消息处理的成功率，从而保证事务的最终一致性



基本使用：

分别创建发送消息的项目和接收消息的控制台项目，这两个项目都安装NuGet包：PabbitMQ.Client

[包使用教学](https://www.rabbitmq.com/client-libraries/dotnet-api-guide)

发送者连接RabbitMQ然后创建信道，把消息发送到交换机

消费者连接RabbitMQ然后绑定队列，声明交换机，声明队列，讲某一个/几个routingKey从交换机绑定到队列中，只要是这个routingKey就发送到这个队列。创建消费者，收到消息之后发送收到消息回调(**消息确认机制**，对于没有确认的消息可以进行消息重发)



在日常项目中，有简化RabbitMQ的框架，也就是简化集成事件的框架，这个框架可以看看微软的eshop项目中使用的EventBus





### 洋葱架构(整洁架构)

分层架构和传统架构

1. 分层架构：把各个组件按照"高内聚、低耦合"的原则组织到不同的项目中
2. 传统的三层架构：用户界面层->业务逻辑层->数据访问层
3. 三层架构的缺点：尽管由DAL，但仍然是面向数据库的思维方式；对于一些简单的、不包含业务逻辑的增删改查类操作，仍然需要BLL进行转发；依赖关系是单线的，所以下一层中的代码不能使用上一层的逻辑



整洁架构：

1. 内层的部分比外层的部分更加的抽象->内层表达抽象，外层表达实现
2. 外层的代码只能调用内层的代码，内层的代码可以通过依赖注入的形式来间接调用外层的代码。













# RabbitMQ专题

[一、相关官方详细教程](https://www.rabbitmq.com/tutorials/tutorial-one-dotnet)

先实现一个最简单的RabbitMQ的利用方式，发送Hello World!
p --> Queue --> c(没有使用交换机)





##  工作队列(Work Queues)

[二、相关官方详细教程](https://www.rabbitmq.com/tutorials/tutorial-two-dotnet)

创建一个工作队列，用于将耗时的任务分配给多个工作进程

工作队列的核心思想是避免立即执行资源密集型任务，从而节省等待时间。将**任务封装成 *消息*并发送到队列**中。后台运行的**工作进程**会从队列中取出任务并最终执行。当运行多个工作进程时，这些任务将在它们之间共享



**循环调度**

使用工作队列/任务队列的优势之一就是能够轻松地并行处理任务。如果积压的工作越来越多，我们可以简单地增加工作进程，从而轻松扩展规模。

经过测试，发现：默认情况下，RabbitMQ 会按顺序将每条消息发送给下一个消费者。平均而言，每个消费者会收到相同数量的消息。这种消息分发方式称为轮询（round-robin）

**RabbitMQ的消息确认机制**



**信息持久化**

```c#
await channel.QueueDeclareAsync(queue: "task_queue", durable: true, exclusive: false,
    autoDelete: false, arguments: null);
//durable：true，可以声明为持久化队列
//但是要注意	RabbitMQ 不允许您使用不同的参数重新定义一个已存在的队列
//至此，我们可以确定task_queue即使 RabbitMQ 重启，队列也不会丢失。现在我们需要将消息标记为持久化消息。
```

公平派遣





## 发布/订阅

[三、发布者/订阅者模式官方教程](https://www.rabbitmq.com/tutorials/tutorial-three-dotnet)

之前，创建工作队列基本假设是每个任务都只分配给一个工作进程。这里采用向多个消费者发送消息。这种模式称为”发布/订阅“

**交换机**

交换机类型：direct、topic、headers和fanout

**临时队列**

```c#
QueueDeclareOk queueDeclareResult = await channel.QueueDeclareAsync();
string queueName = queueDeclareResult.QueueName;
//如果我们不提供任何参数，QueueDeclareAsync() 则会创建一个非持久的、独占的、自动删除的队列，并生成一个名称
//一旦我们断开消费者的连接，队列就应该自动删除
```

绑定(Banding)







# EventBus(事件总线)

EventBus蕴含着**事件驱动架构**的核心思想

EventBus的思想是：我只负责宣布事情发生了，至于谁要处理这件事，我不关心
