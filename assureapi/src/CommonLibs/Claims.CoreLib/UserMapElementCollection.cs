using System.Configuration;

namespace Claims.Cache
{
	public class UserMapElementCollection : ConfigurationElementCollection
	{
		#region Constructor
		public UserMapElementCollection()
		{
		}
		#endregion

		#region Properties
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}
		protected override string ElementName
		{
			get
			{
				return "UserMap";
			}
		}

		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return new ConfigurationPropertyCollection();
			}
		}
		#endregion

		#region Indexers
		public UserMapElement this[int index]
		{
			get
			{
				return (UserMapElement)base.BaseGet(index);
			}
			set
			{
				if (base.BaseGet(index) != null)
				{
					base.BaseRemoveAt(index);
				}
				base.BaseAdd(index, value);
			}
		}

		public new UserMapElement this[string name]
		{
			get
			{
				return (UserMapElement)base.BaseGet(name);
			}
		}
		#endregion

		#region Methods
		public void Add(UserMapElement item)
		{
			base.BaseAdd(item);
		}

		public void Remove(UserMapElement item)
		{
			base.BaseRemove(item);
		}

		public void RemoveAt(int index)
		{
			base.BaseRemoveAt(index);
		}
		#endregion

		#region Overrides
		protected override ConfigurationElement CreateNewElement()
		{
			return new UserMapElement();
		}

		protected override object GetElementKey(ConfigurationElement element)
		{
			return (element as UserMapElement).RmxUser + (element as UserMapElement).ClientId;
		}
		#endregion
	}
}
