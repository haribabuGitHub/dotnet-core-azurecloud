namespace Claims.DataModel
{
    public  class EntityAppointmentList : DataCollection
    {
        internal EntityAppointmentList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "APP_ID";
            this.SQLFromTable = "EHC_APPOINTMENT";
            this.TypeName = "EntityAppointment";
        }
        public new EntityAppointment this[int keyValue] { get { return base[keyValue] as EntityAppointment; } }
        public new EntityAppointment AddNew() { return base.AddNew() as EntityAppointment; }
        public EntityAppointment Add(EntityAppointment obj) { return base.Add(obj) as EntityAppointment; }
        public new EntityAppointment Add(int keyValue) { return base.Add(keyValue) as EntityAppointment; }
    }
}