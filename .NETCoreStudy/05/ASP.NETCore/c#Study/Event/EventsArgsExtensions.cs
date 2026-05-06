using System;
using System.Collections.Generic;
using System.Text;

namespace c_Study.Event;

public static class EventsArgsExtensions
{
    public static void Raise<TEventArgs>(this TEventArgs e, Object sender, ref EventHandler<TEventArgs> eventDelegate)
    {
        EventHandler<TEventArgs> temp = Volatile.Read(ref eventDelegate);
        Console.WriteLine("Notifying subscribers about new mail...");
        temp?.Invoke(sender, e);
    }
}
