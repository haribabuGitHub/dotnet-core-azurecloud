using Claims.Common;
using Claims.DataModel;
using System;

namespace Claims.Infrastructure
{
    public class DocumentListForm : ListFormBase
    {
        public DocumentListForm(FormDataAdaptor formDataAdaptor) : base(formDataAdaptor)
        {
            this.ClassName = "DocumentList";
            this.objDataList = formDataAdaptor.Factory.GetDataModelObject(ClassName, false) as DataCollection;
        }

        public override void Init()
        {
            objDataList.BulkLoadFlag = true;
            objDataList.SQLFilter = $"USER_ID='{Adaptor.UserLogin.LoginName}'";
            OnUpdateForm();
        }
    }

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


#pragma warning disable S125 // Sections of code should not be commented out
                            //public virtual void BeforeRemove(ref bool Cancel, XmlDocument propertyStore) {; }
                            //public virtual void AfterRemove(XmlDocument propertyStore) {; }

        public virtual void BeforeMoveFirst(ref bool Cancel) {}
#pragma warning restore S125 // Sections of code should not be commented out
        public virtual void AfterMoveFirst() {}
        public virtual void OnParentFormChanged() {}

#pragma warning disable S1185 // Overriding members should do more than simply call the same member in the base class
        public override void UpdateObject()
        {
            base.UpdateObject();
        }
#pragma warning restore S1185 // Overriding members should do more than simply call the same member in the base class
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
        public DataCollection objDataList
        {
            set
            {
                m_objDataList = value;
                (m_objDataList as DataCollection).BulkLoadFlag = true;
            }
            get { return m_objDataList as DataCollection; }
        }
        public INavigation pINav
        {
            get { return m_objDataList as INavigation; }
        }
        public IPersistence pIPer
        {
            get { return m_objDataList as IPersistence; }
        }
        //	public virtual bool AddNew()

#pragma warning disable S125 // Sections of code should not be commented out
                            //	{
                            //		bool bCancel = false;
                            //		try
                            //		{
                            //			m_CurrentAction = enumFormActionType.AddNew;
                            //			if (!Adaptor.userLogin.IsAllowedEx(m_SecurityId, FormBase.RMO_CREATE))
                            //			{
                            //				m_CurrentAction = enumFormActionType.None;
                            //				return false;
                            //			}

        //			BeforeAddNew(ref bCancel);
        //			if (!bCancel)
        //				BeforeAction(m_CurrentAction, ref bCancel);

        //			if (bCancel)
        //			{
        //				this.Cancelled = true;
        //				m_CurrentAction = enumFormActionType.None;
        //				return false;
        //			}


        //			objDataList.Save();// = this.objDataList.Context.Factory.GetDataModelObject(objDataList.GetType().Name,false) as DataCollection;

        //			UpdateForm();
        //			AfterAddNew();
        //			AfterAction(m_CurrentAction);
        //		}
        //		catch (Exception e)
        //		{
        //			Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.AddNew.Exception", base.ClientId), Common.BusinessAdaptorErrorType.Error);
        //			m_CurrentAction = enumFormActionType.None;
        //			return false;
        //		}

        //		m_CurrentAction = enumFormActionType.None;
        //		return true;
        //	}

        //	//This is a sham since PopulateObject on a DataCollection will Delete all the way from the Database.
        //	public bool Remove(XmlDocument propertyStore)
        //	{
        //		bool bCancel = false;
        //		try
        //		{
        //			m_CurrentAction = enumFormActionType.Delete;
        //			if (!Adaptor.userLogin.IsAllowedEx(m_SecurityId, FormBase.RMO_DELETE))
        //			{
        //				m_CurrentAction = enumFormActionType.None;
        //				LogSecurityError(RMO_DELETE);
        //				return false;
        //			}

        //			BeforeRemove(ref bCancel, propertyStore);
        //			if (!bCancel)
        //				BeforeAction(m_CurrentAction, ref bCancel);

        //			if (bCancel)
        //			{
        //				this.Cancelled = true;
        //				m_CurrentAction = enumFormActionType.None;
        //				return false;
        //			}

        //			// BSB 01.30.2005 Hacked this routine to allow full application of delete permissions.
        //			// Update the in memory instance 
        //			// Note that deleted items arrive tagged and are
        //			// removed automatically in this process.
        //			objDataList.PopulateObject(propertyStore);

        //			//pIPer.Save(); //In memory list had it's node(s) removed during PopulateObject.
        //			// Now just make this official by calling Save and updating the database.

        //			UpdateForm();
        //			AfterRemove(propertyStore);
        //			AfterAction(m_CurrentAction);
        //		}
        //		//pmahli  MITS 11143 1/7/2008 - Start
        //		catch (RMAppException p_objException)
        //		{
        //			Errors.Add(p_objException, Common.BusinessAdaptorErrorType.Error);
        //			m_CurrentAction = enumFormActionType.None;
        //			return false;
        //		}
        //		//pmahli MITS 11143 1/7/2008 - End
        //		catch (Exception e)
        //		{
        //			Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.Delete.Exception", base.ClientId), Common.BusinessAdaptorErrorType.Error);
        //			m_CurrentAction = enumFormActionType.None;
        //			return false;
        //		}
        //		m_CurrentAction = enumFormActionType.None;
        //		return true;
        //	}

        //	public bool MoveFirst()
        //	{
        //		bool bCancel = false;
        //		try
        //		{
        //			m_CurrentAction = enumFormActionType.MoveFirst;
        //			if (!Adaptor.userLogin.IsAllowedEx(m_SecurityId, FormBase.RMO_VIEW))
        //			{
        //				m_CurrentAction = enumFormActionType.None;
        //				return false;
        //			}

        //			BeforeMoveFirst(ref bCancel);
        //			if (!bCancel)
        //				BeforeAction(m_CurrentAction, ref bCancel);

        //			if (bCancel)
        //			{
        //				this.Cancelled = true;
        //				m_CurrentAction = enumFormActionType.None;
        //				return false;
        //			}
        //			pINav.MoveFirst();

        //			UpdateForm();
        //			m_DataChanged = false;

        //			AfterMoveFirst();
        //			AfterAction(m_CurrentAction);
        //		}
        //		catch (Exception e)
        //		{
        //			Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.MoveFirst.Exception", base.ClientId), Common.BusinessAdaptorErrorType.Error);
        //			m_CurrentAction = enumFormActionType.None;
        //			return false;
        //		}
        //		m_CurrentAction = enumFormActionType.None;
        //		return true;
        //	}
        //}
    }
#pragma warning restore S125 // Sections of code should not be commented out
}
