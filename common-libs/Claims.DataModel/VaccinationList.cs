namespace Claims.DataModel
{
    public class VaccinationList : DataCollection
    {
        internal VaccinationList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "OHM_VACCINE_ROW_ID";
            this.SQLFromTable = "OHM_EMP_VACCINATION";
            this.TypeName = "Vaccination";
        }
        public new Vaccination this[int keyValue] { get { return base[keyValue] as Vaccination; } }
        public new Vaccination AddNew() { return base.AddNew() as Vaccination; }
        public Vaccination Add(Vaccination obj) { return base.Add(obj) as Vaccination; }
        public new Vaccination Add(int keyValue) { return base.Add(keyValue) as Vaccination; }
    }
}
