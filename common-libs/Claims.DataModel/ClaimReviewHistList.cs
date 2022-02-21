using System;

namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forClaimReviewHistList.
    /// </summary>
    public class ClaimReviewHistList :DataCollection
    {
        internal ClaimReviewHistList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"CL_REVIEW_ROW_ID";
			this.SQLFromTable =	"CLAIM_REVIEW_HIST";
			this.TypeName = "ClaimReviewHist";
		}
		public new ClaimReviewHist this[int keyValue]{get{return base[keyValue] as ClaimReviewHist;}}
		public new ClaimReviewHist AddNew(){return base.AddNew() as ClaimReviewHist;}
		public  ClaimReviewHist Add(ClaimReviewHist obj){return base.Add(obj) as ClaimReviewHist;}
		public new ClaimReviewHist Add(int keyValue){return base.Add(keyValue) as ClaimReviewHist;}
		public ClaimReviewHist LastStatusChange()
		{
			//BSB "fake SQL filter  1=0" may not have been set yet.
			// Note that SQL Filter is initialized to in order to indicate that the datacollection is not ready.
			string SQL  = "SELECT MAX(CL_REVIEW_ROW_ID) FROM CLAIM_REVIEW_HIST ";
			if(this.SQLFilter =="")
				this.SQLFilter = " 1=0 ";
			SQL += "WHERE " +  this.SQLFilter;
			int lastChangeId = Context.DbConnLookup.ExecuteInt(SQL);
			if(lastChangeId==0 && this.Count!=0)//Try to get "In Memory Only" item if available.
				foreach(object iKey in this.m_keySet.Keys)
					lastChangeId=Math.Min((int)iKey,lastChangeId);
			return this[lastChangeId];
		}
    }
}