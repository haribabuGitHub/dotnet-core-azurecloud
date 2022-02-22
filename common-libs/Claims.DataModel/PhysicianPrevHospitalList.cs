namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forPhysicianPrevHospitalList.
    /// </summary>
    public class PhysicianPrevHospitalList : DataCollection
    {
        internal PhysicianPrevHospitalList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "PREV_HOSP_ID";
            this.SQLFromTable = "PHYS_PREV_HOSP";
            this.TypeName = "PhysicianPrevHospital";
        }
        public new PhysicianPrevHospital this[int keyValue] { get { return base[keyValue] as PhysicianPrevHospital; } }
        public new PhysicianPrevHospital AddNew() { return base.AddNew() as PhysicianPrevHospital; }
        public PhysicianPrevHospital Add(PhysicianPrevHospital obj) { return base.Add(obj) as PhysicianPrevHospital; }
        public new PhysicianPrevHospital Add(int keyValue) { return base.Add(keyValue) as PhysicianPrevHospital; }
    }
}