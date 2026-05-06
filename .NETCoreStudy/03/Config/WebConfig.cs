using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Config
{
    class WebConfig
    {
        public ConnectStr conn1 {  get; set; }
        public ConnectStr zhoudian {  get; set; }

        public Config config { get; set; }
    }


    class ConnectStr
    {
        public string connectionString {  get; set; }
        public string providerName {  get; set; }
    }

    class Config
    {
        public string Name { get; set; }
        public int Age { get; set; }
        public Proxy proxy { get; set; }
    }

    class Proxy
    {
        public string Address { get; set; }
        public int Port { get; set; }
        public int[] Ids { get; set; }
    }
}
