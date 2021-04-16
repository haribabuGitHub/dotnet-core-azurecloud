using System.Configuration;

namespace Claims.Common
{
    public class NameValueSection : ConfigurationSection
    {
        [ConfigurationProperty("", IsDefaultCollection = true)]
        public NameValueConfigurationCollection Settings
        {
            get { return (NameValueConfigurationCollection)base[""]; }
        } // property Settings

    }
}
