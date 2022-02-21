namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forPatientProcedureList.
    /// </summary>
    public class PatientXProcedureList : DataCollection
    {
        internal PatientXProcedureList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "PROC_ROW_ID";
            this.SQLFromTable = "PATIENT_PROCEDURE";

            this.TypeName = "PatientXProcedure";
        }
        public new PatientXProcedure this[int keyValue] { get { return base[keyValue] as PatientXProcedure; } }
        public new PatientXProcedure AddNew() { return base.AddNew() as PatientXProcedure; }
        public PatientXProcedure Add(PatientXProcedure obj) { return base.Add(obj) as PatientXProcedure; }
        public new PatientXProcedure Add(int keyValue) { return base.Add(keyValue) as PatientXProcedure; }
    }
}