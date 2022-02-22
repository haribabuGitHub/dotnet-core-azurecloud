namespace Claims.DataModel
{
    public class BodyInjuryIllnessList : DataCollection
    {
        internal BodyInjuryIllnessList(bool isLocked, Context context)
            : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "ROW_ID";
            this.SQLFromTable = "INJ_X_ILNS_X_BP";
            this.TypeName = "BodyInjuryIllness";

        }
        public new BodyInjuryIllness this[int keyValue] { get { return base[keyValue] as BodyInjuryIllness; } }
        public new BodyInjuryIllness AddNew() { return base.AddNew() as BodyInjuryIllness; }
        public BodyInjuryIllness Add(BodyInjuryIllness obj) { return base.Add(obj) as BodyInjuryIllness; }
        public new BodyInjuryIllness Add(int keyValue) { return base.Add(keyValue) as BodyInjuryIllness; }
    }
}