using System;
using System.Diagnostics;
namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forPolicyXCvgEnhList.
    /// </summary>
    public class PolicyXCvgEnhList : DataCollection
    {
        internal PolicyXCvgEnhList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "POLCVG_ROW_ID";
            this.SQLFromTable = "POLICY_X_CVG_ENH";

            this.TypeName = "PolicyXCvgEnh";
        }
        //public new PolicyXCvgEnh this[int keyValue]{get{return base[keyValue] as PolicyXCvgEnh;}}

        public override DataObject this[int keyValue]
        {
            get
            {
                StackTrace stackTrace = new StackTrace();
                string sStackTrace = Convert.ToString(stackTrace);
                DataObject objPolicyXCvgEnh;
                if (!base.m_keySet.ContainsKey(keyValue) && sStackTrace.Contains("Riskmaster.ActiveScript.ScriptHost.ExecuteMethod") && sStackTrace.Contains("Riskmaster.Application.FormProcessor.FormProcessor.ProcessForm"))
                {
                    int[] arrKeys = new int[base.m_keySet.Count];
                    base.m_keySet.Keys.CopyTo(arrKeys, 0);
                    objPolicyXCvgEnh = base[arrKeys[keyValue - 1]];
                }
                else
                {
                    objPolicyXCvgEnh = base[keyValue];
                }
                return objPolicyXCvgEnh as PolicyXCvgEnh;
            }
        }
        public new PolicyXCvgEnh AddNew() { return base.AddNew() as PolicyXCvgEnh; }
        public PolicyXCvgEnh Add(PolicyXCvgEnh obj) { return base.Add(obj) as PolicyXCvgEnh; }
        public new PolicyXCvgEnh Add(int keyValue) { return base.Add(keyValue) as PolicyXCvgEnh; }
    }
}