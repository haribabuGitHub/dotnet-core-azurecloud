using Claims.Common;
using Claims.ExceptionTypes;

namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for Supplementals.
    /// </summary>
    public class Acord :SupplementalObject , IDataModel, IPersistence
	{
		internal  Acord(bool isLocked, Context context) : base(isLocked, context)
		{
		
		}
		override protected string OnBuildSuppSectionName(){return "acorddata";}
		override protected string OnBuildSuppSectionTitle(){return "ACORD";}
		public override void Save()
		{
			if((this as IDataModel).DataObjectState == DataObjectState.IsSaving)
			{	
				base.Save();
				return;
			}

            if (this.KeyValue == 0)
            {
                throw new DataModelException(Globalization.GetString("Supplementals.PopulateObject.Exception.NoCreateNewSupp",this.Context.ClientId));
            }

            base.Save ();
		}
	}
}

