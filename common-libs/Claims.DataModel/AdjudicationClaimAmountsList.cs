namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for AdjudicationClaimAmountsList.
    /// </summary>
    public class AdjudicationClaimAmountsList : DataCollection
	{
		internal AdjudicationClaimAmountsList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn = "ADJUDICATION_AMOUNT_ID";
			this.SQLFromTable = "ADJUDICATION_CLAIM_AMOUNTS";
			this.TypeName = "AdjudicationClaimAmounts";
		}
		
        public new AdjudicationClaimAmounts this[int keyValue]{get{return base[keyValue] as AdjudicationClaimAmounts; }}
		
        public new AdjudicationClaimAmounts AddNew(){return base.AddNew() as AdjudicationClaimAmounts; }
		
        public AdjudicationClaimAmounts Add(Claim obj){return base.Add(obj) as AdjudicationClaimAmounts; }
		
        public new AdjudicationClaimAmounts Add(int keyValue){return base.Add(keyValue) as AdjudicationClaimAmounts; }
		
		internal void SetAdjudicationClaimAmountsObject(int keyValue, AdjudicationClaimAmounts objAdjudicationClaimAmounts){base.m_keySet[keyValue]= objAdjudicationClaimAmounts; }		
	}
}