# ASpire 

Aspire是一个用于开发分布式应用的工具链+框架，在一个系统中通常包含：Web API、前端、数据库、Redis、消息队列和多个微服务，这些东西在部署时能一起允许，但在开发时很难同时启动和调试。

Aspire的目标就是：用一套统一的方式，把这些服务"一键启动 + 一起调试 + 一起部署"

Aspire的五个特点：

1. **统一开发体验**(只需要执行dotnet run整个系统都会一起启动)
2. **代码优先**(传统：写各种.yml和json和各种环境变量，现在直接用c#代码直接描述系统结构，如builder.AddProject("webapi"))
3. **本地自动编排**(在开发过程中自动处理服务启动、依赖关系和连接)
4. **开发环境和生产环境统一**(开发时写的系统结构，部署时可以直接复用)
5. **可以部署到任何地方**(使用相同的架构定义，可部署到 Kubernetes、云提供商或您自己的服务器)



## App Host

[以Code-First的中心控制台项目。利用c#来声明、编排和运行整个分布式应用中的所有服务、数据库和底层依赖](https://aspire.dev/zh-cn/get-started/app-host/?lang=csharp)

示例(PostgreSQL 数据库 -> .NET API 服务 -> React 前端)：

```c#
// 1. 创建分布式应用的构建器
var builder = DistributedApplication.CreateBuilder(args);

// 2. 声明底层基础设施（资源）
var postgres = builder.AddPostgres("db")
                      .AddDatabase("appdata")
                      .WithDataVolume();

// 3. 声明后端 API，并注入数据库依赖
var api = builder.AddProject<Projects.Api>("api")
                 .WithReference(postgres)
                 .WaitFor(postgres);

// 4. 声明前端应用，并注入 API 依赖
builder.AddViteApp("frontend", "../frontend")
       .WithHttpEndpoint(env: "PORT")
       .WithReference(api);

// 5. 构建并运行整个分布式系统
builder.Build().Run();
```

**App Host**的四大职责：

1. **服务发现 (Service discovery)**：识别代码中声明的所有服务和资源。
2. **依赖解析 (Dependency resolution)**：根据 `WaitFor` 等指令，按正确的拓扑顺序启动服务。
3. **配置注入 (Configuration injection)**：在服务间自动传递连接字符串、端口和 Endpoint 等，消灭硬编码。
4. **健康监控 (Health monitoring)**：持续观察各服务状态，并在必要时协助重启。





## Resource

[在Aspire的语境中，系统中跑着的任何一个"独立实体"，都被称之为资源，资源可以是自己写的一段代码，也可以是依赖的第三方基础设施](https://aspire.dev/zh-cn/get-started/resources/)

常见的资源类型：

1. **Projects (项目)**：你写的 ASP.NET Core 微服务代码、基于 WPF 或 Blazor 的前端/客户端
2. **Databases (数据库)**：比如 PostgreSQL、MySQL、SQL Server 甚至 MongoDB 等
3. **Caches (缓存)**：比如构建高并发系统时必须要用到的 Redis
4. **Messaging Services (消息队列)**：企业级架构里用来解耦的中间件，比如 RabbitMQ、Kafka 等
5. **AI Services (AI 服务)**：如果你想给你的应用接入大语言模型 (LLMs) 或者其他的 AI 节点，它们也是一种资源
6. **Containers / Executables (容器与可执行文件)**：哪怕是不在官方列表里的自定义 Docker 镜像，或者一个简单的后台 Python/Node.js 脚本，也能被当作资源挂载进来



资源的生命周期：

1. **Discovery (发现)**：分析你的 AppHost 代码，找出所有的资源和相互的依赖关系拓扑图
2. **Startup (启动)**：严格按照依赖图的顺序启动它们（被依赖的底层组件先起）
3. **Health Monitoring (健康监控)**：持续监听各个资源是不是或者（比如数据库是不是还在正常接受连接）
4. **Shutdown (优雅关闭)**：当你停止调试时，Aspire 会体面地把这些数据库、队列和项目全都关闭，不留后台僵尸进程



其他详细资料请看官方文档





## Pipelines (流水线)与应用拓扑 (App topology)

[相关官方文档，随时看官方文档查漏补缺](https://aspire.dev/zh-cn/get-started/pipelines/)

**背景**： App Host 和 Resources，它们让你在**本地开发**时非常爽，但是项目最终是要上线的，以前本地和线下的环境配置逻辑是**割裂**的，上线很麻烦

Aspire的**理念**是：可复用应用拓扑 (Reusable app topology)。**在本地 App Host 里写的那套代码（比如 API 依赖 DB），不仅用于本地运行，Aspire 还会用同一套逻辑，自动生成部署到生产环境的**步骤（Steps）。这种按步骤、带依赖关系、自动化的部署机制，就是Pipelines



Pipeline的核心机制：

Pipeline把复杂的部署过程拆解成了非常细粒度的**步骤**

步骤包含：

1. **名字**：比如 `provision-cosmosdb` (分配数据库空间)、`build-apiservice` (构建 API 镜像)
2. **动作**：具体要干的活（建表、打包、上传等）
3. **依赖关系**：这是核心！比如“推送镜像 (`push-apiservice`)” 必须依赖于 “构建镜像 (`build-apiservice`)” 和 “准备好容器镜像库 (`provision-container-registry`)”



Pipeline的三大执行阶段：

1. **注册阶段 (Registration)**：Aspire 从你的代码里找出所有需要做的事（比如发现你代码里写了 `.AddPostgres()`，它就会自动注册一个“配置云端数据库”的 Step）
2. **解析阶段 (Resolution)**：Aspire 像解数学题一样，分析这些 Steps 谁先谁后。它会画出一张网（依赖图），并找出**哪些事情可以同时做**
3. **执行阶段 (Execution)**：开始干活。它会把没有依赖关系的任务**并行执行**（比如一边在云端建数据库，电脑本地一边在打包前端网页和后端代码），极大地缩短部署时间



Pipeline的四大核心优势：

1. **智能并发 (Intelligent concurrency)**：以前的 CI/CD 往往是串行的（先打包、再建库、再传代码），很慢。Aspire 的 Pipeline 会自动并行化互不依赖的任务。如果你的系统很大，部署时间能从几十分钟缩短到几分钟
2. **精准排错与重试 (Granular control)**：如果部署过程中，网络抖动导致数据库没建成功。你不需要从头再跑一遍所有流程，你可以只让 Aspire 重试那个失败的 Step (`aspire do provision-infra`)，之前打包好的镜像不会重复打包
3. **依赖不会出错**：服务绝不会在数据库建好之前就开始部署，这就避免了“薛定谔的启动报错”
4. **代码即部署**：你可以在 C# 代码里直接写自定义的部署验证逻辑。比如加一个 Step：部署完之后，先用代码测一下 API 接口通不通



```c#
var builder = DistributedApplication.CreateBuilder(args);

// 定义一个自定义的 Pipeline 步骤：部署完之后验证一下健康状态
builder.Pipeline.AddStep("validate-deployment", async context =>
{
    await ValidateApiHealth(context); // 你自己写的测试逻辑
}, requiredBy: WellKnownPipelineSteps.Deploy); // 告诉 Aspire 这个步骤是必须的

// 正常的资源声明
var database = builder.AddPostgres("myapp-db");
builder.AddProject<Api>("api").WithReference(database);
```



## Service Discovery

[官方相关文档](https://aspire.dev/zh-cn/fundamentals/service-discovery/)

**定义**：微服务之间互相寻找并获取对方网络地址(IP和端口)的机制

**核心思想**：**用名字代替具体的 IP/端口**，以应对微服务地址动态变化的问题

Aspire的服务发现主要依赖于.WithReference()扩展方法

**隐式服务发现 (Implicit service discovery by reference)：**

```c#
var catalog = builder.AddProject<Projects.CatalogService>("catalog");
var basket = builder.AddProject<Projects.BasketService>("basket");

// Frontend 引用了 basket 和 catalog
var frontend = builder.AddProject<Projects.MyFrontend>("frontend")
                      .WithReference(basket)
                      .WithReference(catalog);
/*
AppHost 启动时，为 catalog 和 basket 分配了动态端口
因为 frontend 使用了 .WithReference()，Aspire 会在启动 frontend 时，自动生成特定的环境变量或配置
frontend 内部的代码在发起 HTTP 请求时，不需要知道真实的端口
在 frontend 的代码里，调用代码长这样：
*/
// 注意这里的 BaseAddress 是 http://basket，这就是服务发现的魔力！
builder.Services.AddHttpClient<BasketServiceClient>(
    client => client.BaseAddress = new("http://basket"));
//当看到请求地址是 http://basket 时，它会去查本地的环境变量/配置通讯录，然后把请求转发过去
```



**命名端点 (Named endpoints)**

**概念**：有时候，一个微服务不仅仅暴露一个API端口。例如：端口 8080：提供给其他微服务调用的主业务 API。端口 9999：提供给运维人员查看的监控 Dashboard 或者内部管理 API。

```c#
//可以在AppHost中明确指定一个名字为dashboard的端点
var basket = builder.AddProject<Projects.BasketService>("basket")
                    .WithHttpsEndpoint(port: 9999, name: "dashboard"); // 暴露名为 dashboard 的特定端点

//////////////////////////////////////////////////////////调用方使用
//在进行服务发现时，你只需要在服务名字前面加上 _端点名. 即可：
// 访问主业务 API (默认端点)
builder.Services.AddHttpClient<BasketServiceClient>(
    client => client.BaseAddress = new("https+http://basket"));

// 访问监控 Dashboard 端口
builder.Services.AddHttpClient<BasketServiceDashboardClient>(
    client => client.BaseAddress = new("https+http://_dashboard.basket")); // 注意 _dashboard 这个前缀
```



## Service Defaults 

[官方相关文档](https://aspire.dev/zh-cn/fundamentals/service-defaults/)

什么是服务默认配置：

当使用.net Aspire模板创建一个解决方案时，会自动生成一个独立的项目，通常叫：[你的应用名].ServiceDefaults。这个项目**本质上是一个共享的类库**。里面装着**微服务的基础设施标准配置**(比如配置好 OpenTelemetry 遥测、健康检查和服务发现）

使用：在每个微服务项目中的Program.cs里，写**builder.AddServiceDefaults();** 



在ServiceDefaults中的Extensions.cs 文件，可以看出主要干四件事：

1. **配置遥测与链路追踪** (ConfigureOpenTelemetry)
2. **添加默认的健康检查** (AddDefaultHealthChecks)
3. **开启服务发现** (AddServiceDiscovery)
4. **配置具备弹性的 HTTP 客户端** (ConfigureHttpClientDefaults)（重试机制）





## Launch Profiles 

[官方文档](https://aspire.dev/zh-cn/fundamentals/launch-profiles/)





## Health checks

[官方文档](https://aspire.dev/zh-cn/fundamentals/health-checks/)



**微服务内部的健康检查端点 (Application Health Check Endpoints)**





**AppHost 视角的资源健康检查 (AppHost Resource Health Checks)**

通过AppHost 内部配置的健康检查来知道数据库或者别的资源到底有没有真正启动好，之后才能  ".WaitFor(postgres)"

```c#
var catalogApi = builder.AddContainer("catalog-api", "my-docker-image")
                        .WithHttpEndpoint(targetPort: 8080)
                        // 告诉 AppHost：去访问这个容器的 /health 接口
                        .WithHttpHealthCheck("/health"); 

// Frontend 必须等待 catalogApi 的 /health 接口返回 200 之后，才会开始启动
builder.AddProject<Projects.WebApp>("webapp")
       .WithReference(catalogApi)
       .WaitFor(catalogApi);
```





## Telemetry

[官方文档](https://aspire.dev/zh-cn/fundamentals/telemetry/)

遥测：Aspire集成自动设置日志记录、跟踪和指标配置-这些配置被称为可观测性的支柱

可观测性的三大支柱：

1. **Logging (日志)**：记录“发生了什么”。比如“用户 A 登录成功”、“数据库连接超时”。日志是离散的文本信息，主要用来诊断具体的细节错误
2. **Metrics (指标)**：记录“宏观状态”，表现为简单的数值。比如当前的 CPU 占用率、每秒 HTTP 请求量 (QPS)、内存使用量。指标数据量很小，非常适合用来**触发报警**（比如当 CPU 占用率连续 5 分钟超过 90% 时发邮件）
3. **Tracing (链路追踪)**：记录“请求的完整轨迹”。**这是微服务中最核心的监控！** 假设一个下单请求的完整链路是：`前端 -> 订单网关 -> 订单服务 -> 库存服务 -> 数据库`。Tracing 会给这个请求生成一个唯一的 ID (TraceId)。通过这个 ID，你可以清楚地看到这个请求在每一跳花了多少毫秒，到底是库存服务慢了，还是数据库慢了



Aspire实现遥测的原理：

在**Service Defaults**提到过builder.AddServiceDefaults() 里面调用了 ConfigureOpenTelemetry()，它会自动监听.NET内部的API(如：ILogger收集日志，Activity收集链路追踪，Meter收集指标)，并将数据导出



**本地开发时的遥测黑科技**

在Aspire中，启动时，将发生一下工作流程：

1. **仪表盘和开发**者控制平面 (DCP) 启动 — Aspire 仪表盘和开发者控制平面 (DCP) 启动
2. **自动注入环境变量**：AppHost 会“偷偷地”给你所有的微服务项目注入一组 OpenTelemetry 标准的环境变量。其中最关键的是：
   - `OTEL_SERVICE_NAME=myfrontend` (告诉遥测系统，我是前端微服务)
   - `OTEL_EXPORTER_OTLP_ENDPOINT=http://localhost:4318` (告诉微服务：**把你们的遥测数据统统发送到 Dashboard 所在的这个端口**)
3. **数据展现：** 你的微服务开始运行，不断地向 Dashboard 吐出日志、指标和链路。你只要打开浏览器，就能实时看到整个系统的运行脉络



在**部署**时：Aspire会停止提供本地的Dashboard。此时，只需要在云平台的配置中把 `OTEL_EXPORTER_OTLP_ENDPOINT` 这个环境变量，指向你们公司自己的监控服务器地址即可。c#业务代码一行都不用动





## Inner-loop networking overview

[内环网络概述的官方文档](https://aspire.dev/zh-cn/fundamentals/networking-overview/)

Aspire网络管理的四大核心组件

1. **Launch profiles (启动配置)**：定义了期望在哪些端口上运行
2. **Endpoints (端点)**：端点是应用程序与其依赖的服务（例如数据库、消息队列或 API）之间的连接。端点提供服务名称、主机端口、协议和环境变量等信息。可以**隐式**地（通过启动配置文件）或**显式**地（通过调用）向应用程序添加端点`WithEndpoint`
3. **Kestrel 配置**：针对 ASP.NET Core 应用，Aspire 会自动读取和配置 Kestrel Web 服务器的监听端点
4. **Proxies (反向代理)**：当你为一个服务声明了端点，Aspire 不会直接把应用的真实端口暴露出来。相反，它会启动一个轻量级的“反向代理”。请求先打到代理上，代理再把流量转发到应用真实的、可能随机分配的后台端口上





## External parameters

[官方文档](https://aspire.dev/zh-cn/fundamentals/external-parameters/)

在 Aspire 的 AppHost 中，`Parameter` (参数) 是一种特殊的**资源**。它代表了一个可以在运行时外部传入的值（可以是普通字符串、连接字符串，或者是机密的 Secret）

如何定义和使用：

**在AppHost里声明参数**

```c#
var builder = DistributedApplication.CreateBuilder(args);

// 声明一个名为 "example-parameter" 的参数
var myParam = builder.AddParameter("example-parameter-name");

// 把这个参数作为环境变量，传递给你的 API 微服务
builder.AddProject<Projects.ApiService>("api")
       .WithEnvironment("MY_API_URL", myParam);
```

**在本地提供这个参数的值**

```c#
//Aspire 会默认去 AppHost 的 appsettings.json 里的 "Parameters" 节点寻找同名配置：
{
  "Parameters": {
    "example-parameter-name": "https://dev.example.com"
  }
}
```

**在微服务中读取：**你的 API 项目根本不需要知道什么是 Aspire。它只需要像平常一样读取环境变量 `"MY_API_URL"` 就可以了



敏感信息处理：

```c#
// secret: true 是关键
var secretParam = builder.AddParameter("my-secret-key", secret: true);
```



动态构建连接字符串

```c#
var postgres = builder.AddPostgres("postgres");
var database = postgres.AddDatabase("db"); // 这是动态容器生成的连接字符串

// 用 ReferenceExpression.Create 进行安全的字符串拼接！
var pgConnectionString = builder.AddConnectionString(
    "pgdatabase",
    ReferenceExpression.Create($"{database};Include Error Details=true"));

builder.AddProject<Projects.CustomerAPI>("customerapi")
       .WithReference(pgConnectionString);
```





## 使用卷持久化数据

[官方文档](https://aspire.dev/zh-cn/fundamentals/persist-data-volumes/)

容器本身是"无状态、阅后即焚"的，想要保存数据，就必须把数据写到容器外面(物理机硬盘上)

Aspire 提供了两种挂载方式：

1. **Volumes (数据卷 - 推荐)**
   - **是什么：** 由 Docker 引擎全权管理的一块本地硬盘空间。你不知道它具体在 C 盘还是 D 盘的哪个深层目录，但 Docker 知道。
   - **特点：** 性能极高，极其安全。**这是 Aspire 推荐的做法。**
2. **Bind Mounts (绑定挂载)**
   - **是什么：** 强制把容器里的某个目录，映射到你电脑上一个**明确的绝对路径**（比如 `D:\MyTestDatabase`）。
   - **特点：** 适合那种你需要用 Windows 资源管理器直接去查看或修改文件的场景。



如何配置数据持久化

方法一：使用默认的数据卷

```c#
var builder = DistributedApplication.CreateBuilder(args);

// 给数据库加上持久化数据卷
var sql = builder.AddSqlServer("sql")
                 .WithDataVolume() 
                 .AddDatabase("sqldb");
```

方法二：使用绑定挂载 (指定绝对路径)

```c#
var sql = builder.AddSqlServer("sql")
                 // 强制映射到本机的 C:\SqlServer\Data
                 .WithDataBindMount(source: @"C:\SqlServer\Data") 
                 .AddDatabase("sqldb");
```

注意：密码不同步导致数据库无法挂载

Aspire在每次启动都会随机生成一个复杂的密码。如果数据库数据被持久化下来了，数据库内部已经记住了第一次启动时的密码，第二次启动时，Aspire又生成了一个新密码进去，但持久化的数据库文件发现密码对不上，容器就会直接崩溃

解决方案：

固定一个**外部参数** **(External Parameter)**，并把它存到本地的用户机密 (User Secrets) 里

```c#
// 1. 声明一个密码参数（标记为 secret）
var sqlPassword = builder.AddParameter("sql-password", secret: true);

// 2. 把这个固定密码传给数据库容器
var sql = builder.AddSqlServer("sql", password: sqlPassword)
                 .WithDataVolume() // 开启持久化
                 .AddDatabase("sqldb");
```

然后在 AppHost 目录下执行这句命令，把密码固定写死在你本机的安全区：dotnet user-secrets set Parameters:sql-password "MySuperSecretPassword123!"





## Resource annotations

[官方文档](https://aspire.dev/zh-cn/fundamentals/annotations-overview/)

注解是 Aspire 中一项关键的扩展机制，它允许您将元数据和行为附加到资源上。注解提供了一种方法，可以自定义资源在整个应用程序生命周期中的配置、部署和管理方式

什么是注释：

Aspire 中的注解是实现了接口的对象`IResourceAnnotation`。它们附加到资源上，以提供额外的元数据、配置或行为。Aspire 技术栈的各个部分都会使用注解，包括：

- 用于显示自定义 URL 和命令的控制面板。
- 用于生成基础设施即代码的部署工具。
- 用于配置运行时行为的宿主层。
- 资源检查的测试基础设施。

每个注解都与特定的资源相关联，并且可以包含扩展该资源功能所需的任何数据或行为。



## Aspire app lifecycle guide

[官方文档](https://aspire.dev/zh-cn/fundamentals/app-lifecycle/)