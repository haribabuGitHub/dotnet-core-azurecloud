using System.Configuration;

namespace Claims.Cache
{
	public class UserMapElement : ConfigurationElement
	{
		private static readonly ConfigurationProperty s_RmxUser = new ConfigurationProperty("RmxUser", typeof(string), null, ConfigurationPropertyOptions.IsRequired);
		private static readonly ConfigurationProperty s_AcrosoftUserId = new ConfigurationProperty("AcrosoftUserId", typeof(string), null, ConfigurationPropertyOptions.None);
		private static readonly ConfigurationProperty s_AcrosoftPassword = new ConfigurationProperty("AcrosoftPassword", typeof(string), null, ConfigurationPropertyOptions.IsRequired);
		private static readonly ConfigurationProperty s_ClientId = new ConfigurationProperty("ClientId", typeof(string), null, ConfigurationPropertyOptions.IsRequired);//add by mbegum6 for Supporting Acrosoft in MT-Environments for RMA-53858
		private static readonly ConfigurationPropertyCollection s_properties =
			new ConfigurationPropertyCollection
			{
				s_RmxUser,
				s_AcrosoftUserId,
				s_AcrosoftPassword,
				s_ClientId,
			};

		public string RmxUser
		{
			get { return (string)base[s_RmxUser]; }
			set { base[s_RmxUser] = value; }
		}

		public string AcrosoftUserId
		{
			get { return (string)base[s_AcrosoftUserId]; }
			set { base[s_AcrosoftUserId] = value; }
		}

		public string AcrosoftPassword
		{
			get { return (string)base[s_AcrosoftPassword]; }
			set { base[s_AcrosoftPassword] = value; }
		}

		//start by mbegum6 for Supporting Acrosoft in MT-Environments for RMA-53858
		public string ClientId
		{
			get { return (string)base[s_ClientId]; }
			set { base[s_ClientId] = value; }
		}
		//end by mbegum6 for Supporting Acrosoft in MT-Environments for RMA-53858
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return s_properties;
			}
		}
	}
}