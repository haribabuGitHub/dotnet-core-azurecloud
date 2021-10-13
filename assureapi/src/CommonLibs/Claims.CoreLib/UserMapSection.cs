using System.Configuration;

namespace Claims.Cache
{
	public class UserMapSection : ConfigurationSection
	{
		private static readonly ConfigurationProperty s_SectionName = new ConfigurationProperty("name", typeof(string), null, ConfigurationPropertyOptions.None);
		private static readonly ConfigurationProperty s_UserMapElement = new ConfigurationProperty("", typeof(UserMapElementCollection), null, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsDefaultCollection);
		private static readonly ConfigurationPropertyCollection s_properties = new ConfigurationPropertyCollection
			{
				s_SectionName,
				s_UserMapElement,
			};

		public string Name
		{
			get { return (string)base[s_SectionName]; }
			set { base[s_SectionName] = value; }
		}

		public UserMapElementCollection UserMap
		{
			get { return (UserMapElementCollection)base[s_UserMapElement]; }
		}

		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return s_properties;
			}
		}
	}
}