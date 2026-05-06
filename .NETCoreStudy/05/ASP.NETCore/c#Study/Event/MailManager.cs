using System;
using System.Collections.Generic;
using System.Text;

namespace c_Study.Event;
/// <summary>
/// 这是一个标准的事件的正规写法，发布者、订阅者、事件参数、事件触发方法；
/// </summary>
public class MailManager
{
    public event EventHandler<NewMailEventArgs> NewMail;

    protected virtual void OnNewMail(NewMailEventArgs e)
    {
        e.Raise(this, ref NewMail);
    }

    public void SimulateNewMail(String From, String To, String Subject)
    {
        Console.WriteLine("Simulate new mail received.");
        NewMailEventArgs args = new NewMailEventArgs(From, To, Subject);
        OnNewMail(args);// Trigger the event to notify subscribers
    }
}
