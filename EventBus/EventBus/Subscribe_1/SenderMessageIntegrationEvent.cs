using EventBus.Events;
using System;
using System.Collections.Generic;
using System.Text;

namespace Subscribe_1;

public record SenderMessageIntegrationEvent(string from, string to, string @object) : IntegrationEvent;