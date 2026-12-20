using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Microsoft.Extensions.Configuration;

namespace Infrastructure.Persistence.Configuration
{
    public class AppConfig
    {
        public static IConfiguration Build()
        {
            return new ConfigurationBuilder()
                .AddUserSecrets(Assembly.GetEntryAssembly())
                .Build();

        }

    }
}
