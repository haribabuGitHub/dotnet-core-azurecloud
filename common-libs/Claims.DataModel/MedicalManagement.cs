using Claims.Common;
using System;
using System.Linq;

namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for MedicalManagement.cs.
    /// </summary>
    //Created by rgulati9:  EHC Enhancement, RMA-62899
    [Claims.DataModel.Summary("OHM_EMP_DRUG_ENCOUNTERS", "OHM_ENC_ROW_ID")]
    public class MedicalManagement : DataObject
    {
        #region Database Field List
        private readonly string[,] sFields = {
                                        {"MedicalManagementRowId","OHM_ENC_ROW_ID"},
                                       {"EmpEid","EMP_EID"},
                                       {"PiRowId","PI_ROW_ID"},
                                       {"ClaimId","CLAIM_ID"},
                                       {"EncDate","ENC_DATE"},
                                       {"EncTimeinTime","ENC_TIMEIN_TIME"},
                                       {"EncTypeCode","ENC_TYPE_CODE"},
                                       {"EncTabTypeCode","ENC_TAB_TYPE_CODE"},
                                       {"EncWorkrelFlag","ENC_WORKREL_FLAG"},
                                       {"EncClinicCode","ENC_CLINIC_CODE"},
                                       {"EncExamCode","ENC_EXAM_CODE"},
                                       {"EncTreatCode","ENC_TREAT_CODE"},
                                       {"EncWorkcompFlag","ENC_WORKCOMP_FLAG"},
                                       {"EventId","EVENT_ID"},
                                       {"EncNotesMemo","ENC_NOTES_MEMO"},
                                       {"EncNotesMemo_HTMLComments","ENC_NOTES_MEMO_HTMLCOMMENTS"},
                                       {"EncCxrDate","ENC_CXR_DATE"},
                                       {"AppointRowId","APPOINT_ROW_ID"},
                                       {"DttmRcdAdded", "DTTM_RCD_ADDED"},
                                       {"AddedByUser", "ADDED_BY_USER"},
                                       {"DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"},
                                       {"UpdatedByUser", "UPDATED_BY_USER"},
                                       {"DeleteFlag","DELETE_FLAG"},
                                       {"SendFormMail","SEND_FORM_MAIL" }
                                    };
        public int MedicalManagementRowId { get { return GetFieldInt("OHM_ENC_ROW_ID"); } set { SetField("OHM_ENC_ROW_ID", value); } }


        public bool SendFormMail { get { return GetFieldBool("SEND_FORM_MAIL"); } set { SetField("SEND_FORM_MAIL", value); } }


        public int EmpEid { get { return GetFieldInt("EMP_EID"); } set { SetField("EMP_EID", value); } }

        public int PiRowId { get { return GetFieldInt("PI_ROW_ID"); } set { SetField("PI_ROW_ID", value); } }


        public int ClaimId { get { return GetFieldInt("CLAIM_ID"); } set { SetField("CLAIM_ID", value); } }


        public string EncDate { get { return GetFieldString("ENC_DATE"); } set { SetField("ENC_DATE", Conversion.GetDate(value)); } }


        public string EncTimeinTime { get { return GetFieldString("ENC_TIMEIN_TIME"); } set { SetField("ENC_TIMEIN_TIME", Conversion.GetTime(value)); } }


        [ExtendedType(RMExtType.Code, "ENCOUNTER TYPE")]
        public int EncTypeCode { get { return GetFieldInt("ENC_TYPE_CODE"); } set { SetField("ENC_TYPE_CODE", value); } }



        [ExtendedType(RMExtType.Code, "EHC_TAB_TYPE")]
        public int EncTabTypeCode { get { return GetFieldInt("ENC_TAB_TYPE_CODE"); } set { SetField("ENC_TAB_TYPE_CODE", value); } }


        public bool EncWorkrelFlag { get { return GetFieldBool("ENC_WORKREL_FLAG"); } set { SetField("ENC_WORKREL_FLAG", value); } }


        [ExtendedType(RMExtType.Code, "EXAMINER COMPANY/CLINIC")]
        public int EncClinicCode { get { return GetFieldInt("ENC_CLINIC_CODE"); } set { SetField("ENC_CLINIC_CODE", value); } }


        [ExtendedType(RMExtType.Code, "ENCOUNTER EXAMINER")]
        public int EncExamCode { get { return GetFieldInt("ENC_EXAM_CODE"); } set { SetField("ENC_EXAM_CODE", value); } }


        [ExtendedType(RMExtType.Code, "CLINIC TREATMENT")]
        public int EncTreatCode { get { return GetFieldInt("ENC_TREAT_CODE"); } set { SetField("ENC_TREAT_CODE", value); } }



        public bool EncWorkcompFlag { get { return GetFieldBool("ENC_WORKCOMP_FLAG"); } set { SetField("ENC_WORKCOMP_FLAG", value); } }


        public int EventId { get { return GetFieldInt("EVENT_ID"); } set { SetField("EVENT_ID", value); } }


        public string EncNotesMemo { get { return GetFieldString("ENC_NOTES_MEMO"); } set { SetField("ENC_NOTES_MEMO", value); } }


        public string EncNotesMemo_HTMLComments { get { return GetFieldString("ENC_NOTES_MEMO_HTMLCOMMENTS"); } set { SetField("ENC_NOTES_MEMO_HTMLCOMMENTS", value); } }


        public string EncCxrDate { get { return GetFieldString("ENC_CXR_DATE"); } set { SetField("ENC_CXR_DATE", Conversion.GetDate(value)); } }


        public int AppointRowId { get { return GetFieldInt("APPOINT_ROW_ID"); } set { SetField("APPOINT_ROW_ID", value); } }


        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }


        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }


        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }


        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }


        public bool DeleteFlag { get { return GetFieldBool("DELETE_FLAG"); } set { SetField("DELETE_FLAG", value); } }

        #endregion

        private readonly string[,] sChildren = {
                                                        {"PulmonyFunctions","PulmonyFunctions"},
                                                        {"HearingConservation","HearingConservation"},
                                                        {"MedicalManagementXForm", "MedicalManagementXForm" },
                                                        {"MedicalManagementXWDSForm", "MedicalManagementXWDSForm" },
                                                        {"DrugTesting","DrugTesting" },
                                                        {"Alcohol","Alcohol"},
                                                        {"Vaccination","Vaccination" },
                                                        {"Tuberculosis","Tuberculosis" },
                                                        {"VaccinationCompliance", "VaccinationCompliance"}, //erathore : RMA-64273
                                                        {"HepatitisB", "HepatitisB" },  //dkumar328:RMA-62903 
                                                        {"TitersInformationList", "TitersInformationList" },//dkumar328:RMA-65304
														{"VaccinationList", "VaccinationList" }


                                         };

        internal MedicalManagement(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }

        override internal void OnChildPostSave(string childName, IDataModel childValue, bool isNew)
        {
            switch (childName)
            {
                case "PulmonyFunctions":
                    SavePulmonyFunctions(childValue);
                    break;
                case "HearingConservation":
                    SaveHearingConservation(childValue);
                    break;
                case "MedicalManagementXForm":
                    SaveMedicalManagementXForm(childValue);
                    break;
                case "MedicalManagementXWDSForm":
                    SaveMedicalManagementXWDSForm(childValue);
                    break;
                case "DrugTesting":
                    SaveDrugTesting(childValue);
                    break;
                case "Vaccination":
                    SaveVaccination(childValue);
                    break;
                case "Alcohol":
                    SaveAlcohol(childValue);
                    break;
                case "Tuberculosis":
                    if (childValue.DataChanged)
                    {
                        (childValue as Tuberculosis).EmpEid = this.EmpEid;
                        (childValue as Tuberculosis).MedicalManagementRowId = this.MedicalManagementRowId;
                    }
                       (childValue as IPersistence).Save();
                    break;
                case "VaccinationCompliance":
                    if (childValue.DataChanged)
                    {
                        (childValue as VaccinationCompliance).EmpEid = this.EmpEid;
                    }
                       (childValue as IPersistence).Save();
                    break;
                case "VaccinationList":  //erathore : Boosters List 
                    foreach (Vaccination itemValue in (childValue as DataCollection))
                    {
                        itemValue.EmpEid = this.EmpEid;
                        itemValue.MedicalManagementRowId = this.MedicalManagementRowId;
                    }
                    break;
                case "HepatitisB":  //dkumar328:RMA-62903 
                    if (childValue.DataChanged)
                    {
                        (childValue as HepatitisB).EmpEid = this.EmpEid;
                        (childValue as HepatitisB).MedicalManagementRowId = this.MedicalManagementRowId;
                    }
                       (childValue as IPersistence).Save();
                    break;

                case "TitersInformationList":  //dkumar328:RMA-65304
                    foreach (Titers itemValue in (childValue as DataCollection))
                    {
                        itemValue.EmpEid = this.EmpEid;
                        itemValue.MedicalManagementRowId = this.MedicalManagementRowId;
                    }
                    break;
            }
            base.OnChildPostSave(childName, childValue, isNew);
        }

        private void SaveAlcohol(IDataModel childValue)
        {
            if (childValue.DataChanged)
            {
                (childValue as Alcohol).EmpEid = this.EmpEid;
                (childValue as Alcohol).MedicalManagementRowId = this.MedicalManagementRowId;
            }
                               (childValue as IPersistence).Save();
        }

        private void SaveVaccination(IDataModel childValue)
        {
            if (childValue.DataChanged)
            {
                (childValue as Vaccination).EmpEid = this.EmpEid;
                (childValue as Vaccination).MedicalManagementRowId = this.MedicalManagementRowId;
            }
                               (childValue as IPersistence).Save();
        }

        private void SaveDrugTesting(IDataModel childValue)
        {
            if (childValue.DataChanged)
            {
                (childValue as DrugTesting).EmpEid = this.EmpEid;
                (childValue as DrugTesting).MedicalManagementRowId = this.MedicalManagementRowId;
            }
                               (childValue as IPersistence).Save();
        }

        private void SaveMedicalManagementXWDSForm(IDataModel childValue)
        {
            if (childValue.DataChanged)
            {
                (childValue as MedicalManagementXWdsForm).EmpEid = this.EmpEid;
                (childValue as MedicalManagementXWdsForm).MedicalManagementRowId = this.MedicalManagementRowId;
            }
                               (childValue as IPersistence).Save();
        }

        private void SaveMedicalManagementXForm(IDataModel childValue)
        {
            if (childValue.DataChanged || (childValue as MedicalManagementXForm).MedicalManagementMedicationList.DataChanged)
            {
                (childValue as MedicalManagementXForm).EmpEid = this.EmpEid;
                (childValue as MedicalManagementXForm).MedicalManagementRowId = this.MedicalManagementRowId;
            }
                               (childValue as IPersistence).Save();
        }

        private void SaveHearingConservation(IDataModel childValue)
        {
            if (childValue.DataChanged)
            {
                (childValue as HearingConservation).EmpEid = this.EmpEid;
                (childValue as HearingConservation).MedicalManagementRowId = this.MedicalManagementRowId;
            }
                               (childValue as IPersistence).Save();
        }

        private void SavePulmonyFunctions(IDataModel childValue)
        {
            if (childValue.DataChanged)
            {
                (childValue as PulmonyFunctions).EmpEid = this.EmpEid;
                (childValue as PulmonyFunctions).MedicalManagementRowId = this.MedicalManagementRowId;
            }
                               (childValue as IPersistence).Save();
        }

        public PulmonyFunctions PulmonyFunctions
        {
            get
            {
                PulmonyFunctions objItem = base.m_Children["PulmonyFunctions"] as PulmonyFunctions;
                if ((objItem as IDataModel).IsStale)
                {
                    string sql = string.Format("SELECT {0} FROM {1} WHERE {2} = {3} ", objItem.KeyFieldName, objItem.Table, this.KeyFieldName, this.MedicalManagementRowId); //ADD THIS
                    int iChildKeyvalue = Context.DbConnLookup.ExecuteInt(sql); //ADD THIS
                    objItem = this.CreatableMoveChildTo("PulmonyFunctions", (objItem as DataObject), iChildKeyvalue) as PulmonyFunctions;
                }

                return objItem;
            }

        }

        public HearingConservation HearingConservation
        {
            get
            {
                HearingConservation objItem = base.m_Children["HearingConservation"] as HearingConservation;
                if ((objItem as IDataModel).IsStale)
                {
                    string sql = string.Format("SELECT {0} FROM {1} WHERE {2} = {3} ", objItem.KeyFieldName, objItem.Table, this.KeyFieldName, this.MedicalManagementRowId); //ADD THIS
                    int iChildKeyvalue = Context.DbConnLookup.ExecuteInt(sql); //ADD THIS
                    objItem = this.CreatableMoveChildTo("HearingConservation", (objItem as DataObject), iChildKeyvalue) as HearingConservation; // Replace this.MedicalManagementRowId with iChildKeyvalue
                }
                return objItem;
            }
        }


        public MedicalManagementXForm MedicalManagementXForm
        {
            get
            {
                MedicalManagementXForm objItem = base.m_Children["MedicalManagementXForm"] as MedicalManagementXForm;

                if ((objItem as IDataModel).IsStale)
                {
                    string sql = string.Format("SELECT {0} FROM {1} WHERE {2} = {3} AND DELETE_FLAG = 0", objItem.KeyFieldName, objItem.Table, this.KeyFieldName, this.MedicalManagementRowId);
                    int iChildKeyvalue = Context.DbConnLookup.ExecuteInt(sql);

                    objItem = this.CreatableMoveChildTo("MedicalManagementXForm", (objItem as DataObject), iChildKeyvalue) as MedicalManagementXForm;
                }


                return objItem;
            }
        }

        public MedicalManagementXWdsForm MedicalManagementXWDSForm
        {
            get
            {
                MedicalManagementXWdsForm objItem = base.m_Children["MedicalManagementXWDSForm"] as MedicalManagementXWdsForm;

                if ((objItem as IDataModel).IsStale)
                {
                    string sql = string.Format("SELECT {0} FROM {1} WHERE {2} = {3} AND DELETE_FLAG = 0", objItem.KeyFieldName, objItem.Table, this.KeyFieldName, this.MedicalManagementRowId);
                    int iChildKeyvalue = Context.DbConnLookup.ExecuteInt(sql);

                    objItem = this.CreatableMoveChildTo("MedicalManagementXWDSForm", (objItem as DataObject), iChildKeyvalue) as MedicalManagementXWdsForm;
                }

                return objItem;
            }
        }

        public DrugTesting DrugTesting
        {
            get
            {
                DrugTesting objItem = base.m_Children["DrugTesting"] as DrugTesting;
                if ((objItem as IDataModel).IsStale)
                ////objItem = this.CreatableMoveChildTo("DrugTesting", (objItem as DataObject), this.MedicalManagementRowId) as DrugTesting;

                {
                    string sql = string.Format("SELECT {0} FROM {1} WHERE {2} = {3} ", objItem.KeyFieldName, objItem.Table, this.KeyFieldName, this.MedicalManagementRowId); //ADD THIS
                    int iChildKeyvalue = Context.DbConnLookup.ExecuteInt(sql); //ADD THIS
                    objItem = this.CreatableMoveChildTo("DrugTesting", (objItem as DataObject), iChildKeyvalue) as DrugTesting; // Replace this.MedicalManagementRowId with iChildKeyvalue
                }

                return objItem;

            }
        }

        public Alcohol Alcohol
        {

            get
            {
                Alcohol objItem = base.m_Children["Alcohol"] as Alcohol;
                if ((objItem as IDataModel).IsStale)
                {
                    string sql = string.Format("SELECT {0} FROM {1} WHERE {2} = {3} ", objItem.KeyFieldName, objItem.Table, this.KeyFieldName, this.MedicalManagementRowId); //ADD THIS
                    int iChildKeyvalue = Context.DbConnLookup.ExecuteInt(sql); //ADD THIS
                    objItem = this.CreatableMoveChildTo("Alcohol", (objItem as DataObject), iChildKeyvalue) as Alcohol; // Replace this.MedicalManagementRowId with iChildKeyvalue
                }
                return objItem;
            }

        }


        //dkumar328 RMA-62903 
        public Vaccination Vaccination
        {
            get
            {
                Vaccination objItem = base.m_Children["Vaccination"] as Vaccination;
                if ((objItem as IDataModel).IsStale)

                {
                    string sql = string.Format("SELECT {0} FROM {1} WHERE {2} = {3} ", objItem.KeyFieldName, objItem.Table, this.KeyFieldName, this.MedicalManagementRowId); //ADD THIS
                    int iChildKeyvalue = Context.DbConnLookup.ExecuteInt(sql); //ADD THIS
                    objItem = this.CreatableMoveChildTo("Vaccination", (objItem as DataObject), iChildKeyvalue) as Vaccination; // Replace 
                }

                return objItem;

            }
        }

        public Tuberculosis Tuberculosis
        {
            get
            {
                Tuberculosis objItem = base.m_Children["Tuberculosis"] as Tuberculosis;
                if ((objItem as IDataModel).IsStale)
                ////objItem = this.CreatableMoveChildTo("Tuberculosis", (objItem as DataObject), this.MedicalManagementRowId) as Tuberculosis;

                {
                    string sql = string.Format("SELECT {0} FROM {1} WHERE {2} = {3} ", objItem.KeyFieldName, objItem.Table, this.KeyFieldName, this.MedicalManagementRowId); //ADD THIS
                    int iChildKeyvalue = Context.DbConnLookup.ExecuteInt(sql); //ADD THIS
                    objItem = this.CreatableMoveChildTo("Tuberculosis", (objItem as DataObject), iChildKeyvalue) as Tuberculosis; // Replace this.MedicalManagementRowId with iChildKeyvalue
                }

                return objItem;

            }
        }

        //erathore : RMA-64273, Start
        public VaccinationCompliance VaccinationCompliance
        {
            get
            {
                VaccinationCompliance objItem = base.m_Children["VaccinationCompliance"] as VaccinationCompliance;
                if ((objItem as IDataModel).IsStale)
                {
                    string sql = string.Format("SELECT {0} FROM {1} WHERE {2} = {3} ", objItem.KeyFieldName, objItem.Table, this.KeyFieldName, this.MedicalManagementRowId);
                    int iChildKeyvalue = Context.DbConnLookup.ExecuteInt(sql);
                    objItem = this.CreatableMoveChildTo("VaccinationCompliance", (objItem as DataObject), iChildKeyvalue) as VaccinationCompliance;
                }
                return objItem;
            }
        }

        //dkumar328:RMA-62903 
        internal override void OnChildItemAdded(string childName, IDataModel itemValue)
        {
            switch (childName)
            {
                case "TitersInformationList"://dkumar328:RMA-65304
                    itemValue.Parent = this;
                    (itemValue as Titers).TiterRowId = this.MedicalManagementRowId;
                    break;
                case "VaccinationList":
                    itemValue.Parent = this;
                    (itemValue as Vaccination).VaccineRowId = this.MedicalManagementRowId;
                    break;
            }
        }

        //dkumar328:RMA-62903 
        public HepatitisB HepatitisB
        {
            get
            {
                HepatitisB objItem = base.m_Children["HepatitisB"] as HepatitisB;
                if ((objItem as IDataModel).IsStale)

                {
                    string sql = string.Format("SELECT {0} FROM {1} WHERE {2} = {3} ", objItem.KeyFieldName, objItem.Table, this.KeyFieldName, this.MedicalManagementRowId); //ADD THIS
                    int iChildKeyvalue = Context.DbConnLookup.ExecuteInt(sql); //ADD THIS
                    objItem = this.CreatableMoveChildTo("HepatitisB", (objItem as DataObject), iChildKeyvalue) as HepatitisB; // Replace this.MedicalManagementRowId with iChildKeyvalue
                }

                return objItem;

            }
        }

        //dkumar328:RMA-62903 
        //dkumar328:RMA-65304
        public TitersInformationList TitersInformationList
        {
            get
            {
                TitersInformationList objList = base.m_Children["TitersInformationList"] as TitersInformationList;
                if (!base.IsNew && (objList as IDataModel).IsStale)


                    objList.SQLFilter = String.Format("{0}={1} ", "OHM_ENC_ROW_ID", this.KeyFieldValue);

                return objList;
            }
        }

        //erathore : RMA-Boosters List, Start
        public VaccinationList VaccinationList
        {
            get
            {
                VaccinationList objList = base.m_Children["VaccinationList"] as VaccinationList;
                if (!base.IsNew && (objList as IDataModel).IsStale)


                    objList.SQLFilter = String.Format("{0}={1} ", "OHM_ENC_ROW_ID", this.KeyFieldValue);

                return objList;
            }
        }
        //erathore : RMA-Boosters List, End
        //erathore : RMA-64273, End

        public MedicalManagement CreateClone()
        {
            MedicalManagement objClone = Context.Factory.GetDataModelObject("MedicalManagement", true) as MedicalManagement;
            foreach (var sFieldName in from string sFieldName in this.m_Fields
                                       where objClone.m_Fields.ContainsField(sFieldName)
                                       select sFieldName)
            {
                objClone.m_Fields[sFieldName] = this.m_Fields[sFieldName];
            }

            objClone.MedicalManagementRowId = 0;
            if (this.Tuberculosis != null && this.Tuberculosis.TubclRowId > 0)
            {
                objClone.m_Children["Tuberculosis"] = this.Tuberculosis.CreateClone();
            }

            return objClone;
        }


        //OHM_EMP_DRUG_ENCOUNTERS
        public new Supplementals Supplementals
        {
            get
            {
                return base.Supplementals;
            }
        }

        new private void Initialize()
        {
            this.m_sTableName = "OHM_EMP_DRUG_ENCOUNTERS";
            this.KeyFieldName = "OHM_ENC_ROW_ID";
            this.m_sFilterClause = "";
            base.InitFields(sFields);
            this.m_sParentClassName = "Entity";
            base.Initialize();
            base.InitChildren(sChildren);
        }

        internal override string OnBuildDeleteSQL()
        {
            return string.Format("UPDATE OHM_EMP_DRUG_ENCOUNTERS SET DELETE_FLAG = -1, DTTM_RCD_LAST_UPD= '{0}', UPDATED_BY_USER='{1}' WHERE OHM_ENC_ROW_ID = {2}", Common.Conversion.ToDbDateTime(DateTime.Now), Context.RMUser.LoginName, MedicalManagementRowId);
        }
    }
}
