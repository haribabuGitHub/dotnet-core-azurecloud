using System;
using System.Reflection;
using Claims.Common;
using Claims.ExceptionTypes;

namespace Claims.DataModel
{
	/// <summary>
	/// DataLazyLoader wraps an object and any information it will  take to successfully 
	/// create and initialize that object on demand.
	/// </summary>
	internal class DataLazyLoader : DataRoot
	{
		[Flags()]
		internal  enum LoaderStatus
		{
			None = 0,
			TYPE_SELECTED = 2,
            RECORD_KEY_SELECTED = 4,
			PARENT_SELECTED = 8,
			INSTANCE_SELECTED = 16,
			FULLY_CACHED = 32,
			SQL_TEMPLATE_SELECTED = 64
		}
		DataObject m_anyObject = null;
		Type m_anyType = null;
		object m_keyValue = null;

        internal DataLazyLoader(bool isLocked, Context context):base(isLocked, context)
		{
		}
		internal void Initialize(DataObject  targetValue, object recordKeyValue, DataObject parentObject)
		{

			if(Status != 0)
				return;

			Status = 0;
			if(targetValue !=null)
			{	
				m_anyType =  targetValue.GetType();
				Status |= LoaderStatus.TYPE_SELECTED;
				m_anyObject = targetValue;
				Status |= LoaderStatus.INSTANCE_SELECTED;
			}
			if(parentObject !=null)
			{
				base.Parent = parentObject;
				Status |= LoaderStatus.PARENT_SELECTED;
			}
			if(recordKeyValue !=null)
			{	
				m_keyValue = recordKeyValue;
				Status |= LoaderStatus.RECORD_KEY_SELECTED;
			}
		}

		internal object KeyValue
		{
			get{return m_keyValue;}
			set
			{
				if(! base.Locked)
				{
						m_keyValue = value;
						Status |= LoaderStatus.RECORD_KEY_SELECTED;
				}
			}
		}

        internal LoaderStatus Status { get; set; } = 0;


        internal DataObject Instance
		{
			get
            {
                if ((Status & LoaderStatus.FULLY_CACHED) != 0)
                {
                    return m_anyObject;
                }

                // Check for Error Conditions...
                ValidateStatus();
                //We have enough info
                if ((Status & LoaderStatus.INSTANCE_SELECTED) == 0) //Need an instance of inner object.
                {
                    string s = m_anyType.Name;
                    s = s[(s.LastIndexOf(".") + 1)..];
                    m_anyObject = base.Context.Factory.GetDataModelObject(s, true) as DataObject;
                    Status |= LoaderStatus.INSTANCE_SELECTED;
                }

                if ((Status & LoaderStatus.PARENT_SELECTED) != 0 && base.Parent != null)
                    m_anyObject.Parent = base.Parent;

                m_anyObject.MoveTo((int)m_keyValue);
                Status = LoaderStatus.FULLY_CACHED;
                return m_anyObject;
            }

        }

        private void ValidateStatus()
        {
            if (Status == LoaderStatus.None)
                throw new RMAppException(Globalization.GetString("DataLazyLoader.Instance.EmptyException"));
            else if ((Status & LoaderStatus.RECORD_KEY_SELECTED) == 0)
                throw new RMAppException(Globalization.GetString("DataLazyLoader.Instance.MissingRecordKeyException"));
            else if ((Status & LoaderStatus.TYPE_SELECTED) == 0)
                throw new RMAppException(Globalization.GetString("DataLazyLoader.Instance.MissingTypeException"));
            else if (((Status & LoaderStatus.SQL_TEMPLATE_SELECTED) == 0) && (m_anyType.Name.IndexOf("DataSimpleList") >= 0))
                throw new RMAppException(Globalization.GetString("DataLazyLoader.Instance.MissingSQLTemplateException"));
        }
    }
}
