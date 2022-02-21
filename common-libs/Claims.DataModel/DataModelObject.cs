/**********************************************************************************************
 *   Date     |  MITS   | Programmer | Description                                            *
 **********************************************************************************************
 * 11/20/2014 | RMA-1346  | nshah28   | changes for ActivityLog
 **********************************************************************************************/

using Claims.Cache;
using Claims.Common;
using Claims.Db;
using Claims.ExceptionTypes;
using Claims.Models;
using Claims.Scripting;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Dynamic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;   // JP 10.06.2005   For ReaderWriterLock class.
using System.Xml;
namespace Claims.DataModel
{
    // This attribute is only valid on a class.
    // It is used only to flag the field to be presented as "Summary" information about the current instance.
    // Consumed by the base object property get procedure for "Summary"
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class SummaryAttribute : System.Attribute
    {
        public string DefaultProperty { get; set; }
        public string TableName { get; set; }
        public string KeyFieldName { get; set; }

        internal SummaryAttribute(string TableName, string KeyFieldName) { this.TableName = TableName; this.KeyFieldName = KeyFieldName; }
        internal SummaryAttribute(string TableName, string KeyFieldName, string DefaultProp) { this.DefaultProperty = DefaultProp; this.TableName = TableName; this.KeyFieldName = KeyFieldName; }
    }

    // This attribute is only valid on a method or property.
    // It is used to flag the field as an "Extended Type" from the point of view of 
    // presentation level services.  This means it may have additional relevant information 
    // that is not returned as part of the resultant data.  

