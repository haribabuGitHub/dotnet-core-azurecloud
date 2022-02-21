using System;
using System.Diagnostics; //rkulavil :RMA-16573/MITS 37795
namespace Claims.DataModel
{
	/// <summary>
	/// Summary description forPolicyXDcntEnhList.
	/// </summary>
	public class PolicyXDcntEnhList : DataCollection
	{
		internal PolicyXDcntEnhList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"DISCOUNT_ID";
			this.SQLFromTable =	"POLICY_X_DCNT_ENH";
			this.TypeName = "PolicyXDcntEnh";
		}
		
        public override DataObject this[int keyValue]
        {
            get
            {
                StackTrace stackTrace = new StackTrace();
                string sStackTrace = Convert.ToString(stackTrace);
                DataObject objPolicyXDcntEnh;
                if (!base.m_keySet.ContainsKey(keyValue) && sStackTrace.Contains("Riskmaster.ActiveScript.ScriptHost.ExecuteMethod") && sStackTrace.Contains("Riskmaster.Application.FormProcessor.FormProcessor.ProcessForm"))
                {
                    int[] arrKeys = new int[base.m_keySet.Count];
                    base.m_keySet.Keys.CopyTo(arrKeys, 0);
                    objPolicyXDcntEnh = base[arrKeys[keyValue - 1]];
                }
                else
                {
                    objPolicyXDcntEnh = base[keyValue];
                }
                return objPolicyXDcntEnh as PolicyXDcntEnh;
            }
        }
        //rkulavil :RMA-16573/MITS 37795 ends
		public new PolicyXDcntEnh AddNew(){return base.AddNew() as PolicyXDcntEnh;}
		public  PolicyXDcntEnh Add(PolicyXDcntEnh obj){return base.Add(obj) as PolicyXDcntEnh;}
		public new PolicyXDcntEnh Add(int keyValue){return base.Add(keyValue) as PolicyXDcntEnh;}
	}
}