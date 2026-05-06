using System;
using System.Collections.Generic;
using System.Text;

namespace c_Study.Event;

internal class Fax
{
    public void Faxmsg(Object sender, NewMailEventArgs e)
    {
        Console.WriteLine("Fax received.");
        Console.WriteLine($"Message: {e.From}, {e.To},{e.Subject}");
    }

    public Fax(MailManager mm)
    {
        mm.NewMail += Faxmsg;// Subscribe to the NewMail event of MailManager
    }
}
