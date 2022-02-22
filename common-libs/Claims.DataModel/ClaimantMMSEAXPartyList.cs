namespace Claims.DataModel
{
    public class ClaimantMmseaXPartyList : DataCollection
    {

        internal ClaimantMmseaXPartyList(bool isLocked, Context context)
            : base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "MMSEA_CLMT_ROW_ID";
            this.SQLFromTable = "CLAIMANT_X_MMS_CLT";
            this.TypeName = "ClaimantMMSEAXParty";
		}

        public new ClaimantMmseaXParty this[int keyValue] { get { return base[keyValue] as ClaimantMmseaXParty; } }
        public new ClaimantMmseaXParty AddNew() { return base.AddNew() as ClaimantMmseaXParty; }
        public ClaimantMmseaXParty Add(ClaimantMmseaXParty obj) { return base.Add(obj) as ClaimantMmseaXParty; }
        public new ClaimantMmseaXParty Add(int keyValue) { return base.Add(keyValue) as ClaimantMmseaXParty; }
		




    }
}
