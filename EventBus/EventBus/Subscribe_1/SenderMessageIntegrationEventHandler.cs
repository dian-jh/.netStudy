using EventBus.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Subscribe_1;

public class SenderMessageIntegrationEventHandler : IIntegrationEventHandler<SenderMessageIntegrationEvent>
{
    public Task Handle(SenderMessageIntegrationEvent @event)
    {
        Console.WriteLine($"[收到消息通知]");
        Console.WriteLine($"发送人: {@event.from}");
        Console.WriteLine($"接收人: {@event.to}");
        Console.WriteLine($"内容是: {@event.@object}");

        return Task.CompletedTask;
    }
}