    //For example: 
    //	1.) A codeid field returns only an integer id while it still has an associated code table 
    // (needed to help with generating input selections).
    // 2.) A codeid should also (if being presented to the user) be shown as a string.  Therefore,
    // we need to be able to distinguish a codeid from an arbitrary integer field value and behave
    // differently.
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Method)]
    public sealed class ExtendedTypeAttribute : System.Attribute
    {
        public RMExtType FieldType { get; set; }
        public string TableName { get; set; }
        public string ClassName { get; set; }
        public string RenderHint { get; set; }
        public bool IsMultiAllowed { get; set; }
        // npadhy Jira - 6415. This property will be used to set if the UserLookup is Single or Multiple
        // If this property is true then it is user else group
        public ExtendedTypeAttribute(RMExtType FieldType) { Init(FieldType, null, null); }
        public ExtendedTypeAttribute(RMExtType FieldType, string Detail, bool IsMultiAllowed = true) { Init(FieldType, Detail, null, IsMultiAllowed); }
        public ExtendedTypeAttribute(RMExtType FieldType, string Detail, string RenderHint) { Init(FieldType, Detail, RenderHint); }

        private void Init(RMExtType FieldType, string Detail, string RenderHint, bool IsMultiAllowed = true)
        {
            this.FieldType = FieldType;
            if (Detail != null)
            {
                switch (this.FieldType)
                {
                    case RMExtType.ChildLink:
                        this.ClassName = Detail;
                        break;
                    default:
                        this.TableName = Detail;
                        break;
                }
            }
            if (RenderHint != null)
                this.RenderHint = RenderHint;

            this.IsMultiAllowed = IsMultiAllowed;
        }
    }
    public enum RMExtType
    {
        Code = 1,
        CodeList = 2,
        Entity = 3,
        EntityList = 4,
        OrgH = 5,
        ChildLink = 6,
        //Anu Tennyson For MITS 18229 - UAR List Starts
        UARListAL = 7,
        UARListPC = 8,
        //Anu Tennyson For MITS 18229 - UAR List Ends
        EntityAddr = 9, //Added by Amitosh for r8 enhancement of Salvage //sharishkumar Jira 6415(have put comma)
        SysUser = 10,//sharishkumar Jira 6415
        Hyperlink = 11, //WWIG GAP20A - agupta298 - MITS 36804 - JIRA-4691
        SupplookupType = 12,
        SuppCheckbox = 13,
        //Beg rgupta221 JIRA RMA-35024
        CustomHierarcy = 14,
        //end rgupta221 JIRA RMA-35024
        //Beg psetia2 JIRA RMA-19729
        SuppTypeAdminTrackingLookup = 15
        //end psetia2 JIRA RMA-19729 
        , ClientProgIDLookup = 16 //umahajan2  RMA-79989
        , BankAccIDLookup = 17 //umahajan2 RMA-84525
        , IDLookup = 18 //umahajan2 RMA-86659
    }

    public enum DataObjectState
    {
        IsReady = 0,
        IsPopulating = 1,
        IsSerializing = 2,
        IsSaving = 4
    }

    #region Event Plumbing Code
    //**************************************************************
    // Script Event Plumbing Classes & Code
    //**************************************************************

    //EVENT ARGUMENT CLASSES
    // (No Data Currently Passed with these events..)
    public class InitObjEventArgs : EventArgs
    {
        public InitObjEventArgs() { } //No data 
    }

    /// <summary>
    /// event argument for InitDataEvent. MITS 12028
    /// </summary>
    public class InitDataEventArgs : EventArgs
    {
        public InitDataEventArgs() { }
    }
    public class CalculateDataEventArgs : EventArgs
    {
        public CalculateDataEventArgs() { } //No data 
    }
    public class ValidateEventArgs : EventArgs
    {
        public ValidateEventArgs() { } //No data 
    }
    public class BeforeSaveEventArgs : EventArgs
    {
        public BeforeSaveEventArgs() { } //No data 
    }
    public class AfterSaveEventArgs : EventArgs
    {
        public AfterSaveEventArgs() { } //No data 
    }
    public class BeforeDeleteEventArgs : EventArgs
    {
        public BeforeDeleteEventArgs() { } //No data 
    }


    //EVENT DELEGATES
    public delegate void PreInitHandler(object sender, InitObjEventArgs e);
    public delegate void InitObjEventHandler(object sender, InitObjEventArgs e);
    public delegate void InitDataEventHandler(object sender, InitDataEventArgs e);
    public delegate bool CalculateDataEventHandler(object sender, CalculateDataEventArgs e);
    public delegate bool ValidateEventHandler(object sender, ValidateEventArgs e);
    public delegate bool BeforeSaveEventHandler(object sender, BeforeSaveEventArgs e);
    public delegate void AfterSaveEventHandler(object sender, AfterSaveEventArgs e);
    public delegate bool BeforeDeleteEventHandler(object sender, BeforeDeleteEventArgs e);
    #endregion


    //Holds methods\properties required by the
    // factory object creation process.
    public interface IDataModel
    {
        void Initialize(bool isLocked, Context context);
        IDataModel Parent { get; set; }
        bool Locked { get; set; }
        bool IsStale { get; set; }
        Context Context { get; set; }
        bool DataChanged { get; set; }
        bool AnyDataChanged { get; }
        DataObjectState DataObjectState { get; set; }

    }

    public interface INavigation
    {
        event InitObjEventHandler InitObj;
        string Filter { get; set; }
        void MoveFirst();
        void MoveLast();
        void MoveNext();
        void MovePrevious();
        void MoveTo(params int[] keyValue);
    }
    public interface IPersistence
    {
        // E V E N T S
        event InitObjEventHandler InitObj;
        event CalculateDataEventHandler CalculateData;
        event ValidateEventHandler ValidateData;
        event BeforeSaveEventHandler BeforeSave;
        event AfterSaveEventHandler AfterSave;
        // P R O P E R T I E S
        bool IsNew { get; }
        bool DataChanged { get; set; }
        bool AnyDataChanged { get; }

        // M E T H O D S
        void Delete();
        void Save();
        void Refresh();
        bool Validate();
    }


    public class DataRoot : IDisposable, IDataModel
    {
        private bool m_isDataChangedFlagLocked = false;//BSB Fix for linkages tripping dirty flag and causing blank records to save.

        // BSB This was paranoia from the old COM Ref counting days.
        // GC Algo starts walking references at "roots"
        // and will not be affected adversely by circular references.
        // See MSDN Magazine Article at:
        // http://msdn.microsoft.com/msdnmag/issues/1100/GCI/default.aspx
        // for details.
        // Was allowing parent to be GC'd at innappropriate times and causing data loss.
        protected Object m_Parent;
        protected string m_sParentClassName;
        private Claims.DataModel.Context m_Context;
        internal bool m_DataChanged;
        protected bool m_isStale;
        internal bool m_isParentStale = true;   // JP 10.10.2005
        public const int MOVE_FIRST = 1;
        public const int MOVE_LAST = 2;
        public const int MOVE_NEXT = 3;
        public const int MOVE_PREVIOUS = 4;
        public const int TRANSCMD_BEGIN = 1;
        public const int TRANSCMD_COMMIT = 2;
        public const int TRANSCMD_ABORT = 3;
        public const int TRANSCMD_COMMITALL = 4;

        internal DataRoot(bool isLocked, Context context) { (this as IDataModel).Initialize(isLocked, context); }

        void IDataModel.Initialize(bool isLocked, Context context)
        {
            Locked = isLocked;
            m_Context = context;
        }

        /// <summary>
        /// Is this object correspoding to the screen
        /// </summary>
        public int FiringScriptFlag { get; set; } = 0;

        /// <summary>
        /// Check if Validation custom script has already been called. Try to avoid
        /// calling it twice.
        /// </summary>
        public bool IsValidationScriptCalled { get; set; } = false;

        public virtual void InitializeScriptData() { }

        DataObjectState IDataModel.DataObjectState
        {
            get { return DataModelState; }
            set { DataModelState = value; }
        }
        //Make a simple "Best Effort" attempt to load the parent of this object.
        public virtual bool LoadParent()
        {
            if (m_Parent != null && !this.m_isParentStale)
                return true;

            if (String.IsNullOrEmpty(m_sParentClassName))
                return false;

            DataObject child = this as DataObject;
            if (child == null)
                return false;

            DataObject parent = this.Context.Factory.GetDataModelObject(m_sParentClassName, true) as DataObject;

            string foreignKey = SetForeignKey(parent.KeyFieldName);
            int keyValue = Conversion.ConvertObjToInt(child.GetField(foreignKey), this.Context.ClientId);

            if (keyValue == 0)
            {
                return false;
            }

            parent.MoveTo(keyValue);
            this.Parent = parent;
            m_isParentStale = false;
            return true;
        }
        public virtual void ChildFunctionCall() { } //22943

        internal virtual string SetForeignKey(string keyFieldName)
        {
            return keyFieldName;
        }

        //Note:  Uses WeakReference to break circular references with children.
        public virtual IDataModel Parent
        {
            get
            {

                if (m_Parent != null)
                {
                    if (this.m_isParentStale) //BSB Fix for not reloading stale parents.
                    {
                        try //To Navigate the Parent Record Properly.
                        {
                            DataObject parent = (m_Parent as DataObject);
                            int keyValue = Conversion.ConvertObjToInt((this as DataObject).GetField(parent.KeyFieldName), this.Context.ClientId);

                            if (keyValue == 0)
                                return null;

                            parent.MoveTo(keyValue);
                            this.m_isParentStale = false;
                        }
                        catch
                        { return null; }
                    }
                    return (m_Parent as IDataModel);
                }
                return null;
            }
            set
            {
                m_Parent = value;
            }
        }
        //avipinsrivas Start : Worked for Jira-340
        public bool SkipRecordNotFoundError { get; set; }

        public bool Locked { get; set; }

        public Context Context
        {
            get { return m_Context; }
            set
            {
                if (m_Context == null)
                    m_Context = value;

                //BSB Allow for "deactivation" of supp fields to fix Context leak during caching.
#pragma warning disable S3060 // "is" should not be used with "this"
                if (this is SupplementalField && value == null)
#pragma warning restore S3060 // "is" should not be used with "this"
                    m_Context = null;
            }
        }
#pragma warning disable S2292 // Trivial properties should be auto-implemented
        bool IDataModel.IsStale
#pragma warning restore S2292 // Trivial properties should be auto-implemented
        {
            get { return m_isStale; }
            set
            {
                m_isStale = value;
            }
        }
        public bool IsDataChangedFlagLocked() { return m_isDataChangedFlagLocked; }
        internal virtual void LockDataChangedFlag() { m_isDataChangedFlagLocked = true; }
        internal virtual void UnlockDataChangedFlag() { m_isDataChangedFlagLocked = false; }
        public virtual bool DataChanged { get { return m_DataChanged; } set { if (!IsDataChangedFlagLocked()) m_DataChanged = value; } }
        public virtual bool AnyDataChanged { get { return m_DataChanged; } }

        internal DataObjectState DataModelState { get; set; } = DataObjectState.IsReady;

        protected void EnforceLock(bool isInternal)
        {
            if (!isInternal && this.Locked)
                throw new NavigationLockedException(Globalization.GetString("DataModelObject.EnforceLock.Exception.NavigationLocked", this.Context.ClientId));
        }
        #region Work In Progress
        // BSB 1.19.2006 Hacked to protect DataChanged flag during population of 
        // "easily identifiable" foriegn key field values.
        internal bool PopulateScalar(DataObject objTarget, string sProp, XmlElement vValue)
        {
            bool bLockedDataChangedFlag = false;
            try
            {
                object oProp = objTarget.GetProperty(sProp);
                Trace.WriteLine("Populating Scalar: " + sProp);

                if (oProp is DataSimpleList lst) //It's a DataSimpleList
                {
                    lst.ClearAll();
                    foreach (string sCodeId in vValue.Attributes["codeid"].Value.ToString().Split(' '))
                        if (Conversion.IsNumeric(sCodeId) && Int32.Parse(sCodeId) != 0) //BSB 01.25.2005 don't add zero value code ids.
                            lst.Add(Conversion.IsNumeric(sCodeId) ? Int32.Parse(sCodeId) : 0);
                    return true;
                }

                string strValue = vValue.HasAttribute("codeid") ? vValue.Attributes["codeid"].Value : vValue.InnerText;

                DataObject objParent = (this.m_Parent as DataObject);
                bLockedDataChangedFlag = objParent?.KeyFieldName == objTarget.PropertyNameToField(sProp);
                if (bLockedDataChangedFlag)
                    bLockedDataChangedFlag = (Int32.Parse(strValue) <= 0);
                if (bLockedDataChangedFlag)
                    objTarget.LockDataChangedFlag();

                objTarget.SetProperty(sProp, strValue);
                return true;
            }
            finally
            {
                if (bLockedDataChangedFlag)
                    objTarget.UnlockDataChangedFlag();
            }
        }
        #endregion


        //Takes 
        //1.) Extended Type information
        //2.) The Object to be serialized 
        //3.) The property name under which is is to be serialized.
        // Returns information from vValue (Scalar\SimpleList) serialized as an xml string with
        // sufficient intance detail to drive a UI X-Form... (Or at least that's the goal)
        // BSB 11.14.2007 Switch to StringBuilder for performance.
        internal string SerializeScalar(ExtendedTypeAttribute ext, string sProp, object vValue)
        {
            string sTmp1 = "";
            string sTmp2 = "";
            System.Text.StringBuilder sb = new System.Text.StringBuilder(1024);
            vValue ??= "";

            sb.Append("<");
            sb.Append(SerializationContext.XML_NAMESPACE);
            sb.Append(sProp);

            if (ext == null)
            {
                if (vValue is DataSimpleList objSimpleList)
                {
                    sb.Append(" tablename=\"\" codeid=\"");
                    sb.Append(objSimpleList.ToString());
                    sb.Append("\">");
                    foreach (DictionaryEntry obj in objSimpleList)
                    {
                        int i = Int32.Parse(obj.Value.ToString());
                        sb.Append("<Item value=\"");
                        sb.Append(i.ToString());
                        sb.Append("\">");
                        sb.Append(CData(GetCodeString("", i)));
                        sb.Append("</Item>");
                    }
                }
                else
                {
                    sb.Append(">");
                    sb.Append(CData(vValue.ToString()));
                }
            }
            else
            {
                AppendExtnType(ext, ref vValue, ref sTmp1, ref sTmp2, sb);
            }

            if (vValue is DataSimpleList || vValue is EmpXViolationList)
            {
                DataSimpleList oList = vValue as DataSimpleList;
                EmpXViolationList oVList = vValue as EmpXViolationList;
                bool bEmpty = (oList == null && oVList.Count == 0);
                bEmpty = bEmpty || (oVList == null && oList.Count == 0);
                if (bEmpty)
                {
                    sb.Append("<Item value=\"0\">");
                    sb.Append(CData(CommonFunctions.FilterBusinessMessage(Globalization.GetString("DataRoot.SerializeScalar.NoneSelected", this.Context.ClientId), this.Context.Configuration))); //MITS 31060
                    sb.Append("</Item>");
                }
            }

            sb.AppendFormat("</{0}{1}>", SerializationContext.XML_NAMESPACE, sProp);

            return sb.ToString();
        }

        private void AppendExtnType(ExtendedTypeAttribute ext, ref object vValue, ref string sTmp1, ref string sTmp2, StringBuilder sb)
        {
            switch (ext.FieldType)
            {
                case RMExtType.Code:
                    sb.Append(" tablename=\"");
                    sb.Append(GetAttSafeString(ext.TableName));
                    sb.Append("\" codeid=\"");
                    sb.Append(vValue.ToString());
                    sb.Append("\">");
                    sb.Append(GetXmlSafeCodeString(ext.TableName, Int32.Parse(vValue.ToString())));
                    break;
                case RMExtType.Entity:
                    sTmp1 = AppendRMExtTypeEntity(ext, ref vValue, sb);
                    break;
                case RMExtType.CodeList:
                    AppendRMExtTypeCodeList(ext, vValue, ref sTmp1, ref sTmp2, sb);
                    break;
                case RMExtType.EntityList: //Expects children of the form: <item value="id#">My String Representation</item>
                    sTmp1 = AppendRMExtTypeEntityList(ext, vValue, sTmp1, sb);
                    break;
                case RMExtType.CustomHierarcy:
                case RMExtType.OrgH:
                    AppendRMExtTypeOrgh(ext, vValue, out sTmp1, out sTmp2, sb);
                    break;

                case RMExtType.ChildLink:
                    AppendRMExtTypeChildLink(ext, ref vValue, ref sTmp1, sb);

                    break;
                case RMExtType.UARListAL: //Expects children of the form: <item value="id#">My String Representation</item>
                    AppendRMExtTypeUARListAL(ext, vValue, sb);
                    break;
                case RMExtType.UARListPC: //Expects children of the form: <item value="id#">My String Representation</item>
                    AppendRMExtTypeUARListPC(ext, vValue, sb);
                    break;
                case RMExtType.EntityAddr:
                    sTmp1 = AppendRMExtTypeEntityAddr(ref vValue, sb);
                    break;
                case RMExtType.SysUser:
                    vValue = AppendRMExtTypeSysUser(ext, vValue, sb);
                    break;
                case RMExtType.Hyperlink:
                    sb.Append(">");
                    sb.Append(CData(vValue.ToString()));
                    break;
                case RMExtType.ClientProgIDLookup:
                    sTmp1 = AppendRMExtTypeClientProgIDLookup(ext, ref vValue, sb);
                    break;
                case RMExtType.BankAccIDLookup:
                    sTmp1 = string.Empty;
                    if (Conversion.IsNumeric(vValue) && vValue.ToString().Length > 0)
                    {
                        sTmp1 = Context.LocalCache.GetBankAccountName(Int32.Parse(vValue.ToString()));
                    }
                    else
                    {
                        vValue = 0;
                    }

                    sb.Append(" tablename=\"");
                    sb.Append(GetAttSafeString(ext.TableName));
                    sb.Append("\" codeid=\"");
                    sb.Append(vValue.ToString());
                    sb.Append("\">");
                    sb.Append(CData(sTmp1.Trim()));
                    break;
                case RMExtType.IDLookup:
                    sTmp1 = string.Empty;
                    if (Conversion.IsNumeric(vValue) && vValue.ToString().Length > 0)
                    {
                        switch (ext.TableName.ToUpper())
                        {
                            case "UMR":
                                sTmp1 = Context.LocalCache.GetUMRNumber(Int32.Parse(vValue.ToString()));
                                break;
                        }
                    }
                    else
                        vValue = 0;
                    sb.Append(" tablename=\"");
                    sb.Append(GetAttSafeString(ext.TableName));
                    sb.Append("\" codeid=\"");
                    sb.Append(vValue.ToString());
                    sb.Append("\">");
                    sb.Append(CData(sTmp1.Trim()));
                    break;
            }
        }

        private string AppendRMExtTypeClientProgIDLookup(ExtendedTypeAttribute ext, ref object vValue, StringBuilder sb)
        {
            string sTmp1 = string.Empty;
            if (Conversion.IsNumeric(vValue) && vValue.ToString().Length > 0)
            {
                sTmp1 = Context.LocalCache.GetClientProgramNumName(Int32.Parse(vValue.ToString()));
            }
            else
            {
                vValue = 0;
            }
            //umahajan2 RMA-80757 - Start
            sb.Append(" tablename=\"");
            sb.Append(GetAttSafeString(ext.TableName));
            sb.Append("\" codeid=\"");
            sb.Append(vValue.ToString());
            sb.Append("\">");

            sb.Append(CData(sTmp1.Trim()));
            return sTmp1;
        }

        private object AppendRMExtTypeSysUser(ExtendedTypeAttribute ext, object vValue, StringBuilder sb)
        {
            if (ext.IsMultiAllowed)
            {
                sb.Append(" tablename=\"");
                sb.Append(GetAttSafeString(ext.TableName));
                sb.Append("\" codeid=\"");
                sb.Append(vValue.ToString());
                sb.Append("\">");
                DataSimpleList objUsers = vValue as DataSimpleList;
                int count = 0;
                foreach (DictionaryEntry obj in objUsers)
                {
                    //rkaur7
                    count += 1;
                    int value = Int32.Parse(obj.Value.ToString());
                    sb.AppendFormat("<Item value=\"{0}\">", value.ToString());
                    sb.Append(GetXmlSafeCodeString(ext.TableName, value, true));
                    //By rkaur7
                    if (objUsers.Count > count)
                        sb.Append(", ");
                    //code end rkaur7
                    sb.Append("</Item>");
                }
            }
            else
            {
                if (!(Conversion.IsNumeric(vValue) && vValue.ToString().Length > 0))
                {
                    vValue = 0;
                }
                sb.Append(" tablename=\"");
                sb.Append(GetAttSafeString(ext.TableName));
                sb.Append("\" codeid=\"");
                sb.Append(vValue.ToString());
                sb.Append("\">");

                sb.Append(GetXmlSafeCodeString(ext.TableName, Int32.Parse(vValue.ToString()), true));
            }

            return vValue;
        }

        private string AppendRMExtTypeEntityAddr(ref object vValue, StringBuilder sb)
        {
            string sTmp1 = "";
            string sAddr1 = null;
            string sAddr2 = null;
            string sAddr3 = null;
            string sAddr4 = null;
            string sCity = null;
            string sCounty = null;
            string sCountry = null;
            string sZipCode = null;
            string sState = null;
            if (Conversion.IsNumeric(vValue) && vValue.ToString().Length > 0)
            {
                Context.LocalCache.GetAddressInFo(Int32.Parse(vValue.ToString()), ref sAddr1, ref sAddr2, ref sAddr3, ref sAddr4, ref sCity, ref sCounty, ref sState, ref sCountry, ref sZipCode);
                sTmp1 = sAddr1 + " " + sAddr2 + " " + sAddr3 + " " + sAddr4 + " " + sCity + " " + sCounty + " " + sState + " " + sCountry + " " + " " + sZipCode;
            }
            else
            {
                vValue = 0;
            }

            sb.Append(" codeid=\"");
            sb.Append(vValue.ToString());
            sb.Append("\">");
            sb.Append(CData(sTmp1.Trim()));
            return sTmp1;
        }

        private void AppendRMExtTypeUARListPC(ExtendedTypeAttribute ext, object vValue, StringBuilder sb)
        {
            sb.AppendFormat(" tablename=\"{0}\" codeid=\"{1}\">", GetAttSafeString(ext.TableName), vValue.ToString());

            DataSimpleList objList = vValue as DataSimpleList;
            foreach (DictionaryEntry obj in objList)
            {
                int i = Int32.Parse(obj.Value.ToString());
                sb.AppendFormat("<Item value=\"{0}\">", i.ToString());
                sb.Append(CData(Context.LocalCache.GetUARDetailPIN(i)));
                sb.Append("</Item>");
            }
        }

        private void AppendRMExtTypeUARListAL(ExtendedTypeAttribute ext, object vValue, StringBuilder sb)
        {
            sb.AppendFormat(" tablename=\"{0}\" codeid=\"{1}\">", GetAttSafeString(ext.TableName), vValue.ToString());

            DataSimpleList objList = vValue as DataSimpleList;
            foreach (DictionaryEntry obj in objList)
            {
                int i = Int32.Parse(obj.Value.ToString());
                sb.AppendFormat("<Item value=\"{0}\">", i.ToString());
                sb.Append(CData(Context.LocalCache.GetUARDetailVIN(i)));
                sb.Append("</Item>");
            }
        }

        private void AppendRMExtTypeOrgh(ExtendedTypeAttribute ext, object vValue, out string sTmp1, out string sTmp2, StringBuilder sb)
        {
            sb.AppendFormat(" tablename=\"{0}\" codeid=\"{1}\">", GetAttSafeString(ext.TableName), vValue.ToString());
            sTmp1 = ""; sTmp2 = "";
            Context.InternalSettings.CacheFunctions.GetOrgInfo(Int32.Parse(vValue.ToString()), ref sTmp1, ref sTmp2);

            if (!String.IsNullOrEmpty(sTmp1) || !String.IsNullOrEmpty(sTmp2))
            {
                sb.Append(CData(sTmp1 + " - " + sTmp2));
            }
        }

        private void AppendRMExtTypeChildLink(ExtendedTypeAttribute ext, ref object vValue, ref string sTmp1, StringBuilder sb)
        {
            if (Conversion.IsNumeric(vValue) && vValue.ToString().Length > 0)
                sTmp1 = Context.GetRecordDefault(ext.ClassName, Int32.Parse(vValue.ToString()));
            else
                vValue = 0;

            sb.AppendFormat(" defaultdetail=\"{0}\">", GetAttSafeString(sTmp1));
            sb.Append(CData(vValue.ToString()));
        }

        private string AppendRMExtTypeEntityList(ExtendedTypeAttribute ext, object vValue, string sTmp1, StringBuilder sb)
        {
            sb.AppendFormat(" tablename=\"{0}\" codeid=\"{1}\">", GetAttSafeString(ext.TableName), vValue.ToString());

            DataSimpleList objList = vValue as DataSimpleList;
            foreach (DictionaryEntry obj in objList)
            {
                int i = Int32.Parse(obj.Value.ToString());
                sTmp1 = "";
                sb.AppendFormat("<Item value=\"{0}\">", i.ToString());
                //MGaba2:MITS 26249:Adding Abbreviation 
                if (ext.RenderHint == Constants.RenderHints.PREFIX_ENTITY_ABBR)
                    sTmp1 = Context.LocalCache.GetEntityAbbreviation(i) + "-";

                sTmp1 = $"{sTmp1}{Context.LocalCache.GetEntityLastFirstName(i)}";
                sb.Append(CData(sTmp1));
                sb.Append("</Item>");
            }

            return sTmp1;
        }

        private void AppendRMExtTypeCodeList(ExtendedTypeAttribute ext, object vValue, ref string sTmp1, ref string sTmp2, StringBuilder sb)
        {
            sb.Append(" tablename=\"");
            sb.Append(GetAttSafeString(ext.TableName));
            sb.Append("\" codeid=\"");
            sb.Append(vValue.ToString());
            sb.Append("\">");
            if (vValue is EmpXViolationList objViolationList)
                foreach (EmpXViolation o in objViolationList)
                {
                    Context.InternalSettings.CacheFunctions.GetCodeInfo(o.ViolationCode, ref sTmp1, ref sTmp2);

                    sb.AppendFormat("<Item value=\"{0}\">", o.ViolationCode.ToString());
                    sb.Append(CData((string.Concat(sTmp1, " ", sTmp2)).Trim()));
                    sb.Append("</Item>");
                }
            else
            {
                DataSimpleList objList = vValue as DataSimpleList;
                int iListCount = 0;
                foreach (DictionaryEntry obj in objList)
                {
                    iListCount += 1;
                    int i = Int32.Parse(obj.Value.ToString());
                    sb.AppendFormat("<Item value=\"{0}\">", i.ToString());
                    sb.Append(GetXmlSafeCodeString(ext.TableName, i));
                    sb.Append("</Item>");
                }
            }
        }

        private string AppendRMExtTypeEntity(ExtendedTypeAttribute ext, ref object vValue, StringBuilder sb)
        {
            string sTmp1 = "";
            if (Conversion.IsNumeric(vValue) && vValue.ToString().Length > 0)
            {
                if (ext.RenderHint == Constants.RenderHints.PREFIX_ENTITY_ABBR)
                    sTmp1 = Context.LocalCache.GetEntityAbbreviation(Int32.Parse(vValue.ToString()));
                sTmp1 += Context.LocalCache.GetEntityLastFirstName(Int32.Parse(vValue.ToString()));
            }
            else
            {
                vValue = 0;
            }

            sb.Append(" tablename=\"");
            sb.Append(GetAttSafeString(ext.TableName));
            sb.Append("\" codeid=\"");
            sb.Append(vValue.ToString());
            sb.Append("\">");
            sb.Append(CData(sTmp1.Trim()));
            return sTmp1;
        }

        public string GetXmlSafeCodeString(string tableName, int codeId, bool shortCodeOnly = false)
        {
            return CData(GetCodeString(tableName, codeId, shortCodeOnly));
        }
        public string GetAttSafeString(string tableName)
        {
            return tableName.Replace("&", "&amp;").Replace("'", "&apos;");
        }
        internal string CData(string s)
        {
            return String.Concat("<![CDATA["
                , s
                , "]]>");
        }

        private string GetRmSysUsers(int codeId)
        {
            string sSQL = string.Concat("SELECT USER_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME,USER_DETAILS_TABLE.LOGIN_NAME"
                                , " FROM USER_TABLE,USER_DETAILS_TABLE WHERE USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID"
                                , " AND USER_DETAILS_TABLE.USER_ID = "
                                , codeId);

            using (DbReader objReader = DbFactory.GetDbReader(this.Context.ConnectionStrings.RMXSecurity, sSQL))
            {
                if (objReader.Read())
                {
                    string sTmp1 = objReader.GetString("FIRST_NAME");
                    if (sTmp1 != "") sTmp1 += " ";
                    sTmp1 += objReader.GetString("LAST_NAME");
                    return sTmp1 + " " + objReader.GetString("LOGIN_NAME");
                }
            }
            return "";
        }

        // npadhy Start MITS 21945 RMX hangs when user tries to delete a Renew transaction on Policy  management screen
        /// <summary>
        /// It returns the Short Code if the bShortCodeOnly is true. Otherwise same as GetCodeString
        /// </summary>
        /// <param name="tableName"></param>
        /// <param name="codeId"></param>
        /// <param name="bShortCodeOnly"></param>
        /// <returns></returns>
        public string GetCodeString(string tableName, int codeId, bool bShortCodeOnly)
        {
            if (bShortCodeOnly)
            {
                return this.GetCodeString(tableName, codeId);
            }
            else
            {
                return GetCodeString(tableName, codeId);
            }
        }

        public string GetCodeString(string tableName, int codeId)
        {
            string sTmp1 = "", sTmp2 = "", sSQL;
            Claims.Db.DbReader objReader;

            if (tableName.StartsWith("glossary_", StringComparison.OrdinalIgnoreCase))
            {
                return this.Context.DbConnLookup.ExecuteString($"SELECT TABLE_NAME FROM GLOSSARY_TEXT WHERE TABLE_ID = {codeId} AND LANGUAGE_CODE=1033");
            }

            switch (tableName.ToLower())
            {
                case "states":
                    this.Context.InternalSettings.CacheFunctions.GetStateInfo(codeId, ref sTmp1, ref sTmp2);
                    return (string.Concat(sTmp1, " ", sTmp2));
                case "rm_sys_users":
                    return this.GetRmSysUsers(codeId);
                case "rm_sys_groups":
                    sSQL = $"SELECT GROUP_NAME from USER_GROUPS WHERE GROUP_ID = {codeId}";
                    return this.Context.DbConnLookup.ExecuteString(sSQL);
                case "rm_sys_users_ovrdrestclaim":
                    sSQL = string.Concat("SELECT USER_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME,USER_DETAILS_TABLE.LOGIN_NAME"
                    , " FROM USER_TABLE,USER_DETAILS_TABLE WHERE USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID",
                    " AND USER_DETAILS_TABLE.USER_ID = ", codeId);

                    using (objReader = Claims.Db.DbFactory.GetDbReader(this.Context.ConnectionStrings.RMXSecurity, sSQL))
                    {
                        if (objReader.Read())
                        {
                            sTmp1 = objReader.GetString("FIRST_NAME");
                            if (sTmp1 != "") sTmp1 += " ";
                            sTmp1 += objReader.GetString("LAST_NAME");
                            string sSQL1 = "SELECT COUNT(*) FROM CLM_RSTRCTD_USR_OVRD WHERE CLAIM_ID = 0 AND USER_ID=" + codeId;
                            int iOvrdUserCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(Context.DbConn.ConnectionString, sSQL1), this.Context.ClientId);
                            if (iOvrdUserCount > 0)
                            {
                                sTmp1 += " " + objReader.GetString("LOGIN_NAME") + " (System Override)";
                                return sTmp1;
                            }
                            else
                            {
                                return sTmp1 + " " + objReader.GetString("LOGIN_NAME");
                            }
                        }
                    }
                    return "";
                case "orghall":
                    this.Context.InternalSettings.CacheFunctions.GetOrgInfo(codeId, ref sTmp1, ref sTmp2);
                    return (string.Concat(sTmp1, " ", sTmp2));
                default:
                    this.Context.InternalSettings.CacheFunctions.GetCodeInfo(codeId, ref sTmp1, ref sTmp2, this.Context.RMUser.objUser.NlsCode, Context.Configuration);  //Amandeep ML Change                 
                    return (string.Concat(sTmp1, " ", sTmp2));
            }
        }

        /// <summary>
        /// Gets the code list.
        /// </summary>
        /// <param name="codeValue">The code value.</param>
        /// <param name="tableName">Name of the table.</param>
        /// <param name="isStagingpolicySystem">if set to <c>true</c> [is stagingpolicy system].</param>
        /// <returns></returns>
        public List<Codes> GetCodeList(IEnumerable codeValues, string tableName, bool isStagingpolicySystem = false)
        {
            List<Codes> codeList = new List<Codes>();
            foreach (DictionaryEntry codeValue in codeValues)
            {
                codeList.Add(this.GetCodeType(Conversion.ConvertObjToInt(codeValue.Value, this.Context.ClientId), tableName, isStagingpolicySystem));
            }
            return codeList;
        }

        /// <summary>
        /// Gets the type of the orgh.
        /// </summary>
        /// <param name="orghId">The orgh identifier.</param>
        /// <param name="tableName">Name of the table.</param>
        /// <returns></returns>
        public Codes GetOrghType(int orghId, string tableName)
        {
            Codes codeType = new Codes();

            if (orghId.Equals(default))
            {
                codeType.CodeTable = tableName;
                return codeType;
            }

            string shortCode = string.Empty;
            string codeDesc = string.Empty;
            codeType.Id = orghId;
            this.Context.LocalCache.GetOrgInfo(orghId, ref shortCode, ref codeDesc);
            codeType.ShortCode = shortCode;
            codeType.Desc = codeDesc;
            codeType.CodeTable = tableName;
            return codeType;
        }

        /// <summary>
        /// Gets the type of the lookup.
        /// </summary>
        /// <param name="lookupId">The lookup identifier.</param>
        /// <param name="extendedTypeAttribute">The extended type attribute.</param>
        /// <returns></returns>
        public Lookups GetLookupData(int lookupId, Claims.DataModel.ExtendedTypeAttribute extendedTypeAttribute)
        {
            Lookups lookupType = new Lookups();
            string sTemp = string.Empty;
            switch (extendedTypeAttribute.FieldType)
            {
                case RMExtType.Entity:
                    sTemp = GetEntityDescription(lookupId, extendedTypeAttribute);
                    break;
                case RMExtType.EntityAddr:
                    string sAddr1 = null;
                    string sAddr2 = null;
                    string sAddr3 = null;
                    string sAddr4 = null;
                    string sCity = null;
                    string sCounty = null;
                    string sCountry = null;
                    string sZipCode = null;
                    string sState = null;
                    if (lookupId > 0)
                    {
                        Context.LocalCache.GetAddressInFo(lookupId, ref sAddr1, ref sAddr2, ref sAddr3, ref sAddr4, ref sCity, ref sCounty, ref sState, ref sCountry, ref sZipCode);
                        sTemp = sAddr1 + " " + sAddr2 + " " + sAddr3 + " " + sAddr4 + " " + sCity + " " + sCounty + " " + sState + " " + sCountry + " " + " " + sZipCode;
                    }
                    break;
                case RMExtType.SysUser:
                    if (lookupId > 0)
                    {
                        sTemp = this.GetCodeString(extendedTypeAttribute.TableName, lookupId, true);
                    }
                    break;
                case RMExtType.ChildLink:
                    sTemp = string.Empty;
                    if (lookupId > 0)
                        sTemp = Context.GetRecordDefault(extendedTypeAttribute.ClassName, lookupId);
                    break;
                case RMExtType.ClientProgIDLookup:
                    sTemp = string.Empty;
                    if (lookupId > 0)
                    {
                        sTemp = Context.LocalCache.GetClientProgramNumName(lookupId);
                    }
                    break;
                case RMExtType.BankAccIDLookup:
                    sTemp = string.Empty;
                    if (lookupId > 0)
                    {
                        sTemp = Context.LocalCache.GetBankAccountName(lookupId);
                    }
                    break;
                case RMExtType.IDLookup:
                    sTemp = GetLookUpIdDescription(lookupId, extendedTypeAttribute);
                    break;
            }

            lookupType.Id = lookupId;
            lookupType.desc = sTemp;
            return lookupType;
        }

        private string GetLookUpIdDescription(int lookupId, ExtendedTypeAttribute extendedTypeAttribute)
        {
            string sTemp = string.Empty;
            if (lookupId > 0)
            {
                switch (extendedTypeAttribute.TableName.ToUpper())
                {
                    case "UMR":
                        sTemp = Context.LocalCache.GetUMRNumber(lookupId);
                        break;
                }
            }

            return sTemp;
        }

        private string GetEntityDescription(int lookupId, ExtendedTypeAttribute extendedTypeAttribute)
        {
            string sTemp = string.Empty;
            if (lookupId > 0)
            {
                if (extendedTypeAttribute.RenderHint == Constants.RenderHints.PREFIX_ENTITY_ABBR)
                {
                    sTemp = Context.LocalCache.GetEntityAbbreviation(lookupId);
                }

                sTemp += Context.LocalCache.GetEntityLastFirstName(lookupId);
            }

            return sTemp;
        }



        /// <summary>
        /// Gets the lookup list.
        /// </summary>
        /// <param name="lookupIds">The lookup ids.</param>
        /// <param name="extendedTypeAttribute">The extended type attribute.</param>
        /// <returns></returns>
        public List<Lookups> GetLookupList(IEnumerable lookupIds, ExtendedTypeAttribute extendedTypeAttribute)
        {
            List<Lookups> lookuplist = new List<Lookups>();
            foreach (DictionaryEntry obj in lookupIds)
            {
                int lookupId = (int)obj.Value;
                Lookups lookupType = new Lookups();
                switch (extendedTypeAttribute.FieldType)
                {
                    case RMExtType.UARListAL:
                        lookupType.desc = Context.LocalCache.GetUARDetailVIN(lookupId);
                        lookupType.Id = lookupId;
                        break;
                    case RMExtType.UARListPC:
                        lookupType.desc = Context.LocalCache.GetUARDetailPIN(lookupId);
                        lookupType.Id = lookupId;
                        break;
                    case RMExtType.SysUser:
                        if (lookupId > 0)
                        {
                            lookupType.desc = this.GetCodeString(extendedTypeAttribute.TableName, lookupId, true);
                            lookupType.Id = lookupId;
                        }
                        break;
                    case RMExtType.EntityList:
                        string sTemp = string.Empty;
                        if (lookupId > 0)
                        {
                            if (extendedTypeAttribute.RenderHint == Constants.RenderHints.PREFIX_ENTITY_ABBR)
                                sTemp = Context.LocalCache.GetEntityAbbreviation(lookupId);

                            sTemp += Context.LocalCache.GetEntityLastFirstName(lookupId);

                        }

                        lookupType.Id = lookupId;
                        lookupType.desc = sTemp;
                        break;
                }

                lookuplist.Add(lookupType);

            }
            return lookuplist;
        }

        /// <summary>
        /// Gets the user lookup list.
        /// </summary>
        /// <param name="lookupIds">The lookup ids.</param>
        /// <param name="extendedTypeAttribute">The extended type attribute.</param>
        /// <returns></returns>
        public List<UserLookup> GetUserLookupList(IEnumerable lookupIds, ExtendedTypeAttribute extendedTypeAttribute)
        {
            List<UserLookup> lookuplist = new List<UserLookup>();
            foreach (DictionaryEntry obj in lookupIds)
            {
                int lookupId = (int)obj.Value;
                UserLookup lookupType = new UserLookup();
                if (lookupId > 0)
                {
                    lookupType.name = this.GetCodeString(extendedTypeAttribute.TableName, lookupId, true);
                    if (extendedTypeAttribute.TableName.Equals("rm_sys_users", StringComparison.OrdinalIgnoreCase))
                    {
                        lookupType.userID = lookupId;
                        lookupType.type = "U";
                    }
                    else
                    {
                        lookupType.groupID = lookupId;
                        lookupType.type = "G";
                    }
                }
                lookuplist.Add(lookupType);
            }
            return lookuplist;
        }

        /// <summary>
        /// Gets the user lookup.
        /// </summary>
        /// <param name="lookupIds">The lookup ids.</param>
        /// <param name="extendedTypeAttribute">The extended type attribute.</param>
        /// <returns></returns>
        public List<UserLookup> GetUserLookup(int lookupId, ExtendedTypeAttribute extendedTypeAttribute)
        {
            List<UserLookup> lookuplist = new List<UserLookup>();

            UserLookup lookupType = new UserLookup();
            if (lookupId > 0)
            {
                lookupType.name = this.GetCodeString(extendedTypeAttribute.TableName, lookupId, true);
                if (extendedTypeAttribute.TableName.Equals("rm_sys_users", StringComparison.OrdinalIgnoreCase))
                {
                    lookupType.userID = lookupId;
                    lookupType.type = "U";
                }
                else
                {
                    lookupType.groupID = lookupId;
                    lookupType.type = "G";
                }
            }
            lookuplist.Add(lookupType);

            return lookuplist;
        }

        /// <summary>
        /// Gets the type of the code.
        /// </summary>
        /// <param name="codeValue">The code value.</param>
        /// <param name="tableName">Name of the table.</param>
        /// <returns></returns>
        public Codes GetCodeType(int codeValue, string tableName, bool isStagingpolicySystem = false)
        {
            Codes codeType = new Codes();
            if (codeValue.Equals(default))
            {
                codeType.CodeTable = tableName;
                return codeType;
            }

            string shortCode = string.Empty;
            string codeDesc = string.Empty;
            string relatedShortCode = string.Empty;
            codeType.Id = codeValue;

            string sSQL;
            if (isStagingpolicySystem)
            {
                sSQL = String.Format(@"SELECT C.CODE_ID, C.SHORT_CODE, C.CODE_DESC, C.CODE_TABLE FROM CODES C WHERE C.CODE_ID = {0}" +
                                    " AND C.CODE_TABLE= '{1}'", codeValue, tableName);

                using DbReader objReader = DbFactory.ExecuteReader(this.Context.DbConn.ConnectionString, sSQL);
                while (objReader.Read())
                {
                    shortCode = objReader.GetString("SHORT_CODE");
                    codeDesc = objReader.GetString("CODE_DESC");
                }
            }
            else
            {
                if (tableName is null)
                {
                    tableName = string.Empty;
                }

                switch (tableName.ToLower())
                {
                    case "states":
                        GetStateCodeDetails(codeValue, ref shortCode, ref codeDesc, ref relatedShortCode);
                        break;
                    case "rm_sys_users":
                        shortCode = GetSystemUserDetails(codeValue);
                        break;

                    case "rm_sys_users_ovrdrestclaim":
                        shortCode = GetRmSysUsersOvrdrestClaimDetails(codeValue);
                        break;

                    case "glossary_":
                        sSQL = $"SELECT TABLE_NAME FROM GLOSSARY_TEXT WHERE TABLE_ID= {codeValue} AND LANGUAGE_CODE=1033";
                        using (DbReader objReader = Claims.Db.DbFactory.GetDbReader(this.Context.DbConn.ConnectionString, sSQL))
                        {
                            if (objReader.Read())
                            {
                                shortCode = objReader.GetString("TABLE_NAME");
                            }
                        }
                        break;

                    case "orghall":
                        this.Context.InternalSettings.CacheFunctions.GetStateInfo(codeValue, ref shortCode, ref codeDesc);
                        break;

                    default:
                        this.Context.LocalCache.GetCodeInfo(codeValue, ref shortCode, ref codeDesc, this.Context.RMUser.objUser.NlsCode);
                        break;
                }
            }
            codeType.ShortCode = shortCode;
            codeType.Desc = codeDesc;
            codeType.CodeTable = tableName;
            codeType.RelatedShortCode = relatedShortCode;
            return codeType;
        }

        private string GetRmSysUsersOvrdrestClaimDetails(int codeValue)
        {
            string shortCode = string.Empty;
            string sSQL = string.Concat("SELECT USER_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME,USER_DETAILS_TABLE.LOGIN_NAME"
                                  , " FROM USER_TABLE,USER_DETAILS_TABLE WHERE USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID"
                                  , " AND USER_DETAILS_TABLE.USER_ID = "
                                  , codeValue);
            using (DbReader objReader = Claims.Db.DbFactory.GetDbReader(this.Context.ConnectionStrings.RMXSecurity, sSQL))
            {
                if (objReader.Read())
                {
                    shortCode = objReader.GetString("FIRST_NAME");
                    if (shortCode != "")
                    {
                        shortCode += " ";
                    }

                    shortCode += objReader.GetString("LAST_NAME");
                    string sSQL1 = "SELECT COUNT(*) FROM CLM_RSTRCTD_USR_OVRD WHERE CLAIM_ID = 0 AND USER_ID=" + codeValue;
                    int iOvrdUserCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(Context.DbConn.ConnectionString, sSQL1), this.Context.ClientId);
                    if (iOvrdUserCount > 0)
                    {
                        shortCode += " " + objReader.GetString("LOGIN_NAME");
                        shortCode += " (System Override)";
                    }
                    else
                    {
                        shortCode = shortCode + " " + objReader.GetString("LOGIN_NAME");
                    }
                }
            }

            return shortCode;
        }

        private string GetSystemUserDetails(int codeValue)
        {
            string shortCode = string.Empty;
            string sSQL = string.Concat("SELECT USER_TABLE.USER_ID,USER_TABLE.LAST_NAME,USER_TABLE.FIRST_NAME,USER_DETAILS_TABLE.LOGIN_NAME"
                                  , " FROM USER_TABLE,USER_DETAILS_TABLE WHERE USER_TABLE.USER_ID = USER_DETAILS_TABLE.USER_ID", " AND USER_DETAILS_TABLE.USER_ID = "
                                  , codeValue);
            using (DbReader objReader = Claims.Db.DbFactory.GetDbReader(this.Context.ConnectionStrings.RMXSecurity, sSQL))
            {
                if (objReader.Read())
                {
                    shortCode = objReader.GetString("FIRST_NAME");
                    if (shortCode != "")
                    {
                        shortCode += " ";
                    }

                    shortCode += objReader.GetString("LAST_NAME");
                    shortCode = shortCode + " " + objReader.GetString("LOGIN_NAME");
                }
            }

            return shortCode;
        }

        private void GetStateCodeDetails(int codeValue, ref string shortCode, ref string codeDesc, ref string relatedShortCode)
        {
            using DbReader rdr = DbFactory.GetDbReader(this.Context.DbConn.ConnectionString, "SELECT STATE_ID,STATE_NAME,COUNTRY_ID FROM STATES WHERE STATE_ROW_ID = " + codeValue);
            if (rdr != null && rdr.Read())
            {
                shortCode = rdr.GetString("STATE_ID");
                codeDesc = rdr.GetString("STATE_NAME");
                relatedShortCode = rdr.GetString("COUNTRY_ID");

            }
        }

        #region IDisposable Members
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
        }

        #endregion
    }
    /// <summary>
    /// Base class for all ported RMObjLib classes.
    ///Only holds "disconnected" data items.
    /// </summary>
    public class DataObject : DataRoot, INavigation, IPersistence
    {
        private const int FULLMASK = 1220400601;
        private const int PARTIALMASK = 1220400602;
        private const int ISMASKON = 1220400600;
        internal static int NestedDumpLevel { get; private set; } = 0;
        protected readonly Hashtable m_PropertyInfoMap = new Hashtable(StringComparer.OrdinalIgnoreCase);  // JP 10.10.2005   Static hash table of PROPERTYINFO classes.
        private static readonly ReaderWriterLock m_PropertyInfoMapLock = new ReaderWriterLock();  // JP 10.06.2005   Lock to protect writes of static PropertyInfo hash table.
        private static readonly Hashtable m_ClassMetaInfoMap = new Hashtable(StringComparer.OrdinalIgnoreCase);  // BSB 01.08.2006   Static hash table of ClassMetaInfo objects.
        private static readonly ReaderWriterLock m_ClassMetaInfoMapLock = new ReaderWriterLock();  // BSB 01.10.06 Lock to protect writes of static MetaInfo.
        private static readonly Hashtable m_DeletionProhibitedChildTypes = new Hashtable(StringComparer.OrdinalIgnoreCase);

        public static Hashtable DeletionProhibitedChildTypes
        {
            get { return m_DeletionProhibitedChildTypes; }
        }

        protected string m_Summary;
        protected string m_sTableName;
        protected string m_sFilterClause;
        protected string m_sSQL;
        internal DataFieldList m_Fields = new DataFieldList();
        internal DataChildList m_Children = new DataChildList();
        internal Supplementals m_Supplementals = null;
        internal Hashtable m_PropertyMap = new Hashtable(StringComparer.OrdinalIgnoreCase);
        protected string m_sDateTimeStamp = "";
        private bool m_isNew = true;
        private bool m_isActionOwner = false;
        private bool m_isTransactionOwner = false;
        public bool IsActionOwner { get { return m_isActionOwner; } }
        public bool IsTransactionOwner { get { return m_isTransactionOwner; } }

        //EVENTS
        public event InitObjEventHandler InitObj;
        public event InitDataEventHandler InitData;
        public event CalculateDataEventHandler CalculateData;
        public event ValidateEventHandler ValidateData;
        public event BeforeSaveEventHandler BeforeSave;
        public event AfterSaveEventHandler AfterSave;
        public event BeforeDeleteEventHandler BeforeDelete;

        public bool ByPassPolicyactivityLogimporttool { get; set; } = false;

        public bool ByPassFasLogForimporttool { get; set; } = false;

        public bool IsMigrationImport { get; set; } = false;

        public bool ByPassClaimActivityLogimporttool { get; set; } = false;

        public bool ByPassScriptEditor { get; set; } = false;
        public bool ExcludeParentFromSave { get; set; } = false;

        public int ExistingClaimPolicy { get; set; } = -1;
        public bool DefaultDateTimeAndUser { get; set; } = true;
        public bool ByPassPostTransCommit { get; set; } = false;

        /// <summary>
        /// Raise an event to call custom script Init function
        /// MITS 12028
        /// </summary>
        public override void InitializeScriptData()
        {
            this.InitData(this, new InitDataEventArgs());
        }

        private void InitObjDefaultHandler(object sender, InitObjEventArgs e)
        {
            bool bWasLocked = Locked;
            this.Context.PreInitThrow(this, e);
            this.Locked = bWasLocked;
        }

        private void InitDataDefaultHandler(object sender, InitDataEventArgs e)
        {
            if (this.FiringScriptFlag != 0)
            {
                Context.RunDataModelScript(ScriptTypes.SCRIPTID_INITIALIZE, sender);
            }
        }
        private bool CalculateDataDefaultHandler(object sender, CalculateDataEventArgs e)
        {
            //MITS 12028 Only call script when the action is originated from the specified screen
            if (this.FiringScriptFlag == 2)
            {
                Context.RunDataModelScript(ScriptTypes.SCRIPTID_CALCULATE, sender);
                this.FiringScriptFlag++;
            }
            return (Context.ScriptValidationErrors.Count == 0);
        }
        private bool ValidateDefaultHandler(object sender, ValidateEventArgs e)
        {
            //MITS 12028 Only call script when the action is originated from the specified screen
            if (this.FiringScriptFlag == 3 && (!this.IsValidationScriptCalled))
            {
                Context.RunDataModelScript(ScriptTypes.SCRIPTID_VALIDATE, sender);
                this.IsValidationScriptCalled = true;
                this.FiringScriptFlag++;
            }
            return (Context.ScriptValidationErrors.Count == 0);
        }
        private bool BeforeSaveDefaultHandler(object sender, BeforeSaveEventArgs e)
        {
            //MITS 12028 Only call script when the action is originated from the specified screen
            if (this.FiringScriptFlag == 4)
            {
                Context.RunDataModelScript(ScriptTypes.SCRIPTID_BEFORESAVE, sender);
                this.FiringScriptFlag++;
            }
            return (Context.ScriptValidationErrors.Count == 0);
        }
        private void AfterSaveDefaultHandler(object sender, AfterSaveEventArgs e)
        {
            //MITS 12028 Only call script when the action is originated from the specified screen
            if (this.FiringScriptFlag == 5)
            {
                Context.RunDataModelScript(ScriptTypes.SCRIPTID_AFTERSAVE, sender);
            }
        }
        private bool BeforeDeleteDefaultHandler(object sender, BeforeDeleteEventArgs e)
        {
            //MITS 12028 Only call script when the action is originated from the specified screen
            if (this.FiringScriptFlag == 6)
            {
                Context.RunDataModelScript(ScriptTypes.SCRIPTID_BEFOREDELETE, sender);
            }
            return (Context.ScriptValidationErrors.Count == 0);
        }

        //INNER CLASSES
        public ArrayList SerializationSequence
        {
            get
            {
                this.MetaInfo.PropertyLock.AcquireReaderLock(-1);
                try
                {
                    return (ArrayList)this.MetaInfo.SerializationSequence.Clone();
                }
                finally { this.MetaInfo.PropertyLock.ReleaseReaderLock(); }
            }

        }
        internal ClassMetaInfo MetaInfo
        {
            get
            {
                string sClassName = this.Context.ClientId + "." + this.Context.RMDatabase.DataSourceName + "." + this.GetType().Name;
                m_ClassMetaInfoMapLock.AcquireReaderLock(-1);
                try
                {
                    if (m_ClassMetaInfoMap.ContainsKey(sClassName))
                        return m_ClassMetaInfoMap[sClassName] as ClassMetaInfo;
                }
                finally { m_ClassMetaInfoMapLock.ReleaseReaderLock(); }

                //Not already loaded - must prepare, store and return a valid ClassMetaInfo...
                m_ClassMetaInfoMapLock.AcquireWriterLock(-1);
                try
                {
                    // BSB 1.27.2005 
                    // Threading Issue Fix -Add another check in case between the end of the read 
                    // and the start of the write lock some other thread has 
                    // finished populating the Map.
                    ClassMetaInfo ret = null;
                    if (m_ClassMetaInfoMap.ContainsKey(sClassName))
                        ret = m_ClassMetaInfoMap[sClassName] as ClassMetaInfo;
                    else
                    {
                        ret = new ClassMetaInfo(this);
                        m_ClassMetaInfoMap.Add(sClassName, ret);
                    }
                    return ret;

                }
                finally { m_ClassMetaInfoMapLock.ReleaseWriterLock(); }


            }
        }
        private DataTable GetSchemaTable()
        {
            DbReader objReader = null;
            try
            {
                objReader = base.Context.DbConnLookup.ExecuteReader(String.Concat("SELECT * FROM "
                    , this.m_sTableName
                    , " WHERE 1=0"
                    ));
                return objReader.GetSchemaTable();
            }
            finally
            {
                if (objReader != null)
                    objReader.Close();
            }
        }

        // Get SerializationSequence from any base object(s)
        // Then wait for InitChilren\InitFields to populate the 
        // remaining slots.
        private ArrayList GetBaseSerializationSequence()
        {
            Type b = this.GetType().BaseType;

            ArrayList ret = new ArrayList(this.Properties.Count);
            ClassMetaInfo baseClassMetaInfo;
            if (b.Name != "DataObject")
            {
                //Fetch SerializationSequence of Immediate Base object.
                bool bAlreadyLocked = (m_ClassMetaInfoMapLock.IsReaderLockHeld || m_ClassMetaInfoMapLock.IsWriterLockHeld);
                if (!bAlreadyLocked)
                    m_ClassMetaInfoMapLock.AcquireReaderLock(-1);
                try
                {
                    baseClassMetaInfo = DataObject.m_ClassMetaInfoMap[this.Context.ClientId + "." + this.Context.RMDatabase.DataSourceName + "." + b.Name] as ClassMetaInfo;
                }
                finally { if (!bAlreadyLocked) m_ClassMetaInfoMapLock.ReleaseReaderLock(); }

                if (baseClassMetaInfo != null) //Apply BaseSerializationSequence (to be extended by our own InitXXX routines.)
                {
                    baseClassMetaInfo.PropertyLock.AcquireReaderLock(-1);
                    try
                    {
                        ret = baseClassMetaInfo.SerializationSequence.Clone() as ArrayList;
                    }
                    finally { baseClassMetaInfo.PropertyLock.ReleaseReaderLock(); }
                }// Otherwise: we're being invoked on the way 
                 // to building a derived class before the base class has 
                 // been added yet.  Let the Initxxx routines run in order and this should be fine...
            }
            return ret;
        }

        private Hashtable GetPropertyMetaInfoMap()
        {
            Type b = this.GetType().BaseType;
            Hashtable ret = new Hashtable(this.Properties.Count);
            ClassMetaInfo baseClassMetaInfo;
            if (b.Name != "DataObject")
            {
                //Fetch SerializationSequence of Immediate Base object.
                bool bAlreadyLocked = (m_ClassMetaInfoMapLock.IsReaderLockHeld || m_ClassMetaInfoMapLock.IsWriterLockHeld);
                if (!bAlreadyLocked)
                    m_ClassMetaInfoMapLock.AcquireReaderLock(-1);
                try
                {
                    baseClassMetaInfo = DataObject.m_ClassMetaInfoMap[this.Context.ClientId + "." + this.Context.RMDatabase.DataSourceName + "." + b.Name] as ClassMetaInfo;
                }
                finally { if (!bAlreadyLocked) m_ClassMetaInfoMapLock.ReleaseReaderLock(); }

                //Apply Base PropertyMetaInfoMap (to be extended by our own InitXXX routines.)
                if (baseClassMetaInfo != null) //Apply PropertyMetaInfoMap (to be extended by our own InitXXX routines.)
                {
                    baseClassMetaInfo.PropertyLock.AcquireReaderLock(-1);
                    try
                    {
                        ret = baseClassMetaInfo.PropertyMetaInfoMap.Clone() as Hashtable;
                    }
                    finally { baseClassMetaInfo.PropertyLock.ReleaseReaderLock(); }

                }// Otherwise: we're being invoked on the way 
                 // to building a derived class before the base class has 
                 // been added yet.  Let the Initxxx routines run in order and this should be fine...
            }
            return ret;

        }
        public class ClassMetaInfo
        {
            private readonly ReaderWriterLock m_PropertyLock = new ReaderWriterLock();
            public ReaderWriterLock PropertyLock { get { return m_PropertyLock; } }

            private readonly Hashtable m_SchemaTableMap = null;
            private readonly ArrayList m_SerializationSequence = null;//SerializationSequence (ArrayList of PropertyMetaInfo)
            private readonly Hashtable m_PropertyMetaInfoMap = null; //Hash of PropertyMetaInfo(s) on PropertyName
            private Hashtable m_PropertyDefaultsMap = null;//Hash of PropertyDefaults on PropertyName



            public bool IsFullyPrepared { get { return (IsChildrenPrepared && IsFieldsPrepared); } }

            public DataTable LazyLoadedSchemaTable(DataObject buildFrom)
            {
                LockCookie cookie = new LockCookie();
                bool bDownGradeOnly = false;

                if (!m_SchemaTableMap.ContainsKey(buildFrom.Context.DbConn.ConnectionString))
                {
                    if (PropertyLock.IsReaderLockHeld)
                    {
                        cookie = PropertyLock.UpgradeToWriterLock(-1);
                        bDownGradeOnly = true;
                    }
                    else
                        PropertyLock.AcquireWriterLock(-1);

                    try
                    {
                        m_SchemaTableMap.Add(buildFrom.Context.DbConn.ConnectionString, buildFrom.GetSchemaTable());
                    }
                    finally
                    {
                        // Ensure that the lock is released.
                        if (bDownGradeOnly)
                            PropertyLock.DowngradeFromWriterLock(ref cookie);
                        else
                            PropertyLock.ReleaseWriterLock();
                    }
                }
                return (DataTable)m_SchemaTableMap[buildFrom.Context.DbConn.ConnectionString];
            }
            public ArrayList SerializationSequence { get { return m_SerializationSequence; } }
            public Hashtable PropertyMetaInfoMap { get { return m_PropertyMetaInfoMap; } }

            public bool IsFieldsPrepared { get; set; }
            public bool IsChildrenPrepared { get; set; }

            public Hashtable LazyLoadedPropertyDefaultsMap(DataObject objBuildFrom)
            {
                LockCookie cookie = new LockCookie();
                bool bDownGradeOnly = false;

                if (m_PropertyDefaultsMap == null)
                {
                    if (PropertyLock.IsReaderLockHeld)
                    {
                        cookie = PropertyLock.UpgradeToWriterLock(-1);
                        bDownGradeOnly = true;
                    }
                    else
                        PropertyLock.AcquireWriterLock(-1);

                    try
                    {
                        m_PropertyDefaultsMap = objBuildFrom.GetPropertyDefaults();
                    }
                    finally
                    {
                        // Ensure that the lock is released.
                        if (bDownGradeOnly)
                            PropertyLock.DowngradeFromWriterLock(ref cookie);
                        else
                            PropertyLock.ReleaseWriterLock();
                    }
                }
                return m_PropertyDefaultsMap;
            }

            internal ClassMetaInfo(DataObject buildFrom)
            {
                this.PropertyLock.AcquireWriterLock(-1);
                try
                {
                    m_SchemaTableMap = new Hashtable(50)
                    {
                        { buildFrom.Context.DbConn.ConnectionString, buildFrom.GetSchemaTable() }
                    };
                    m_SerializationSequence = buildFrom.GetBaseSerializationSequence();
                    m_PropertyMetaInfoMap = buildFrom.GetPropertyMetaInfoMap();
                    IsFieldsPrepared = false;
                    IsChildrenPrepared = false;
                }
                finally { this.PropertyLock.ReleaseWriterLock(); }
            }

        }

        //Represent an Item in the "Per Derived Class Static" Property Meta Info Cache
        //Supports Perf improvement for Serialize\Populate Routines
        public class PropertyMetaInfo
        {
            private ExtendedTypeAttribute m_ExtendedTypeAttribute = null;
            public ExtendedTypeAttribute ExtendedTypeAttribute { get { return m_ExtendedTypeAttribute; } }

            private string m_PropertyName = "";
            public string PropertyName { get { return m_PropertyName; } }

            private bool m_IsDbField = false;
            public bool IsDbField { get { return m_IsDbField; } }

            internal PropertyMetaInfo(string propertyName, bool isDbField) //,object defaultValue)
            {
                Init(propertyName, isDbField, null);
            }
            internal PropertyMetaInfo(string propertyName, bool isDbField, ExtendedTypeAttribute ext) //,object defaultValue)
            {
                Init(propertyName, isDbField, ext);
            }
            private void Init(string propertyName, bool isDbField, ExtendedTypeAttribute ext) //,object defaultValue)
            {
                m_ExtendedTypeAttribute = ext;
                m_PropertyName = propertyName;
                m_IsDbField = isDbField;
            }

        }

        //METHODS
        #region Constructor Logic
        static DataObject()
        {
            // BSB 04.17.2007 These types cannot be deleted by their parents.
            // The developer must explicitly call delete on each
            // object if they wish to force deletion.
            // In some cases (Veh, Entity) deletion may in fact mean
            // simply flagging the record as deleted.
            m_DeletionProhibitedChildTypes.Add("Entity", "Entity");
            m_DeletionProhibitedChildTypes.Add("Policy", "Policy");
            m_DeletionProhibitedChildTypes.Add("PolicyEnh", "PolicyEnh");
            m_DeletionProhibitedChildTypes.Add("DisabilityPlan", "DisabilityPlan");
            m_DeletionProhibitedChildTypes.Add("FundsList", "FundsList");
            m_DeletionProhibitedChildTypes.Add("ReserveCurrentList", "ReserveCurrentList");
            m_DeletionProhibitedChildTypes.Add("FundsTransSplitList", "FundsTransSplitList");
            m_DeletionProhibitedChildTypes.Add("BrsInvoice", "BrsInvoice");
            m_DeletionProhibitedChildTypes.Add("BrsInvoiceDetail", "BrsInvoiceDetail");
            m_DeletionProhibitedChildTypes.Add("MedicalStaff", "MedicalStaff");
            m_DeletionProhibitedChildTypes.Add("Patient", "Patient");
            m_DeletionProhibitedChildTypes.Add("Physician", "Physician");
            m_DeletionProhibitedChildTypes.Add("Employee", "Employee");
            m_DeletionProhibitedChildTypes.Add("Vehicle", "Vehicle");
            m_DeletionProhibitedChildTypes.Add("VehicleXAccDateList", "VehicleXAccDateList");
            m_DeletionProhibitedChildTypes.Add("VehicleXInspctList", "VehicleXInspctList");
        }
        internal DataObject(Context context) : base(true, context)
        {
            Configure();
        }
        internal DataObject(bool isLocked, Context context)
            : base(isLocked, context)
        {
            Configure();
        }
        #endregion

        #region IPersistence Implementation
        /// <summary>
        /// Delete
        /// </summary>
        public virtual void Delete()
        {
            if (!this.BeforeDelete(this, new BeforeDeleteEventArgs()))
            {
                throw new RMAppException("DataObject.Delete.Exception");
            }

            EnforceLock(Assembly.GetCallingAssembly().FullName == Assembly.GetExecutingAssembly().FullName);
            this.m_isTransactionOwner = false;
            //Record not in DB yet. Just clear memory and exit.
            if (this.IsNew)
            {
                this.Clear();
                return;
            }

            //We cannot in good conscience delete a stale object since it may be hanging off of a parent left over 
            // from a previous and unrelated parent record.  This is because children don't automatically load until their property is 
            // accessed from the parent.  
            // Therefore, during the parent delete, we should make sure that all child properties get touched before the 
            // delete call is propogated or else are deleted in some other way. (See OnChildDelete())
            if ((this as IDataModel).IsStale)
            {
                this.Clear();
                return;
            }

            try
            {
                if (this.Context.DbTrans == null)
                {
                    this.Context.DbTrans = this.Context.DbConn.BeginTransaction();
                    this.m_isTransactionOwner = true;
                }
                LogClaimActivity("DEL");
                object[] arr = this.m_Children.GetKeyArray();
                string sChildTypeName = "";
                string sChildName = string.Empty;
                for (int i = 0; i < arr.Length; i++)
                {
                    sChildTypeName = this.m_Children[(string)arr[i]].GetType().Name;
                    sChildName = (string)arr[i];
                    if (!(DataObject.m_DeletionProhibitedChildTypes.ContainsKey(sChildTypeName) ||
                        DataObject.m_DeletionProhibitedChildTypes.ContainsValue(sChildName)))
                        OnChildDelete((string)arr[i], this.m_Children[(string)arr[i]] as IDataModel);
                }
                if (OnSuppDelete())
                {
                    m_Supplementals.Delete();
                }

                string SQL = OnBuildDeleteSQL();
                DbCommand cmd = Context.DbConn.CreateCommand();
                cmd.Transaction = this.Context.DbTrans;
                cmd.CommandText = SQL;
                cmd.ExecuteNonQuery();

                if (this.IsTransactionOwner)
                {
                    this.OnPreCommitDelete();
                    Context.DbTrans.Commit();
                    this.OnPostCommitDelete();
                }
                this.Clear();
            }
            catch (Exception e)
            {
                if (Context.DbTrans != null)
                    Context.DbTrans.Rollback();
                throw new RMAppException("DataObject.Delete.Exception", e);
            }
            finally
            {
                if (this.IsTransactionOwner)
                {
                    this.Context.DbTrans = null;
                    this.m_isTransactionOwner = false;
                }
            }
        }

        /// <summary>
        /// Provides an interception point for derived classes  to decide whether 
        /// or not the save should be bubbled to a parent object and handled there instead.
        /// 
        /// Overridden only in implementing classes that choose NOT to bubble saves.
        /// </summary>
        protected virtual bool OnForceParentSave()
        {
            return true;
        }
        /// <summary>
        /// Provides an interception point for derived classes  to generate and assign 
        /// a new unique key from the glossary (or not as desired.)
        /// 
        /// Overridden only in implementing classes that choose NOT to generate a glossary unique row id.
        /// </summary>
        protected virtual void OnBuildNewUniqueId()
        {
            this.KeyFieldValue = Context.GetNextUID(this.Table);
        }

        /// <summary>
        /// Provides an interception point for derived classes to handle 
        /// singleton activities required before the full save can be committed.
        /// </summary>
        protected virtual void OnPreCommitSave()
        {
            //Nothing here just a hook for derived classes.
        }

        /// <summary>
        /// Provides an interception point for derived classes to handle 
        /// singleton activities required immediately after the full save has been committed.
        /// </summary>
        protected virtual void OnPostCommitSave()
        {
            //Nothing here just a hook for derived classes.
        }
        public delegate void PostCurrentObjectSaveHandler();
        public event PostCurrentObjectSaveHandler OnPostCurrentObjectSave;

        public void PostCurrentObjectSaveThrow()
        {

            if (OnPostCurrentObjectSave != null)
            {
                PostCurrentObjectSaveHandler objEventToInvoke = OnPostCurrentObjectSave;
                OnPostCurrentObjectSave = null;
                objEventToInvoke();
            }
            else
            {
                this.OnPostCurrentObjectSave = null;
            }
        }

        /// <summary>
        /// Provides an interception point for derived classes to handle 
        /// singleton activities required before the full delete can be committed.
        /// This code is run IF AND ONLY IF the delete is INITIATED on this object.
        /// It ONLY runs on the object upon which client code initiated the deletion.
        /// It is NEVER invoked on a "cascading" deleted object. 
        /// </summary>
        protected virtual void OnPreCommitDelete()
        {
            //Nothing here just a hook for derived classes.
        }

        /// <summary>
        /// Provides an interception point for derived classes to handle 
        /// singleton activities required immediately after the full delete has been committed.
        /// This code is run IF AND ONLY IF the delete is INITIATED on this object.
        /// It ONLY runs on the object upon which client code initiated the deletion.
        /// It is NEVER invoked on a "cascading" deleted object. 
        /// </summary>
        protected virtual void OnPostCommitDelete()
        {
            //Nothing here just a hook for derived classes.
        }


        public virtual bool WillSave()
        {
            //Check for Dirty
            if (!this.AnyDataChanged)
                return false;

            //Check for Stale
            if ((this as IDataModel).IsStale)
                return false;

            return true;
        }

        /// <summary>
        /// Save provides a basic save functionality calling out to overridden methods for custom logic in 
        /// the implementing classes.
        /// </summary>
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public virtual void Save()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            bool isNew = false;
            bool isStamped = this.m_Fields.ContainsField("DTTM_RCD_LAST_UPD");
            bool bThisRoutineWroteToDb = false;
            this.m_isActionOwner = true;
            m_sDateTimeStamp = Common.Conversion.ToDbDateTime(DateTime.Now);
            IPersistence pIPer;
            try
            {
                if (this.DataModelState == DataObjectState.IsSaving)
                    this.m_isActionOwner = false;

                this.DataModelState = DataObjectState.IsSaving;

                if (!this.AnyDataChanged || (this as IDataModel).IsStale)
                    return;
                ValidateScripting();

#pragma warning disable S3060 // "is" should not be used with "this"
                if (this.m_isActionOwner && !IsMigrationImport && this is Claim claim && this.IsNew && claim.AdjusterList != null && claim.AdjusterList.Count == 0 && !((IDataModel)claim.AdjusterList).IsStale)
#pragma warning restore S3060 // "is" should not be used with "this"
                {
                    AutoAssignAdjuster();
                }

                if (OnForceParentSave() && this.Parent is DataObject objParent)
                {
                    pIPer = objParent as IPersistence;
                    if (objParent.DataModelState != DataObjectState.IsSaving && (pIPer.IsNew || pIPer.AnyDataChanged))
                    {
                        pIPer.Save();
                        if (this.IsNew || this.AnyDataChanged)
                        {
                            this.Save();
                        }
                        return;
                    }
                }

                if (this.Context.DbTrans == null)
                {
                    this.Context.DbTrans = Context.DbConn.BeginTransaction();
                    this.m_isTransactionOwner = true;
                }
                object[] arr = this.m_Children.GetKeyArray();
                CallOnChildPreSave(arr);
                ExecuteWriter(ref isNew, isStamped, ref bThisRoutineWroteToDb);

                TableChecks();

                //JIRA RMA-1346 nshah28 End
                //Nitin Sachdeva: Mits:26418 - Claim Activity log
                if (!IsMigrationImport && !ByPassClaimActivityLogimporttool)
                {
                    LogClaimActivity("New");
                }
                //Book-Keeping Now that we should have the current table data saved, let's say we're not "new" anymore.
                m_isNew = false;

                //For each Child object, simply notify our derived class implementation for each known object.
                arr = this.m_Children.GetKeyArray();
                CallOnChildPostSave(isNew, arr);

                if (!IsMigrationImport)
                {
                    if (!ByPassPolicyactivityLogimporttool)
                        LogActivityForPolicyInterface(isNew);

                    if (!ByPassFasLogForimporttool)
                    {
                        LogActivityForFASInterface();
                    }
                }
                //************************************************************************
                // SUPPLEMENTALS IMPLEMENTATION
                //************************************************************************
                if (m_Supplementals.DefinitionLoaded)
                {
                    CallOnSetSupplementalKeyValues();
                    //BSB Moved after Key Assignment (Key value assignment should not affect DataChanged status)
                    // Fix for an issue where if the user changes a claim immediately after creating it 
                    // with no intervening navigation, the serialized Supp key does not reflect that 
                    // of the new claim.  This causes any further save attempt to actually create
                    // a supp row unnecessarily.
                    if (m_Supplementals.DataChanged)
                        this.Supplementals.Save();
                }

                this.PostCurrentObjectSaveThrow();
                if (this.m_isTransactionOwner)
                {
                    OnPreCommitSave();
                    Context.DbTrans.Commit();
                    Context.DbTrans = null;
                }
                // BSB 08.21.2006 Book-keep in-memory locking stamps immediately
                // after commit (if committing) in case something in 
                // PostTransThrow or OnPostCommitSave
                // needs to update these same records we need the stamps to be
                // up to date.
                if (isStamped && bThisRoutineWroteToDb)
                {
                    if (isNew)
                    {
                        this.m_Fields["DTTM_RCD_ADDED"] = m_sDateTimeStamp;
                        this.m_Fields["ADDED_BY_USER"] = Context.RMUser.LoginName;
                    }
                    this.m_Fields["DTTM_RCD_LAST_UPD"] = m_sDateTimeStamp;
                    this.m_Fields["UPDATED_BY_USER"] = Context.RMUser.LoginName;
                }
                if (this.IsTransactionOwner)
                {
                    if (!ByPassPostTransCommit)
                    {
                        Context.PostTransThrow();
                    }
                    else
                    {
                        Context.DestroyPostTransForMigration();
                    }
                    OnPostCommitSave();
                }

                this.ChildFunctionCall();
                this.m_DataChanged = false;

                this.AfterSave(this, new AfterSaveEventArgs());
            }
            catch (RMAppException)
            {
                if (Context.DbTrans != null)
                {
                    try { Context.DbTrans.Rollback(); }
                    catch
                    {
                        // Don't throw exception in case of failure.
                    }
                    Context.DbTrans = null;
                }
                throw;
            }
            //Deb: throw the RM Exeception
            catch (Exception e)
            {
                if (Context.DbTrans != null)
                {
                    try { Context.DbTrans.Rollback(); }
                    catch
                    {
                        // Don't throw exception in case of failure.
                    }
                    Context.DbTrans = null;
                }
                throw new RMAppException("DataObject.Save.Exception", e);
            }
            finally
            {
                if (this.IsTransactionOwner)
                {
                    this.Context.DbTrans = null;
                    this.m_isTransactionOwner = false;
                }
                if (this.IsActionOwner)
                {
                    this.DataModelState = DataObjectState.IsReady;
                    this.m_isActionOwner = false;
                }
            }
        }

        private void ExecuteWriter(ref bool isNew, bool isStamped, ref bool bThisRoutineWroteToDb)
        {
            if (this.DataChanged || this.IsNew)
            {
                bThisRoutineWroteToDb = true;
                DbWriter objWriter = GetDbWriter(isStamped);
                objWriter.Tables.Add(this.Table);
                objWriter.DefaultDateTimeAndUser = this.DefaultDateTimeAndUser;
                int iBES = 0;
                int iConfRec = 0;
                CommonFunctions.GetBesConfFlag(this.Context.RMDatabase.DataSourceId, this.Context.ConnectionStrings.RMXSecurity, ref iBES, ref iConfRec);
                if (objWriter.Tables[0].ToString().Equals("ADDRESS") && this.KeyFieldValue > 0)
                {
                    this.m_isNew = false;
                }

                if (objWriter.Tables[0].ToString().Equals("ENTITY") && this.KeyFieldValue == 0 && string.IsNullOrEmpty((this as Entity).LastName))
                {
                    this.m_isNew = false;
                }

                isNew = ExecuteQuery(isNew, objWriter, iBES);
                AddFields(objWriter);
                objWriter.Execute(this.Context.DbTrans);
            }
        }

        private bool ExecuteQuery(bool isNew, DbWriter objWriter, int iBES)
        {
            if (this.IsNew)
            {
                OnBuildNewUniqueId();
                if (Context.DbConn.DatabaseType == eDatabaseType.DBMS_IS_ORACLE && (string)objWriter.Tables[0] == "WPA_DIARY_ENTRY" && iBES == -1)
                {
                    objWriter.Tables[0] = "WPA_DIARY_ENTRY_SYNM";
                }

                isNew = true;
                AddDataFields(objWriter);
            }
            else
            {
                if (Context.DbConn.DatabaseType == eDatabaseType.DBMS_IS_ORACLE && (string)objWriter.Tables[0] == "WPA_DIARY_ENTRY" && iBES == -1)
                {
                    objWriter.Tables[0] = "WPA_DIARY_ENTRY_SYNM";
                }
                objWriter.Where.Add(string.Format(" {0}={1} ", this.KeyFieldName, this.KeyFieldValue));
            }

            return isNew;
        }

        private void AddFields(DbWriter objWriter)
        {
            object[] arr = this.m_Fields.GetKeyArray();
            for (int i = 0; i < arr.Length; i++)
            {
                objWriter.Fields.Add((string)arr[i], this.GetField((string)arr[i]));
            }
        }

        private void CallOnChildPostSave(bool isNew, object[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
                if (!(this.m_Children[(string)arr[i]] as IDataModel).IsStale)
                    CallOnChildPostSave((string)arr[i], this.m_Children[(string)arr[i]] as IDataModel, isNew);
        }

        private void TableChecks()
        {
            if (this.Table == "RESERVE_CURRENT")
            {
                string sResStatusShortCode = Context.LocalCache.GetRelatedShortCode(((ReserveCurrent)(this)).ResStatusCode).ToUpper();
                if (sResStatusShortCode == "H" || sResStatusShortCode == "O" || sResStatusShortCode == "RE")
                {
                    m_isNew = true;
                }
            }

            // If new claim created, updated date is blank. so set m_isNew=true
            if (this.Table == "CLAIM" && ((Claim)(this)).DttmRcdLastUpd == "")
            {
                m_isNew = true;
            }

            if (this.Table == "FUNDS")
            {
                string sTransStatus = Context.LocalCache.GetShortCode(((Funds)(this)).StatusCode).ToUpper();
                if (((Funds)(this)).VoidFlag || ((Funds)(this)).StopPayFlag || ((Funds)(this)).ReissueFlag || ((Funds)(this)).OffSetFlag || ((Funds)(this)).FinalPaymentFlag || sTransStatus == "P")//pgupta93: RMA-48872 IC Retrofit
                {
                    m_isNew = true;
                }
            }
        }

        private void AddDataFields(DbWriter objWriter)
        {
            this.MetaInfo.PropertyLock.AcquireReaderLock(-1);
            try
            {
                DataTable schemaTable = this.MetaInfo.LazyLoadedSchemaTable(this);
                if (schemaTable.Rows.Count != m_Fields.Count())
                    foreach (DataRow row in schemaTable.Rows)
                    {
                        string ColumnName = row["ColumnName"].ToString();
                        if (!this.m_Fields.ContainsField(ColumnName))
                            objWriter.Fields.Add(ColumnName, DataObject.GetCLRTypeDefault(row["DataType"].ToString()));
                    }
            }
            finally { this.MetaInfo.PropertyLock.ReleaseReaderLock(); }
        }

        private DbWriter GetDbWriter(bool isStamped)
        {
            DbWriter objWriter;
            if (!this.IsNew && base.Context.IsImportToolMigration)
            {
                objWriter = DbFactory.GetDbWriter(Context.DbConn, m_sDateTimeStamp, Context.RMUser.LoginName, this.GetFieldString("DTTM_RCD_LAST_UPD"));
            }
            else
            {
                objWriter = isStamped
                    ? DbFactory.GetDbWriter(Context.DbConn, m_sDateTimeStamp, Context.RMUser.LoginName, this.GetFieldString("DTTM_RCD_LAST_UPD"))
                    : DbFactory.GetDbWriter(Context.DbConn);
            }

            return objWriter;
        }

        private void CallOnChildPreSave(object[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
                if (!(this.m_Children[(string)arr[i]] as IDataModel).IsStale)
                    CallOnChildPreSave((string)arr[i], this.m_Children[(string)arr[i]] as IDataModel);
        }

        private void ValidateScripting()
        {
            if (this.m_isActionOwner && !ByPassScriptEditor && Context.LocalCache.IsScriptEditorEnabled())
            {
                if (!this.CalculateData(this, new CalculateDataEventArgs()))
                {
                    throw new RMAppException(string.Format("ScriptEditor.CalculateData.ValidationFailure: Error occurred while saving {0} record", this.m_sTableName));
                }
                if (!this.ValidateData(this, new ValidateEventArgs()))
                {
                    throw new RMAppException(string.Format("ScriptEditor.ValidateData.ValidationFailure: Error occurred while saving {0} record", this.m_sTableName));
                }
                if (!this.BeforeSave(this, new BeforeSaveEventArgs()))
                {
                    throw new RMAppException(string.Format("ScriptEditor.BeforeSave.ValidationFailure: Error occurred while saving {0} record", this.m_sTableName));
                }
            }
        }

        //Start averma62 MITS 32386 rmA - FAS Integration
        private void LogActivityForFASInterface()
        {
            //asharma326 Insert data to fas table when FAS is ON MITS 34849 
            if (this.Context.InternalSettings.SysSettings.EnableFAS == -1)
            {
                int iClaimId = 0;
                try
                {
                    //asharma326 MITS 34785
                    if (this.Table == "RESERVE_CURRENT" || this.Table == "EXPERT" || this.Table == "PERSON_INVOLVED"
                        || this.Table == "CLAIM_ADJUSTER" || this.Table == "CLAIM_X_PROPERTYLOSS" || this.Table == "UNIT_STAT"
                        || this.Table == "EVENT" || this.Table == "CLAIM" || this.Table == "CLAIMANT" || this.Table == "CLAIM_X_POLICY"
                        || this.Table == "CLAIM_X_LITIGATION" || this.Table == "DEFENDANT" || this.Table == "FUNDS"
                        || this.Table == "CLAIM_X_PROPERTY" || this.Table == "CLAIM_X_LIABILITYLOSS" || this.Table == "ENTITY_X_ADDRESSES" || this.Table == "UNIT_X_CLAIM")
                    {
                        string sSelectSQL;
                        switch (this.Table)
                        {
                            case "CLAIM":
                                iClaimId = (this as Claim).ClaimId;
                                break;

                            case "CLAIMANT":
                                iClaimId = (this as Claimant).ClaimId;
                                break;

                            case "CLAIM_X_LITIGATION":

                                iClaimId = (this as ClaimXLitigation).ClaimId;
                                break;

                            case "DEFENDANT":
                                iClaimId = (this as Defendant).ClaimId;
                                break;

                            case "FUNDS":
                                iClaimId = (this as Funds).ClaimId;
                                break;

                            case "UNIT_STAT":
                                iClaimId = (this as UnitStat).ClaimId;
                                break;

                            case "CLAIM_X_LIABILITYLOSS":
                                iClaimId = (this as ClaimXLiabilityLoss).ClaimId;
                                break;

                            case "CLAIM_X_PROPERTYLOSS":
                                iClaimId = (this as ClaimXPropertyLoss).ClaimId;
                                break;

                            case "UNIT_X_CLAIM":
                                iClaimId = (this as UnitXClaim).ClaimId;
                                break;

                            case "CLAIM_X_POLICY":
                                iClaimId = (this as ClaimXPolicy).ClaimId;
                                break;
                            case "CLAIM_ADJUSTER":
                                iClaimId = (this as ClaimAdjuster).ClaimId;
                                break;
                            case "EXPERT":
                                sSelectSQL = "SELECT CLAIM_ID FROM CLAIM_X_LITIGATION WHERE LITIGATION_ROW_ID =" + (this as Expert).LitigationRowId;
                                iClaimId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(Context.DbConn.ConnectionString, sSelectSQL), this.Context.ClientId);
                                break;
                            case "RESERVE_CURRENT":
                                iClaimId = (this as ReserveCurrent).ClaimId;
                                break;
                        }
                        if (iClaimId > 0)
                        {
                            sSelectSQL = "SELECT ROW_ID FROM RMA_FAS_CLAIM_EXP WHERE CLAIM_ID=" + iClaimId;
                            int iRowId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(Context.DbConn.ConnectionString, sSelectSQL), this.Context.ClientId);
                            CommonFunctions.CreateLogForFASInterface(Context.DbConn.ConnectionString, iRowId, iClaimId, this.Context.ClientId);
                        }

                    }
                }
                catch (Exception e)
                {
                    throw new RMAppException("LogActivityForFASInterface.Save.Exception", e);
                }
            }
        }
        //End averma62 MITS 32386 rmA - FAS Integration



        //RMA-17183
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        public int FundsClaimActLog(Funds objFunds, ref StringBuilder sbText, bool bPrinted, int iActType)
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            int baseCurrencyCode = this.Context.InternalSettings.SysSettings.BaseCurrencyType;
            int paymentCurrencyCode = objFunds.PmtCurrencyType; //nshah28 RMA-31995    
            double dAmount = ((Funds)(this)).Amount;
            Entity oEntity = (Entity)Children["PayeeEntity"];
            string flagType = string.Empty;
            string ssType = string.Empty;
            sbText = new StringBuilder();
            string sReserveType = string.Empty;// 26700-
            string sSuppPay = string.Empty;
            bool bIsFirstFinalPayment = false;
            foreach (FundsTransSplit objSplit in (this as Funds).TransSplitList)
            {
                sReserveType = Context.LocalCache.GetCodeDesc(objSplit.ReserveTypeCode);//26700
                bIsFirstFinalPayment = objSplit.IsFirstFinal;
            }
            //RMA-17183

            //some where this 2 fields are set as "1" OR "-1", so "0" always be false rest is True
            if (((Funds)(this)).CollectionFlag)
            {
                flagType = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Collection", this.Context.ClientId), this.Context.Configuration);
                if (iActType != 0)
                    iActType = Context.LocalCache.GetCodeId("FINCOL", "CLAIM_ACTIVITY_TYPE");
            }

            if (((Funds)(this)).PaymentFlag)
            {
                flagType = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Payment", this.Context.ClientId), this.Context.Configuration);
                if (iActType != 0)
                    iActType = Context.LocalCache.GetCodeId("FINPAY", "CLAIM_ACTIVITY_TYPE");
            }

            if (((Funds)(this)).VoidFlag.ToString() == "True")
            {
                ssType = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Void", this.Context.ClientId), this.Context.Configuration);
            }
            else if (((Funds)(this)).StopPayFlag.ToString() == "True")
                ssType = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.StopPay", this.Context.ClientId), this.Context.Configuration);
            else
            {
                if (((Funds)(this)).FinalPaymentFlag.ToString() == "True")
                    ssType += (ssType == "") ? CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Finalpayment", this.Context.ClientId), this.Context.Configuration) : "/" + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Finalpayment", this.Context.ClientId), this.Context.Configuration);

                if (((Funds)(this)).OffSetFlag.ToString() == "True")
                    ssType += (ssType == "") ? CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Offset", this.Context.ClientId), this.Context.Configuration) : "/" + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Offset", this.Context.ClientId), this.Context.Configuration); //If condition 

                if (((Funds)(this)).ReissueFlag.ToString() == "True")
                    ssType += (ssType == "") ? CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Reissue", this.Context.ClientId), this.Context.Configuration) : "/" + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Reissue", this.Context.ClientId), this.Context.Configuration); //If condition 

                if (((Funds)(this)).IsEFTPayment.ToString() == "True")
                    ssType += (ssType == "") ? CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.EFT", this.Context.ClientId), this.Context.Configuration) : "/" + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.EFT", this.Context.ClientId), this.Context.Configuration); //If condition 

                if (((Funds)(this)).IsSupplementalPay.ToString() == "True")
                    ssType += (ssType == "") ? CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Supplemental", this.Context.ClientId), this.Context.Configuration) : "/" + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Supplemental", this.Context.ClientId), this.Context.Configuration); //If condition 

                if (bIsFirstFinalPayment)
                    ssType += (ssType == "") ? CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.FirstFinal", this.Context.ClientId), this.Context.Configuration) : "/" + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.FirstFinal", this.Context.ClientId), this.Context.Configuration);

                if (Context.LocalCache.GetShortCode(((Funds)(this)).StatusCode).ToUpper() == "RD")
                {
                    ssType += (ssType == "") ? CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Denied", this.Context.ClientId), this.Context.Configuration) : "/" + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Denied", this.Context.ClientId), this.Context.Configuration);
                }
            }

            //RMA- 20532
            sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Recorded", this.Context.ClientId), this.Context.Configuration) + ": ");
            //RMA-17183
            if (((Funds)(this)).IsSupplementalPay.ToString() == "True")
            {
                sSuppPay = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Supplemental", this.Context.ClientId), this.Context.Configuration);
                sbText.Append(sSuppPay);
            }

            if (!string.IsNullOrEmpty(sSuppPay))
                sbText.Append(" ");

            //vgupta203,RMA-34257
            if (((Funds)(this)).VoidFlag.ToString() == "True")
            {
                string sVoidedText = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Voided", this.Context.ClientId), this.Context.Configuration);
                sbText.Append(sVoidedText + " " + flagType);
                sbText.Append(", ");
                sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.ReasonCode", this.Context.ClientId), this.Context.Configuration));
                sbText.Append(": ");
                sbText.Append(((Funds)(this)).VoidReason);
            }
            else
            {
                string sStatus;
                if (Context.LocalCache.GetShortCode(((Funds)(this)).StatusCode).ToUpper() == "H" || Context.LocalCache.GetShortCode(((Funds)(this)).StatusCode).ToUpper() == "Q")
                {
                    sStatus = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Hold", this.Context.ClientId), this.Context.Configuration);
                    sbText.Append(sStatus + " " + flagType);
                }
                else if (Context.LocalCache.GetShortCode(((Funds)(this)).StatusCode).ToUpper() == "P")
                {
                    sStatus = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Printed", this.Context.ClientId), this.Context.Configuration);
                    sbText.Append(sStatus + " " + flagType);
                }
                else
                {
                    sbText.Append(flagType);
                }
            }


            sbText.Append(", ");
            sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Amount", this.Context.ClientId), this.Context.Configuration));
            sbText.Append(": ");
            if (this.Context.InternalSettings.SysSettings.UseMultiCurrency != 0)
                sbText.Append(CommonFunctions.ConvertCurrencyByShortCodeFormat(paymentCurrencyCode, ((Funds)(this)).PmtCurrencyAmount, Context.DbConn.ConnectionString, this.Context.ClientId));
            else
                sbText.Append(CommonFunctions.ConvertByCurrencyCode(baseCurrencyCode, dAmount, Context.DbConn.ConnectionString, this.Context.ClientId, this.Context.Configuration));

            sbText.Append(", ");
            sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.CtlNumber", this.Context.ClientId), this.Context.Configuration));
            sbText.Append(": ");
            sbText.Append(((Funds)(this)).CtlNumber);
            sbText.Append(", ");

            if (((Funds)(this)).CollectionFlag)
                sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Payor", this.Context.ClientId), this.Context.Configuration));
            else
                sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Payee", this.Context.ClientId), this.Context.Configuration));
            sbText.Append(": ");
            sbText.Append(oEntity.LastName + " " + oEntity.FirstName);
            sbText.Append(", ");
            if (Context.LocalCache.GetShortCode(((Funds)(this)).StatusCode).ToUpper() == "P")
            {
                sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.ReserveType", this.Context.ClientId), this.Context.Configuration));
                sbText.Append(": ");
                sbText.Append(sReserveType);
                sbText.Append(", ");
            }

            if (!string.IsNullOrEmpty(ssType))
            {
                sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Type", this.Context.ClientId), this.Context.Configuration));
                sbText.Append(": ");
                sbText.Append(ssType);
            }
            return iActType;
        }

        /// <summary>
        /// Returns date in Db format
        /// </summary>
        /// <param name="dt"></param>
        /// <returns></returns>
        private string GetDateinYYYYMMDD(DateTime dt)//nagarwal42 RMA-49118
        {
            string sDate = dt.Year.ToString();
            if (dt.Month.ToString().Length == 1)
                sDate = sDate + "0" + dt.Month.ToString();
            else
                sDate += dt.Month.ToString();

            if (dt.Day.ToString().Length == 1)
                sDate = $"{sDate}0{dt.Day}";
            else
                sDate += dt.Day.ToString();
            return sDate;
        }
        /// <summary>
        /// Capture the claim activity log data and save to database.
        /// </summary>
        /// <param name="sOptType">Operation type</param>
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        private void LogClaimActivity(string sOptType)
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            Claim oClaim = null;
            string recordId = string.Empty;
            int iTableId = 0;
            int iOptType = 0;
            bool bAllowLog = false;
            string sLogText = string.Empty;
            int iActType = 0;
            string sRecordNumber = string.Empty;
            Entity oEntity = null;
            Dictionary<string, string> objPlaceHolder = new Dictionary<string, string>();
            string sSql = string.Empty;
            StringBuilder sbClaimIds = null;
            StringBuilder sbText = null;
            DbReader oReader = null;
            string sTable = string.Empty;
            int iPrimaryPolicyId = 0;
            int baseCurrencyCode = this.Context.InternalSettings.SysSettings.BaseCurrencyType;
            try
            {
                oClaim = this.Parent as Claim;
                if (this.Table == "RESERVE_CURRENT" || this.Table == "FUNDS_TRANS_SPLIT" || this.Table == "RESERVE_HISTORY" || this.Table == "CLAIM_SUPP" || this.Table == "CLAIM_X_POLICY" || this.Table == "CLAIM" || this.Table == "PERSON_INVOLVED" || this.Table == "SALVAGE" || this.Table == "UNIT_X_CLAIM" || this.Table == "POLICY_X_CVG_TYPE" || this.Table == "POLICY_X_UNIT" || this.Table == "POLICY_X_CVG_ENH" || this.Table == "FUNDS" || this.Table == "DEFENDANT" || this.Table == "FUNDS_AUTO" || this.Table == "ENTITY" || this.Table == "ENT_ID_TYPE" || this.Table == "PMT_APPROVAL_HIST" || oClaim != null)
                {
                    sTable = this.Table;
                    if (oClaim == null) oClaim = this as Claim;

                    if (oClaim != null && !oClaim.FinancialData.FinancialKey.PolicyCvgRowId)
                    {
                        iPrimaryPolicyId = this.Context.InternalSettings.ColLobSettings[oClaim.LineOfBusCode].UseEnhPolFlag != 0
                            ? oClaim.PrimaryPolicyIdEnh
                            : oClaim.PrimaryPolicyId;
                    }


                    bAllowLog = sOptType == "New"
                        ? m_isNew && this.Context.InternalSettings.SysSettings.ClaimActivityLog
                        : this.Context.InternalSettings.SysSettings.ClaimActivityLog;

                    if (bAllowLog)
                    {
                        iTableId = this.Context.LocalCache.GetTableId(sTable);
                        iOptType = this.Context.LocalCache.GetCodeId(sOptType, "OPERATION_TYPE");
                        bAllowLog = CommonFunctions.bClaimActLogSetup(Context.DbConn.ConnectionString, iTableId, iOptType, ref sLogText, ref iActType, this.Context.ClientId);
                        if (bAllowLog)
                        {
                            sbText = new StringBuilder();
                            if (oClaim != null)
                            {
                                recordId = oClaim.ClaimId.ToString();
                                sRecordNumber = oClaim.ClaimNumber;
                                switch (sTable)
                                {
                                    case "CLAIM_SUPP":
                                        break;
                                    case "CLAIM_STATUS_HIST":
                                        objPlaceHolder.Add("<CLAIMSTATUS>", Context.LocalCache.GetCodeDesc(oClaim.ClaimStatusCode));
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.New", this.Context.ClientId), this.Context.Configuration));
                                        sbText.Append(" ");
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Claim", this.Context.ClientId), this.Context.Configuration));
                                        sbText.Append(" ");
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Status", this.Context.ClientId), this.Context.Configuration));
                                        sbText.Append(": ");
                                        sbText.Append(Context.LocalCache.GetCodeDesc(oClaim.ClaimStatusCode));
                                        break;
                                    case "CLAIM_X_POLICY":
                                        LogClaimActivityForPolicy(sOptType, oClaim.ClaimId, ((ClaimXPolicy)(this)).PolicyId);
                                        bAllowLog = false;
                                        break;
                                    case "CLAIM_X_PROPERTYLOSS":
                                        sbText.Append("Property: ");
                                        sbText.Append(Context.LocalCache.GetCodeDesc(((ClaimXPropertyLoss)(this)).PropertyType));
                                        break;
                                    case "CLAIM":
                                        GetOptType(sOptType, sbText);

                                        sbText.Append(" ");
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Claim", this.Context.ClientId), this.Context.Configuration));
                                        sbText.Append(":");
                                        sbText.Append(sRecordNumber);
                                        break;
                                    case "UNIT_X_CLAIM":
                                        recordId = ((UnitXClaim)(this)).ClaimId.ToString();
                                        sLogText = "Unit: " + ((UnitXClaim)(this)).Vehicle.VehicleModel + " " + ((UnitXClaim)(this)).Vehicle.VehicleMake + " - " + sLogText;
                                        break;
                                    case "CLAIM_X_LITIGATION":
                                        GetOptType(sOptType, sbText);
                                        sbText.Append(": ");
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Litigation", this.Context.ClientId), this.Context.Configuration));
                                        sbText.Append(", ");
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Status", this.Context.ClientId), this.Context.Configuration));
                                        sbText.Append(": ");
                                        sbText.Append(Context.LocalCache.GetCodeDesc(((ClaimXLitigation)(this)).LitStatusCode));
                                        break;
                                    case "CLAIM_X_SUBRO":
                                        sbText.Append("Subrogation for (");
                                        sbText.Append(Context.LocalCache.GetCodeDesc(((ClaimXSubrogation)(this)).SubStatusCode));
                                        sbText.Append(") ");
                                        sbText.Append(Context.LocalCache.GetCodeDesc(((ClaimXSubrogation)(this)).SubTypeCode));
                                        break;
                                    case "CLAIM_X_MEDIATION":
                                        sbText.Append("Mediation for (");
                                        sbText.Append(Context.LocalCache.GetCodeDesc(((ClaimXMediation)(this)).MedStatusCode));
                                        sbText.Append(") ");
                                        sbText.Append(Context.LocalCache.GetCodeDesc(((ClaimXMediation)(this)).MedStatusCode));
                                        break;
                                    case "CLAIM_X_ARB":
                                        sbText.Append("Arbitration for (");
                                        sbText.Append(Context.LocalCache.GetCodeDesc(((ClaimXArbitration)(this)).ArbStatusCode));
                                        sbText.Append(") ");
                                        sbText.Append(Context.LocalCache.GetCodeDesc(((ClaimXArbitration)(this)).ArbTypeCode));
                                        break;
                                    case "CLAIM_ADJUSTER":
                                        GetOptType(sOptType, sbText);
                                        string sClaimType = Context.LocalCache.GetCodeDesc(((this as ClaimAdjuster).Parent as Claim).ClaimTypeCode);
                                        string sDateOfLoss = (((this as ClaimAdjuster).Parent as Claim).Parent as Event).DateOfEvent;
                                        string sClaimStatus = Context.LocalCache.GetCodeDesc(((this as ClaimAdjuster).Parent as Claim).ClaimStatusCode);
                                        sbText.Append(" ");
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Adjuster", this.Context.ClientId), this.Context.Configuration));
                                        sbText.Append(": ");
                                        oEntity = ((Entity)(this.Children["AdjusterEntity"]));
                                        sbText.Append(oEntity.LastName + " " + oEntity.FirstName);
                                        sbText.Append(", ");
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.AdjusterType", this.Context.ClientId), this.Context.Configuration));
                                        sbText.Append(": ");
                                        sbText.Append(Context.LocalCache.GetCodeDesc(((ClaimAdjuster)(this)).AdjusterType));
                                        sbText.Append(", ");
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.ClaimType", this.Context.ClientId), this.Context.Configuration));
                                        sbText.Append(": ");
                                        sbText.Append(sClaimType);
                                        sbText.Append(", ");
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.DateOfLoss", this.Context.ClientId), this.Context.Configuration));
                                        sbText.Append(": ");
                                        sbText.Append(sDateOfLoss);
                                        sbText.Append(", ");
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.ClaimStatus", this.Context.ClientId), this.Context.Configuration));
                                        sbText.Append(": ");
                                        sbText.Append(sClaimStatus);
                                        break;
                                    case "CLAIMANT":
                                        GetOptType(sOptType, sbText);
                                        sbText.Append(" ");
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Claimant", this.Context.ClientId), this.Context.Configuration));
                                        sbText.Append(": ");
                                        oEntity = ((Entity)(this.Children["ClaimantEntity"]));
                                        sbText.Append(oEntity.LastName);
                                        sbText.Append(", ");
                                        sbText.Append(oEntity.FirstName);
                                        break;
                                    case "DEFENDANT":
                                        GetOptType(sOptType, sbText);
                                        sbText.Append(" ");
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Defendant", this.Context.ClientId), this.Context.Configuration));
                                        sbText.Append(": ");
                                        recordId = ((Defendant)(this)).ClaimId.ToString();
                                        sbText.Append(((Defendant)this).DefendantEntity.LastName + ", " + ((Defendant)this).DefendantEntity.FirstName);
                                        break;
                                    case "FUNDS":
                                        iActType = FundsClaimActLog(this as Funds, ref sbText, false, iActType);
                                        recordId = ((Funds)(this)).ClaimId.ToString();
                                        break;
                                    case "RESERVE_CURRENT":
                                        recordId = ((ReserveCurrent)(this)).ClaimId.ToString();
                                        string sEntityLName = "";
                                        string sEntityFName = "";
                                        string sClaimantFullText = "";
                                        Context.LocalCache.GetEntityInfo(((ReserveCurrent)(this)).ClaimantEid, ref sEntityFName, ref sEntityLName);
                                        sClaimantFullText = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Claimant", this.Context.ClientId), this.Context.Configuration);
                                        if (!string.IsNullOrEmpty((sEntityFName + sEntityLName).Trim()))
                                            sClaimantFullText += ": " + sEntityLName + ", " + sEntityFName;
                                        string sAction = "";
                                        iActType = Context.LocalCache.GetCodeId("FINRSV", "CLAIM_ACTIVITY_TYPE");//17183 End
                                        sSql = "select RES_STATUS_CODE from RSV_SUP_APPROVAL_HIST where RC_ROW_ID=" + ((ReserveCurrent)(this)).RcRowId + " order by DTTM_RCD_ADDED desc";
                                        using (oReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, sSql))
                                        {
                                            if (oReader.Read() && oReader.GetValue("RES_STATUS_CODE") != DBNull.Value)
                                            {
                                                sAction = Context.LocalCache.GetCodeDesc(oReader.GetInt32("RES_STATUS_CODE"));
                                                if (Context.LocalCache.GetShortCode(oReader.GetInt32("RES_STATUS_CODE")).ToUpper() == "H")
                                                {
                                                    sAction = Context.LocalCache.GetRelatedShortCode(((ReserveCurrent)(this)).ResStatusCode).ToUpper() == "O"
                                                        ? CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Approved", this.Context.ClientId), this.Context.Configuration)
                                                        : string.Empty;
                                                }
                                                if (Context.LocalCache.GetShortCode(oReader.GetInt32("RES_STATUS_CODE")).ToUpper() == "A" || Context.LocalCache.GetShortCode(oReader.GetInt32("RES_STATUS_CODE")).ToUpper() == "R")
                                                {
                                                    if (Context.LocalCache.GetRelatedShortCode(((ReserveCurrent)(this)).ResStatusCode).ToUpper() == "H")
                                                    {
                                                        sAction = Context.LocalCache.GetCodeDesc(((ReserveCurrent)(this)).ResStatusCode); //Hold
                                                    }
                                                    else
                                                    {
                                                        bAllowLog = false;
                                                    }
                                                }

                                                if (Context.LocalCache.GetShortCode(oReader.GetInt32("RES_STATUS_CODE")).ToUpper() == "R" && Context.LocalCache.GetRelatedShortCode(((ReserveCurrent)(this)).ResStatusCode).ToUpper() == "O")
                                                {
                                                    bAllowLog = false;
                                                }
                                            }
                                        }
                                        if (string.IsNullOrEmpty(sAction))
                                        {
                                            if (Context.LocalCache.GetRelatedShortCode(((ReserveCurrent)(this)).ResStatusCode).ToUpper() == "O" && ((ReserveCurrent)(this)).DttmRcdLastUpd == "")
                                            {
                                                sAction = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Add", this.Context.ClientId), this.Context.Configuration);
                                            }
                                            else
                                            {
                                                sAction = Context.LocalCache.GetCodeDesc(((ReserveCurrent)(this)).ResStatusCode);
                                                if (Context.LocalCache.GetRelatedShortCode(((ReserveCurrent)(this)).ResStatusCode).ToUpper() == "O")
                                                {
                                                    bAllowLog = false;
                                                }
                                            }
                                        }

                                        sbText.Append(sAction + " " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Reserve", this.Context.ClientId), this.Context.Configuration) + ": ");
                                        sbText.Append(Context.LocalCache.GetCodeDesc(((ReserveCurrent)(this)).ReserveTypeCode));
                                        if ((oClaim.LineOfBusCode == 844) || ((this as ReserveCurrent).FinancialData.FinancialKey.ClaimantEid)) //JIRA RMA-31476 nshah28 
                                        {
                                            sbText.Append(", " + sClaimantFullText);
                                        }
                                        sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Amount", this.Context.ClientId), this.Context.Configuration) + ": ");
                                        if (Context.InternalSettings.SysSettings.UseMultiCurrency != 0)
                                            sbText.Append(CommonFunctions.ConvertCurrencyByShortCodeFormat(((ReserveCurrent)(this)).ClaimCurrencyCode, ((ReserveCurrent)(this)).ClaimCurrIncurrredAmt, Context.DbConn.ConnectionString, this.Context.ClientId));
                                        else
                                            sbText.Append(CommonFunctions.ConvertByCurrencyCode(baseCurrencyCode, ((ReserveCurrent)(this)).IncurredAmount, Context.DbConn.ConnectionString, this.Context.ClientId, this.Context.Configuration));
                                        sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Date", this.Context.ClientId), this.Context.Configuration) + ": ");
                                        string date = GetDateinYYYYMMDD(DateTime.Now);//nagarwal42 RMA-49118
                                        sbText.Append(Conversion.GetDBDateFormat(date, "dd-MMM-yyyy"));
                                        AppendPolicyName(sbText);
                                        break;
                                }
                                oClaim = null;
                            }
                            else
                            {
                                switch (sTable)
                                {
                                    case "FUNDS":
                                        iActType = FundsClaimActLog(this as Funds, ref sbText, false, iActType);
                                        recordId = ((Funds)(this)).ClaimId.ToString();
                                        break;
                                    case "FUNDS_TRANS_SPLIT":
                                        string sCtlNumber = string.Empty;
                                        string sType = string.Empty;
                                        string sStatus = string.Empty;
                                        string sSuppPay = string.Empty;
                                        oEntity = ((Funds)(this.Parent)).PayeeEntity;
                                        if (this.Parent != null)
                                        {
                                            recordId = ((Funds)(this.Parent)).ClaimId.ToString();
                                            sCtlNumber = ((Funds)(this.Parent)).CtlNumber;

                                            if (((Funds)(this.Parent)).CollectionFlag.ToString() == "True")
                                            {
                                                sType = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Collection", this.Context.ClientId), this.Context.Configuration);
                                                if (iActType != 0)
                                                {
                                                    iActType = Context.LocalCache.GetCodeId("FINCOL", "CLAIM_ACTIVITY_TYPE");
                                                }
                                            }

                                            if (((Funds)(this.Parent)).PaymentFlag.ToString() == "True")
                                            {
                                                sType = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Payment", this.Context.ClientId), this.Context.Configuration);
                                                if (iActType != 0)
                                                {
                                                    iActType = Context.LocalCache.GetCodeId("FINPAY", "CLAIM_ACTIVITY_TYPE");
                                                }
                                            }
                                        }
                                        else
                                        {
                                            bool bSuccess = false;
                                            sSql = "select FUNDS.CLAIM_ID,FUNDS.CTL_NUMBER,CLAIM_NUMBER,CLAIMANT_EID,VOID_FLAG,COLLECTION_FLAG,PAYMENT_FLAG,FINAL_PAYMENT_FLAG,REISSUE_FLAG FROM FUNDS where FUNDS.TRANS_ID=" + Convert.ToString(((FundsTransSplit)(this)).TransId);
                                            using (oReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, sSql))
                                            {
                                                while (oReader.Read())
                                                {
                                                    recordId = oReader.GetInt32("CLAIM_ID").ToString();
                                                    sCtlNumber = oReader.GetValue("CTL_NUMBER").ToString();
                                                    if (Conversion.CastToType<int>(oReader.GetValue("COLLECTION_FLAG").ToString(), out bSuccess) == -1)
                                                        sType = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Collection", this.Context.ClientId), this.Context.Configuration);
                                                    if (Conversion.CastToType<int>(oReader.GetValue("PAYMENT_FLAG").ToString(), out bSuccess) == -1)
                                                        sType = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Payment", this.Context.ClientId), this.Context.Configuration);
                                                }
                                            }
                                        }
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Recorded", this.Context.ClientId), this.Context.Configuration) + ": ");
                                        if (((Funds)(this.Parent)).IsSupplementalPay.ToString() == "True")
                                        {
                                            sSuppPay = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Supplemental", this.Context.ClientId), this.Context.Configuration);
                                            sbText.Append(sSuppPay);
                                        }
                                        if (!string.IsNullOrEmpty((sSuppPay)))
                                            sbText.Append(" ");
                                        if (Context.LocalCache.GetShortCode(((Funds)(this.Parent)).StatusCode).ToUpper() == "H" || Context.LocalCache.GetShortCode(((Funds)(this.Parent)).StatusCode).ToUpper() == "Q")
                                        {
                                            sStatus = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Hold", this.Context.ClientId), this.Context.Configuration);
                                            sbText.Append(sStatus + " " + sType);
                                        }
                                        else if (Context.LocalCache.GetShortCode(((Funds)(this.Parent)).StatusCode).ToUpper() == "P")
                                        {
                                            sStatus = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Printed", this.Context.ClientId), this.Context.Configuration);
                                            sbText.Append(sStatus + " " + sType);
                                        }
                                        else
                                        {
                                            sbText.Append(sType);
                                        }

                                        sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Amount", this.Context.ClientId), this.Context.Configuration) + ": ");
                                        if (Context.InternalSettings.SysSettings.UseMultiCurrency != 0)
                                            sbText.Append(CommonFunctions.ConvertCurrencyByShortCodeFormat(((Funds)(this.Parent)).PmtCurrencyType, ((FundsTransSplit)(this)).PmtCurrencyAmount, Context.DbConn.ConnectionString, this.Context.ClientId));
                                        else
                                            sbText.Append(CommonFunctions.ConvertByCurrencyCode(baseCurrencyCode, ((FundsTransSplit)(this)).Amount, Context.DbConn.ConnectionString, this.Context.ClientId, this.Context.Configuration));
                                        sbText.Append(", ");
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.CtlNumber", this.Context.ClientId), this.Context.Configuration));
                                        sbText.Append(": ");
                                        sbText.Append(sCtlNumber);
                                        sbText.Append(", ");
                                        if (((Funds)(this.Parent)).CollectionFlag.ToString() == "True")
                                            sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Payor", this.Context.ClientId), this.Context.Configuration));
                                        else
                                            sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Payee", this.Context.ClientId), this.Context.Configuration));

                                        sbText.Append(": ");
                                        sbText.Append(oEntity.LastName + " " + oEntity.FirstName);
                                        sbText.Append(", ");
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.ReserveType", this.Context.ClientId), this.Context.Configuration));
                                        sbText.Append(": ");
                                        sbText.Append(Context.LocalCache.GetCodeDesc(((FundsTransSplit)(this)).ReserveTypeCode));

                                        if (((FundsTransSplit)(this)).IsFirstFinal)
                                        {
                                            sbText.Append(", ");
                                            sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Type", this.Context.ClientId), this.Context.Configuration));
                                            sbText.Append(": ");
                                            sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.FirstFinal", this.Context.ClientId), this.Context.Configuration));
                                        }
                                        sbText.Append(", ");
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.TransType", this.Context.ClientId), this.Context.Configuration));
                                        sbText.Append(": ");
                                        sbText.Append(Context.LocalCache.GetCodeDesc(((FundsTransSplit)(this)).TransTypeCode));
                                        if (Context.LocalCache.GetCodeDesc(((FundsTransSplit)(this)).TransTypeCode) == "Void")
                                        {
                                            sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.ReasonCode", this.Context.ClientId), this.Context.Configuration));
                                            sbText.Append(": ");
                                            sbText.Append((this.Parent as Funds).VoidReason);
                                        }
                                        break;
                                    case "RESERVE_HISTORY":
                                        recordId = ((ReserveHistory)(this)).ClaimId.ToString();
                                        oClaim = (Claim)this.Context.Factory.GetDataModelObject("Claim", false);
                                        oClaim.MoveTo(((ReserveHistory)(this)).ClaimId);
                                        double dOriginalAmt = 0.00;
                                        dOriginalAmt = ((ReserveHistory)(this)).ReserveAmount - ((ReserveHistory)(this)).ChangeAmount;
                                        string sEntityLName = "";
                                        string sEntityFName = "";
                                        string sClaimantFullText = "";
                                        Context.LocalCache.GetEntityInfo(((ReserveHistory)(this)).ClaimantEid, ref sEntityFName, ref sEntityLName);
                                        sClaimantFullText = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Claimant", this.Context.ClientId), this.Context.Configuration);
                                        if (!string.IsNullOrEmpty((sEntityFName + sEntityLName).Trim()))
                                            sClaimantFullText += ": " + sEntityLName + ", " + sEntityFName;
                                        if (iActType != 0)
                                            iActType = Context.LocalCache.GetCodeId("FINRSV", "CLAIM_ACTIVITY_TYPE");//17183 ends
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Updated", this.Context.ClientId), this.Context.Configuration) + " " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Reserve", this.Context.ClientId), this.Context.Configuration) + ": ");
                                        sbText.Append(Context.LocalCache.GetCodeDesc(((ReserveHistory)(this)).ReserveTypeCode));
                                        if (oClaim.LineOfBusCode == 844 || ((this.Parent is ReserveCurrent) && (this.Parent as ReserveCurrent).FinancialData != null && (this.Parent as ReserveCurrent).FinancialData.FinancialKey.ClaimantEid)) //JIRA RMA-31476 nshah28 
                                            sbText.Append(", " + sClaimantFullText); //JIRA RMA-31476 nshah28

                                        if ((this.Parent is ReserveCurrent) && (this.Parent as ReserveCurrent).IsNew) //issue of RMA-20221(error on transaction saving)
                                        {
                                            sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Amount", this.Context.ClientId), this.Context.Configuration) + ": ");
                                            if (Context.InternalSettings.SysSettings.UseMultiCurrency != 0)
                                                sbText.Append(CommonFunctions.ConvertCurrencyByShortCodeFormat(((ReserveHistory)(this)).ClaimCurrencyCode, ((ReserveHistory)(this)).ClaimCurrReserveAmt, Context.DbConn.ConnectionString, this.Context.ClientId));
                                            else
                                                sbText.Append(CommonFunctions.ConvertByCurrencyCode(baseCurrencyCode, ((ReserveHistory)(this)).ReserveAmount, Context.DbConn.ConnectionString, this.Context.ClientId, this.Context.Configuration));
                                        }
                                        else
                                        {
                                            sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.OriginalAmt", this.Context.ClientId), this.Context.Configuration) + ": ");
                                            if (Context.InternalSettings.SysSettings.UseMultiCurrency != 0)
                                                sbText.Append(CommonFunctions.ConvertCurrencyByShortCodeFormat(((ReserveHistory)(this)).ClaimCurrencyCode, ((ReserveHistory)(this)).ClaimCurrReserveAmt - ((ReserveHistory)(this)).ClaimCurrChangeAmount, Context.DbConn.ConnectionString, this.Context.ClientId));
                                            else
                                                sbText.Append(CommonFunctions.ConvertByCurrencyCode(baseCurrencyCode, dOriginalAmt, Context.DbConn.ConnectionString, this.Context.ClientId, this.Context.Configuration));
                                            sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.ChangeAmt", this.Context.ClientId), this.Context.Configuration) + ": ");
                                            if (Context.InternalSettings.SysSettings.UseMultiCurrency != 0)
                                                sbText.Append(CommonFunctions.ConvertCurrencyByShortCodeFormat(((ReserveHistory)(this)).ClaimCurrencyCode, ((ReserveHistory)(this)).ClaimCurrReserveAmt, Context.DbConn.ConnectionString, this.Context.ClientId));
                                            else
                                                sbText.Append(CommonFunctions.ConvertByCurrencyCode(baseCurrencyCode, ((ReserveHistory)(this)).ReserveAmount, Context.DbConn.ConnectionString, this.Context.ClientId, this.Context.Configuration));
                                        }

                                        sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Status", this.Context.ClientId), this.Context.Configuration) + ": ");
                                        sbText.Append(Context.LocalCache.GetCodeDesc(((ReserveHistory)(this)).ResStatusCode));
                                        sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Date", this.Context.ClientId), this.Context.Configuration) + ": ");
                                        string date = GetDateinYYYYMMDD(DateTime.Now);//nagarwal42 RMA-49118
                                        sbText.Append(Conversion.GetDBDateFormat(date, "dd-MMM-yyyy"));

                                        if (((ReserveHistory)(this)).CoverageLossId > 0)
                                        {
                                            sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Policy", this.Context.ClientId), this.Context.Configuration) + ": ");
                                            sSql = "select POLICY_NAME,POLICY_NUMBER from COVERAGE_X_LOSS inner join POLICY_X_CVG_TYPE on COVERAGE_X_LOSS.POLCVG_ROW_ID=POLICY_X_CVG_TYPE.POLCVG_ROW_ID inner join POLICY_X_UNIT on POLICY_X_UNIT.POLICY_UNIT_ROW_ID = POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID inner join POLICY on POLICY.POLICY_ID=POLICY_X_UNIT.POLICY_ID where COVERAGE_X_LOSS.CVG_LOSS_ROW_ID=" + ((ReserveHistory)(this)).CoverageLossId;
                                            using (oReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, sSql))
                                            {
                                                while (oReader.Read())
                                                {
                                                    sbText.Append(oReader.GetString("POLICY_NAME"));
                                                }
                                            }
                                        }
                                        break;
                                    case "RESERVE_CURRENT":
                                        recordId = ((ReserveCurrent)(this)).ClaimId.ToString();
                                        oClaim = (Claim)this.Context.Factory.GetDataModelObject("Claim", false);
                                        oClaim.MoveTo(((ReserveCurrent)(this)).ClaimId);
                                        sEntityLName = "";
                                        sEntityFName = "";
                                        Context.LocalCache.GetEntityInfo(((ReserveCurrent)(this)).ClaimantEid, ref sEntityFName, ref sEntityLName);
                                        sClaimantFullText = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Claimant", this.Context.ClientId), this.Context.Configuration);
                                        if (!string.IsNullOrEmpty((sEntityFName + sEntityLName).Trim()))
                                            sClaimantFullText += ": " + sEntityLName + ", " + sEntityFName;

                                        string sAction = "";
                                        if (iActType != 0)
                                            iActType = Context.LocalCache.GetCodeId("FINRSV", "CLAIM_ACTIVITY_TYPE");//17183 Ends
                                        sSql = "SELECT RES_STATUS_CODE FROM RSV_SUP_APPROVAL_HIST WHERE RC_ROW_ID=" + ((ReserveCurrent)(this)).RcRowId + " ORDER BY DTTM_RCD_ADDED DESC";
                                        using (oReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, sSql))
                                        {
                                            if (oReader.Read() && oReader.GetValue("RES_STATUS_CODE") != DBNull.Value)
                                            {
                                                sAction = Context.LocalCache.GetCodeDesc(oReader.GetInt32("RES_STATUS_CODE"));

                                                if (Context.LocalCache.GetShortCode(oReader.GetInt32("RES_STATUS_CODE")).ToUpper() == "H")
                                                {
                                                    sAction = Context.LocalCache.GetRelatedShortCode(((ReserveCurrent)this).ResStatusCode).ToUpper() == "O"
                                                        ? CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Approved", this.Context.ClientId), this.Context.Configuration)
                                                        : string.Empty;
                                                }

                                                if (Context.LocalCache.GetShortCode(oReader.GetInt32("RES_STATUS_CODE")).ToUpper() == "A" || Context.LocalCache.GetShortCode(oReader.GetInt32("RES_STATUS_CODE")).ToUpper() == "R")
                                                {
                                                    if (Context.LocalCache.GetRelatedShortCode(((ReserveCurrent)(this)).ResStatusCode).ToUpper() == "H")
                                                    {
                                                        sAction = Context.LocalCache.GetCodeDesc(((ReserveCurrent)(this)).ResStatusCode); //Hold
                                                    }
                                                    else
                                                    {
                                                        bAllowLog = false;
                                                    }
                                                }
                                                if (Context.LocalCache.GetShortCode(oReader.GetInt32("RES_STATUS_CODE")).ToUpper() == "R" && Context.LocalCache.GetRelatedShortCode(((ReserveCurrent)(this)).ResStatusCode).ToUpper() == "O")
                                                    bAllowLog = false;
                                            }
                                        }

                                        if (sAction == "")
                                        {
                                            if (Context.LocalCache.GetRelatedShortCode(((ReserveCurrent)(this)).ResStatusCode).ToUpper() == "O" && ((ReserveCurrent)(this)).DttmRcdLastUpd == "")
                                            {
                                                sAction = CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Add", this.Context.ClientId), this.Context.Configuration);
                                            }
                                            else
                                            {
                                                sAction = Context.LocalCache.GetCodeDesc(((ReserveCurrent)(this)).ResStatusCode);
                                                if (Context.LocalCache.GetRelatedShortCode(((ReserveCurrent)(this)).ResStatusCode).ToUpper() == "O")
                                                {
                                                    bAllowLog = false;
                                                }
                                            }
                                        }

                                        sbText.Append(sAction + " " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Reserve", this.Context.ClientId), this.Context.Configuration) + ": ");
                                        sbText.Append(Context.LocalCache.GetCodeDesc(((ReserveCurrent)(this)).ReserveTypeCode));

                                        if (sAction == "Rejected")
                                        {
                                            sbText.Append(", ");
                                            sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.ReasonCode", this.Context.ClientId), this.Context.Configuration));
                                            sbText.Append(": ");
                                            sbText.Append(((ReserveCurrent)(this)).AppRejReason);
                                        }

                                        if (((this as ReserveCurrent).FinancialData.FinancialKey.ClaimantEid)) //JIRA RMA-31476 nshah28
                                            sbText.Append(", " + sClaimantFullText); //JIRA RMA-31476 nshah28
                                        sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Amount", this.Context.ClientId), this.Context.Configuration) + ": ");
                                        if (Context.InternalSettings.SysSettings.UseMultiCurrency != 0)
                                            sbText.Append(CommonFunctions.ConvertCurrencyByShortCodeFormat(((ReserveCurrent)(this)).ClaimCurrencyCode, ((ReserveCurrent)(this)).ClaimCurrIncurrredAmt, Context.DbConn.ConnectionString, this.Context.ClientId));
                                        else
                                            sbText.Append(CommonFunctions.ConvertByCurrencyCode(baseCurrencyCode, ((ReserveCurrent)(this)).IncurredAmount, Context.DbConn.ConnectionString, this.Context.ClientId, this.Context.Configuration));
                                        sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Date", this.Context.ClientId), this.Context.Configuration) + ": ");
                                        string datetime = GetDateinYYYYMMDD(DateTime.Now);//nagarwal42 RMA-49118
                                        sbText.Append(Conversion.GetDBDateFormat(datetime, "dd-MMM-yyyy"));
                                        if (((ReserveCurrent)(this)).CoverageLossId > 0)
                                        {
                                            sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Policy", this.Context.ClientId), this.Context.Configuration) + ": ");
                                            sSql = "select POLICY_NAME,POLICY_NUMBER from COVERAGE_X_LOSS inner join POLICY_X_CVG_TYPE on COVERAGE_X_LOSS.POLCVG_ROW_ID=POLICY_X_CVG_TYPE.POLCVG_ROW_ID inner join POLICY_X_UNIT on POLICY_X_UNIT.POLICY_UNIT_ROW_ID = POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID inner join POLICY on POLICY.POLICY_ID=POLICY_X_UNIT.POLICY_ID where COVERAGE_X_LOSS.CVG_LOSS_ROW_ID=" + ((ReserveCurrent)(this)).CoverageLossId;

                                            using (oReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, sSql))
                                            {
                                                while (oReader.Read())
                                                {
                                                    sbText.Append(oReader.GetString("POLICY_NAME"));
                                                }
                                            }
                                        }
                                        break;
                                    case "PMT_APPROVAL_HIST":
                                        AppendPmtApprovalHist(ref recordId, ref iActType, ref sSql, sbText, baseCurrencyCode);
                                        break;
                                    case "DEFENDANT":
                                        GetOptType(sOptType, sbText);
                                        sbText.Append(" ");
                                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Defendant", this.Context.ClientId), this.Context.Configuration));
                                        sbText.Append(": ");
                                        recordId = ((Defendant)(this)).ClaimId.ToString();
                                        sbText.Append(((Defendant)this).DefendantEntity.LastName + ", " + ((Defendant)this).DefendantEntity.FirstName);
                                        break;
                                    case "PERSON_INVOLVED":
                                        AppendPersonInvolved(out recordId, out oEntity, out sSql, out sbClaimIds, sbText, out oReader);
                                        break;
                                    case "UNIT_X_CLAIM":
                                        recordId = ((UnitXClaim)(this)).ClaimId.ToString();
                                        sLogText = "Unit: " + ((UnitXClaim)(this)).Vehicle.VehicleModel + " " + ((UnitXClaim)(this)).Vehicle.VehicleMake + " - " + sLogText;
                                        break;
                                    case "SALVAGE":
                                        AppendSalvage(out recordId, out sSql, out sbClaimIds, sbText, out oReader);
                                        break;
                                    case "FUNDS_AUTO":
                                        AppendFundsAuto(out recordId, out oEntity, sbText, baseCurrencyCode);
                                        break;
                                    case "POLICY_X_UNIT":
                                        AppendPolicyUnit(out recordId, out sSql, out sbClaimIds, sbText, out oReader);
                                        break;
                                    case "POLICY_X_CVG_ENH":
                                        LogPolicyXCvgEnh(out recordId, out sSql, out sbClaimIds, sbText, out oReader);
                                        break;
                                    case "POLICY_X_CVG_TYPE":
                                        LogPolicyXCvgType(ref recordId, ref sLogText, ref sSql, ref sbClaimIds, sbText, ref oReader);
                                        break;
                                }
                            }
                            if (sbText.Length > 0)
                                sbText.Append(" - ");
                            sbText.Append(sLogText);
                            PopulateEntityDetails(oEntity, objPlaceHolder);

                            objPlaceHolder.Add("<CLAIMNUMBER>", sRecordNumber);
                            sLogText = FillLogText(sLogText, objPlaceHolder);

                            oEntity = null;
                            objPlaceHolder = null;
                            sbClaimIds = null;
                            if (sbText.Length > 0)
                                sLogText = sbText.ToString();
                            if (bAllowLog)
                                CommonFunctions.CreateClaimActivityLog(Context.DbConn.ConnectionString, Context.RMUser.LoginName, recordId, iActType, sLogText, this.Context.ClientId);
                            bAllowLog = false;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw new RMAppException("LogClaimActivity.Save.Exception", e);
            }
            finally
            {
                oEntity = null;
                oClaim = null;
                sbText = null;
                objPlaceHolder = null;
                if (oReader != null)
                    oReader.Dispose();
            }
        }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        private void AppendPmtApprovalHist(ref string recordId, ref int iActType, ref string sSql, StringBuilder sbText, int baseCurrencyCode)
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            if (((PmtApprovalHist)(this)).LogClaimActivity.ToString() == "True") //RMA-34257 ,vgupta203
            {
                bool bPaymentFlag = false;
                bool bCollectionFlag = false;
                double dPmyCurrencyAmt = 0.0;
                int iPmtCurrencyCode = 0;
                sSql = "select PAYMENT_FLAG, COLLECTION_FLAG,PMT_CURRENCY_AMOUNT,PMT_CURRENCY_CODE from FUNDS where TRANS_ID=" + ((PmtApprovalHist)(this)).TransId;
                using (DbReader oDbReader = Context.DbConnLookup.ExecuteReader(sSql))
                {
                    if (oDbReader.Read())
                    {
                        bPaymentFlag = Convert.ToBoolean(oDbReader.GetValue("PAYMENT_FLAG"));
                        bCollectionFlag = Convert.ToBoolean(oDbReader.GetValue("COLLECTION_FLAG"));
                        dPmyCurrencyAmt = Convert.ToDouble(oDbReader.GetValue("PMT_CURRENCY_AMOUNT")); //JIRA RMA-31995 nshah28
                        iPmtCurrencyCode = Convert.ToInt32(oDbReader.GetValue("PMT_CURRENCY_CODE")); //JIRA RMA-31995 nshah28
                    }
                }

                iActType = GetActType(iActType, bPaymentFlag, bCollectionFlag);

                if (((PmtApprovalHist)(this)).DeniedFlag.ToString() == "True" || ((PmtApprovalHist)(this)).VoidedFlag.ToString() == "True") //RMA-35495 ,vgupta203
                {

                    if (((PmtApprovalHist)(this)).VoidedFlag.ToString() == "True")//RMA-35495 ,vgupta203
                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Voided", this.Context.ClientId), this.Context.Configuration));
                    else
                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Denied", this.Context.ClientId), this.Context.Configuration));
                }
                else
                {
                    if (Context.LocalCache.GetShortCode(((PmtApprovalHist)(this)).PmtApprovalStatus).ToUpper() == "R")
                    {
                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Approved", this.Context.ClientId), this.Context.Configuration));
                    }
                    if (Context.LocalCache.GetShortCode(((PmtApprovalHist)(this)).PmtApprovalStatus).ToUpper() == "H")
                    {
                        sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Hold", this.Context.ClientId), this.Context.Configuration));
                    }
                }

                sbText.Append(" ");
                if (bPaymentFlag)
                    sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Payment", this.Context.ClientId), this.Context.Configuration) + " ");
                else
                    sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Collection", this.Context.ClientId), this.Context.Configuration) + " ");

                //RMA-36183 ,vgupta203 start
                if (((PmtApprovalHist)(this)).DeniedFlag.ToString() == "True" || ((PmtApprovalHist)(this)).VoidedFlag.ToString() == "True")
                {
                    sbText.Append(", ");
                    sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.ReasonCode", this.Context.ClientId), this.Context.Configuration));
                    sbText.Append(": ");
                    //RMA-35495 ,vgupta203 start
                    if (((PmtApprovalHist)(this)).VoidedFlag.ToString() == "True")
                        sbText.Append(((PmtApprovalHist)(this)).VoidReason);
                    else
                        sbText.Append(((PmtApprovalHist)(this)).Reason);
                    //RMA-35495 ,vgupta203 end
                }
                sbText.Append(", ");

                sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Amount", this.Context.ClientId), this.Context.Configuration) + ": ");
                if (Context.InternalSettings.SysSettings.UseMultiCurrency != 0)
                    sbText.Append(CommonFunctions.ConvertCurrencyByShortCodeFormat(iPmtCurrencyCode, dPmyCurrencyAmt, Context.DbConn.ConnectionString, this.Context.ClientId));
                else
                    sbText.Append(CommonFunctions.ConvertByCurrencyCode(baseCurrencyCode, ((PmtApprovalHist)(this)).Amount, Context.DbConn.ConnectionString, this.Context.ClientId, this.Context.Configuration));
                //JIRA RMA-31995 nshah28 end

                sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.CtlNumber", this.Context.ClientId) + ": ", this.Context.Configuration));
                sbText.Append(((PmtApprovalHist)(this)).CtlNumber);
                recordId = ((PmtApprovalHist)(this)).ClaimId.ToString();
                //Added:RMA-17183
            }
        }

        private void AppendPersonInvolved(out string recordId, out Entity oEntity, out string sSql, out StringBuilder sbClaimIds, StringBuilder sbText, out DbReader oReader)
        {
            sSql = "SELECT CLAIM_ID FROM CLAIM WHERE CLAIM.EVENT_ID =" + ((PersonInvolved)(this)).EventId;
            using (oReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, sSql))
            {
                sbClaimIds = new StringBuilder();
                while (oReader.Read())
                {
                    if (sbClaimIds.Length > 0)
                        sbClaimIds.Append(",");
                    sbClaimIds.Append(oReader.GetInt32("CLAIM_ID").ToString());
                }
            }
            recordId = sbClaimIds.ToString();
            oEntity = ((Entity)(this.Children["PiEntity"]));
            sbText.Append(Context.LocalCache.GetCodeDesc(((PersonInvolved)(this)).PiTypeCode));
            sbText.Append(":");
            sbText.Append(this.Default);
        }

        private void AppendSalvage(out string recordId, out string sSql, out StringBuilder sbClaimIds, StringBuilder sbText, out DbReader oReader)
        {
            string sParentname = string.Empty;
            sParentname = ((Salvage)(this)).ParentName;
            sSql = sParentname == "UnitXClaim"
                ? "SELECT CLAIM.CLAIM_ID, VEHICLE.VEHICLE_MODEL, VEHICLE.VEHICLE_MAKE FROM CLAIM, UNIT_X_CLAIM, VEHICLE WHERE CLAIM.CLAIM_ID = UNIT_X_CLAIM.CLAIM_ID AND VEHICLE.UNIT_ID = UNIT_X_CLAIM.UNIT_ID AND UNIT_X_CLAIM.UNIT_ROW_ID =" + ((Salvage)(this)).ParentId
                : "SELECT CLAIM.CLAIM_ID, CLAIM_X_PROPERTYLOSS.PROPERTYTYPE FROM CLAIM, CLAIM_X_PROPERTYLOSS WHERE CLAIM.CLAIM_ID = CLAIM_X_PROPERTYLOSS.CLAIM_ID and CLAIM_X_PROPERTYLOSS.ROW_ID= " + ((Salvage)(this)).ParentId;
            using (oReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, sSql))
            {
                sbClaimIds = new StringBuilder();
                while (oReader.Read())
                {
                    if (sbClaimIds.Length > 0)
                        sbClaimIds.Append(",");
                    sbClaimIds.Append(oReader.GetInt32("CLAIM_ID").ToString());
                    if (sParentname == "UnitXClaim")
                    {
                        sbText.Append("Salvage for Unit: ");
                        sbText.Append(oReader.GetString("VEHICLE_MODEL"));
                        sbText.Append(" ");
                        sbText.Append(oReader.GetString("VEHICLE_MAKE"));
                    }
                    else
                    {
                        sbText.Append("Salvage for Property: ");
                        sbText.Append(Context.LocalCache.GetCodeDesc(oReader.GetInt("PROPERTYTYPE")));
                    }
                }
            }
            recordId = sbClaimIds.ToString();
        }

        private void AppendFundsAuto(out string recordId, out Entity oEntity, StringBuilder sbText, int baseCurrencyCode)
        {
            oEntity = ((Entity)this.Children["PayeeEntity"]);
            string sResType = string.Empty;
            foreach (FundsAutoSplit objAutoSplit in ((FundsAuto)(this)).AutoSplitList)
            {
                sResType = Context.LocalCache.GetCodeDesc(objAutoSplit.ReserveTypeCode);
            }

            recordId = ((FundsAuto)(this)).ClaimId.ToString();
            sbText.Append("Payments scheduled - Amount: ");
            if (Context.InternalSettings.SysSettings.UseMultiCurrency != 0)
                sbText.Append(CommonFunctions.ConvertCurrencyByShortCodeFormat(((FundsAuto)(this)).PmtCurrencyType, ((FundsAuto)(this)).Amount, Context.DbConn.ConnectionString, this.Context.ClientId));
            else
                sbText.Append(CommonFunctions.ConvertByCurrencyCode(baseCurrencyCode, ((FundsAuto)(this)).Amount, Context.DbConn.ConnectionString, this.Context.ClientId, this.Context.Configuration));
            sbText.Append(", ");
            sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.CtlNumber", this.Context.ClientId), this.Context.Configuration));
            sbText.Append(": ");
            sbText.Append(((FundsAuto)(this)).CtlNumber);
            sbText.Append(", ");
            sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Payee", this.Context.ClientId), this.Context.Configuration));
            sbText.Append(": ");
            sbText.Append(oEntity.LastName + " " + oEntity.FirstName);
            sbText.Append(", ");
            sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.ReserveType", this.Context.ClientId), this.Context.Configuration));
            sbText.Append(": ");
            sbText.Append(sResType);
        }

        private void PopulateEntityDetails(Entity oEntity, Dictionary<string, string> objPlaceHolder)
        {
            if (oEntity != null)
            {
                objPlaceHolder.Add("<ADDR1>", oEntity.Addr1);
                objPlaceHolder.Add("<ADDR2>", oEntity.Addr2);
                objPlaceHolder.Add("<ADDR3>", oEntity.Addr3);
                objPlaceHolder.Add("<ADDR4>", oEntity.Addr4);
                objPlaceHolder.Add("<CITY>", oEntity.City);
                objPlaceHolder.Add("<STATE>", Context.LocalCache.GetStateCode(oEntity.StateId));
                objPlaceHolder.Add("<PSTCDE>", oEntity.ZipCode);
                objPlaceHolder.Add("<COUNTRY>", Context.LocalCache.GetCodeDesc(oEntity.CountryCode));
                objPlaceHolder.Add("<COUNTY>", oEntity.County);
            }
        }

        private static string FillLogText(string sLogText, Dictionary<string, string> objPlaceHolder)
        {
            foreach (var opair in objPlaceHolder.Where(opair => sLogText.Contains(opair.Key)))
            {
                sLogText = sLogText.Replace(opair.Key, opair.Value);
            }

            return sLogText;
        }

        private void AppendPolicyUnit(out string recordId, out string sSql, out StringBuilder sbClaimIds, StringBuilder sbText, out DbReader oReader)
        {
            sSql = "SELECT CLAIM_ID FROM CLAIM_X_POLICY WHERE POLICY_ID=" + ((PolicyXUnit)(this)).PolicyId;
            using (oReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, sSql))
            {
                sbClaimIds = new StringBuilder();
                while (oReader.Read())
                {
                    if (sbClaimIds.Length > 0)
                        sbClaimIds.Append(",");
                    sbClaimIds.Append(oReader.GetInt32("CLAIM_ID").ToString());
                }
            }
            sSql = ((PolicyXUnit)(this)).UnitType == "V"
                ? "SELECT VEHICLE_MAKE, VEHICLE_MODEL FROM VEHICLE WHERE UNIT_ID=" + ((PolicyXUnit)(this)).UnitId
                : "SELECT ADDR1, ADDR2, ADDR3, ADDR4 FROM PROPERTY_UNIT WHERE PROPERTY_ID=" + ((PolicyXUnit)(this)).UnitId;
            using (oReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, sSql))
            {
                while (oReader.Read())
                {
                    sbText.Append("Policy Unit: ");
                    sbText.Append(oReader.GetString(0));
                    sbText.Append(" ");
                    sbText.Append(oReader.GetString(1));
                    if (((PolicyXUnit)(this)).UnitType != "V")
                    {
                        sbText.Append(" ");
                        sbText.Append(oReader.GetString(2));
                        sbText.Append(" ");
                        sbText.Append(oReader.GetString(3));
                    }
                }
            }
            recordId = sbClaimIds.ToString();
        }

        private void AppendPolicyName(StringBuilder sbText)
        {
            if (((ReserveCurrent)(this)).CoverageLossId > 0)
            {
                sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Policy", this.Context.ClientId), this.Context.Configuration) + ": ");
                string sSql = "select POLICY_NAME,POLICY_NUMBER from COVERAGE_X_LOSS inner join POLICY_X_CVG_TYPE on COVERAGE_X_LOSS.POLCVG_ROW_ID=POLICY_X_CVG_TYPE.POLCVG_ROW_ID inner join POLICY_X_UNIT on POLICY_X_UNIT.POLICY_UNIT_ROW_ID = POLICY_X_CVG_TYPE.POLICY_UNIT_ROW_ID inner join POLICY on POLICY.POLICY_ID=POLICY_X_UNIT.POLICY_ID where COVERAGE_X_LOSS.CVG_LOSS_ROW_ID=" + ((ReserveCurrent)(this)).CoverageLossId;
                using (DbReader oReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, sSql))
                {
                    while (oReader.Read())
                    {
                        sbText.Append(oReader.GetString("POLICY_NAME"));
                    }
                }
            }
        }

        private void LogPolicyXCvgEnh(out string recordId, out string sSql, out StringBuilder sbClaimIds, StringBuilder sbText, out DbReader oReader)
        {
            sbText.Append("Coverage Type: ");
            if (this.Table == "POLICY_X_CVG_ENH")
            {
                sSql = "SELECT CLAIM_ID FROM CLAIM WHERE PRIMARY_POLICY_ID =" + ((PolicyXCvgEnh)(this)).PolicyId;
                sbText.Append(Context.LocalCache.GetShortCode(((PolicyXCvgEnh)(this)).CoverageTypeCode));
            }
            else
            {
                sSql = "SELECT CLAIM_ID FROM CLAIM WHERE PRIMARY_POLICY_ID =" + ((PolicyXCvgType)(this)).PolicyId;
                sbText.Append(Context.LocalCache.GetShortCode(((PolicyXCvgType)(this)).CoverageTypeCode));
            }
            using (oReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, sSql))
            {
                sbClaimIds = new StringBuilder();
                while (oReader.Read())
                {
                    if (sbClaimIds.Length > 0)
                        sbClaimIds.Append(",");
                    sbClaimIds.Append(oReader.GetInt32("CLAIM_ID").ToString());
                }
            }
            recordId = sbClaimIds.ToString();
        }

        private void LogPolicyXCvgType(ref string recordId, ref string sLogText, ref string sSql, ref StringBuilder sbClaimIds, StringBuilder sbText, ref DbReader oReader)
        {
            int iPolicyUnit = ((PolicyXCvgType)(this)).PolicyUnitRowId;
            if (iPolicyUnit > 0)
            {
                string sUnitType = string.Empty;
                sSql = "SELECT CLAIM_ID, UNIT_TYPE FROM CLAIM_X_POLICY, POLICY_X_UNIT WHERE CLAIM_X_POLICY.POLICY_ID = POLICY_X_UNIT.POLICY_ID AND POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + iPolicyUnit;
                using (oReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, sSql))
                {
                    sbClaimIds = new StringBuilder();
                    while (oReader.Read())
                    {
                        if (sbClaimIds.Length > 0)
                            sbClaimIds.Append(",");
                        sbClaimIds.Append(oReader.GetInt32("CLAIM_ID").ToString());
                        sUnitType = oReader.GetString("UNIT_TYPE");
                    }
                }
                recordId = sbClaimIds.ToString();
                sSql = sUnitType == "V"
                    ? "SELECT VEHICLE_MAKE, VEHICLE_MODEL FROM VEHICLE, POLICY_X_UNIT WHERE VEHICLE.UNIT_ID =POLICY_X_UNIT.UNIT_ID AND  POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + iPolicyUnit
                    : "SELECT ADDR1, ADDR2, ADDR3, ADDR4 FROM PROPERTY_UNIT, POLICY_X_UNIT WHERE PROPERTY_UNIT.PROPERTY_ID =POLICY_X_UNIT.UNIT_ID AND  POLICY_X_UNIT.POLICY_UNIT_ROW_ID=" + iPolicyUnit;

                using (oReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, sSql))
                {
                    while (oReader.Read())
                    {
                        sLogText = sUnitType == "V"
                            ? string.Format("Unit: {0} {1} -", oReader.GetString(0), oReader.GetString(1)) + sLogText
                            : string.Format("Unit: {0} {1} {2} {3} -", oReader.GetString(0), oReader.GetString(1), oReader.GetString(2), oReader.GetString(3)) + sLogText;
                    }
                }
                sbText.Append("Coverage Type: ");
                sbText.Append(Context.LocalCache.GetShortCode(((PolicyXCvgType)(this)).CoverageTypeCode));
                sbText.Append(" ");
            }
        }

        private void GetOptType(string sOptType, StringBuilder sbText)
        {
            if (sOptType == "New")
                sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Created", this.Context.ClientId), this.Context.Configuration));
            if (sOptType == "DEL")
                sbText.Append(CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Del", this.Context.ClientId), this.Context.Configuration));
        }

        private int GetActType(int iActType, bool bPaymentFlag, bool bCollectionFlag)
        {
            if (iActType != 0)
            {
                if (bPaymentFlag)
                {
                    iActType = Context.LocalCache.GetCodeId("FINPAY", "CLAIM_ACTIVITY_TYPE");
                }
                else if (bCollectionFlag)
                {
                    iActType = Context.LocalCache.GetCodeId("FINCOL", "CLAIM_ACTIVITY_TYPE");
                }
            }

            return iActType;
        }

#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        private void LogActivityForPolicyInterface(bool isNew)
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            int iForeignTableId = 0;
            string sSelectSQL = string.Empty;
            int iClaimId = 0;
            int iForeignTableKey = 0;
            int iActivityRowId = 0;
            Claim objClaim = null;
            int iActivityType = 0;
            double iChangeAmount = 0;
            int iReserveHistId = 0;//23318
            StringBuilder strSQL = null;
            Dictionary<string, object> dictParams = null;
            bool bUploadActivity = true;
            int iCheckStatus = 0;
            bool bIntegralRecoveryReserve = false;
            try
            {
                if (Context.InternalSettings.SysSettings.UsePolicyInterface && (this.Table == "RESERVE_CURRENT" || this.Table == "FUNDS" || this.Table == "CLAIM")) //|| this.Table == "EVENT"  || this.Table == "EVENT_SUPP" 
                {
                    switch (this.Table)
                    {
                        case "FUNDS":
                            if ((this as Funds).FinancialData.FinancialKey.PolicyCvgRowId)
                            {
                                iForeignTableId = this.Context.LocalCache.GetTableId("FUNDS");
                                string sSelectSQLNew = string.Empty;
                                int iVoidFlagExistng;
                                bool bUploadPayment = true;
                                iClaimId = (this as Funds).ClaimId;
                                iForeignTableKey = this.KeyFieldValue;
                                using (objClaim = (Claim)this.Context.Factory.GetDataModelObject("Claim", false))
                                {
                                    objClaim.MoveTo(iClaimId);
                                    foreach (FundsTransSplit objFundsTransSplit in (this as Funds).TransSplitList)
                                    {
                                        ReserveCurrent objRsvCurr = (ReserveCurrent)this.Context.Factory.GetDataModelObject("ReserveCurrent", false);
                                        objRsvCurr.MoveTo(objFundsTransSplit.RCRowId);
                                        CvgXLoss objCvgXLoss = (CvgXLoss)this.Context.Factory.GetDataModelObject("CvgXLoss", false);
                                        objCvgXLoss.MoveTo(objRsvCurr.CoverageLossId);
                                        PolicyXCvgType objPolicyXCvgType = (PolicyXCvgType)this.Context.Factory.GetDataModelObject("PolicyXCvgType", false);
                                        objPolicyXCvgType.MoveTo(objCvgXLoss.PolCvgRowId);
                                        PolicyXUnit objPolUnit = (PolicyXUnit)this.Context.Factory.GetDataModelObject("PolicyXUnit", false);
                                        objPolUnit.MoveTo(objPolicyXCvgType.PolicyUnitRowId);
                                        Policy objPolicy = (Policy)this.Context.Factory.GetDataModelObject("Policy", false);
                                        objPolicy.MoveTo(objPolUnit.PolicyId);

                                        if (objPolicy.PolicySystemId > 0)
                                        {
                                            if (CommonFunctions.GetPolicySystemTypeText(objPolicy.PolicySystemId, Context.DbConn.ConnectionString) == CommonFunctions.GetPolicySystemTypeIndicatorText(Constants.POLICY_SYSTEM_TYPE.INTEGRAL)) //Payal RMA:13298
                                            {
                                                //Payal -- Starts for RMA:7484
                                                if ((this as Funds).VoidFlag || (this as Funds).StopPayFlag)//stop pay void IC changes
                                                {
                                                    iActivityType = (this as Funds).CollectionFlag
                                                        ? objPolicy.Context.LocalCache.GetCodeId("OR", "ACTIVITY_TYPE")
                                                        : objPolicy.Context.LocalCache.GetCodeId("OA", "ACTIVITY_TYPE");
                                                }
                                                else
                                                {
                                                    iActivityType = (this as Funds).CollectionFlag
                                                        ? objPolicy.Context.LocalCache.GetCodeId("PR", "ACTIVITY_TYPE")
                                                        : objPolicy.Context.LocalCache.GetCodeId("PP", "ACTIVITY_TYPE");
                                                }
                                                if ((!(this as Funds).VoidFlag) && !(this as Funds).StopPayFlag)//stop pay void IC changes
                                                {

                                                    sSelectSQL = "SELECT ACTIVITY_ROW_ID FROM ACTIVITY_TRACK WHERE POLICY_SYSTEM_ID =" + objPolicy.PolicySystemId + " AND CLAIM_ID=" + iClaimId + " AND FOREIGN_TABLE_ID =" + iForeignTableId + " AND FOREIGN_TABLE_KEY = " + iForeignTableKey + " AND UPLOAD_FLAG = -1  AND CHECK_STATUS <> " + this.Context.LocalCache.GetCodeId("P", "CHECK_STATUS");
                                                    iActivityRowId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(Context.DbConn.ConnectionString, sSelectSQL), this.Context.ClientId);
                                                    if (iActivityRowId != 0)
                                                    {
                                                        sSelectSQL = "SELECT CHECK_STATUS FROM ACTIVITY_TRACK WHERE ACTIVITY_ROW_ID=" + iActivityRowId + " ";
                                                        iCheckStatus = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(Context.DbConn.ConnectionString, sSelectSQL), this.Context.ClientId);
                                                        if (iCheckStatus == this.Context.LocalCache.GetCodeId("H", "CHECK_STATUS") && ((this as Funds).StatusCode) == this.Context.LocalCache.GetCodeId("R", "CHECK_STATUS"))
                                                        {
                                                            sSelectSQL = "SELECT ACTIVITY_ROW_ID FROM ACTIVITY_TRACK WHERE POLICY_SYSTEM_ID =" + objPolicy.PolicySystemId + " AND CLAIM_ID=" + iClaimId + " AND FOREIGN_TABLE_ID =" + iForeignTableId + " AND FOREIGN_TABLE_KEY = " + iForeignTableKey + " AND UPLOAD_FLAG = -1  AND CHECK_STATUS = " + this.Context.LocalCache.GetCodeId("R", "CHECK_STATUS");
                                                            iActivityRowId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(Context.DbConn.ConnectionString, sSelectSQL), this.Context.ClientId);
                                                        }
                                                    }
                                                    //Resolving the issue when manual check and printing is done directly without released
                                                    else
                                                    {
                                                        sSelectSQL = "SELECT CHECK_STATUS FROM ACTIVITY_TRACK WHERE POLICY_SYSTEM_ID =" + objPolicy.PolicySystemId + " AND CLAIM_ID=" + iClaimId + " AND FOREIGN_TABLE_ID =" + iForeignTableId + " AND FOREIGN_TABLE_KEY = " + iForeignTableKey + " AND UPLOAD_FLAG = -1 ";
                                                        iCheckStatus = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(Context.DbConn.ConnectionString, sSelectSQL), this.Context.ClientId);
                                                        if (iCheckStatus == ((this as Funds).StatusCode))
                                                        {
                                                            bUploadPayment = false;
                                                        }
                                                    }

                                                }
                                            }
                                            //Payal -- Ends for RMA:7484
                                            else  //Payal RMA:13298
                                            {
                                                iActivityType = (CommonFunctions.GetPolicySystemTypeText(Context.DbConn.ConnectionString, objPolicy.PolicySystemId) != CommonFunctions.GetPolicySystemTypeIndicatorText(Constants.POLICY_SYSTEM_TYPE.STAGING)) && ((((this as Funds).VoidFlag) || ((this as Funds).StopPayFlag)) && ((this as Funds).StatusCode == this.Context.LocalCache.GetCodeId("P", "CHECK_STATUS")))
                                                    ? objPolicy.Context.LocalCache.GetCodeId("OA", "ACTIVITY_TYPE")
                                                    : objPolicy.Context.LocalCache.GetCodeId("PP", "ACTIVITY_TYPE");

                                                sSelectSQL = "SELECT ACTIVITY_ROW_ID FROM ACTIVITY_TRACK WHERE POLICY_SYSTEM_ID =" + objPolicy.PolicySystemId + " AND CLAIM_ID=" + iClaimId + " AND FOREIGN_TABLE_ID =" + iForeignTableId + " AND FOREIGN_TABLE_KEY = " + iForeignTableKey + " AND UPLOAD_FLAG = -1 AND CHECK_STATUS <> " + this.Context.LocalCache.GetCodeId("P", "CHECK_STATUS");
                                                iActivityRowId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(Context.DbConn.ConnectionString, sSelectSQL), this.Context.ClientId);
                                                if (iActivityRowId == 0)
                                                {
                                                    sSelectSQLNew = "SELECT * FROM ACTIVITY_TRACK WHERE POLICY_SYSTEM_ID =" + objPolicy.PolicySystemId + " AND CLAIM_ID=" + iClaimId + " AND FOREIGN_TABLE_ID =" + iForeignTableId + " AND FOREIGN_TABLE_KEY = " + iForeignTableKey + " ORDER BY ACTIVITY_ROW_ID DESC";
                                                    using DbReader objReader = DbFactory.ExecuteReader(Context.DbConn.ConnectionString, sSelectSQLNew);
                                                    if (objReader.Read())
                                                    {
                                                        iVoidFlagExistng = Conversion.ConvertObjToInt(objReader.GetValue("VOID_FLAG"), this.Context.ClientId);
                                                        if (((this as Funds).VoidFlag == (this as Funds).PreviousObjectState.VoidFlag && (this as Funds).StopPayFlag == (this as Funds).PreviousObjectState.StopPayFlag) || ((this as Funds).VoidFlag != (this as Funds).PreviousObjectState.VoidFlag && iVoidFlagExistng == Conversion.ConvertBoolToInt((this as Funds).VoidFlag, this.Context.ClientId)) || ((this as Funds).StopPayFlag != (this as Funds).PreviousObjectState.StopPayFlag && iVoidFlagExistng == Conversion.ConvertBoolToInt((this as Funds).StopPayFlag, this.Context.ClientId)))//stop pay void Ic changes
                                                        {
                                                            // if any one of previous data is changed, we need to upload again.
                                                            bUploadPayment = false;
                                                        }
                                                    }
                                                }
                                            }

                                            bool bVoidStop = false;
                                            if ((this as Funds).VoidFlag || (this as Funds).StopPayFlag)
                                            {
                                                bVoidStop = true;
                                            }
                                            if (bUploadPayment)
                                            {
                                                if ((this as Funds).StatusCode == this.Context.LocalCache.GetCodeId("RD", "CHECK_STATUS"))
                                                {
                                                    CommonFunctions.CreateLogForPolicyInterface(Context.DbConn.ConnectionString, iActivityRowId, Context.RMUser.LoginName, iClaimId, iForeignTableId, iForeignTableKey, 0, objPolicy.PolicySystemId, iActivityType, (this as Funds).AccountId, 0, objRsvCurr.ResStatusCode, 0, (this as Funds).StatusCode, Conversion.ConvertBoolToInt(bVoidStop, this.Context.ClientId), Conversion.ConvertBoolToInt((this as Funds).CollectionFlag, this.Context.ClientId), true, this.Context.ClientId, 0, 0, string.Empty, 0);//RMA-23318 //stop pay void IC changes
                                                }
                                                else
                                                {
                                                    CommonFunctions.CreateLogForPolicyInterface(Context.DbConn.ConnectionString, iActivityRowId, Context.RMUser.LoginName, iClaimId, iForeignTableId, iForeignTableKey, 0, objPolicy.PolicySystemId, iActivityType, (this as Funds).AccountId, 0, objRsvCurr.ResStatusCode, 0, (this as Funds).StatusCode, Conversion.ConvertBoolToInt(bVoidStop, this.Context.ClientId), Conversion.ConvertBoolToInt((this as Funds).CollectionFlag, this.Context.ClientId), false, this.Context.ClientId, 0, 0, string.Empty, 0);//RMA-23318 //stop pay void IC changes
                                                }
                                            }
                                            //aaggarwal29 : MITS 35586 end
                                            //Ankit Start : Work on MITS - 34569
                                            objPolicy.Dispose();
                                            objRsvCurr.Dispose();
                                            objCvgXLoss.Dispose();
                                            objPolicyXCvgType.Dispose();
                                            objPolUnit.Dispose();
                                            break;
                                            //Ankit End
                                        }
                                        objPolicy.Dispose();
                                        objRsvCurr.Dispose();
                                        objCvgXLoss.Dispose();
                                        objPolicyXCvgType.Dispose();
                                        objPolUnit.Dispose();
                                    }
                                }
                            }
                            break;

                        case "RESERVE_CURRENT":

                            if ((this as ReserveCurrent).FinancialData.FinancialKey.PolicyCvgRowId && ((((!string.Equals((this as ReserveCurrent).UpdateType, "Funds", StringComparison.InvariantCultureIgnoreCase)) || (string.Equals((this as ReserveCurrent).UpdateType, "Funds", StringComparison.InvariantCultureIgnoreCase) && (this as ReserveCurrent).UpdateActivityTrack)) && ((this as ReserveCurrent).IsFirstFinalReserve != -1) && (!(this as ReserveCurrent).OnlyReserveReasonChanged) && (this as ReserveCurrent).SaveActivityTrackForReserve) || (string.Equals((this as ReserveCurrent).UpdateType, "Funds") && ((this as ReserveCurrent).IsFirstFinalReserve == -1) && (this.Context.LocalCache.GetShortCode((this as ReserveCurrent).ResStatusCode) == "C"))) && (this.Context.LocalCache.GetShortCode((this as ReserveCurrent).ResStatusCode) != "H") && (this.Context.LocalCache.GetShortCode((this as ReserveCurrent).ResStatusCode) != "R"))
                            {
                                iForeignTableId = this.Context.LocalCache.GetTableId("RESERVE_CURRENT");
                                iClaimId = (this as ReserveCurrent).ClaimId;
                                iForeignTableKey = this.KeyFieldValue;
                                int maxReserveHistory = 0;
                                string ssql = string.Empty;

                                ssql = "SELECT VOID_FLAG FROM FUNDS F JOIN FUNDS_TRANS_SPLIT FT ON F.TRANS_ID=FT.TRANS_ID WHERE FT.RC_ROW_ID=" + iForeignTableKey;

                                int voidflag = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(Context.DbConn.ConnectionString, ssql), this.Context.ClientId);
                                if ((this as ReserveCurrent).ReserveHistoryList != null)
                                {
                                    maxReserveHistory = (this as ReserveCurrent).ReserveHistoryList.Cast<ReserveHistory>().Max(x => x.RsvRowId);
                                    ReserveHistory objRsvHist = (ReserveHistory)this.Context.Factory.GetDataModelObject("ReserveHistory", false);
                                    objRsvHist.MoveTo(maxReserveHistory);
                                    iChangeAmount = objRsvHist.PolicyCurrChangeAmount; //Now chnage amount will be populated in the activity track based on policy conversion factor
                                    iReserveHistId = objRsvHist.RsvRowId;//23318
                                    objRsvHist.Dispose();
                                }

                                using (objClaim = (Claim)this.Context.Factory.GetDataModelObject("Claim", false))
                                {
                                    objClaim.MoveTo(iClaimId);
                                    CvgXLoss objCvgXLoss = (CvgXLoss)this.Context.Factory.GetDataModelObject("CvgXLoss", false);
                                    objCvgXLoss.MoveTo((this as ReserveCurrent).CoverageLossId);
                                    PolicyXCvgType objPolicyXCvgType = (PolicyXCvgType)this.Context.Factory.GetDataModelObject("PolicyXCvgType", false);
                                    objPolicyXCvgType.MoveTo(objCvgXLoss.PolCvgRowId);
                                    PolicyXUnit objPolUnit = (PolicyXUnit)this.Context.Factory.GetDataModelObject("PolicyXUnit", false);
                                    objPolUnit.MoveTo(objPolicyXCvgType.PolicyUnitRowId);
                                    Policy objPolicy = (Policy)this.Context.Factory.GetDataModelObject("Policy", false);
                                    objPolicy.MoveTo(objPolUnit.PolicyId);
                                    if ((CommonFunctions.GetPolicySystemTypeText(objPolicy.PolicySystemId, Context.DbConn.ConnectionString) == CommonFunctions.GetPolicySystemTypeIndicatorText(Constants.POLICY_SYSTEM_TYPE.INTEGRAL)) && (objPolicy.Context.LocalCache.GetShortCode(objPolicy.Context.LocalCache.GetRelatedCodeId((this as ReserveCurrent).ReserveTypeCode)) == "R"))
                                    {
                                        bIntegralRecoveryReserve = true;
                                    }

                                    if (objPolicy.PolicySystemId > 0)
                                    {
                                        if (isNew)
                                        {
                                            if (objPolicy.Context.LocalCache.GetShortCode(objPolicy.Context.LocalCache.GetRelatedCodeId((this as ReserveCurrent).ResStatusCode)) == "O")
                                            {

                                                iActivityType = bIntegralRecoveryReserve ? objPolicy.Context.LocalCache.GetCodeId("OP", "ACTIVITY_TYPE") : objPolicy.Context.LocalCache.GetCodeId("OC", "ACTIVITY_TYPE");

                                            }
                                            else if (objPolicy.Context.LocalCache.GetShortCode(objPolicy.Context.LocalCache.GetRelatedCodeId((this as ReserveCurrent).ResStatusCode)) == "R")
                                            {
                                                iActivityType = bIntegralRecoveryReserve ? objPolicy.Context.LocalCache.GetCodeId("RR", "ACTIVITY_TYPE") : objPolicy.Context.LocalCache.GetCodeId("RO", "ACTIVITY_TYPE");

                                            }
                                            else if (objPolicy.Context.LocalCache.GetShortCode(objPolicy.Context.LocalCache.GetRelatedCodeId((this as ReserveCurrent).ResStatusCode)) == "C")
                                            {
                                                sSelectSQL = "SELECT COUNT(1) FROM FUNDS_TRANS_SPLIT  WHERE RC_ROW_ID=" + iForeignTableKey;
                                                int iTransCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(Context.DbConn.ConnectionString, sSelectSQL), this.Context.ClientId);

                                                if (iTransCount > 0)
                                                {

                                                    iActivityType = bIntegralRecoveryReserve ? objPolicy.Context.LocalCache.GetCodeId("CS", "ACTIVITY_TYPE") : objPolicy.Context.LocalCache.GetCodeId("CL", "ACTIVITY_TYPE");
                                                }
                                                else
                                                {
                                                    iActivityType = bIntegralRecoveryReserve ? objPolicy.Context.LocalCache.GetCodeId("CO", "ACTIVITY_TYPE") : objPolicy.Context.LocalCache.GetCodeId("NC", "ACTIVITY_TYPE");
                                                }

                                            }
                                            else
                                            {
                                                iActivityType = bIntegralRecoveryReserve ? objPolicy.Context.LocalCache.GetCodeId("OP", "ACTIVITY_TYPE") : objPolicy.Context.LocalCache.GetCodeId("OC", "ACTIVITY_TYPE");

                                            }
                                        }
                                        else
                                        {
                                            if (this.Context.LocalCache.GetShortCode((this as ReserveCurrent).ResStatusCode) == "A")
                                            {
                                                if (iChangeAmount == 0)
                                                {
                                                    ReserveHistory objRsvHist = (ReserveHistory)this.Context.Factory.GetDataModelObject("ReserveHistory", false);
                                                    objRsvHist.MoveTo(maxReserveHistory - 1);
                                                    iChangeAmount = objRsvHist.PolicyCurrChangeAmount; //Now chnage amount will be populated in the activity track based on policy conversion factor
                                                    objRsvHist.Dispose();
                                                }
                                                if ((this as ReserveCurrent).ReserveHistoryList.Count == 2)
                                                {
                                                    if (objPolicy.Context.LocalCache.GetShortCode(objPolicy.Context.LocalCache.GetRelatedCodeId((this as ReserveCurrent).ResStatusCode)) == "C")
                                                    {
                                                        sSelectSQL = "SELECT COUNT(1) FROM FUNDS_TRANS_SPLIT  WHERE RC_ROW_ID=" + iForeignTableKey;
                                                        int iTransCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(Context.DbConn.ConnectionString, sSelectSQL), this.Context.ClientId);

                                                        if (iTransCount > 0)
                                                        {
                                                            iActivityType = bIntegralRecoveryReserve ? objPolicy.Context.LocalCache.GetCodeId("CS", "ACTIVITY_TYPE") : objPolicy.Context.LocalCache.GetCodeId("CL", "ACTIVITY_TYPE");
                                                        }
                                                        else
                                                        {
                                                            iActivityType = bIntegralRecoveryReserve ? objPolicy.Context.LocalCache.GetCodeId("CO", "ACTIVITY_TYPE") : objPolicy.Context.LocalCache.GetCodeId("NC", "ACTIVITY_TYPE");
                                                        }
                                                    }
                                                    else
                                                    {
                                                        iActivityType = bIntegralRecoveryReserve ? objPolicy.Context.LocalCache.GetCodeId("OP", "ACTIVITY_TYPE") : objPolicy.Context.LocalCache.GetCodeId("OC", "ACTIVITY_TYPE");

                                                    }
                                                }
                                                else if ((this as ReserveCurrent).ReserveHistoryList.Count > 2)
                                                {
                                                    if (objPolicy.Context.LocalCache.GetShortCode(objPolicy.Context.LocalCache.GetRelatedCodeId((this as ReserveCurrent).ResStatusCode)) == "C")
                                                    {
                                                        sSelectSQL = "SELECT COUNT(1) FROM FUNDS_TRANS_SPLIT  WHERE RC_ROW_ID=" + iForeignTableKey;
                                                        int iTransCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(Context.DbConn.ConnectionString, sSelectSQL), this.Context.ClientId);

                                                        if (iTransCount > 0)
                                                        {
                                                            iActivityType = bIntegralRecoveryReserve ? objPolicy.Context.LocalCache.GetCodeId("CS", "ACTIVITY_TYPE") : objPolicy.Context.LocalCache.GetCodeId("CL", "ACTIVITY_TYPE");
                                                        }
                                                        else
                                                        {
                                                            iActivityType = bIntegralRecoveryReserve ? objPolicy.Context.LocalCache.GetCodeId("CO", "ACTIVITY_TYPE") : objPolicy.Context.LocalCache.GetCodeId("NC", "ACTIVITY_TYPE");
                                                        }
                                                    }
                                                    else
                                                    {
                                                        iActivityType = bIntegralRecoveryReserve ? objPolicy.Context.LocalCache.GetCodeId("CR", "ACTIVITY_TYPE") : objPolicy.Context.LocalCache.GetCodeId("RC", "ACTIVITY_TYPE");

                                                    }
                                                }
                                            }
                                            else if (objPolicy.Context.LocalCache.GetShortCode(objPolicy.Context.LocalCache.GetRelatedCodeId((this as ReserveCurrent).ResStatusCode)) == "C")
                                            {
                                                sSelectSQL = "SELECT COUNT(1) FROM FUNDS_TRANS_SPLIT  WHERE RC_ROW_ID=" + iForeignTableKey;
                                                int iTransCount = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(Context.DbConn.ConnectionString, sSelectSQL), this.Context.ClientId);

                                                if (iTransCount > 0)
                                                {
                                                    if (((this as ReserveCurrent).IsFirstFinalReserve == -1) && voidflag == -1)
                                                    {
                                                        iActivityType = objPolicy.Context.LocalCache.GetCodeId("NC", "ACTIVITY_TYPE");
                                                    }
                                                    else
                                                    {
                                                        iActivityType = bIntegralRecoveryReserve ? objPolicy.Context.LocalCache.GetCodeId("CS", "ACTIVITY_TYPE") : objPolicy.Context.LocalCache.GetCodeId("CL", "ACTIVITY_TYPE");
                                                    }
                                                }
                                                else
                                                {
                                                    iActivityType = bIntegralRecoveryReserve ? objPolicy.Context.LocalCache.GetCodeId("CO", "ACTIVITY_TYPE") : objPolicy.Context.LocalCache.GetCodeId("NC", "ACTIVITY_TYPE");
                                                }
                                            }
                                            else if (objPolicy.Context.LocalCache.GetShortCode(objPolicy.Context.LocalCache.GetRelatedCodeId((this as ReserveCurrent).ResStatusCode)) == "R")
                                            {
                                                iActivityType = bIntegralRecoveryReserve ? objPolicy.Context.LocalCache.GetCodeId("RR", "ACTIVITY_TYPE") : objPolicy.Context.LocalCache.GetCodeId("RO", "ACTIVITY_TYPE");
                                            }
                                            else
                                            {
                                                iActivityType = bIntegralRecoveryReserve ? objPolicy.Context.LocalCache.GetCodeId("CR", "ACTIVITY_TYPE") : objPolicy.Context.LocalCache.GetCodeId("RC", "ACTIVITY_TYPE");
                                            }
                                        }

                                        double iBalanceAmount = 0;
                                        double iChangeAmt = 0;
                                        int iRsvStatus = 0;
                                        dictParams = new Dictionary<string, object>();
                                        strSQL = new StringBuilder();
                                        strSQL.AppendFormat("SELECT * FROM ACTIVITY_TRACK WHERE CLAIM_ID= {0} AND FOREIGN_TABLE_ID ={1}  AND FOREIGN_TABLE_KEY = {2} ", "~CLAIM_ID~", "~FOREIGN_TABLE_ID~", "~FOREIGN_TABLE_KEY~");
                                        strSQL.Append("AND UPLOAD_FLAG = -1 ");
                                        strSQL.Append("ORDER BY ACTIVITY_ROW_ID DESC");

                                        dictParams.Add("CLAIM_ID", iClaimId);
                                        dictParams.Add("FOREIGN_TABLE_ID", iForeignTableId);
                                        dictParams.Add("FOREIGN_TABLE_KEY", iForeignTableKey);

                                        using (DbReader objrdr = DbFactory.ExecuteReader(Context.DbConn.ConnectionString, strSQL.ToString(), dictParams))
                                        {
                                            if (objrdr.Read())
                                            {
                                                iBalanceAmount = Conversion.ConvertObjToDouble(objrdr.GetValue("RESERVE_AMOUNT"), this.Context.ClientId);
                                                iRsvStatus = Conversion.ConvertObjToInt(objrdr.GetValue("RESERVE_STATUS"), this.Context.ClientId);
                                                iChangeAmt = Conversion.ConvertObjToDouble(objrdr.GetValue("CHANGE_AMOUNT"), this.Context.ClientId);
                                            }
                                            else
                                            {
                                                if (!isNew)
                                                {
                                                    Dictionary<string, object> sqlParams = new Dictionary<string, object>();
                                                    StringBuilder sSQL = new StringBuilder();
                                                    sSQL.AppendFormat("SELECT * FROM ACTIVITY_TRACK WHERE CLAIM_ID= {0} AND FOREIGN_TABLE_ID ={1}  AND FOREIGN_TABLE_KEY = {2} ", "~CLAIM_ID~", "~FOREIGN_TABLE_ID~", "~FOREIGN_TABLE_KEY~");
                                                    sSQL.Append("AND UPLOAD_FLAG = 0 ");
                                                    sSQL.Append("ORDER BY ACTIVITY_ROW_ID DESC");

                                                    sqlParams.Add("CLAIM_ID", iClaimId);
                                                    sqlParams.Add("FOREIGN_TABLE_ID", iForeignTableId);
                                                    sqlParams.Add("FOREIGN_TABLE_KEY", iForeignTableKey);

                                                    using DbReader objreader = DbFactory.ExecuteReader(Context.DbConn.ConnectionString, sSQL.ToString(), sqlParams);
                                                    if (objreader.Read())
                                                    {
                                                        iBalanceAmount = Conversion.ConvertObjToDouble(objreader.GetValue("RESERVE_AMOUNT"), this.Context.ClientId);
                                                        iRsvStatus = Conversion.ConvertObjToInt(objreader.GetValue("RESERVE_STATUS"), this.Context.ClientId);
                                                        iChangeAmt = Conversion.ConvertObjToDouble(objreader.GetValue("CHANGE_AMOUNT"), this.Context.ClientId);
                                                    }
                                                }
                                            }
                                        }

                                        if ((this as ReserveCurrent).IsFirstFinalReserve == -1)
                                        {
                                            if ((((this as ReserveCurrent).PolicyCurrBalAmt != iBalanceAmount) || (Context.LocalCache.GetRelatedCodeId((this as ReserveCurrent).ResStatusCode) != Context.LocalCache.GetRelatedCodeId(iRsvStatus)) || (iChangeAmount != iChangeAmt)) && voidflag == -1)
                                            {
                                                CommonFunctions.CreateLogForPolicyInterface(Context.DbConn.ConnectionString, iActivityRowId, Context.RMUser.LoginName, iClaimId, iForeignTableId, iForeignTableKey, 0, objPolicy.PolicySystemId, iActivityType, 0, (this as ReserveCurrent).PolicyCurrBalAmt, (this as ReserveCurrent).ResStatusCode, iChangeAmount, 0, 0, 0, false, this.Context.ClientId, 0, 0, string.Empty, iReserveHistId);//RMA-23318 add iReserveHistId parameter
                                            }
                                        }
                                        else
                                        {

                                            if (((this as ReserveCurrent).PolicyCurrBalAmt != iBalanceAmount) || (Context.LocalCache.GetRelatedCodeId((this as ReserveCurrent).ResStatusCode) != Context.LocalCache.GetRelatedCodeId(iRsvStatus)) || (iChangeAmount != iChangeAmt))
                                            {
                                                if (isNew)
                                                {
                                                    CommonFunctions.CreateLogForPolicyInterface(Context.DbConn.ConnectionString, iActivityRowId, Context.RMUser.LoginName, iClaimId, iForeignTableId, iForeignTableKey, 0, objPolicy.PolicySystemId, iActivityType, 0, (this as ReserveCurrent).PolicyCurrBalAmt, (this as ReserveCurrent).ResStatusCode, iChangeAmount, 0, 0, 0, false, this.Context.ClientId, 0, 0, string.Empty, iReserveHistId);//RMA -23318 add iReserveHistId parameter
                                                }
                                                else if ((((this as ReserveCurrent).PolicyCurrBalAmt != (this as ReserveCurrent).PreviousObjectState.PolicyCurrBalAmt) && ((this as ReserveCurrent).PolicyCurrBalAmt != iBalanceAmount)) || (this as ReserveCurrent).ResStatusCode != (this as ReserveCurrent).PreviousObjectState.ResStatusCode && objPolicy.Context.LocalCache.GetShortCode(objPolicy.Context.LocalCache.GetRelatedCodeId((this as ReserveCurrent).ResStatusCode)) != "H")
                                                {
                                                    CommonFunctions.CreateLogForPolicyInterface(Context.DbConn.ConnectionString, iActivityRowId, Context.RMUser.LoginName, iClaimId, iForeignTableId, iForeignTableKey, 0, objPolicy.PolicySystemId, iActivityType, 0, (this as ReserveCurrent).PolicyCurrBalAmt, (this as ReserveCurrent).ResStatusCode, iChangeAmount, 0, 0, 0, false, this.Context.ClientId, 0, 0, string.Empty, iReserveHistId);
                                                }
                                            }
                                        }
                                        objPolicy.Dispose();
                                        objCvgXLoss.Dispose();
                                        objPolicyXCvgType.Dispose();
                                        objPolUnit.Dispose();
                                    }
                                }
                            }
                            break;

                        case "CLAIM":
                            if ((this as Claim).FinancialData.FinancialKey.PolicyCvgRowId)
                            {
                                iForeignTableId = 0;
                                iClaimId = this.KeyFieldValue;
                                iForeignTableKey = 0;
                                using (objClaim = (Claim)this.Context.Factory.GetDataModelObject("Claim", false))
                                {
                                    objClaim.MoveTo(iClaimId);

                                    foreach (ClaimXPolicy objClaimXPolicy in objClaim.ClaimPolicyList)
                                    {
                                        if (objClaimXPolicy != null) //RMA:14824
                                        {
                                            bUploadActivity = true;
                                            Policy objPolicy = (Policy)this.Context.Factory.GetDataModelObject("Policy", false);
                                            objPolicy.MoveTo(objClaimXPolicy.PolicyId);
                                            if (objClaim.ReserveCurrentList.Count == 0 && CommonFunctions.GetPolicySystemTypeText(objPolicy.PolicySystemId, Context.DbConn.ConnectionString) == CommonFunctions.GetPolicySystemTypeIndicatorText(Constants.POLICY_SYSTEM_TYPE.INTEGRAL))
                                                bUploadActivity = false;
                                            else if (CommonFunctions.GetPolicySystemTypeText(objPolicy.PolicySystemId, Context.DbConn.ConnectionString) == CommonFunctions.GetPolicySystemTypeIndicatorText(Constants.POLICY_SYSTEM_TYPE.STAGING)) //RMA-10039
                                                bUploadActivity = false; //RMA-10039
                                            else if (CommonFunctions.GetPolicySystemTypeText(objPolicy.PolicySystemId, Context.DbConn.ConnectionString) == CommonFunctions.GetPolicySystemTypeIndicatorText(Constants.POLICY_SYSTEM_TYPE.CLCSA)) //RMA-10038
                                                bUploadActivity = false; // RMA-10038


                                            if (objPolicy.PolicySystemId > 0 && bUploadActivity)
                                            {
                                                sSelectSQL = "SELECT ACTIVITY_ROW_ID FROM ACTIVITY_TRACK WHERE POLICY_SYSTEM_ID = " + objPolicy.PolicySystemId + " AND CLAIM_ID=" + iClaimId + " AND FOREIGN_TABLE_ID =" + iForeignTableId + " AND FOREIGN_TABLE_KEY = " + iForeignTableKey + " AND UPLOAD_FLAG = -1";

                                                iActivityRowId = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(Context.DbConn.ConnectionString, sSelectSQL), this.Context.ClientId);

                                                if (iActivityRowId == 0)
                                                {
                                                    CommonFunctions.CreateLogForPolicyInterface(Context.DbConn.ConnectionString, iActivityRowId, Context.RMUser.LoginName, iClaimId, iForeignTableId, iForeignTableKey, 0, objPolicy.PolicySystemId, 0, 0, 0, 0, 0, 0, 0, 0, false, this.Context.ClientId, 0, 0, string.Empty, iReserveHistId);//RMA-23318 add iReserveHistId parameter
                                                }
                                            }
                                            objPolicy.Dispose();
                                        }
                                    }
                                }
                            }
                            break;
                    }
                }
            }
            catch (Exception e)
            {
                throw new RMAppException("LogActivityForPolicyInterface.Save.Exception", e);
            }
            finally
            {
                dictParams = null;
                strSQL = null;
            }
        }

        private void LogClaimActivityForPolicy(string sOptType, int irecordId, int iPolicy)
        {
            string sLogText = string.Empty;
            int iActType = 0;
            StringBuilder sbText = new StringBuilder();
            if (this.Context.InternalSettings.SysSettings.ClaimActivityLog)
            {
                int iTableId = this.Context.LocalCache.GetTableId("CLAIM_X_POLICY");
                int iOptType = this.Context.LocalCache.GetCodeId(sOptType, "OPERATION_TYPE");
                bool bAllowLog = CommonFunctions.bClaimActLogSetup(Context.DbConn.ConnectionString, iTableId, iOptType, ref sLogText, ref iActType, this.Context.ClientId);
                string sTable = "POLICY_X_CVG_TYPE";
                DbReader oReader;
                if (bAllowLog)
                {
                    string sSql = Context.DbConn.DatabaseType == eDatabaseType.DBMS_IS_SQLSRVR
            ? "SELECT CASE WHEN POLICY_NUMBER IS NULL THEN POLICY_NAME ELSE POLICY_NAME + ' (' + POLICY_NUMBER + ')' END AS policy_NameNumber,Policy_Symbol,Master_Company,Module,EFFECTIVE_DATE,EXPIRATION_DATE  FROM POLICY WHERE POLICY_ID = "
            : "SELECT CASE WHEN POLICY_NUMBER IS NULL THEN POLICY_NAME ELSE POLICY_NAME || ' (' || POLICY_NUMBER || ')' END AS policy_NameNumber,Policy_Symbol,Master_Company,Module,EFFECTIVE_DATE,EXPIRATION_DATE FROM POLICY WHERE POLICY_ID = ";

                    using (oReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, sSql + iPolicy))
                    {
                        while (oReader.Read())
                        {
                            GetOptType(sOptType, sbText);
                            sbText.Append(" " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.Policy", this.Context.ClientId), this.Context.Configuration) + ": ");
                            sbText.Append(oReader.GetString("policy_NameNumber"));
                            string sEFFECTIVE_DATE = Conversion.GetDBDateFormat(oReader.GetString("EFFECTIVE_DATE"), "d");
                            string sEXPIRATION_DATE = Conversion.GetDBDateFormat(oReader.GetString("EXPIRATION_DATE"), "d");

                            sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.EffDate", this.Context.ClientId), this.Context.Configuration) + ": ");
                            sbText.Append(sEFFECTIVE_DATE);
                            sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.ExpDate", this.Context.ClientId), this.Context.Configuration) + ": ");
                            sbText.Append(sEXPIRATION_DATE);
                            AppendPolicyDetails(sbText, oReader);
                        }
                    }

                    sbText.Append(sLogText);

                    if (sbText.Length > 0)
                    {
                        sLogText = sbText.ToString();
                    }

                    CommonFunctions.CreateClaimActivityLog(Context.DbConn.ConnectionString, Context.RMUser.LoginName, irecordId.ToString(), iActType, sLogText, this.Context.ClientId);
                }
                CreateClaimsLogs(irecordId, iPolicy, iOptType, sTable);
            }
        }

        private void AppendPolicyDetails(StringBuilder sbText, DbReader oReader)
        {
            if (this.Context.InternalSettings.SysSettings.UsePolicyInterface)
            {
                if (oReader.GetValue("Policy_Symbol") != DBNull.Value)
                {
                    sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.PolicySymbol", this.Context.ClientId), this.Context.Configuration) + ": ");
                    sbText.Append(Convert.ToString(oReader.GetString("Policy_Symbol")));
                }
                if (oReader.GetValue("Master_Company") != DBNull.Value)
                {
                    sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.MasterCompany", this.Context.ClientId), this.Context.Configuration) + ": ");
                    sbText.Append(Convert.ToString(oReader.GetString("Master_Company")));
                }
                if (oReader.GetValue("Module") != DBNull.Value)
                {
                    sbText.Append(", " + CommonFunctions.FilterBusinessMessage(Globalization.GetString("ClmActivityLog.ModuleNo", this.Context.ClientId), this.Context.Configuration) + ": ");
                    sbText.Append(Convert.ToString(oReader.GetString("Module")));
                }
            }
        }

        private void CreateClaimsLogs(int irecordId, int iPolicy, int iOptType, string sTable)
        {
            string sLogText = string.Empty;
            string sTempLog = string.Empty;
            string sSql = string.Empty;
            int iActType = 0;
            int iTempActType = 0;
            bool bAllowLog;
            bool bAllowUnit = CommonFunctions.bClaimActLogSetup(Context.DbConn.ConnectionString, Context.LocalCache.GetTableId("POLICY_X_UNIT"), iOptType, ref sTempLog, ref iTempActType, this.Context.ClientId);
            bAllowLog = CommonFunctions.bClaimActLogSetup(Context.DbConn.ConnectionString, Context.LocalCache.GetTableId(sTable), iOptType, ref sLogText, ref iActType, this.Context.ClientId);
            int iLastUnit = 0;
            if (bAllowLog || bAllowUnit)
            {
                if (Context.DbConn.DatabaseType == eDatabaseType.DBMS_IS_SQLSRVR)
                    sSql = "SELECT PC.COVERAGE_TYPE_CODE, CASE PU.UNIT_TYPE WHEN 'V' THEN VEHICLE.VEHICLE_MAKE + ' ' + VEHICLE.VEHICLE_MODEL ELSE PROPERTY_UNIT.ADDR1 + ' ' + ISNULL(PROPERTY_UNIT.ADDR2, '') + ' ' + ISNULL(PROPERTY_UNIT.ADDR3, '') + ' ' + ISNULL(PROPERTY_UNIT.ADDR4, '')";
                else if (Context.DbConn.DatabaseType == eDatabaseType.DBMS_IS_ORACLE)
                    sSql = "SELECT PC.COVERAGE_TYPE_CODE, CASE PU.UNIT_TYPE WHEN 'V' THEN VEHICLE.VEHICLE_MAKE || ' ' || VEHICLE.VEHICLE_MODEL ELSE PROPERTY_UNIT.ADDR1 || ' ' || NVL(PROPERTY_UNIT.ADDR2, '') || ' ' || NVL(PROPERTY_UNIT.ADDR3, '') || ' ' || NVL(PROPERTY_UNIT.ADDR4, '')";
                sSql += " END AS UNIT, PU.POLICY_UNIT_ROW_ID FROM POLICY_X_CVG_TYPE PC, POLICY_X_UNIT PU LEFT OUTER JOIN VEHICLE ON VEHICLE.UNIT_ID = PU.UNIT_ID";
                sSql += " LEFT OUTER JOIN PROPERTY_UNIT ON PU.UNIT_ID = PROPERTY_UNIT.PROPERTY_ID WHERE PC.POLICY_UNIT_ROW_ID = PU.POLICY_UNIT_ROW_ID";
                sSql += " AND PU.POLICY_ID =" + iPolicy + " ORDER BY PU.POLICY_UNIT_ROW_ID";
                using DbReader oReader = DbFactory.GetDbReader(Context.DbConn.ConnectionString, sSql);
                while (oReader.Read())
                {
                    string sText;
                    if (oReader.GetInt32("POLICY_UNIT_ROW_ID") != iLastUnit && bAllowUnit)
                    {
                        sText = string.Format("Unit: {0} -", oReader.GetString("UNIT")) + sTempLog;
                        CommonFunctions.CreateClaimActivityLog(Context.DbConn.ConnectionString, Context.RMUser.LoginName, irecordId.ToString(), iTempActType, sText, this.Context.ClientId);
                    }

                    if (bAllowLog)
                    {
                        sText = string.Format("Coverage Type: {0} - Unit: {1} - ", Context.LocalCache.GetShortCode(oReader.GetInt32("COVERAGE_TYPE_CODE")), oReader.GetString("UNIT")) + sLogText;
                        CommonFunctions.CreateClaimActivityLog(Context.DbConn.ConnectionString, Context.RMUser.LoginName, irecordId.ToString(), iActType, sText, this.Context.ClientId);
                    }
                    iLastUnit = oReader.GetInt32("POLICY_UNIT_ROW_ID");
                }
            }
        }

        /// <summary>
        /// Refresh clears the values for all fields and children.
        /// </summary>
        public virtual void Refresh(bool bClearChildren)
        {
            bool isNew = true;
            if (bClearChildren)
            {
                this.Clear();
                isNew = false;
            }

            if (!this.IsNew && !isNew)
            {
                this.LoadData();
                this.ForceLoadAllChildren();
            }
            else
            {
                (this as IDataModel).IsStale = false;
                (this as IDataModel).DataChanged = false;
            }
        }

        /// <summary>
        /// Author: Sumit Kumar
        /// Date : 06/08/2010
        /// MITS: 20483
        /// Description : If Refresh is called directly then Child values will be cleared.
        /// </summary>
        public virtual void Refresh()
        {
            Refresh(true);
        }

        //This function touches all child properties via their property get routines.
        // Could be a performance issue but is required before a delete can be properly performed.
        protected void ForceLoadAllChildren()
        {
            foreach (string s in this.m_Children)
                this.GetProperty(s);
        }
        #endregion

        #region Generic Property code.
        protected void SetFieldAndNavTo(string fieldName, object targetValue, string navChildName)
        { SetFieldAndNavTo(fieldName, targetValue, navChildName, false); }
        protected void SetFieldAndNavTo(string fieldName, object targetValue, string navChildName, bool bForceLoad)
        {
            int keyValue = 0;
            bool bFieldDataChanged = false;

            if (targetValue != null)
                keyValue = (int)targetValue;

            bool bPrevDataChanged = m_DataChanged;
            this.m_DataChanged = false;

            try
            {
                SetField(fieldName, targetValue);
                bFieldDataChanged = this.m_DataChanged;
            }
            finally
            { this.m_DataChanged |= bPrevDataChanged; }

            if (keyValue != 0 && (bFieldDataChanged || bForceLoad))
                try { (this.m_Children[navChildName] as DataObject).MoveTo(keyValue); }
                catch (RecordNotFoundException ex)
                {
                    throw new RecordNotFoundException(String.Format(Globalization.GetString(ex.Message, this.Context.ClientId), this.GetType().Name, this.m_sTableName, this.KeyFieldName, this.KeyFieldValue), ex);
                }
                catch (Exception e)
                {
                    (this.m_Children[navChildName] as DataObject).Clear();
                    throw new DataModelException(String.Format(Globalization.GetString("DataModel.SetFieldAndNavTo.Exception", this.Context.ClientId), this.Table, navChildName, keyValue) + e.Message, e);
                }
            else if (bFieldDataChanged && (!(this.m_Children[navChildName] as DataObject).AnyDataChanged) && !bFieldDataChanged)
                (this.m_Children[navChildName] as DataObject).Clear();
        }
        protected void SetField(string fieldName, object targetValue)
        {
            bool bChangedValue = false;
            //Do the Trim Silently for now, could throw an error message...
            if (targetValue is string)
            {
                int MaxLength;
                this.MetaInfo.PropertyLock.AcquireReaderLock(-1);
                try
                {
                    MaxLength = (int)this.MetaInfo.LazyLoadedSchemaTable(this).Select(String.Format("ColumnName='{0}'", fieldName))[0]["ColumnSize"];
                }
                finally { this.MetaInfo.PropertyLock.ReleaseReaderLock(); }
                if (MaxLength < (targetValue as string).Length)
                    targetValue = (targetValue as string).Substring(0, MaxLength);
                bChangedValue = (targetValue.ToString() != this.m_Fields[fieldName].ToString());

            }
            //For Numerics, allow 0 to test equivalent to ""...
            //Abhishek MITS 11072, added (targetValue is long)
            else if (targetValue is int || targetValue is double || targetValue is float || targetValue is Int16 || targetValue is long)
            {
                if (this.m_Fields.ContainsField(fieldName))
                {
                    if (string.IsNullOrEmpty(this.m_Fields[fieldName].ToString()))
                    {
                        bChangedValue = !Conversion.ConvertObjToDouble(targetValue, this.Context.ClientId).Equals(default);
                    }
                    else
                    {
                        bChangedValue = (targetValue.ToString() != this.m_Fields[fieldName].ToString());
                    }
                }
            }
            else if (targetValue is bool)
            {
                bChangedValue = (targetValue.ToString() != Conversion.ConvertObjToBool(this.m_Fields[fieldName], this.Context.ClientId).ToString());
            }

            //rkulavil: RMA-44425 starts
            //if(bChangedValue||IsNew)
            if (bChangedValue)
            //rkulavil: RMA-44425 ends
            {
                this.m_Fields[fieldName] = targetValue;
                this.DataChanged = true;
            }


        }
        //Deb MITS 25775 
        //mbahl3 mits:29316
        protected void SetFieldForTaxId(string fieldName, object targetValue)
        {
            bool bChangedValue = false;
            //Do the Trim Silently for now, could throw an error message...
            if (targetValue is string)
            {
                int MaxLength;
                this.MetaInfo.PropertyLock.AcquireReaderLock(-1);
                try
                {
                    MaxLength = (int)this.MetaInfo.LazyLoadedSchemaTable(this).Select(String.Format("ColumnName='{0}'", fieldName))[0]["ColumnSize"];
                }
                finally { this.MetaInfo.PropertyLock.ReleaseReaderLock(); }
                if (MaxLength < (targetValue as string).Length)
                    targetValue = (targetValue as string).Substring(0, MaxLength);
                bChangedValue = (targetValue.ToString() != this.m_Fields[fieldName].ToString());
            }

            if (bChangedValue && !targetValue.ToString().Contains("#"))
            {
                this.m_Fields[fieldName] = targetValue;
                this.DataChanged = true;
            }
            //mbahl3 mits:29316

        }//Deb MITS 25775 
         //Gets the Current Child Value using the Property Accessor.
        public object GetProperty(string propertyName, params object[] propertyParams)
        {
            try
            {
                PropertyInfo prop;
                m_PropertyInfoMapLock.AcquireReaderLock(-1);
                try
                {
                    string sClass = this.Context.ClientId + "." + this.Context.RMDatabase.DataSourceName + "." + this.GetType().Name;
                    prop = (PropertyInfo)m_PropertyInfoMap[sClass + "." + propertyName];
                }
                finally
                {
                    m_PropertyInfoMapLock.ReleaseReaderLock();
                }

                return prop.GetValue(this, propertyParams);
            }
            catch (Exception e)
            { throw new DataModelException(String.Format(Globalization.GetString("Datamodel.GetProperty.Exception", this.Context.ClientId), propertyName, this.GetType().Name, this.KeyFieldValue), e); }

        }

        public bool SetProperty(string propertyName, object propertyValue)
        {
            object propertyParams;
            try
            {
                PropertyInfo propInfo = this.GetType().GetProperty(propertyName);
                propertyParams = propertyValue;
                if (!propInfo.CanWrite)
                    return false;

                if (propertyValue.GetType().Name == "String")  //We recieved a string (try to pick a more specific type base on Property Type
                {
                    string sPropertyValue = propertyValue as string;
                    if (propInfo.PropertyType.Name == "Boolean")
                        propertyParams = Conversion.ConvertStrToBool(sPropertyValue);
                    else if (propInfo.PropertyType.Name == "Int16")
                        propertyParams = Convert.ToInt16(sPropertyValue);
                    else if (propInfo.PropertyType.Name == "Int32")
                        propertyParams = Conversion.ConvertStrToInteger(sPropertyValue);
                    else if (propInfo.PropertyType.Name == "Int64")
                        propertyParams = Convert.ToInt64(sPropertyValue);
                    else if (propInfo.PropertyType.Name == "Double")
                        propertyParams = Conversion.ConvertStrToDouble(sPropertyValue);
                    else if (propInfo.PropertyType.Name == "Decimal")
                        propertyParams = Convert.ToDecimal(sPropertyValue);

                }

                propInfo.SetValue(this, propertyParams, null);
                return true;
            }
            catch (Exception e)
            { throw new RMAppException(Globalization.GetString("DataModelObject.SetProperty.Exception", this.Context.ClientId), e); }

        }
        internal object GetField(string fieldName) { return this.m_Fields[fieldName]; }
        //MITS 11072 Abhishek
        //Function converts string value to long value
        internal long GetFieldlong(string fieldName)
        {
            return Conversion.ConvertStrToLong(this.m_Fields[fieldName].ToString());
        }
        internal int GetFieldInt(string fieldName)
        {
            /*
                * Changed by Tanuj 29-Aug-2005
                * This function will now return the value properly.
                * If the value is more then the maximum database can accept, insertion will fail with the following exception->
                * "Arithmetic overflow error for data type"
                * */
            return Conversion.ConvertObjToInt(this.m_Fields[fieldName], this.Context.ClientId);
        }
        internal string GetFieldStringFallback(string fieldName, string fallBackFieldName)
        {
            string sRet = GetFieldString(fieldName);
            if (sRet == "" && fallBackFieldName != "")
            {
                sRet = GetFieldString(fallBackFieldName).Replace("\n", "").Replace("\r", "<br/>");
            }
            sRet = sRet.Replace('\a', ' ');
            return sRet;
        }
        internal string GetFieldString(string fieldName)
        {
            object ret = this.m_Fields[fieldName];
            if (!(ret is string))
                ret = "";

            return (string)ret;
        }
        //Deb MITS 25775 
        //mbahl3 mits:29316
        //modified for RMA-24485 :aaggarwal29
        internal string GetFieldStringForTaxId(string fieldName, string sCountryCode)
        {
            object ret = this.m_Fields[fieldName];
            string sDirection = "";
            int iMaskLength = 0;
            if (!(ret is string))
                ret = "";
            if (this.m_Fields[sCountryCode] != null && !string.IsNullOrEmpty(this.m_Fields[sCountryCode].ToString()))
            {
                GetMaskLengthAndDirection(sCountryCode, ref sDirection, ref iMaskLength);
            }

            if (this.Context.RMUser.IsAllowed(FULLMASK) && this.Context.RMUser.IsAllowed(ISMASKON) && !string.IsNullOrEmpty((string)ret) && (!this.IsNew))
            {
                string sInput = ret.ToString();
                string sTemp = new Regex("\\d").Replace(sInput, "#");
                ret = sTemp;
            }
            else if (this.Context.RMUser.IsAllowed(PARTIALMASK) && this.Context.RMUser.IsAllowed(ISMASKON) && !string.IsNullOrEmpty((string)ret) && (!this.IsNew))
            {
                int iCount = (iMaskLength != 0) ? iMaskLength : 5;
                ret = MaskTaxId(ret, sDirection, iCount);
            }

            return (string)ret;
        }//Deb MITS 25775 

        private void GetMaskLengthAndDirection(string sCountryCode, ref string sDirection, ref int iMaskLength)
        {
            string sSQL = "SELECT MASK_DIRECTION , MASK_LENGTH, SSN_FORMATDESC FROM SSN_FORMAT WHERE COUNTRY_ID = " + this.m_Fields[sCountryCode].ToString();
            if (this.Context.DbTrans != null)
            {
                using DbReader objReader = base.Context.DbConn.ExecuteReader(sSQL, this.Context.DbTrans);
                if (objReader.Read())
                {
                    sDirection = objReader.GetString("MASK_DIRECTION");
                    iMaskLength = objReader.GetInt16("MASK_LENGTH");
                }
            }
            else
            {
                using DbReader objReader = base.Context.DbConn.ExecuteReader(sSQL);
                if (objReader.Read())
                {
                    sDirection = objReader.GetString("MASK_DIRECTION");
                    iMaskLength = objReader.GetInt16("MASK_LENGTH");
                }
            }
        }

        private static object MaskTaxId(object ret, string sDirection, int iCount)
        {
            string sTemp;
            string sInput;
            int ioffset = 0, iTotMaskLen = 0;
            switch (sDirection.ToUpper())
            {
                case "R":
                    sTemp = ret.ToString()[^iCount..];
                    do
                    {
                        ioffset = sTemp.Count(x => x == '-');
                        iTotMaskLen = ioffset + iCount;
                        sTemp = ret.ToString()[^iTotMaskLen..];
                    } while (sTemp.Count(z => Char.IsNumber(z)) != iCount);
                    sInput = sTemp;
                    sTemp = new Regex("\\d").Replace(sInput, "#");
                    ret = ret.ToString().Substring(0, ret.ToString().Length - iTotMaskLen) + sTemp;
                    break;
                default:
                    sTemp = ret.ToString().Substring(0, iCount);
                    do
                    {
                        ioffset = sTemp.Count(x => x == '-');
                        iTotMaskLen = ioffset + iCount;
                        sTemp = ret.ToString().Substring(0, iTotMaskLen);
                    } while (sTemp.Count(z => Char.IsNumber(z)) != iCount);
                    sInput = sTemp;
                    sTemp = new Regex("\\d").Replace(sInput, "#");
                    ret = sTemp + ret.ToString()[iTotMaskLen..];
                    break;
            }

            return ret;
        }

        internal bool GetFieldBool(string fieldName)
        {
            object ret = this.m_Fields[fieldName];

            if (ret == null)
                return false;
            if (!(ret is bool))
            {
                if (Conversion.IsNumeric(ret))
                    return (ret.ToString() != "0");
                else
                    return false;
            }
            else
            {
                return (bool)ret;
            }
        }

        internal float GetFieldFloat(string fieldName)
        {
            object ret = this.m_Fields[fieldName];
            return !(ret is float) ? 0 : (float)ret;
        }
        internal double GetFieldDouble(string fieldName)
        {
            object ret = this.m_Fields[fieldName];
            return !(ret is double) ? 0 : (double)ret;
        }

        #endregion

        #region IDataModelObject Implementation
        public string Table
        {
            get { return m_sTableName; }
            set
            {
                if (m_sTableName != value)
                {
                    m_sTableName = value;
                    m_Supplementals.TableName = OnBuildSuppTableName();
                }
            }

        }
        internal virtual Supplementals Supplementals
        {
            get
            {
                if (!m_Supplementals.DefinitionLoaded)
                {
                    // Fix for parent reload destroying current data during creation of supplementals
                    // object.  The parent property was being left marked stale
                    // because execution does not pass through "OnChildInit" for 
                    // supplementals.
                    (m_Supplementals as DataRoot).Parent = this;  // BSB 11.18.2005
                    (m_Supplementals as DataRoot).m_isParentStale = false;  // BSB 10.18.2005
                    m_Supplementals.TableName = OnBuildSuppTableName();
                    m_Supplementals.LockDataChangedFlag();
                    // ABhateja, 08.03.2007
                    // MITS 10049, assign the KeyValue using the function.
                    // This function is overridden in PiPatient.cs
                    OnSetSupplementalKeyValues();
                    m_Supplementals.UnlockDataChangedFlag();
                    m_Supplementals.Refresh();
                }

                if ((m_Supplementals as IDataModel).IsStale)
                {
                    // ABhateja, 08.03.2007
                    // MITS 10049, assign the KeyValue using the function.
                    // This function is overridden in PiPatient.cs
                    OnSetSupplementalKeyValues();
                    m_Supplementals.Refresh();
                }
                return m_Supplementals;
            }
        }
        public virtual string KeyFieldName { get; set; }
        public virtual int KeyFieldValue { get { return GetFieldInt(KeyFieldName); } set { SetField(KeyFieldName, value); } }
        internal DataFieldList Fields { get { return m_Fields; } }
        internal DataChildList Children { get { return m_Children; } }

        protected void Configure()
        {
            if (this.m_Supplementals == null) this.m_Supplementals = Context.Factory.GetDataModelObject("Supplementals", true) as Supplementals;
            m_Supplementals.Parent = this;
            this.m_Supplementals.InitObj += new InitObjEventHandler(InitObjDefaultHandler);
            this.m_Supplementals.CalculateData += new CalculateDataEventHandler(CalculateDataDefaultHandler);
            this.m_Supplementals.ValidateData += new ValidateEventHandler(ValidateDefaultHandler);
            this.m_Supplementals.BeforeSave += new BeforeSaveEventHandler(BeforeSaveDefaultHandler);
            this.m_Supplementals.AfterSave += new AfterSaveEventHandler(AfterSaveDefaultHandler);
            this.m_Supplementals.BeforeDelete += new BeforeDeleteEventHandler(BeforeDeleteDefaultHandler);

            if (InitObj == null) InitObj += new InitObjEventHandler(InitObjDefaultHandler);
            if (InitData == null) InitData += new InitDataEventHandler(InitDataDefaultHandler);
            if (CalculateData == null) CalculateData += new CalculateDataEventHandler(CalculateDataDefaultHandler);
            if (ValidateData == null) ValidateData += new ValidateEventHandler(ValidateDefaultHandler);
            if (BeforeSave == null) BeforeSave += new BeforeSaveEventHandler(BeforeSaveDefaultHandler);
            if (AfterSave == null) AfterSave += new AfterSaveEventHandler(AfterSaveDefaultHandler);
            if (BeforeDelete == null) BeforeDelete += new BeforeDeleteEventHandler(BeforeDeleteDefaultHandler);
        }

        //The "callback" point for derived object implementors to kick off 
        // the initialization script once the derived object is fully prepared.
        protected void Initialize()
        {
            this.Clear();
            this.InitObj(this, new InitObjEventArgs());
        }
        #endregion

        #region Property & Child Naming, Enumeration and Membership Tests
        public ICollection Properties { get { return m_PropertyMap.Keys; } }
        public bool HasChildProperty(string propertyName, bool ignoreCase)
        {
            if (this.m_Children.ContainsChild(propertyName, ignoreCase))
                return true;
            else //Check for fake children added only to the ProperyMap but not to the childList. BSB 12.13.2004
                return (!this.HasFieldProperty(this.PropertyNameToField(propertyName), ignoreCase) && this.HasProperty(propertyName, ignoreCase));
        }

        public bool HasProperty(string propertyName) { return m_PropertyMap.ContainsKey(propertyName); }
        public bool HasProperty(string propertyName, bool ignoreCase)
        {
            if (!ignoreCase)
                return this.HasProperty(propertyName);

            //Check Object Field Properties
            bool ret = m_PropertyMap.ContainsKey(propertyName.ToUpper());
            return ret;
        }
        public bool HasFieldProperty(string fieldName)
        {
            return this.m_Fields.ContainsField(fieldName);
        }
        public bool HasFieldProperty(string fieldName, bool ignoreCase)
        {
            bool ret = false;

            if (!ignoreCase)
                return this.HasFieldProperty(fieldName);

            //Check Object Field Properties
            //				string sFieldName = fieldName.ToUpper();  // JP 10.10.2005
            foreach (string s in m_Fields.Keys)
                if (0 == String.Compare(s, fieldName, ignoreCase))
                    return true;

            return ret;
        }

        public string PropertyNameToField(string propertyName)
        {
            string ret = m_PropertyMap[propertyName] as string;
            if (ret == null)
                ret = "";
            return ret;
        }

        public string FieldNameToProperty(string fieldName)
        {
            string s = fieldName.IndexOf('.') > -1 ? fieldName.Split('.')[1] : fieldName;
            foreach (DictionaryEntry mapping in m_PropertyMap)
            {
                if ((string)mapping.Value == s)
                {
                    return (string)mapping.Key;
                }
            }

            throw new DataModelException(String.Format(Globalization.GetString("DataObject.FieldNameToProperty.Exception.UnrecognizedField", this.Context.ClientId), s));
        }

        internal override void LockDataChangedFlag()
        {
            base.LockDataChangedFlag();
            if (m_Supplementals != null && m_Supplementals.DefinitionLoaded)
            {
                m_Supplementals.LockDataChangedFlag();
            }
        }
        internal override void UnlockDataChangedFlag()
        {
            base.UnlockDataChangedFlag();
            if (m_Supplementals != null && m_Supplementals.DefinitionLoaded)
                m_Supplementals.UnlockDataChangedFlag();
        }



        //Try to pull out a summary property name and use it to get a summary value.
        // Otherwise, just return "n/a".
        virtual public string Default
        {
            get
            {
                string sField = "n/a";
                SummaryAttribute objSummary;

                object[] obj = this.GetType().GetCustomAttributes(typeof(Claims.DataModel.SummaryAttribute), false);

                if (obj != null && obj.Length != 0)
                {
                    objSummary = obj[0] as SummaryAttribute;
                    sField = objSummary.DefaultProperty;
                }

                if (!this.HasProperty(sField, true))
                    return sField;
                else
                    return this.GetProperty(sField).ToString();
            }
        }
        #endregion

        #region XML Serialization Logic
        #region Work In Progress
        public bool PopulateObject(XmlDocument propertyStore)
        {
            return PopulateObject(propertyStore, this.GetType().Name, false);
        }
        public bool PopulateObject(XmlDocument propertyStore, bool bKeepCurrentData)
        {
            return PopulateObject(propertyStore, this.GetType().Name, bKeepCurrentData);
        }
        internal bool PopulateObject(XmlDocument propertyStore, string rootTagName)
        {
            return PopulateObject(propertyStore, rootTagName, false);

        }
        //BSB Added bKeepCurrent to allow caller to prevent record data from being refreshed from the 
        // Database.  Kind of a fringe case currently only for Claim(WC) which meddles around in the 
        // in-memory Event object, then later calls PopulateObject against the parent Event expecting
        // to keep the earlier changes.
        internal virtual bool PopulateObject(XmlDocument propertyStore, string rootTagName, bool bKeepCurrentData)
        {
            string sId = string.Empty;
            XmlReader xmlValidator = null;
            try
            {
                rootTagName = GetRootTagName(propertyStore, rootTagName);

                //b.) Document Validates?
                propertyStore = ValidateDocument(propertyStore, rootTagName, xmlValidator);

                //2.) If propertyStore represents an existing object then Navigate this object to the existing record.
                XmlElement elt;
                try { elt = propertyStore.DocumentElement.SelectSingleNode(this.FieldNameToProperty(this.KeyFieldName)) as XmlElement; }
                catch (Exception e)
                {
                    throw new XmlOperationException(String.Format(Globalization.GetString("DataModelObject.PopulateObject.Exception.KeyFieldNameMissing", this.Context.ClientId), rootTagName + "." + this.KeyFieldName), e);
                }

                if (elt != null)
                {
                    sId = elt.HasAttribute("codeid") ? elt.Attributes["codeid"].Value : elt.InnerText;
                }

                //This test works for one to many children but fails for 
                // 1:{1|0} relations since they share the same key.
                bool bAddingNew = (Conversion.ConvertStrToInteger(sId) <= 0);

                if (ShouldMoveDataObject(bKeepCurrentData, bAddingNew))//Optional 1:1 record added on the fly...
                    try { this.MoveTo(Int32.Parse(sId)); }//Test if record is in DB - if not, treat as new.
                    catch (RecordNotFoundException) { bAddingNew = true; (this as IDataModel).IsStale = false; this.DataChanged = false; }

                //3.) (if not new) Compare top level TimeStamp?
                ValidateDttmRcdLastUpd(propertyStore, bAddingNew);

                //4.) For all children object data in the propertyStore.
                //a.) IF child is SimpleList - then treat this as a scalar and handle it in the PopulateScalar function.
                //b.) IF child is Singleton - then recursively call PopulateObject with the child object data Xml sub-tree.
                //c.) IF child is DataCollection - then call PopulateObject on the collection?
                //d.) IF child is Supplementals - then call PopulateObject on the Supplementals class.
                //e.) IF child is Scalar - then apply property values to this object using PopulateScalar function.
                foreach (XmlElement item in propertyStore.SelectNodes(String.Format("/{0}/*", rootTagName)))
                {
                    PopulateDataRoot(bKeepCurrentData, item);
                } //End "For Each Property"				
                Trace.WriteLine(String.Format("Populated {0} DataChanged: {1}", rootTagName, this.DataChanged));
                return true;
            }
            finally
            {
                this.DataModelState = DataObjectState.IsReady;
            }
        }

        private void PopulateDataRoot(bool bKeepCurrentData, XmlElement item)
        {
            string sProp = item.LocalName;
            object o = sProp.Equals("Parent") || sProp.Equals("Supplementals") ? null : this.GetProperty(sProp);
            if (ShouldPopulateProperty(sProp, o))
            {
                if (!sProp.Equals("Parent")) //  MiTS 32157
                {
                    if (ShouldPopulateSupplementals(sProp)) //  MiTS 32157
                        this.Supplementals.PopulateObject(Utilities.XmlElement2XmlDoc(item), sProp);

                    if (item.HasChildNodes) //XML Does not contain information about this child
                        PopulateDataRoot(bKeepCurrentData, item, sProp, o);
                }
            }
            else
            {
                /*** Scalar Field Value ***/
                PopulateScalar(this, sProp, item);
            }
        }

        private static void PopulateDataRoot(bool bKeepCurrentData, XmlElement item, string sProp, object o)
        {
            if (o is DataObject objChild) //XML Contains UPDATE or CREATE  information for this child.
                objChild.PopulateObject(Utilities.XmlElement2XmlDoc(item), sProp, bKeepCurrentData); //Note that child creation will be handled automatically via the propery accesor.

            if (o is SupplementalObject objSuppBase && objSuppBase.TableName == item.GetAttribute("tablename")) //XML Contains UPDATE or CREATE  information for this child.
                objSuppBase.PopulateObject(Utilities.XmlElement2XmlDoc(item), sProp); //Note that child creation will be handled automatically via the propery accesor.

            if (o is DataCollection objList && item.HasChildNodes)
            {
                objList.PopulateObject(Utilities.XmlElement2XmlDoc(item), sProp, bKeepCurrentData); //Note that list creation will be handled automatically via the propery accesor.
            }
        }

        private bool ShouldPopulateProperty(string sProp, object o)
        {
            return (this.HasChildProperty(sProp, true) || sProp.Equals("Parent") || sProp.Equals("Supplementals")) && !(o is DataSimpleList);
        }

        private bool ShouldPopulateSupplementals(string sProp)
        {
            return sProp.Equals("Supplementals") && this.GetType().GetProperty("Supplementals") != null && this.Supplementals != null;
        }

        private void ValidateDttmRcdLastUpd(XmlDocument propertyStore, bool bAddingNew)
        {
            if (!bAddingNew && propertyStore.SelectSingleNode("/*/DttmRcdLastUpd") is XmlElement elt && this.GetProperty("DttmRcdLastUpd").ToString() != elt.InnerText)
                throw new DataModelException(String.Format(Globalization.GetString("DataModelObject.PopulateObject.Exception.RecordAlreadyChanged", this.Context.ClientId), this.GetType().Name + "." + this.KeyFieldName, this.KeyFieldValue));
        }

        private static bool ShouldMoveDataObject(bool bKeepCurrentData, bool bAddingNew)
        {
            return !bAddingNew && !bKeepCurrentData;
        }

        private XmlDocument ValidateDocument(XmlDocument propertyStore, string rootTagName, XmlReader xmlValidator)
        {
            try
            {
                if (propertyStore.DocumentElement.Name == "Instance") //Then this is the first time we're seeing this document, (Worth doing the validation) 
                {
                    XmlUtilityFunctions.ExtractInstanceInfo(ref propertyStore, rootTagName);
                }
            }
            catch (Exception e)
            {
                throw new XmlOperationException(String.Format(Globalization.GetString("DataModelObject.PopulateObject.Exception.SchemaValidationException", this.Context.ClientId), rootTagName), e);
            }
            finally
            {
                if (xmlValidator != null)
                    xmlValidator.Close();
                if (SerializationContext.RWLock.IsReaderLockHeld)
                    SerializationContext.RWLock.ReleaseReaderLock();
            }

            return propertyStore;
        }

        private string GetRootTagName(XmlDocument propertyStore, string rootTagName)
        {
            this.DataModelState = DataObjectState.IsPopulating;
            if (propertyStore.DocumentElement.Name != rootTagName &&
                propertyStore.SelectSingleNode(String.Format("/Instance/{0}", rootTagName)) == null)
            {
                Type objBaseType = this.GetType();
                while (objBaseType.Name != propertyStore.DocumentElement.Name &&
                    objBaseType.Name != "Object")
                    objBaseType = objBaseType.BaseType;

                if (propertyStore.DocumentElement.Name == objBaseType.Name)
                {
                    rootTagName = objBaseType.Name;
                }
                else
                    throw new XmlOperationException(String.Format(Globalization.GetString("DataModelObject.PopulateObject.Exception.RootElementMismatch", this.Context.ClientId), propertyStore.DocumentElement.Name, rootTagName));
            }

            return rootTagName;
        }

        #endregion
        private Hashtable Trim = null;
        public string SerializeObject(Hashtable TrimProperty)
        {
            SerializationContext objContext = new SerializationContext
            {
                RequestDom = new XmlDocument(),
            };
            this.Trim = TrimProperty;
            objContext.RequestDom.LoadXml(String.Format("<{0} />", this.GetType().Name));
            return SerializeObject(objContext);
        }
        public string SerializeObject()
        {
            SerializationContext objContext = new SerializationContext
            {
                RequestDom = new XmlDocument()
            };
            this.Trim = new Hashtable();
            objContext.RequestDom.LoadXml(String.Format("<{0} />", this.GetType().Name));
            return SerializeObject(objContext);
        }
        public string SerializeObject(XmlDocument dom, Hashtable TrimProperty)
        {
            SerializationContext objContext = new SerializationContext
            {
                RequestDom = dom
            };
            this.Trim = TrimProperty;
            objContext.ElementTag = this.GetType().Name;
            objContext.RequestXPath = String.Format("/{0}", objContext.ElementTag);
            return SerializeObject(objContext);
        }
        public string SerializeObject(XmlDocument dom)
        {
            SerializationContext objContext = new SerializationContext
            {
                RequestDom = dom
            };
            this.Trim = new Hashtable();
            objContext.ElementTag = this.GetType().Name;
            objContext.RequestXPath = String.Format("/{0}", objContext.ElementTag);
            return SerializeObject(objContext);
        }
        //BSB 11.14.2007 Performance Change
        // 20-30 ms Per Request spent on string concatenation here.
        // Switch to String Builder
        internal string SerializeObject(SerializationContext objContext)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder(4096);
            string sReturn = "";
            DataRoot objRoot = this;
            try
            {
                this.DataModelState = DataObjectState.IsSerializing;
                bool bEntryCall = IsEntryCall(objContext);

                if (!(objRoot is DataObject))
                {
                    return bEntryCall ? string.Format(@"<Instance>{0}</Instance>", sReturn) : sReturn;
                }

                object o = null;
                string sProp = "";
                this.MetaInfo.PropertyLock.AcquireReaderLock(-1);
                try
                {
                    DataObject objData = objRoot as DataObject;
                    foreach (DataObject.PropertyMetaInfo objPropMeta in objData.MetaInfo.SerializationSequence)
                    {
                        sProp = objPropMeta.PropertyName;// See note on TrimSerialization Implementation.
                        if (IsTrimContainsProperty(objData, sProp))
                            continue;
                        o = GetProperty(objData, sProp);
                        SerializDataObject(objContext, sb, o, sProp, objData);

                    } //End "For Each Property"
                }
                catch (Exception)
                {
                    // Don't Throw.
                }
                finally
                {
                    ReleaseReaderLock();
                }
                sReturn = String.Format("<{0}>{1}</{0}>", objContext.ElementTag, sb.ToString());
                return bEntryCall ? String.Format(@"<Instance>{0}</Instance>", sReturn) : sReturn;
            }
            finally
            {
                this.DataModelState = DataObjectState.IsReady;
            }
        }

        private void SerializDataObject(SerializationContext objContext, StringBuilder sb, object o, string sProp, DataObject objData)
        {
            if (ShouldSerializeProperty(objData, o, sProp)) // MITS 32157
            {
                if (!sProp.Equals("Parent"))
                {
                    SerializeDataObject(objContext, sb, o, sProp);
                    AppendDataCollection(objContext, sb, o, sProp);
                    SerializeSupplementalObject(objContext, sb, o, sProp);
                }
                else
                {
                    sb.Append(SerializeScalar(null, sProp, o != null ? (o as DataObject).Default : ""));
                    SerializeSupplementals(objContext, sb, objData);
                }
            }
            else
            {
                ExtendedTypeAttribute ext = GetExtendedTypeAttribute(objData.GetType(), sProp);
                sb.Append(SerializeScalar(ext, sProp, o));
            }
        }

        private static bool ShouldSerializeProperty(DataObject objData, object o, string sProp)
        {
            return (objData.HasChildProperty(sProp, true) || sProp.Equals("Parent")) && !(o is DataSimpleList);
        }

        private bool IsTrimContainsProperty(DataObject objData, string sProp)
        {
            return objData.OnTrimSerialization(sProp) || (Trim != null && Trim.ContainsKey(sProp));
        }

        private void ReleaseReaderLock()
        {
            if (this.MetaInfo.PropertyLock.IsReaderLockHeld)
            {
                this.MetaInfo.PropertyLock.ReleaseReaderLock();
            }
        }

        private object GetProperty(DataObject objData, string sProp)
        {
            object o;
            try { o = objData.GetProperty(sProp); }
            catch (Exception e)
            {
                throw new DataModelException(string.Format(Globalization.GetString("Serialization.PropertyDataException", this.Context.ClientId), sProp, objData.GetType().Name, objData.KeyFieldValue), e);
            }

            return o;
        }

        private static void SerializeSupplementalObject(SerializationContext objContext, StringBuilder sb, object o, string sProp)
        {
            if (o is SupplementalObject objSuppBase)
                sb.Append(objContext.IsRequested(sProp) ? objSuppBase.SerializeObject(objContext.CreateChild(sProp)) : "");
        }

        private static void SerializeDataObject(SerializationContext objContext, StringBuilder sb, object o, string sProp)
        {
            if (o is DataObject objChild)
            {
                sb.Append(objContext.IsRequested(sProp) ? objChild.SerializeObject(objContext.CreateChild(sProp)) : "");
            }
        }

        private void SerializeSupplementals(SerializationContext objContext, StringBuilder sb, DataObject objData)
        {
            if (objData.GetType().GetProperty("Supplementals") != null && objContext.IsRequested("Supplementals"))
            {
                sb.Append(objData.Supplementals != null ?
                    objData.Supplementals.SerializeObject(objContext.CreateChild("Supplementals")) :
                    SerializeScalar(null, "Supplementals", ""));
            }
        }

        private bool IsEntryCall(SerializationContext objContext)
        {
            bool bEntryCall = false;
            if (objContext.ElementTag == null || string.IsNullOrEmpty(objContext.ElementTag)) // MITS 32157
            {
                objContext.ElementTag = this.GetType().Name;
                if (objContext.RequestXPath == null || string.IsNullOrEmpty(objContext.RequestXPath)) // MITS 32157
                {
                    objContext.RequestXPath = objContext.ElementTag;
                    bEntryCall = true;
                }
            }

            return bEntryCall;
        }

        private static void AppendDataCollection(SerializationContext objContext, StringBuilder sb, object o, string sProp)
        {
            if (o is DataCollection objList)
            {
                sb.Append(string.Format("<{0} count=\"{1}\" committedcount=\"{2}\">", sProp, objList.Count, objList.CommittedCount));

                if (objContext.IsRequested(sProp))
                    foreach (DataObject objItem in objList)
                        sb.Append(objItem.SerializeObject(objContext.CreateChild("")));

                sb.Append(String.Format("</{0}>", sProp));
            }
        }

        //BSB 08.10.2005 To be overloaded by a data class when for whatever reason
        // the property needs to be excluded from XML representations of the 
        // in memory object.  
        // The first example of this is the Pi Derived class implementations 
        // that need to eliminate PiEntity which is always a duplicate of the
        // more specific entity linked from the derived type.  For example:
        // The physician entity "overrides" the PiEntity but the derived class
        // has both of them hanging off of it.  The derived code can ensure that 
        // the same entity is always used but it cannot "remove" the duplicated property.
        // this is confusing users and causing data integrity\overwrite problems when 
        // repopulating the objects. 
        public virtual bool OnTrimSerialization(string sProp) { return false; }

        internal virtual void CallOnSetSupplementalKeyValues()
        {
            try
            {
                (m_Supplementals as DataRoot).LockDataChangedFlag();
                OnSetSupplementalKeyValues();//implmented by Derived classes.
            }
            finally
            {
                (m_Supplementals as DataRoot).UnlockDataChangedFlag();
            }
        }
        internal virtual void OnSetSupplementalKeyValues() { m_Supplementals.KeyValue = KeyFieldValue; }

        public ExtendedTypeAttribute GetExtendedTypeAttribute(Type t, string s)
        {
            ExtendedTypeAttribute ext = null;
            PropertyInfo prop = null;

            m_PropertyInfoMapLock.AcquireReaderLock(-1);
            try
            {
                string sClass = this.Context.ClientId + "." + this.Context.RMDatabase.DataSourceName + "." + t.Name;
                prop = (PropertyInfo)m_PropertyInfoMap[sClass.ToUpper() + "." + s.ToUpper()];
            }
            finally
            {
                m_PropertyInfoMapLock.ReleaseReaderLock();
            }
            try
            {
                //srajindersin MITS 32606 dt:05/14/2013
                if (prop.GetCustomAttributes(typeof(ExtendedTypeAttribute), false).Length > 0)
                {
                    ext = prop.GetCustomAttributes(typeof(ExtendedTypeAttribute), false)[0] as ExtendedTypeAttribute;
                }
            }
            catch (IndexOutOfRangeException)
            {
                // Don't throw exception in case of failure.
            }
            return ext;
        }

        #endregion

        //Add all object Fields into the Field Collection from our Field List.
        private protected virtual void InitFields(string[,] sFields)
        {
            if (this.MetaInfo.PropertyLock.IsReaderLockHeld)
            {
                this.MetaInfo.PropertyLock.UpgradeToWriterLock(-1);
            }
            else
            {
                this.MetaInfo.PropertyLock.AcquireWriterLock(-1);
            }
            try
            {
                bool bMetaInfoPrepared = this.MetaInfo.IsFieldsPrepared;
                PropertyMetaInfo objPropInfo;

                for (int i = 0; i < sFields.GetLength(0); i++)
                {
                    if (ObjPreviousObjectList.ContainsKey(sFields[i, 1]))
                    {
                        ObjPreviousObjectList[sFields[i, 1]] = sFields[i, 0];
                    }
                    else
                    {
                        ObjPreviousObjectList.Add(sFields[i, 1], sFields[i, 0]);
                    }
                    this.m_Fields[sFields[i, 1]] = "";
                    this.m_PropertyMap[sFields[i, 0]] = sFields[i, 1];
                    if (!bMetaInfoPrepared)
                    {
                        //Create a PropertyMetaInfo Object.
                        objPropInfo = new PropertyMetaInfo(sFields[i, 0], true);
                        if (!this.MetaInfo.PropertyMetaInfoMap.ContainsKey(sFields[i, 0]))
                        {
                            //Add it to the Sequence.
                            this.MetaInfo.SerializationSequence.Add(objPropInfo);
                            //Add it to the Map.
                            this.MetaInfo.PropertyMetaInfoMap.Add(sFields[i, 0], objPropInfo);
                        }
                    }
                }
                InitParent();
                this.MetaInfo.IsFieldsPrepared = true;
            }
            finally
            {
                if (this.MetaInfo.PropertyLock.IsWriterLockHeld)
                {
                    this.MetaInfo.PropertyLock.ReleaseWriterLock();
                }
            }
        }
        // If appropriate - add Parent to mappings.
        // Note: This is also used as an anchor point for Serializing Supps if present.
        // Therefore there is an assumption that "Parent" will always be the last 
        // child or field serialized (followed by Supps.)
        protected virtual void InitParent()
        {
            this.MetaInfo.PropertyLock.AcquireWriterLock(-1);
            try
            {

                bool bMetaInfoPrepared = this.MetaInfo.IsFullyPrepared;
                PropertyMetaInfo objPropInfo;

                this.m_PropertyMap["Parent"] = "PARENT";
                if (!bMetaInfoPrepared && !MetaInfo.PropertyMetaInfoMap.Contains("Parent"))
                {
                    objPropInfo = new PropertyMetaInfo("Parent", true);
                    this.MetaInfo.SerializationSequence.Add(objPropInfo);
                    this.MetaInfo.PropertyMetaInfoMap.Add("Parent", objPropInfo);
                }
            }
            finally { this.MetaInfo.PropertyLock.ReleaseWriterLock(); }
        }
        // If appropriate - add a Logical Child to mappings.
        // Note: This "child" is not a db representation - it's only an "in memory" short-cut.
        protected virtual void InitLogicalChild(string sProp)
        {
            this.MetaInfo.PropertyLock.AcquireWriterLock(-1);
            try
            {

                bool bMetaInfoPrepared = this.MetaInfo.IsFullyPrepared;
                PropertyMetaInfo objPropInfo;

                this.m_PropertyMap[sProp] = sProp.ToUpper();
                if (!bMetaInfoPrepared && !MetaInfo.PropertyMetaInfoMap.Contains(sProp))
                {
                    objPropInfo = new PropertyMetaInfo(sProp, false);
                    this.MetaInfo.SerializationSequence.Add(objPropInfo);
                    this.MetaInfo.PropertyMetaInfoMap.Add(sProp, objPropInfo);
                }
            }
            finally { this.MetaInfo.PropertyLock.ReleaseWriterLock(); }
        }
        //Add all child objects into the Field Collection from our Field List.
        private protected virtual void InitChildren(string[,] sChildren)
        {
            this.MetaInfo.PropertyLock.AcquireWriterLock(-1);
            try
            {

                bool bMetaInfoPrepared = this.MetaInfo.IsChildrenPrepared;
                PropertyMetaInfo objPropInfo;

                //Add all object Children into the Children collection from our "sChildren" list.
                for (int i = 0; i < sChildren.GetLength(0); i++)
                {
                    CallOnChildInit(sChildren[i, 0], sChildren[i, 1]);
                    this.m_PropertyMap[sChildren[i, 0]] = sChildren[i, 0].ToUpper();
                    if (!bMetaInfoPrepared)
                    {
                        //Create a PropertyMetaInfo Object.
                        objPropInfo = new PropertyMetaInfo(sChildren[i, 0], false);
                        if (!this.MetaInfo.PropertyMetaInfoMap.ContainsKey(sChildren[i, 0]))
                        {
                            //Add it to the Sequence.
                            this.MetaInfo.SerializationSequence.Add(objPropInfo);
                            //Add it to the Map.
                            this.MetaInfo.PropertyMetaInfoMap.Add(sChildren[i, 0], objPropInfo);
                        }
                    }
                }
                InitParent();
                this.MetaInfo.IsChildrenPrepared = true;
            }
            finally { this.MetaInfo.PropertyLock.ReleaseWriterLock(); }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                base.Dispose(disposing);
            }
        }

        #region Draft Implementation complete
        override public bool AnyDataChanged
        {
            get
            {
                if (this.DataChanged)
                    return true;

                if (m_Supplementals.DataChanged)
                    return true;

                //Check all object Children from the Children collection.
                object[] arr = this.m_Children.GetKeyArray();
                for (int i = 0; i < arr.Length; i++)
                    if ((this.m_Children[(string)arr[i]] as IDataModel).AnyDataChanged)
                        return true;
                return false;
            }
        }

        virtual public bool IsNew
        {
            get { return (m_isNew || this.KeyFieldValue <= 0); }
        }
        protected void MoveAndLoad(int moveDirection)
        {
            DbReader rdr = null;
            string sSQL = "";
            int lNewID = 0;

            try
            {
                switch (moveDirection)
                {
                    case MOVE_FIRST:
                        sSQL = String.Format("SELECT MIN({0}) FROM {1} WHERE {2}>0", this.KeyFieldName, this.m_sTableName, this.KeyFieldName);
                        break;
                    case MOVE_LAST:
                        sSQL = String.Format("SELECT MAX({0}) FROM {1}", this.KeyFieldName, this.m_sTableName);
                        break;
                    case MOVE_NEXT:
                        sSQL = String.Format("SELECT MIN({0}) FROM {1} WHERE {2}>{3}", this.KeyFieldName, this.m_sTableName, this.KeyFieldName, GetFieldInt(KeyFieldName));
                        break;
                    case MOVE_PREVIOUS:
                        if (GetFieldInt(KeyFieldName) == 0)
                            sSQL = String.Format("SELECT MIN({0}) FROM {1} WHERE {2}>{3}", this.KeyFieldName, this.m_sTableName, this.KeyFieldName, GetFieldInt(KeyFieldName));
                        else
                            sSQL = String.Format("SELECT MAX({0}) FROM {1} WHERE {2}<{3}", this.KeyFieldName, this.m_sTableName, this.KeyFieldName, GetFieldInt(KeyFieldName));
                        break;
                }

                //Apply Filter Clause
                sSQL = OnApplyFilterClauseSQL(sSQL);

                ///Fetch the RowId
                try { rdr = base.Context.DbConnLookup.ExecuteReader(sSQL); }
                catch (Exception e) { throw new DataModelException(String.Format("DataModel could not fetch the next row id to load using the following SQL\n\n {0}\n\nCheck the Filter clause.", sSQL), e); }
                if (rdr.Read())
                    lNewID = rdr.GetInt(0);
                rdr.Close();
                rdr = null;

                //Only if New Unique ID is not 0 and New Unique ID different than old one
                if (lNewID != 0 && (lNewID != GetFieldInt(KeyFieldName) || (this as IDataModel).IsStale))
                {
                    this.Clear();
                    m_Fields[KeyFieldName] = lNewID;
                    LoadData();
                }
                else
                {
                    //MITS 12028 working on a new record and call Init custom script
                    if (this.FiringScriptFlag != 0)
                    {
                        this.InitializeScriptData();
                    }
                }
            }
            catch (Exception e)
            {
                throw new RMAppException(Globalization.GetString("DataModelObject.MoveAndLoad.Exception", this.Context.ClientId), e);
            }
            finally
            {
                if (rdr != null)
                    rdr.Close();
            }
        }
        // Allow Derived classes to hook in and add further specialized "default" values here.
        // Primary Example is: PiEmployee (or other specialized Pi types) where the PiTypeCode
        // should be defaulted to something meaningfull.  Occurs AFTER the default 
        // clear implementation which at this time will always be run.
        internal virtual object OnGetPropertyDefaultValue(string propName) { return null; }

        //The "interception" point for object implementors to handle
        //modifying SQL statement for delete.
        internal virtual string OnBuildDeleteSQL()
        {
            return String.Format("DELETE FROM {0} WHERE {1}={2}", this.m_sTableName, this.KeyFieldName, GetFieldInt(KeyFieldName).ToString());
        }
        //The "interception" point for object implementors to handle
        // inclusion\exclusion of supplementals for delete.
        internal virtual bool OnSuppDelete()
        {
            return true;
        }
        //The "interception" point for object implementors to handle
        //modifying the default supp table name.
        internal virtual string OnBuildSuppTableName() { return this.Table + "_SUPP"; }

        //The "interception" point for object implementors to handle
        //modifying SQL statment for navigation.
        internal virtual string OnApplyFilterClauseSQL(string CurrentSQL)
        {
            string sSQL = CurrentSQL;
            if (m_sFilterClause != "")
                if (sSQL.IndexOf(" WHERE ") > -1)
                    sSQL += " AND (" + m_sFilterClause + ")";
                else
                    sSQL += " WHERE " + m_sFilterClause;
            return sSQL;
        }

        //These methods are the "interception" point for object implementors to handle
        // custom requirements of each child object during the associated "event" processing.
        internal virtual void OnChildInit(string childName, string childType)
        {
            IDataModel obj = Context.Factory.GetDataModelObject(childType, true);
            obj.Parent = this;

            (obj as DataRoot).m_isParentStale = false;  // JP 10.10.2005

            //BSB Hack to set stale flag properly for child records of a "new" object.
            obj.IsStale = false;
            this.m_Children[childName] = obj;

        }
        internal virtual void CallOnChildInit(string childName, string childType)
        {
            OnChildInit(childName, childType);//implmented by Derived classes.
                                              //BSB 12.14.2005 Fix for DataChanged flipped by child initialization routines that 
                                              // may trigger the DataChanged flag.  Example: Entity where TableId is set and 
                                              // entity type is then locked. (Previously caused infinite save loop\stack overflow on 
                                              // Physician and Medstaff)
            (this.m_Children[childName] as IDataModel).DataChanged = false;
        }
        internal virtual void OnChildLoad(string childName, IDataModel childValue)
        {
            childValue.IsStale = true;
        }

        /// <summary>
        /// Used as a spot to ensure that DataChangedFlag gets locked before the child object 
        /// linkages are updated.  Ensures that the simple act of setting linkages does not cause an 
        /// otherwise blank record to wind up looking "changed" and hence add a blank row to 
        /// the database.
        /// </summary>
        /// <param name="childName"></param>
        /// <param name="childValue"></param>
        internal virtual void CallOnChildPreSave(string childName, IDataModel childValue)
        {
            try
            {
                (childValue as DataRoot).LockDataChangedFlag();
                OnChildPreSave(childName, childValue);//implmented by Derived classes.
            }
            finally
            {
                (childValue as DataRoot).UnlockDataChangedFlag();
            }
        }
        /// <summary>
        /// Called during save before the top level class saves it's fields.
        /// </summary>
        /// <param name="childName"></param>
        /// <param name="childValue"></param>
        internal virtual void OnChildPreSave(string childName, IDataModel childValue)
        {
            //implmented by Derived classes.
        }

        /// <summary>
        /// Used as a spot to ensure that DataChangedFlag gets locked before the child object 
        /// linkages are updated.  Ensures that the simple act of setting linkages does not cause an 
        /// otherwise blank record to wind up looking "changed" and hence add a blank row to 
        /// the database.
        /// </summary>
        /// <param name="childName"></param>
        /// <param name="childValue"></param>
        internal virtual void CallOnChildPostSave(string childName, IDataModel childValue, bool isNew)
        {
            try
            {
                (childValue as DataRoot).LockDataChangedFlag();
                OnChildPostSave(childName, childValue, isNew);//implmented by Derived classes.
            }
            finally
            {
                (childValue as DataRoot).UnlockDataChangedFlag();
            }
        }
        /// <summary>
        /// Called during save after the top level class saves it's fields.
        /// </summary>
        /// <param name="childName"></param>
        /// <param name="childValue"></param>
        internal virtual void OnChildPostSave(string childName, IDataModel childValue, bool isNew)
        {
            if (childValue.DataChanged && childValue is IPersistence)
                (childValue as IPersistence).Save();
            //Re-implemented by Derived classes when special behavior is desired..

        }
        /// <summary>
        /// Used as a spot to ensure that DataChangedFlag gets locked before the child object 
        /// linkages are updated.  Ensures that the simple act of setting linkages does not cause an 
        /// otherwise blank record to wind up looking "changed" and hence add a blank row to 
        /// the database.
        /// </summary>
        /// <param name="childName"></param>
        /// <param name="childValue"></param>
        internal virtual void CallOnChildItemAdded(string childName, IDataModel childValue)
        {
            try
            {
                (childValue as DataRoot).LockDataChangedFlag();
                OnChildItemAdded(childName, childValue);//implmented by Derived classes.
            }
            finally
            {
                (childValue as DataRoot).UnlockDataChangedFlag();
            }
        }
        internal virtual void OnChildItemAdded(string childName, IDataModel itemValue)
        {
            //Re-implemented by Derived classes when special behavior is desired..
            itemValue.Parent = this;
            // Fix for parent reload destroying current data during save of 
            // collection member.  The parent property was being left marked stale
            // because execution does not pass through "OnChildInit" for 
            // child list items.
            (itemValue as DataRoot).m_isParentStale = false;  // BSB 10.18.2005

        }
        internal virtual void OnChildDelete(string childName, IDataModel childValue)
        {
            //Re-implemented by Derived classes when special behavior is desired..
            IPersistence pIPer = childValue as IPersistence;
            if (pIPer == null && !(childValue is DataSimpleList))
                return;

            //Be sure to refresh so that child is not stale and cause delete to be skipped.)
            if (pIPer != null && childValue.IsStale)
            {
                this.GetProperty(childName);
            }
            if (childValue is DataSimpleList)
            {
                //BSB Must use property accessor in order to get any parent info applied properly on the child/list.
                this.GetProperty(childName);
                (childValue as DataSimpleList).DeleteSimpleList();
                return;
            }
            pIPer?.Delete();
        }

        protected virtual void LoadData()
        {
            LoadData(null);
        }

        public void AddProperty(ExpandoObject expando, string propertyName, object propertyValue)
        {
            // ExpandoObject supports IDictionary so we can extend it like this
            var expandoDict = expando as IDictionary<string, object>;
            if (expandoDict.ContainsKey(propertyName))
                expandoDict[propertyName] = propertyValue;
            else
                expandoDict.Add(propertyName, propertyValue);
        }
        //May be called by DataCollection Class during load in order to "bunch up" the read queries for 
        // loading a collection if desired.
        internal virtual void LoadData(DbReader objReader)
        {
            Claims.Db.DbReader rdr = objReader;
            bool bNoRecordFound = false;
            Type objectType = this.GetType();
            rdr = GetReader(rdr, objReader);
            if (objReader == null && !rdr.Read())
            {
                CloseReaders(objReader, rdr);
                bNoRecordFound = true;
                if (this.SkipRecordNotFoundError)
                {
                    rdr = null;
                    this.SkipRecordNotFoundError = false;
                }
                else
                    throw new RecordNotFoundException(String.Format(Globalization.GetString("DataObject.LoadData.Exception.RecordNotFound", this.Context.ClientId), this.GetType().Name, this.m_sTableName, this.KeyFieldName, this.KeyFieldValue));
            }

            try
            {
                LoadProperties(rdr, objectType);
                object[] arr = this.m_Children.GetKeyArray();
                OnLoadChild(arr);
                CloseReaders(objReader, rdr);

                if (!m_Supplementals.DefinitionLoaded)
                    m_Supplementals.TableName = OnBuildSuppTableName();

                (m_Supplementals as IDataModel).IsStale = true;
                (m_Supplementals as DataRoot).m_isParentStale = false;
                OnSetSupplementalKeyValues();
                m_Supplementals.DataChanged = false;
                if (this.Locked)    // JP 10.10.2005
                {
                    m_isParentStale = false;
                    DataObject objParent = (this.m_Parent as DataObject);
                    if (objParent != null && objParent.IsNew)
                        this.m_Parent = null; //Trash it 
                }
                else
                {
                    m_isParentStale = true;
                }

                if (!bNoRecordFound)
                {
                    m_isNew = false;
                }

                (this as IDataModel).IsStale = false;
            }
            catch (Exception e)
            {
                throw HandleLoadDataException(e);
            }
            finally
            {
                if (objReader == null && rdr != null)
                {
                    rdr.Close();
                    rdr.Dispose();
                }
            }
        }

        private void LoadProperties(DbReader rdr, Type objectType)
        {
            object[] arr = this.m_Fields.GetKeyArray();
            if (rdr != null)
            {
                for (int i = 0; i < arr.Length; i++)
                {
                    this.m_Fields[(string)arr[i]] = rdr.GetValue((string)arr[i]);
                    if ((this.ObjPreviousObjectList != null && (this.ObjPreviousObjectList.Count > 0) && (this.ObjPreviousObjectList.ContainsKey((string)arr[i]))))//check arraylist
                    {
                        PropertyInfo targetProperty = objectType.GetProperty(this.ObjPreviousObjectList[(string)arr[i]]);
                        if (targetProperty != null)
                        {
                            AddProperty(PreviousObjectState as ExpandoObject, this.ObjPreviousObjectList[(string)arr[i]], targetProperty.GetValue(this, null));
                        }
                    }
                }
            }
        }

        private DbReader GetReader(DbReader rdr, DbReader objReader)
        {
            try
            {
                if (rdr == null)
                {
                    this.m_sSQL = string.Concat("SELECT "
                        , this.m_Fields.ToString()
                        , " FROM "
                        , this.m_sTableName
                        , " WHERE "
                        , this.KeyFieldName
                        , "="
                        , GetFieldInt(KeyFieldName).ToString());
                    if (base.Context.DbConnLookup.State == ConnectionState.Closed)
                        base.Context.DbConnLookup.Open();
                    rdr = base.Context.DbConnLookup.ExecuteReader(this.m_sSQL);
                }
            }
            catch (Exception e)
            {
                CloseReaders(objReader, rdr);
                throw HandleLoadDataException(e);
            }
            return rdr;
        }

        private void OnLoadChild(object[] arr)
        {
            for (int i = 0; i < arr.Length; i++)
                OnChildLoad((string)arr[i], this.m_Children[(string)arr[i]] as IDataModel);
        }

        private void CloseReaders(DbReader objReader, DbReader rdr)
        {
            if (objReader == null && rdr != null) //If passed in a reader, leave it for the caller to manage.
                rdr.Close();
        }

        private System.Exception HandleLoadDataException(Exception e)
        {
            System.Diagnostics.Trace.WriteLine("Exception caught in LoadData: " + e.Message);

            //Not A Riskmaster Specific Error yet.
            if (e.GetType().FullName.IndexOf("Riskmaster.") <= 0)
                return new DataModelException(String.Format(Globalization.GetString("DataObject.LoadData.Exception", this.Context.ClientId), this.Table, e.Message), e);
            else
                return e;
        }
        public virtual void MoveFirst()
        {
            EnforceLock(Assembly.GetCallingAssembly().FullName == Assembly.GetExecutingAssembly().FullName);
            MoveAndLoad(MOVE_FIRST);
        }
        public virtual void MoveLast()
        {
            EnforceLock(Assembly.GetCallingAssembly().FullName == Assembly.GetExecutingAssembly().FullName);
            MoveAndLoad(MOVE_LAST);
        }
        public virtual void MoveNext()
        {
            EnforceLock(Assembly.GetCallingAssembly().FullName == Assembly.GetExecutingAssembly().FullName);
            MoveAndLoad(MOVE_NEXT);
        }
        public virtual void MovePrevious()
        {
            EnforceLock(Assembly.GetCallingAssembly().FullName == Assembly.GetExecutingAssembly().FullName);
            MoveAndLoad(MOVE_PREVIOUS);
        }

        public virtual void MoveTo(params int[] keyValue)
        {
            try
            {
                EnforceLock((Assembly.GetCallingAssembly().FullName == Assembly.GetExecutingAssembly().FullName) || CacheCommonFunctions.CheckCallingStack("Claims.Common"));
                if (keyValue.Length == 0)
                    throw new DataModelException(String.Format(Globalization.GetString("DataObject.MoveTo.Exception.MissingKeyValue", this.Context.ClientId), this.FieldNameToProperty(this.KeyFieldName)));

                //BSB 03.01.2006 Hack to fix unintentional dependency on zero key value DB records.
                //Make this routine behave the same way as "move and load".
                // See property accessor changes and CreateableMoveTo() for related changes.
                if (keyValue[0] > 0)
                {
                    Clear();
                    m_Fields[KeyFieldName] = keyValue[0];
                    LoadData();
                }
            }
            catch (RecordNotFoundException e)
            {
                throw this.Table.ToUpper() switch
                {
                    // handled specifically to entity table if entity has been deleted jira RMA-18636
                    "ENTITY" => new RecordNotFoundException(String.Format(Globalization.GetString("DataObject.MoveTo.Exception.EntityNotFound", this.Context.ClientId), e.Message)),
                    _ => new RecordNotFoundException(String.Format(Globalization.GetString("DataObject.MoveTo.Exception.RecordNotFound", this.Context.ClientId), this.GetType().Name, this.m_sTableName, this.KeyFieldName, this.KeyFieldValue)),
                };
            }
            catch (Exception e)
            {
                throw new DataModelException(String.Format(Globalization.GetString("DataModel.MoveTo.Exception", this.Context.ClientId), this.Table, keyValue) + e.Message, e);
            }
        }

        internal virtual DataObject CreatableMoveChildTo(string sChildName, DataObject objChild, int keyValue)
        {
            bool bCreate = true;
            if (keyValue > 0)
            {
                try
                {
                    objChild.MoveTo(keyValue);
                    bCreate = false;
                }
                catch (RecordNotFoundException)
                {
                    // Don't throw exception in case of failure.
                }
            }

            // 12.27.2005 BSB Allow for creation of new record on the fly.
            if (bCreate)
            {
                CallOnChildInit(sChildName, objChild.GetType().Name);
                objChild = m_Children[sChildName] as DataObject;
            }
            return objChild;
        }

        string INavigation.Filter
        {
            get { return this.m_sFilterClause; }
            set
            {
                EnforceLock(Assembly.GetCallingAssembly().FullName == Assembly.GetExecutingAssembly().FullName);
                m_sFilterClause = value;
            }
        }

        public bool BUseLegacyComments { get; set; } = false;
        public dynamic PreviousObjectState { get; set; } = new ExpandoObject();
        public Dictionary<string, string> ObjPreviousObjectList { get; set; } = new Dictionary<string, string>();
        public string SysUXFormIdName { get; set; } = string.Empty;

        static object GetCLRTypeDefault(string sTypeName)
        {
            object ret = null;
            string trimmedTypeName = sTypeName.Replace("System.", "");
            switch (trimmedTypeName)
            {
                case "Int16":
                case "Int32":
                    return 0;
                case "Single":
                case "Double":
                    return 0.0;
                case "Decimal":
                    return 0.0;
                case "Boolean":
                    return false;
            }
            return ret;
        }

        // JP 10.06.2005 *START*  Function to get numeric properties from a class. Will cache results statically since this operation is expensive and gets called a lot by the DataObject.Clear function.
        private Hashtable GetPropertyDefaults()
        {
            string sClassName = this.Context.ClientId + "." + this.Context.RMDatabase.DataSourceName + "." + this.GetType().Name;
            LockCookie cookie = new LockCookie();
            bool bDownGradeOnly = false;
            Hashtable h = new Hashtable();
            try
            {
                // Build and cache defaults 1st time through
                PropertyInfo[] props = this.GetType().GetProperties(BindingFlags.Instance | BindingFlags.GetProperty | BindingFlags.Public);
                if (m_PropertyInfoMapLock.IsReaderLockHeld)
                {
                    cookie = m_PropertyInfoMapLock.UpgradeToWriterLock(-1);
                    bDownGradeOnly = true;
                }
                else
                    m_PropertyInfoMapLock.AcquireWriterLock(-1);

                for (int i = 0; i < props.Length; i++)
                {
                    // Cache numeric default values for properties

                    //BSB Specialty Case - Allow Derived class to supply 
                    // a the default value to be cached. Example: PiTypeCode
                    object obj = OnGetPropertyDefaultValue(props[i].Name);
                    if (obj != null)
                        h[this.PropertyNameToField(props[i].Name)] = obj;
                    else
                        switch (props[i].PropertyType.Name)
                        {
                            case "Int16":
                            case "Int32":
                                h[this.PropertyNameToField(props[i].Name)] = 0;
                                break;
                            case "Single":
                            case "Double":
                                h[this.PropertyNameToField(props[i].Name)] = 0.0;
                                break;
                            case "Boolean":
                                h[this.PropertyNameToField(props[i].Name)] = false;
                                break;
                        }

                    // Cache property info objects
                    m_PropertyInfoMap[sClassName + "." + props[i].Name] = props[i];
                }
            }
            finally
            {
                // Ensure that the lock is released.
                if (bDownGradeOnly)
                    m_PropertyInfoMapLock.DowngradeFromWriterLock(ref cookie);
                else
                    m_PropertyInfoMapLock.ReleaseWriterLock();
            }

            // Return hashtable
            return h;
        }

        /// <summary>
        /// Simplistic implementation clears all standard Field data from the object.
        /// </summary>
        ///<remarks>Not previously standard but common enough to include here.</remarks>
        protected virtual void Clear()
        {
            this.m_Fields.Clear();
            this.m_Children.Clear(this.IsNew);


            //Set Numeric and Boolean fields to their defaults 
            //Don't save nulls on new DB record for these fields.

            //List out the current property return types.
            if (m_Fields.Keys.Count > 0)  // JP 10.06.2005   Don't bother with any of this if m_Fields is not initialized yet (.Clear is called sometimes before m_Fields has been populated).
            {
                //For each property default the value according to return type.
                object[] arr = this.m_Fields.GetKeyArray();
                this.MetaInfo.PropertyLock.AcquireReaderLock(-1);
                try
                {
                    Hashtable h = MetaInfo.LazyLoadedPropertyDefaultsMap(this); //GetPropertyDefaults(this.GetType().Name);  // JP 10.06.2005   Get hash table with numeric defaults for this class.

                    for (int i = 0; i < arr.Length; i++)
                    {
                        if (h.ContainsKey((string)arr[i]))
                            this.m_Fields[(string)arr[i]] = h[(string)arr[i]];
                    }
                }
                finally { this.MetaInfo.PropertyLock.ReleaseReaderLock(); }
            }
        }

        #endregion
        public string Dump()
        {
            NestedDumpLevel++;
            string s = "";
            string sIndent = "";
            for (int i = 1; i < NestedDumpLevel; i++)
                sIndent = $"{sIndent}\t";

            foreach (DictionaryEntry mapping in m_PropertyMap)
                if (m_Fields.ContainsField((string)mapping.Value))
                    s = $"{s}{sIndent}{(string)mapping.Key}={GetField((string)mapping.Value)}\n";
                else if (m_Children[(string)mapping.Value] is IDataModel)
                    s = $"{s}{sIndent}{(string)mapping.Key}=\n{m_Children[(string)mapping.Value] as IDataModel}\n";
                else if (m_Children[(string)mapping.Value] == null)
                    s = $"{s}{sIndent}{(string)mapping.Value} -  was null.";
                else
                    s = $"{s}{sIndent}{(string)mapping.Value} -  {m_Children[(string)mapping.Value].GetType().Name}";
            NestedDumpLevel--;
            return s;
        }
        public bool Validate() { return this.ValidateData(this, new ValidateEventArgs()); }

        /// <summary>
        /// Put the Comments/HTMLComments in the SysExData if the values are set in the InitCClaim script
        /// or if Legacy_Comments is true
        /// </summary>
        /// <param name="oPropertyStore">Serialized XML for claim object</param>
        /// <param name="RecordId">Record Id associated with the comments</param>
        public virtual void GetCommentsXml(ref XmlDocument oSysExData, int RecordId)
        {
            if (oSysExData == null)
                return;

            if (BUseLegacyComments || RecordId <= 0)
            {
                XmlNode objComments = oSysExData.SelectSingleNode("/SysExData/Comments");
                Object oProperty = this.GetProperty("Comments");
                if (oProperty != null)
                {
                    string sComments = oProperty.ToString();    //this.Comments
                    if (objComments == null)
                    {
                        objComments = oSysExData.CreateElement("Comments");
                        objComments.AppendChild(oSysExData.CreateCDataSection(sComments));
                        oSysExData.DocumentElement.AppendChild(objComments);
                    }
                    else
                        objComments.InnerText = sComments;
                }

                XmlNode objHTMLComments = oSysExData.SelectSingleNode("/SysExData/HTMLComments");
                oProperty = this.GetProperty("HTMLComments");
                if (oProperty != null)
                {
                    string sHTMLComments = oProperty.ToString();    //this.HTMLComments
                    if (objHTMLComments == null)
                    {
                        objHTMLComments = oSysExData.CreateElement("HTMLComments");
                        objHTMLComments.AppendChild(oSysExData.CreateCDataSection(sHTMLComments));
                        oSysExData.DocumentElement.AppendChild(objHTMLComments);
                    }
                    else
                        objHTMLComments.InnerText = sHTMLComments;
                }
            }
        }


        /// <summary>
        /// Set the Comments/HTMLComments based on the value in the SysExData
        /// or if Legacy_Comments is true
        /// </summary>
        /// <param name="oPropertyStore">Serialized XML for claim object</param>
        /// <param name="RecordId">Record Id associated with the comments</param>
        public virtual void UpdateObjectComments(XmlDocument oSysExData, int RecordId)
        {
            if (oSysExData == null)
                return;

            if (BUseLegacyComments || RecordId <= 0)
            {
                XmlNode objNode = oSysExData.SelectSingleNode("/SysExData/Comments");
                if (objNode != null)
                {
                    this.SetProperty("Comments", objNode.InnerText);
                }

                objNode = oSysExData.SelectSingleNode("/SysExData/HTMLComments");
                if (objNode != null)
                {
                    this.SetProperty("HTMLComments", objNode.InnerText);
                }
            }
        }


        //Nima; MITS 20168
