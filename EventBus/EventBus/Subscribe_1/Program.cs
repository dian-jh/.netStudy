using EventBus.Abstractions;
using EventBus.Events;
using EventBusRabbitMQ;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using RabbitMQ.Client;
using Subscribe_1;
using System.Diagnostics.CodeAnalysis;

var services = new ServiceCollection();

// 1. 基础配置
services.AddLogging(configure => configure.AddConsole());
services.Configure<EventBusOptions>(options => {
    options.SubscriptionClientName = "test_consumer_queue";
    options.RetryCount = 5;
});

// 2. 注册 RabbitMQ 连接
var factory = new ConnectionFactory()
{
    HostName = "localhost",
    UserName = "Admin",
    Password = "123456",
};
IConnection connection = await factory.CreateConnectionAsync();
services.AddSingleton<IConnection>(connection);

// 3. 基础设施注册
services.AddSingleton<RabbitMQTelemetry>();
services.AddSingleton<EventBusSubscriptionInfo>();
services.AddOptions<EventBusSubscriptionInfo>();

// 4. 链式调用注册 (这里现在能跑通了)
services.AddEventBus()
        .AddSubscription<SenderMessageIntegrationEvent, SenderMessageIntegrationEventHandler>();

// 5. 构建并启动
var serviceProvider = services.BuildServiceProvider();

// 这里的逻辑微调：从 IHostedService 获取，确保生命周期一致
var hostedService = serviceProvider.GetRequiredService<IHostedService>();
await hostedService.StartAsync(default);

Console.WriteLine("--- 消费者已启动，正在等待消息... ---");

while (true) { await Task.Delay(1000); }

// --- 核心脚手架：将 eShop 的复杂逻辑封装成简单的扩展方法 ---

public interface IEventBusBuilder
{
    IServiceCollection Services { get; }
}

internal class EventBusBuilder(IServiceCollection services) : IEventBusBuilder
{
    public IServiceCollection Services => services;
}

public static class EventBusExtensions
{
    // 对应 services.AddEventBus()
    public static IEventBusBuilder AddEventBus(this IServiceCollection services)
    {
        services.AddSingleton<IEventBus, RabbitMQEventBus>();
        // 关键：把 RabbitMQEventBus 同时注册为 HostedService
        services.AddHostedService(sp => (RabbitMQEventBus)sp.GetRequiredService<IEventBus>());
        return new EventBusBuilder(services);
    }

    // 对应 .AddSubscription<T, TH>()
    // 这就是你之前代码里“消失”的那个方法，必须写在这里！
    public static IEventBusBuilder AddSubscription<T, [DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)] TH>(this IEventBusBuilder eventBusBuilder)
        where T : IntegrationEvent
        where TH : class, IIntegrationEventHandler<T>
    {
        // 1. 注册 Handler 到 DI 容器（使用 Keyed Service）
        eventBusBuilder.Services.AddKeyedTransient<IIntegrationEventHandler, TH>(typeof(T));

        // 2. 将事件类型存入映射字典，供 RabbitMQEventBus 运行时查询
        eventBusBuilder.Services.Configure<EventBusSubscriptionInfo>(o => {
            o.EventTypes[typeof(T).Name] = typeof(T);
        });

        return eventBusBuilder;
    }
}