using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;

namespace Config
{
    static class FXConfigExtensions
    {
        public static IConfigurationBuilder AddFXConfig(this IConfigurationBuilder cb, 
            string path =null)
        {
            if (path == null) path = "web.config";
            cb.Add(new FXConfigSource() { Path = path });
            return cb;
        }
    }
}
