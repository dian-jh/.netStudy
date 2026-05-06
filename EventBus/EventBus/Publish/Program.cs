using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using EventBusRabbitMQ;
using EventBus.Abstractions;
using Publish;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

// 1. 创建 DI 容器
var services = new ServiceCollection();

// 2. 模拟/注册基础服务
services.AddLogging(configure => configure.AddConsole());

// 3. 配置 RabbitMQ 连接信息
services.Configure<EventBusOptions>(options =>
{
    options.RetryCount = 5;
    options.SubscriptionClientName = "test_queue"; // 订阅者的名字
});

// 4. 注册 RabbitMQ 官方客户端的连接
var rabbitHost = Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? "localhost";
var rabbitUser = Environment.GetEnvironmentVariable("RABBITMQ_USERNAME") ?? "guest";
var rabbitPassword = Environment.GetEnvironmentVariable("RABBITMQ_PASSWORD") ?? "guest";
var rabbitPortRaw = Environment.GetEnvironmentVariable("RABBITMQ_PORT");
var rabbitPort = int.TryParse(rabbitPortRaw, out var rabbitPortValue) ? rabbitPortValue : 5672;

var factory = new ConnectionFactory()
{
    HostName = rabbitHost,
    Port = rabbitPort,
    UserName = rabbitUser,
    Password = rabbitPassword
};

IConnection connection;
try
{
    connection = await factory.CreateConnectionAsync();
}
catch (AuthenticationFailureException ex)
{
    Console.Error.WriteLine($"RabbitMQ 鉴权失败: {ex.Message}");
    Console.Error.WriteLine($"请检查账号密码（当前 Host={rabbitHost}, User={rabbitUser}），或通过环境变量 RABBITMQ_HOST / RABBITMQ_PORT / RABBITMQ_USERNAME / RABBITMQ_PASSWORD 覆盖。");
    return;
}
catch (BrokerUnreachableException ex)
{
    Console.Error.WriteLine($"RabbitMQ 连接失败: {ex.Message}");
    Console.Error.WriteLine($"请确认 RabbitMQ 已启动且可访问（当前 Host={rabbitHost}, Port={rabbitPort}）。");
    return;
}
services.AddSingleton<IConnection>(connection);

// 5. 注册 eShop 相关的辅助类
services.AddSingleton<RabbitMQTelemetry>();
services.AddSingleton<EventBusSubscriptionInfo>();
services.AddOptions<EventBusSubscriptionInfo>(); // 必须注册这个，否则 IOptions 拿不到值

// 6. 注册 EventBus 实例
services.AddSingleton<IEventBus, RabbitMQEventBus>();

// 7. 构建服务提供者
var serviceProvider = services.BuildServiceProvider();

// 8. 获取 EventBus 并启动（关键！）
var eventBus = serviceProvider.GetRequiredService<IEventBus>() as RabbitMQEventBus;
if (eventBus is null)
{
    Console.Error.WriteLine("未找到 RabbitMQEventBus 实例，请检查 DI 注册。");
    return;
}
// 模拟 HostedService 的启动逻辑，建立物理连接
await eventBus.StartAsync(default);

// 9. 发送消息
var smie = new SenderMessageIntegrationEvent("Alice", "Mini", "Hello!");
await eventBus.PublishAsync(smie);

Console.WriteLine("消息已发送！");
