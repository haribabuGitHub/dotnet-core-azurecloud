using Claims.Common;
using Claims.DataModel;
using System;

namespace Claims.Infrastructure
{
    public class ListFormBase : FormBase
    {
        public ListFormBase(FormDataAdaptor fda) : base(fda)
        {
            m_fda = fda;
        }
        private object m_objDataList;
        public string ClassName { get; set; }
        public virtual void BeforeAddNew(ref bool Cancel) {}
        public virtual void AfterAddNew() {}
        public virtual void BeforeMoveFirst(ref bool Cancel) {}
        public virtual void AfterMoveFirst() {}
        public virtual void OnParentFormChanged() {}

        override public void UpdateForm()
        {
            try
            {
                OnUpdateForm();
                m_DataChanged = false;
            }
            catch (Exception e)
            {
                Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.UpdateForm.Exception", base.ClientId), BusinessAdaptorErrorType.Error);
            }
        }
        public DataCollection DataList
        {
            set
            {
                m_objDataList = value;
                (m_objDataList as DataCollection).BulkLoadFlag = true;
            }
            get { return m_objDataList as DataCollection; }
        }
        public INavigation Navigation
        {
            get { return m_objDataList as INavigation; }
        }
        public IPersistence Persistence
        {
            get { return m_objDataList as IPersistence; }
        }
    }
}