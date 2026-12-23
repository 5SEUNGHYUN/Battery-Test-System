using System;
using System.Globalization;
using System.Resources;

namespace Monitor.userclass
{
    public static class ResourceManagerHelper
    {
        public static string GetString(string key, string culture)
        {
            var resourceManager = new ResourceManager("Monitor.Translation.Translation", typeof(ResourceManagerHelper).Assembly);
            var cultureInfo = new CultureInfo(culture);
            return resourceManager.GetString(key, cultureInfo);
        }
    }
}
