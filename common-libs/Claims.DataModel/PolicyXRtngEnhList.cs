using System;
using System.Diagnostics;
namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forPolicyXRtngEnhList.
    /// </summary>
    public class PolicyXRtngEnhList : DataCollection
    {
        internal PolicyXRtngEnhList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "RATING_ID";
            this.SQLFromTable = "POLICY_X_RTNG_ENH";
            this.TypeName = "PolicyXRtngEnh";
        }

        public override DataObject this[int keyValue]
        {
            get
            {
                StackTrace stackTrace = new StackTrace();
                string sStackTrace = Convert.ToString(stackTrace);
                DataObject objPolicyXRtngEnh;
                if (!base.m_keySet.ContainsKey(keyValue) && sStackTrace.Contains("Riskmaster.ActiveScript.ScriptHost.ExecuteMethod") && sStackTrace.Contains("Riskmaster.Application.FormProcessor.FormProcessor.ProcessForm"))
                {
                    int[] arrKeys = new int[base.m_keySet.Count];
                    base.m_keySet.Keys.CopyTo(arrKeys, 0);
                    objPolicyXRtngEnh = base[arrKeys[keyValue - 1]];
                }
                else
                {
                    objPolicyXRtngEnh = base[keyValue];
                }
                return objPolicyXRtngEnh as PolicyXRtngEnh;
            }
        }

        public new PolicyXRtngEnh AddNew() { return base.AddNew() as PolicyXRtngEnh; }
        public PolicyXRtngEnh Add(PolicyXRtngEnh obj) { return base.Add(obj) as PolicyXRtngEnh; }
        public new PolicyXRtngEnh Add(int keyValue) { return base.Add(keyValue) as PolicyXRtngEnh; }
    }
}