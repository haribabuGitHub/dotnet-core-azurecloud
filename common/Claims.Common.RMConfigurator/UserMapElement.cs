using System.Configuration;

namespace Claims.Common
{
	public class UserMapElement : ConfigurationElement
	{
		#region Constructors
		static UserMapElement()
		{

			s_RmxUser = new ConfigurationProperty("RmxUser", typeof(string), null, ConfigurationPropertyOptions.IsRequired);

			s_AcrosoftUserId = new ConfigurationProperty("AcrosoftUserId", typeof(string), null, ConfigurationPropertyOptions.None);

			s_AcrosoftPassword = new ConfigurationProperty("AcrosoftPassword", typeof(string), null, ConfigurationPropertyOptions.IsRequired);

			s_ClientId = new ConfigurationProperty("ClientId", typeof(string), null, ConfigurationPropertyOptions.IsRequired);//add by mbegum6 for Supporting Acrosoft in MT-Environments for RMA-53858

			s_properties = new ConfigurationPropertyCollection();

			s_properties.Add(s_RmxUser);
			s_properties.Add(s_AcrosoftUserId);
			s_properties.Add(s_AcrosoftPassword);
			s_properties.Add(s_ClientId);//add by mbegum6 for Supporting Acrosoft in MT-Environments for RMA-53858
		}
		#endregion

		#region Fields
		private static ConfigurationPropertyCollection s_properties;
		private static ConfigurationProperty s_RmxUser;
		private static ConfigurationProperty s_AcrosoftUserId;
		private static ConfigurationProperty s_AcrosoftPassword;
		private static ConfigurationProperty s_ClientId;//add by mbegum6 for Supporting Acrosoft in MT-Environments for RMA-53858
		#endregion

		#region Properties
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
		#endregion
	}
}
