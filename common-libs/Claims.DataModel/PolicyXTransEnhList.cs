namespace Claims.DataModel
{
    using System;
    using System.Diagnostics;

    /// <summary>
    /// Summary description forPolicyXTransEnhList.
    /// </summary>
    public class PolicyXTransEnhList : DataCollection
    {
        internal PolicyXTransEnhList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "TRANSACTION_ID";
            this.SQLFromTable = "POLICY_X_TRANS_ENH";

            this.TypeName = "PolicyXTransEnh";
        }
        //public new PolicyXTransEnh this[int keyValue]{get{return base[keyValue] as PolicyXTransEnh;}}

        public override DataObject this[int keyValue]
        {
            get
            {
                StackTrace stackTrace = new StackTrace();
                string sStackTrace = Convert.ToString(stackTrace);
                DataObject objPolicyXTransEnh;
                if (!base.m_keySet.ContainsKey(keyValue) && sStackTrace.Contains("Riskmaster.ActiveScript.ScriptHost.ExecuteMethod") && sStackTrace.Contains("Riskmaster.Application.FormProcessor.FormProcessor.ProcessForm"))
                {
                    int[] arrKeys = new int[base.m_keySet.Count];
                    base.m_keySet.Keys.CopyTo(arrKeys, 0);
                    objPolicyXTransEnh = base[arrKeys[keyValue - 1]];
                }
                else
                {
                    objPolicyXTransEnh = base[keyValue];
                }
                return objPolicyXTransEnh as PolicyXTransEnh;
            }
        }
        public new PolicyXTransEnh AddNew() { return base.AddNew() as PolicyXTransEnh; }
        public PolicyXTransEnh Add(PolicyXTransEnh obj) { return base.Add(obj) as PolicyXTransEnh; }
        public new PolicyXTransEnh Add(int keyValue) { return base.Add(keyValue) as PolicyXTransEnh; }
    }
}