namespace Claims.Infrastructure
{
    using Claims.Common;
    using Claims.Db;
    using System.Collections.Generic;

    internal class ClaimForm : DataEntryFormBase
    {
        public ClaimForm(FormDataAdaptor formDataAdaptor)
            : base(formDataAdaptor)
        {
            m_ClassName = "Claim";
        }

        internal override void UpdateRequestData()
        {
            this.RequestData.SysFormName = this.GetFormName(this.RequestData.SysFormId);
            this.RequestData.SysSid = CommonHelper.GetSecurityId(this.RequestData.SysFormName);
        }

        internal string GetFormName(int claimId)
        {
            Dictionary<string, int> objParms = new();
            objParms.Add("CLAIMID", claimId);
            string sql = "SELECT CT.SHORT_CODE FROM CLAIM C INNER JOIN CODES CD ON CD.CODE_ID=C.LINE_OF_BUS_CODE INNER JOIN CODES_TEXT CT ON CT.CODE_ID= CD.CODE_ID WHERE CLAIM_ID=~CLAIMID~";
            object o = DbFactory.ExecuteScalar(this.m_fda.UserLogin.objRiskmasterDatabase.ConnectionString, sql, objParms);
            return $"claim{Conversion.ConvertObjToStr(o).ToLower()}";
        }
    }
}