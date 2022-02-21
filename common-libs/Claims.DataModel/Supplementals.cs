using Claims.Common;
using Claims.ExceptionTypes;

namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for Supplementals.
    /// </summary>
    public class Supplementals : SupplementalObject //, IDataModel, IPersistence, IEnumerable
    {
        internal Supplementals(bool isLocked, Context context) : base(isLocked, context) { Initialize(); }
        private void Initialize()
        {
            // Do Nothing.
        }

        public override void Save()
        {
            if ((this as IDataModel).DataObjectState == DataObjectState.IsSaving)
            {
                base.Save();
                return;
            }

            if (this.KeyValue == 0)
                throw new DataModelException(Globalization.GetString("Supplementals.PopulateObject.Exception.NoCreateNewSupp", this.Context.ClientId));

            base.Save();
        }

    }
}