#pragma warning disable S3776 // Cognitive Complexity of methods should not be too high
        private void AutoAssignAdjuster()
#pragma warning restore S3776 // Cognitive Complexity of methods should not be too high
        {
            int autoAssignFlag = 0;
            bool prioritizeAdjusters = false;
            Event objEvent = null;
            ClaimAdjuster objAdjuster = null;
            Claims.Db.DbReader objReader = null;
            StringBuilder strSql = new StringBuilder();
            StringBuilder strSkipSql = new StringBuilder();
            StringBuilder sSql = new StringBuilder();
            StringBuilder sSelSql = new StringBuilder();
            Dictionary<string, object> sqlParameter = new Dictionary<string, object>();
            List<AdjList> adjlist = new List<AdjList>();
            bool bIsOracle = false;
            int adjEId = 0;
            int SWI = 0;
            long lastDTTM = 0;
            int defultAdjEId = default;
            int autoAssignId = default;
            string adjListId = default;

            prioritizeAdjusters = this.Context.InternalSettings.SysSettings.PrioritizeAdjusters;
            if (!((IDataModel)((Claim)this).AdjusterList).IsStale)
            {
                using (objReader = DbFactory.GetDbReader(this.Context.DbConn.ConnectionString, "SELECT STR_PARM_VALUE FROM PARMS_NAME_VALUE WHERE PARM_NAME='ADJ_AUTOASSIGN_FLAG'"))
                {
                    if (objReader != null && objReader.Read())
                    {
                        autoAssignFlag = Conversion.ConvertObjToInt(objReader[0], this.Context.ClientId);
                    }
                }

                if (autoAssignFlag > 0)
                {
                    this.LoadParent();
                    objEvent = (Event)this.Parent;

                    bIsOracle = DbFactory.IsOracleDatabase(this.Context.DbConn.ConnectionString);

                    strSql.Append(string.Format("SELECT {0}, {1}, {2}, {3}, {4}"
                        , "AUTO_ASSIGN_ID" //0
                        , "ADJ_EID" //1
                        , "FORCE_WORK_ITEMS" //2
                        , "SKIP_WORK_ITEMS" //3
                        , "DTTM_LAST_ASSIGNED") //4
                    );

                    if (autoAssignFlag == 2) //auto assign based on Work Items
                    {
                        strSql = !bIsOracle
                            ? strSql.Append(",(SELECT COUNT(CAJ.CLAIM_ID) FROM CLAIM_ADJUSTER CAJ  INNER JOIN CLAIM CLM ON CAJ.CLAIM_ID = CLM.CLAIM_ID  INNER JOIN CODES  CDS ON CLM.CLAIM_STATUS_CODE = CDS.CODE_ID  INNER JOIN EVENT  EVT ON CLM.EVENT_ID = EVT.EVENT_ID  WHERE CDS.SHORT_CODE <> 'C' AND CAJ.ADJUSTER_EID = ADJ.ADJ_EID  AND (ADJ.DEPT_EIDS IS NULL OR ADJ.DEPT_EIDS = '' OR (CHARINDEX(CONVERT(varchar,EVT.DEPT_EID), ADJ.DEPT_EIDS) > 0))  AND (ADJ.LOB_CODES IS NULL OR ADJ.LOB_CODES = '' OR (CHARINDEX(CONVERT(varchar,CLM.LINE_OF_BUS_CODE), ADJ.LOB_CODES) > 0))  AND (ADJ.CLAIM_TYPE_CODES IS NULL OR ADJ.CLAIM_TYPE_CODES='' OR (CHARINDEX(convert(varchar,CLM.CLAIM_TYPE_CODE) , ADJ.CLAIM_TYPE_CODES) > 0))  AND (ADJ.JURISDICTION_CODES IS NULL OR ADJ.JURISDICTION_CODES = '' OR (CHARINDEX(convert(varchar ,CLM.FILING_STATE_ID) , ADJ.JURISDICTION_CODES) > 0)) ) CLAIM_COUNTER ")
                            : strSql.Append(",(SELECT COUNT(CAJ.CLAIM_ID) FROM CLAIM_ADJUSTER CAJ INNER JOIN CLAIM CLM ON CAJ.CLAIM_ID = CLM.CLAIM_ID INNER JOIN CODES  CDS ON CLM.CLAIM_STATUS_CODE = CDS.CODE_ID INNER JOIN EVENT  EVT ON CLM.EVENT_ID = EVT.EVENT_ID WHERE CDS.SHORT_CODE <> 'C' AND CAJ.ADJUSTER_EID = ADJ.ADJ_EID AND (Trim(ADJ.DEPT_EIDS) IS NULL OR (INSTR(ADJ.DEPT_EIDS,EVT.DEPT_EID)>0)) AND (TRIM(ADJ.LOB_CODES) IS NULL OR (INSTR(ADJ.LOB_CODES,CLM.LINE_OF_BUS_CODE)>0)) AND (TRIM(ADJ.CLAIM_TYPE_CODES) IS NULL OR (INSTR(ADJ.CLAIM_TYPE_CODES,CLM.CLAIM_TYPE_CODE)>0)) AND (TRIM(ADJ.JURISDICTION_CODES) IS NULL OR (INSTR(ADJ.JURISDICTION_CODES,CLM.FILING_STATE_ID)>0)) ) CLAIM_COUNTER ");
                    }
                    strSql.Append(string.Format(" FROM {0} WHERE  {1} AND {2} AND  {3} AND   {4} AND {5} NOT IN"
                        , "AUTO_ASSIGN_ADJ ADJ" //0
                        , Utilities.GetMultiCodeFieldWhereClauseSearchForAnyItem("LOB_CODES", ((Claim)this).LineOfBusCode.ToString(), bIsOracle) //2
                        , Utilities.GetMultiCodeFieldWhereClauseSearchForAnyItem("DEPT_EIDS", objEvent.DeptEid.ToString(), bIsOracle) //4
                        , Utilities.GetMultiCodeFieldWhereClauseSearchForAnyItem("CLAIM_TYPE_CODES", ((Claim)this).ClaimTypeCode.ToString(), bIsOracle) //6
                           , Utilities.GetMultiCodeFieldWhereClauseSearchForAnyItem("JURISDICTION_CODES", ((Claim)this).FilingStateId.ToString(), bIsOracle) //8  //Added by Amitosh for MITS 26355 
                        , "ADJ_EID") //9
                    );
                    //skhare7 MITS 28499
                    strSql.Append(string.Format(" (SELECT {0} FROM {1} WHERE {2} >= {3} AND {2} <= {4}) ORDER BY {5} DESC"
                        , "DISTINCT ENTITY_ID" //0
                        , "ENTITY_NON_AVL" //1
                        , Conversion.ToDbDateTime(Conversion.GetOverRideDate(this.Context.ClientId, this.Context.Configuration, this.Context.ConnectionStrings)) //2
                        , "ENTITY_NON_AVL_START" //3
                        , "ENTITY_NON_AVL_END" //4
                        , "FORCE_WORK_ITEMS") //5
                    );

                    switch (autoAssignFlag) //auto assign based on Work Items
                    {
                        case 2:
                            strSql.Append(", CLAIM_COUNTER ASC, DTTM_LAST_ASSIGNED ASC");
                            break;
                        default:
                            strSql.Append(", DTTM_LAST_ASSIGNED ASC");
                            break;
                    }
                    using (objReader = DbFactory.GetDbReader(this.Context.DbConn.ConnectionString, strSql.ToString()))
                    {
                        while (objReader != null && objReader.Read())
                        {
                            AdjList list = new AdjList();
                            if (prioritizeAdjusters && (((Claim)this).LineOfBusCode == 243 || ((Claim)this).LineOfBusCode == 844))
                            {
                                list.AutoAssignId = Conversion.ConvertObjToInt(objReader[0], this.Context.ClientId);
                                list.AdjusterId = Conversion.ConvertObjToInt(objReader[1], this.Context.ClientId);
                                defultAdjEId = (defultAdjEId == 0) ? Conversion.ConvertObjToInt(objReader[1], this.Context.ClientId) : defultAdjEId;
                                adjListId = string.IsNullOrEmpty(adjListId) ? Conversion.ConvertObjToInt(objReader[1], this.Context.ClientId).ToString() : (string.Join(",", adjListId, (Conversion.ConvertObjToInt(objReader[1], this.Context.ClientId).ToString())));
                                SWI = 1;
                            }
                            else
                            {
                                if (Conversion.ConvertObjToInt(objReader[3], this.Context.ClientId) > 0)
                                {
                                    if (strSkipSql.Length == 0)
                                    {
                                        adjEId = Conversion.ConvertObjToInt(objReader[1], this.Context.ClientId);
                                        SWI = Conversion.ConvertObjToInt(objReader[3], this.Context.ClientId);
                                        lastDTTM = Conversion.ConvertObjToInt64(objReader[4], this.Context.ClientId);

                                        strSkipSql.Append(string.Format(" WHERE {0} = {1}"
                                            , "AUTO_ASSIGN_ID" //0
                                            , Conversion.ConvertObjToInt(objReader[0], this.Context.ClientId)) //1
                                        );
                                    }
                                    else
                                    {
                                        if (Conversion.ConvertObjToInt(objReader[3], this.Context.ClientId) < SWI)
                                        {
                                            adjEId = Conversion.ConvertObjToInt(objReader[1], this.Context.ClientId);
                                            SWI = Conversion.ConvertObjToInt(objReader[3], this.Context.ClientId);
                                            lastDTTM = Conversion.ConvertObjToInt64(objReader[4], this.Context.ClientId);
                                        }
                                        else if (Conversion.ConvertObjToInt(objReader[3], this.Context.ClientId) == SWI && Conversion.ConvertObjToInt64(objReader[4], this.Context.ClientId) < lastDTTM)
                                        {
                                            adjEId = Conversion.ConvertObjToInt(objReader[1], this.Context.ClientId);
                                            lastDTTM = Conversion.ConvertObjToInt64(objReader[4], this.Context.ClientId);
                                        }
                                        strSkipSql.Append(string.Format(" OR {0} = {1}"
                                            , "AUTO_ASSIGN_ID" //0
                                            , Conversion.ConvertObjToInt(objReader[0], this.Context.ClientId)) //1
                                        );
                                    }
                                }
                                else
                                {
                                    if (Conversion.ConvertObjToInt(objReader[2], this.Context.ClientId) > 0)
                                    {
                                        //update AUTO_ASSIGN_ADJ table and decrease FORCE_WORK_ITEMS by 1
                                        if (strSql.Length > 0)
                                        {
                                            strSql.Remove(0, strSql.Length);
                                        }
                                        strSql.Append(string.Format("UPDATE {0} SET {1} = {1} - 1 WHERE {2} = {3}"
                                            , "AUTO_ASSIGN_ADJ" //0
                                            , "FORCE_WORK_ITEMS" //1
                                            , "AUTO_ASSIGN_ID" //2
                                            , Conversion.ConvertObjToInt(objReader[0], this.Context.ClientId)) //3
                                        );
                                        this.Context.DbConn.ExecuteNonQuery(strSql.ToString());
                                    }
                                    adjEId = Conversion.ConvertObjToInt(objReader[1], this.Context.ClientId);
                                    SWI = 1;
                                    break;
                                }
                            }

                            adjlist.Add(list);
                        }
                        if (prioritizeAdjusters && (((Claim)this).LineOfBusCode == 243 || ((Claim)this).LineOfBusCode == 844))
                        {
                            int claimantEId = ((Claim)this).PrimaryClaimant.ClaimantEid;
                            if (claimantEId != 0)
                            {
                                if (!bIsOracle)
                                {
                                    sSql.Append(string.Format("SELECT CA.ADJUSTER_EID FROM CLAIM C INNER JOIN CLAIMANT CL ON CL.CLAIM_ID = C.CLAIM_ID INNER JOIN CLAIM_ADJUSTER CA ON CA.CLAIM_ID=C.CLAIM_ID AND CA.CURRENT_ADJ_FLAG = -1 WHERE CL.CLAIMANT_EID = {0} AND C.DTTM_RCD_LAST_UPD > REPLACE(CONVERT(VARCHAR, DATEADD(YEAR,-2,GETDATE()),112),'/','') + REPLACE(CONVERT(VARCHAR, DATEADD(YEAR,-2,GETDATE()),108),':','') ORDER BY C.DTTM_RCD_LAST_UPD DESC", "~claimantEId~"));
                                    sqlParameter.Add("claimantEId", claimantEId);
                                }
                                else
                                {
                                    sSql.Append("SELECT CA.ADJUSTER_EID FROM CLAIM C INNER JOIN CLAIMANT CL ON CL.CLAIM_ID = C.CLAIM_ID INNER JOIN CLAIM_ADJUSTER CA ON CA.CLAIM_ID = C.CLAIM_ID AND CA.CURRENT_ADJ_FLAG = -1 WHERE CL.CLAIMANT_EID = ~claimantEId~ AND C.DTTM_RCD_LAST_UPD > add_months(sysdate, -24) ORDER BY C.DTTM_RCD_LAST_UPD DESC");
                                    sqlParameter.Add("claimantEId", claimantEId);
                                }
                                using (objReader = DbFactory.ExecuteReader(this.Context.DbConn.ConnectionString, sSql.ToString(), sqlParameter))
                                {
                                    while (objReader != null && objReader.Read())
                                    {
                                        int tempAdjusterId = adjListId.Contains(Conversion.ConvertObjToInt(objReader[0], this.Context.ClientId).ToString()) ? Conversion.ConvertObjToInt(objReader[0], this.Context.ClientId) : adjEId;
                                        adjEId = string.IsNullOrEmpty(adjListId) ? adjEId : tempAdjusterId;
                                        if (adjEId != 0)
                                        {
                                            break;
                                        }
                                    }
                                }
                            }
                            if (adjEId == 0)
                            {
                                adjEId = defultAdjEId;
                            }
                            autoAssignId = ((adjlist.Find(x => x.AdjusterId == adjEId)) != null) ? (adjlist.Find(x => x.AdjusterId == adjEId).AutoAssignId) : autoAssignId;
                            sSelSql.Append(string.Format("SELECT AUTO_ASSIGN_ID,SKIP_WORK_ITEMS,FORCE_WORK_ITEMS,DTTM_LAST_ASSIGNED FROM AUTO_ASSIGN_ADJ WHERE ADJ_EID = {0} AND AUTO_ASSIGN_ID = {1}", "~adjEId~", "~autoAssignId~"));
                            sqlParameter.Add("adjEId", adjEId);
                            sqlParameter.Add("autoAssignId", autoAssignId);
                            using (objReader = DbFactory.ExecuteReader(this.Context.DbConn.ConnectionString, sSelSql.ToString(), sqlParameter))
                            {
                                if (objReader != null && objReader.Read())
                                {
                                    if (Conversion.ConvertObjToInt(objReader[1], this.Context.ClientId) > 0)
                                    {
                                        if (strSkipSql.Length == 0)
                                        {
                                            SWI = Conversion.ConvertObjToInt(objReader[1], this.Context.ClientId);

                                            strSkipSql.Append(string.Format(" WHERE {0} = {1}"
                                                , "AUTO_ASSIGN_ID" //0
                                                , Conversion.ConvertObjToInt(objReader[0], this.Context.ClientId)) //1
                                            );
                                        }
                                    }
                                    else if (Conversion.ConvertObjToInt(objReader[2], this.Context.ClientId) > 0)
                                    {
                                        if (strSql.Length > 0)
                                        {
                                            strSql.Remove(0, strSql.Length);
                                        }
                                        strSql.Append(string.Format("UPDATE {0} SET {1} = {1} - 1 WHERE {2} = {3}"
                                            , "AUTO_ASSIGN_ADJ" //0
                                            , "FORCE_WORK_ITEMS" //1
                                            , "AUTO_ASSIGN_ID" //2
                                            , Conversion.ConvertObjToInt(objReader[0], this.Context.ClientId)) //3
                                        );
                                        this.Context.DbConn.ExecuteNonQuery(strSql.ToString());
                                    }
                                }
                            }
                        }
                        if (adjEId != 0)
                        {
                            objAdjuster = (ClaimAdjuster)this.Context.Factory.GetDataModelObject("ClaimAdjuster", false);
                            objAdjuster.ClaimId = ((Claim)this).ClaimId;
                            objAdjuster.AdjusterEid = adjEId;
                            objAdjuster.AutoAssignFlag = true;
                            if (this.Context.InternalSettings.SysSettings.UseAdjusterTrackingHistory)
                            {
                                int codeId = Context.LocalCache.GetCodeId("ACT", "ADJUSTER_STATUS");
                                objAdjuster.AdjusterStatusCode = codeId;
                                objAdjuster.StatusComment = Globalization.GetString("AdjusterChangeDesc.AutoAssignAdj", this.Context.ClientId, this.Context.RMUser.objUser.NlsCode.ToString());
                            }
                            ((Claim)this).AdjusterList.Add(objAdjuster);
                        }
                        if (strSkipSql.Length > 0)
                        {

                            strSkipSql.Insert(0, string.Format("UPDATE {0} SET {1} = {1} - {2}, {3} = {4}"
                                , "AUTO_ASSIGN_ADJ" //0
                                , "SKIP_WORK_ITEMS" //1
                                , SWI //2
                                , "DTTM_LAST_ASSIGNED" //3
                                , Conversion.ToDbDateTime(DateTime.Now)) //4
                            );
                            this.Context.DbConn.ExecuteNonQuery(strSkipSql.ToString());
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Gets the type of the extended.
        /// </summary>
        /// <param name="extendedType">Type of the extended.</param>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="tableName">Name of the table.</param>
        /// <returns></returns>
        internal Codes GetExtendedType(RMExtType extendedType, string fieldName, string tableName)
        {
            Codes returnObject = default;
            switch (extendedType)
            {
                case RMExtType.Code:
                    {
                        returnObject = this.GetCodeType(fieldName, tableName);
                        break;
                    }
                case RMExtType.CustomHierarcy:
                case RMExtType.OrgH:
                    {
                        returnObject = this.GetOrghType(fieldName, tableName);
                        break;
                    }
            }

            return returnObject;
        }

        /// <summary>
        /// Gets the type of the orgh.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="tableName">Name of the table.</param>
        /// <returns></returns>
        private Codes GetOrghType(string fieldName, string tableName)
        {
            Codes codeType = new Codes();
            int? codeId = this.m_Fields[fieldName] as int?;

            if (codeId is null)
            {
                codeType.Id = 0;
                return codeType;
            }

            string shortCode = string.Empty;
            string codeDesc = string.Empty;
            codeType.Id = Conversion.ConvertObjToInt(codeId.Value, this.Context.ClientId);
            this.Context.LocalCache.GetOrgInfo(codeId.Value, ref shortCode, ref codeDesc);
            codeType.ShortCode = shortCode;
            codeType.Desc = codeDesc;
            codeType.CodeTable = tableName;
            return codeType;
        }

        /// <summary>
        /// Gets the type of the code.
        /// </summary>
        /// <param name="fieldName">Name of the field.</param>
        /// <param name="tableName">Name of the table.</param>
        /// <returns></returns>
        public Codes GetCodeType(string fieldName, string tableName)
        {
            Codes codeType = new Codes();
            int? codeId = this.m_Fields[fieldName] as int?;

            if (codeId == null)
            {
                codeType.Id = 0;
                return codeType;
            }

            string shortCode = string.Empty;
            string codeDesc = string.Empty;
            codeType.Id = Conversion.ConvertObjToInt(codeId.Value, this.Context.ClientId);
            this.Context.LocalCache.GetCodeInfo(codeId.Value, ref shortCode, ref codeDesc, 1033);
            codeType.ShortCode = shortCode;
            codeType.Desc = codeDesc;
            codeType.CodeTable = tableName;
            return codeType;
        }
    }

    internal class SerializationContext
    {
        public static readonly ReaderWriterLock RWLock = new ReaderWriterLock();  // BSB 12.19.2005   Lock to protect static XmlSchema.
        public string RequestXPath; //XPath string for the current location in the objRequestDom.
        public XmlDocument RequestDom; //XML Document explicitly tagged for all requested children.
        public string ElementTag; //XML Element Tag name to use instead of defaulting to the object type.

        /// <summary>
        /// Gets an empty string for the XML Namespace information 
        /// </summary>
        public static string XML_NAMESPACE
        {
            get
            {
                return string.Empty;
            }//get
        }//property: XML_NAMESPACE

        //Prepare a new Context for a Recursive call.
        //1.) Fix the RequestXPath for the child context.
        //2.) Apply a new elementTag
        //3.) Copy the remaining info from the parent Context. (this)
        public SerializationContext CreateChild(string elementTag)
        {
            SerializationContext objTmpContext = new SerializationContext
            {
                RequestDom = this.RequestDom,
                RequestXPath = this.RequestXPath + "/" + elementTag,
                ElementTag = elementTag,
            };
            return objTmpContext;
        }
        internal bool IsRequested(string sProp)
        {
            return (this.RequestDom.SelectSingleNode(this.RequestXPath + "/" + sProp) != null);
        }
    }
}