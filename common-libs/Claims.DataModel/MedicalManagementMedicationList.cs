namespace Claims.DataModel
{
    public  class MedicalManagementMedicationList : DataCollection
    {
        internal MedicalManagementMedicationList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "ENCFRM_GRID_ROW_ID"; 
            this.SQLFromTable = "EHC_ENCFRM_GRID";
            this.TypeName = "MedicalManagementMedication";
        }
        public new MedicalManagementMedication this[int keyValue] { get { return base[keyValue] as MedicalManagementMedication; } }
        public new MedicalManagementMedication AddNew() { return base.AddNew() as MedicalManagementMedication; }
        public MedicalManagementMedication Add(MedicalManagementMedication obj) { return base.Add(obj) as MedicalManagementMedication; }
        public new MedicalManagementMedication Add(int keyValue) { return base.Add(keyValue) as MedicalManagementMedication; }
    }
}