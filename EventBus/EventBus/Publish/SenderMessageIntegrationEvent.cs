using EventBus.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Publish;

public record SenderMessageIntegrationEvent(string from, string to, string @object): IntegrationEvent;
