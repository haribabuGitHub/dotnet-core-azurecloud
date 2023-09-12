using Claims.DataModel;

namespace Claims.Infrastructure
{
    public class FormExtender
    {
        private readonly DataEntryFormBase m_pFormDataEntry = null;

        //Expose flag for checking if DM object is available...
        public bool HasDataObject
        {
            get
            {
                if (m_pFormDataEntry == null)
                    return false;
                return m_pFormDataEntry.m_objData is DataObject;
            }
        }
        //Expose DM object if available.
        public DataObject DataObject
        {
            get
            {
                if (m_pFormDataEntry == null)
                    return null;

                return m_pFormDataEntry.m_objData as DataObject;
            }
        }

        internal FormExtender(FormBase formBase)
        {
            m_pFormDataEntry = formBase as DataEntryFormBase;
        }
    }
}