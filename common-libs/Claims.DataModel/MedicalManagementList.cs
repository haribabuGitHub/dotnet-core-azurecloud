namespace Claims.DataModel
{
    public class MedicalManagementList : DataCollection
    {
        internal MedicalManagementList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "OHM_ENC_ROW_ID"; //RMA-8753 nshah28(commenting "ADDRESS_ID" and introduce this)
            this.SQLFromTable = "OHM_EMP_DRUG_ENCOUNTERS";
            this.TypeName = "MedicalManagement";
        }
        public new MedicalManagement this[int keyValue] { get { return base[keyValue] as MedicalManagement; } }
        public new MedicalManagement AddNew() { return base.AddNew() as MedicalManagement; }
        public MedicalManagement Add(MedicalManagement obj) { return base.Add(obj) as MedicalManagement; }
        public new MedicalManagement Add(int keyValue) { return base.Add(keyValue) as MedicalManagement; }
    }
}