using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml;

namespace Config
{
    class FXConfigProvider : FileConfigurationProvider
    {

        public FXConfigProvider(FileConfigurationSource source) : base(source)
        {
        }

        public override void Load(Stream stream)
        {
            var data = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.Load(stream);
            var csNodes = xmlDoc.SelectNodes("/configuration/connectionStrings/add");
            foreach(XmlNode xmlNode in csNodes.Cast<XmlNode>())
            {
                string name = xmlNode.Attributes["name"].Value;
                string connectionString = xmlNode.Attributes["connectionString"].Value;
                var attProviderName = xmlNode.Attributes["providerName"];
                //映射成name为主节点，其他两个为从节点
                //[conn1:{connectionString:"asdfa",providerName:"mysql"},
                //conn2:{connectionString:"22222222",providerName:"mysql"}]
                data[$"{name}:connectionString"] = connectionString;


                if (attProviderName != null)
                {
                    data[$"{name}:providerName"] = attProviderName.Value;
                }
            }


            var asNodes = xmlDoc.SelectNodes("/configuration/appSettings/add");
            foreach (XmlNode xmlNode in asNodes.Cast<XmlNode>())
            {
                string key = xmlNode.Attributes["key"].Value;
                key = key.Replace(",", ":");
                string value = xmlNode.Attributes["value"].Value;
                data[key] = value;              
            }

            this.Data = data;
        }
    }
}
