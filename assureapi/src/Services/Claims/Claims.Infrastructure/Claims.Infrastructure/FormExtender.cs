using Claims.DataModel;

namespace Claims.Infrastructure
{
    public class FormExtender
    {
        //Wrap an internal FormBase object
#pragma warning disable S2933
#pragma warning disable S4487 // Fields that are only assigned in the constructor should be "readonly"
        private FormBase m_FormBase = null;
#pragma warning restore S2933 // Fields that are only assigned in the constructor should be "readonly"
#pragma warning disable S2933 // Fields that are only assigned in the constructor should be "readonly"
// Add readonly modifier
        private DataEntryFormBase m_pFormDataEntry = null;
#pragma warning restore S4487 // Add readonly modifier
#pragma warning restore S2933 // Fields that are only assigned in the constructor should be "readonly"

        //Expose flag for checking if DM object is available...
        public bool HasDataObject
        {
            get
            {
                if (m_pFormDataEntry == null)
                    return false;
#pragma warning disable S2219 // Runtime type checking should be simplified
                return (m_pFormDataEntry.m_objData as DataObject) != null;
#pragma warning restore S2219 // Runtime type checking should be simplified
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
            m_FormBase = formBase;
            m_pFormDataEntry = formBase as DataEntryFormBase;
        }
    }
}