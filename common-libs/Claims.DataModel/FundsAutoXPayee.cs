using System.Linq;

namespace Claims.DataModel
{
    [Claims.DataModel.Summary("FUNDS_AUTO_X_PAYEE", "PAYEE_ROW_ID")]
   public class FundsAutoXPayee : DataObject
    {
        
        private readonly string[,] sFields = {
                                         {"PayeeEid", "PAYEE_EID"},
                                         {"TransId", "FUNDS_AUTO_TRANS_ID"},
                                         {"Payee1099Flag", "PAYEE_1099_FLAG"},
										 {"AddedByUser", "ADDED_BY_USER"},
										 {"DttmRcdAdded", "DTTM_RCD_ADDED"},
										 {"UpdatedByUser", "UPDATED_BY_USER"},
    			                         {"DttmRcdLastUpd", "DTTM_RCD_LAST_UPD"},
    				                     {"PayeeRowId", "PAYEE_ROW_ID"},
                                         {"PayeeTypeCode", "PAYEE_TYPE_CODE"},
                                         {"OrderBy","ORDER_BY"},
                                         {"PhraseTypeCode", "PHRASE_TYPE_CODE"},
                                         {"BeforePayee", "BEFORE_PAYEE"},
                                         //{"PayeeErRowId", "PAYEE_ER_ROW_ID"}     //avipinsrivas Start : Worked for Jira-340
                                         {"SeqNumber", "SEQ_NUMBER"} //pmadan2 RMA-63449
                    		};

        [ExtendedTypeAttribute(RMExtType.Code, "PAYEE_TYPE")]
        public int PayeeTypeCode { get { return GetFieldInt("PAYEE_TYPE_CODE"); } set { SetField("PAYEE_TYPE_CODE", value); } }
        public string AddedByUser { get { return GetFieldString("ADDED_BY_USER"); } set { SetField("ADDED_BY_USER", value); } }
        public string DttmRcdAdded { get { return GetFieldString("DTTM_RCD_ADDED"); } set { SetField("DTTM_RCD_ADDED", value); } }
        public string UpdatedByUser { get { return GetFieldString("UPDATED_BY_USER"); } set { SetField("UPDATED_BY_USER", value); } }
        public string DttmRcdLastUpd { get { return GetFieldString("DTTM_RCD_LAST_UPD"); } set { SetField("DTTM_RCD_LAST_UPD", value); } }
          [ExtendedTypeAttribute(RMExtType.Entity, "ANY")]
        public int  PayeeEid { get { return GetFieldInt("PAYEE_EID"); } set { SetField("PAYEE_EID", value); } }
          public int TransId { get { return GetFieldInt("FUNDS_AUTO_TRANS_ID"); } set { SetField("FUNDS_AUTO_TRANS_ID", value); } }
        public bool Payee1099Flag { get { return GetFieldBool("PAYEE_1099_FLAG"); } set { SetField("PAYEE_1099_FLAG", value); } }
        public int PayeeRowId { get { return GetFieldInt("PAYEE_ROW_ID"); } set { SetField("PAYEE_ROW_ID", value); } }
        //RKOTAK:MITS 29024
        public int OrderBy { get { return GetFieldInt("ORDER_BY"); } set { SetField("ORDER_BY", value); } }
        //Ankit Start : Financial Enhancements - Payee Phrase Change
        public int PhraseTypeCode { get { return GetFieldInt("PHRASE_TYPE_CODE"); } set { SetField("PHRASE_TYPE_CODE", value); } }
        public int BeforePayee { get { return GetFieldInt("BEFORE_PAYEE"); } set { SetField("BEFORE_PAYEE", value); } }
		public int SeqNumber { get { return GetFieldInt("SEQ_NUMBER"); } set { SetField("SEQ_NUMBER", value); } } //pmadan2 for 63449
        //Ankit End
        //public int PayeeErRowId { get { return GetFieldInt("PAYEE_ER_ROW_ID"); } set { SetField("PAYEE_ER_ROW_ID", value); } }      //avipinsrivas Start : Worked for Jira-340

        internal FundsAutoXPayee(bool isLocked, Context context)
            : base(isLocked, context)
        {
            this.Initialize();
        }
        new private void Initialize()
        {
            this.m_sTableName = "FUNDS_AUTO_X_PAYEE";
            this.KeyFieldName = "PAYEE_ROW_ID";
            this.m_sFilterClause = "";

        
            base.InitFields(sFields);

            this.m_sParentClassName = "FundsAuto";
            base.Initialize(); 
        }

        //rkotak:start, mits 29024
        public override void Save()
        {
            string sentityList = (this.Parent as FundsAuto).EntityListOrder;
            string[] sEntityOrder = sentityList.Split('#');
            for (int i = 0; i < sEntityOrder.Length; i++)
            {
                if (sEntityOrder[i] == this.PayeeEid.ToString())
                {
                    this.OrderBy = i + 1;
                    break;
                }
            }
            base.Save();
        }
        //rkotak:end, mits 29024

        //Amitosh for MITS 27283  

     
        public FundsXPayee CreateFundsXPayeeClone()
        {
            FundsXPayee objFundsXPayee = Context.Factory.GetDataModelObject("FundsXPayee", true) as FundsXPayee;
            foreach (var sFieldName in from string sFieldName in this.m_Fields
                                       where objFundsXPayee.m_Fields.ContainsField(sFieldName)
                                       select sFieldName)
            {
                objFundsXPayee.m_Fields[sFieldName] = this.m_Fields[sFieldName];
            }

            objFundsXPayee.DataChanged = true;
            return objFundsXPayee;
        }

      
         //End Amitosh
    }
}
