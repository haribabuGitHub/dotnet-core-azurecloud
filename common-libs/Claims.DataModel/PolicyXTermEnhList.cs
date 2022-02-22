
using System;
using System.Diagnostics;
namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forPolicyXTermEnhList.
    /// </summary>
    public class PolicyXTermEnhList : DataCollection
    {
        internal PolicyXTermEnhList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "TERM_ID";
            this.SQLFromTable = "POLICY_X_TERM_ENH";
            this.TypeName = "PolicyXTermEnh";
        }

        public override DataObject this[int keyValue]
        {
            get
            {
                StackTrace stackTrace = new StackTrace();
                string sStackTrace = Convert.ToString(stackTrace);
                DataObject objPolicyXTermEnh;
                if (!base.m_keySet.ContainsKey(keyValue) && sStackTrace.Contains("Riskmaster.ActiveScript.ScriptHost.ExecuteMethod") && sStackTrace.Contains("Riskmaster.Application.FormProcessor.FormProcessor.ProcessForm"))
                {
                    int[] arrKeys = new int[base.m_keySet.Count];
                    base.m_keySet.Keys.CopyTo(arrKeys, 0);
                    objPolicyXTermEnh = base[arrKeys[keyValue - 1]];
                }
                else
                {
                    objPolicyXTermEnh = base[keyValue];
                }
                return objPolicyXTermEnh as PolicyXTermEnh;
            }
        }

        public new PolicyXTermEnh AddNew() { return base.AddNew() as PolicyXTermEnh; }
        public PolicyXTermEnh Add(PolicyXTermEnh obj) { return base.Add(obj) as PolicyXTermEnh; }
        public new PolicyXTermEnh Add(int keyValue) { return base.Add(keyValue) as PolicyXTermEnh; }
    }
}