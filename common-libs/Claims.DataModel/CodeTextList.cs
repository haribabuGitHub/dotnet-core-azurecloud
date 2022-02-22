using System.Collections;
namespace Claims.DataModel
{
    /// <summary>
    /// The base class for an iteratable collection used to represent 1 to many record 
    /// relationships from the parent side.
    /// </summary>
    public class CodeTextList : DataRoot, IEnumerable
	{
		internal Hashtable m_values = new Hashtable();
		private readonly string m_itemTypeName="CodeTextItem";
		internal CodeTextList(bool isLocked,Context context):base(isLocked, context){(this as IDataModel).Initialize(isLocked, context);}
		public virtual  CodeTextItem AddNew()
		{
			CodeTextItem obj= (this.Context.Factory.GetDataModelObject(m_itemTypeName,true) as CodeTextItem);
			obj.Parent = this.Parent;
			return Add(obj);
		}

		public CodeTextItem Add(CodeTextItem obj)
		{

			m_values.Add(obj.GetHashCode(),obj);
			base.m_DataChanged= true;
			if(this.Parent is Code)
				obj.CodeId = (this.Parent as Code).CodeId;
			return obj;
		}
	
		public bool Remove(int codeId, int langId)
		{
			bool bRet = false;
			foreach(CodeTextItem obj in this)
				if(obj.CodeId == codeId && obj.LanguageCode== langId)
				{
					Remove(obj);
					bRet = true;
				}
			return bRet;
		}
		public bool Remove(CodeTextItem obj)
		{
			if(m_values.Contains(obj.GetHashCode()))
				m_values.Remove(obj.GetHashCode());
			return true;
		}

		private CodeTextItem  this[int hashValue]
		{
			get
			{
				if(m_values.Contains(hashValue))
					return (CodeTextItem) m_values[hashValue];
				else
					return (CodeTextItem) null;
			}
		}
		public int Count{	get{return this.m_values.Count;}
		}
		#region Enumeration Implementation
		IEnumerator IEnumerable.GetEnumerator(){return new CodeTextListEnumerator(this);}
		class CodeTextListEnumerator : IEnumerator
		{
			int m_iPos = -1;
            readonly CodeTextList m_parent = null;
            readonly object[] keys = null;

			internal CodeTextListEnumerator(CodeTextList parent)
			{
				m_parent = parent;
				keys = new object[m_parent.m_values.Keys.Count];
				m_parent.m_values.Keys.CopyTo(keys, 0);
			}
			public void Reset()
			{
				m_iPos = -1;
			}

			public object Current
			{
				get
				{
					if (m_iPos < 0 || m_iPos >= keys.Length)
						return null;
					return m_parent[(int)keys[m_iPos]];
				}
			}

			public bool MoveNext()
			{
				m_iPos++;
				return !(m_iPos < 0 || m_iPos >= keys.Length);
			}
		}
		#endregion

		override public  bool DataChanged
		{
			get
			{
				if (base.m_DataChanged)
					return true;

				foreach(CodeTextItem obj in this)
					if(obj.DataChanged)
						return true;
				return false;
			}
			set
			{
				base.m_DataChanged= value;
				foreach(CodeTextItem obj in this)
					obj.DataChanged = value;
			}
		}
	}
}