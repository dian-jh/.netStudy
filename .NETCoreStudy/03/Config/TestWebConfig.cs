using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Config
{
    class TestWebConfig
    {
        private IOptionsSnapshot<WebConfig> optWC;
        public TestWebConfig(IOptionsSnapshot<WebConfig> optWC)
        {
            this.optWC = optWC;
        }

        public void Test()
        {
            var wc = optWC.Value;
            Console.WriteLine(wc.conn1.connectionString);
            Console.WriteLine(wc.config.Age);
            Console.WriteLine(wc.config.proxy.Address);
        }
    }
}
