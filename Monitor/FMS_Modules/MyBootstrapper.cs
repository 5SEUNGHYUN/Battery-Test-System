using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Nancy;
using Nancy.Configuration;
using Nancy.Json;

namespace Monitor
{
    internal class MyBootstrapper : DefaultNancyBootstrapper
    {
        public override void Configure(INancyEnvironment environment)
        {            
            environment.Json(retainCasing:true);
            base.Configure(environment);
        }
    }
}
