using Claims.Common;
using Claims.ExceptionTypes;

namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for PersonInvolvedList.
    /// Note: Unlike legacy version, this list is fully indexed by PI_ROW_ID.
    /// </summary>
    public class PersonInvolvedList : DataCollection
	{
		internal PersonInvolvedList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"PI_ROW_ID";
			this.SQLFromTable =	"PERSON_INVOLVED";
			
			this.TypeName = "PersonInvolved";
		}

		public new PersonInvolved this[int keyValue]{get{return base[keyValue] as PersonInvolved;}}

		public PersonInvolved AddNewPiByType(PiType ePiType)
		{
            string typeName = ePiType switch
            {
                PiType.PiEmployee => "PiEmployee",
                PiType.PiMedicalStaff => "PiMedicalStaff",
                PiType.PiOther => "PiOther",
                PiType.PiDriver => "PiDriver",// mbahl3 Driver changes
                PiType.PiPatient => "PiPatient",
                PiType.PiPhysician => "PiPhysician",
                PiType.PiWitness => "PiWitness",
                _ => throw new DataModelException("PersonInvolvedList.Exception.PiTypeNotImplemented"),
            };
            PersonInvolved objPI = Context.Factory.GetDataModelObject(typeName,true) as PersonInvolved;
			return this.Add(objPI) as PersonInvolved;
		}
		//Throw error - must use AddNewPiType()
        public override DataObject AddNew() { throw new DataModelException(Globalization.GetString("PersonInvolvedList.Exception.SpecificPiTypeRequired", this.Context.ClientId)); }
		protected override string DerivedTypeNameFromKey(int keyValue)
        {
            int piTypeCode = Context.DbConnLookup.ExecuteInt("SELECT PI_TYPE_CODE FROM PERSON_INVOLVED WHERE PI_ROW_ID=" + keyValue);
            string shortCode = Context.LocalCache.GetShortCode(piTypeCode);
            return GetPiType(shortCode);
        }

        public static string GetPiType(string shortCode)
        {
            return shortCode switch
            {
                "E" => "PiEmployee",
                "MED" => "PiMedicalStaff",
                "O" => "PiOther",
                "D" => "PiDriver",// Driver changes
                "P" => "PiPatient",
                "PHYS" => "PiPhysician",
                "W" => "PiWitness",
                _ => throw new DataModelException("PersonInvolvedList.Exception.PiTypeNotImplemented"),
            };
        }


        //Specific Add by Pi Type
        public  PiEmployee Add(PiEmployee obj){return base.Add(obj) as PiEmployee;}
		public  PiMedicalStaff Add(PiMedicalStaff obj){return base.Add(obj) as PiMedicalStaff;}
		public  PiOther Add(PiOther obj){return base.Add(obj) as PiOther;}
        public PiDriver Add(PiDriver obj) { return base.Add(obj) as PiDriver; }
		public  PiPatient Add(PiPatient obj){return base.Add(obj) as PiPatient;}
		public  PiPhysician Add(PiPhysician obj){return base.Add(obj) as PiPhysician;}
		public  PiWitness Add(PiWitness obj){return base.Add(obj) as PiWitness;}

		public new PersonInvolved Add(int keyValue){return base.Add(keyValue) as PersonInvolved;}

		//Fetch PI Logic
		public PersonInvolved GetPrimaryPi()
		{
			int minRowId=-1; 
			foreach(int PiRowId in this.m_keySet.Keys)
				if(minRowId==-1 || PiRowId<minRowId)
					minRowId=PiRowId;

			if(minRowId==-1)
				return null;
			else
				return this[minRowId]; //-1 Returns Null
		}
		public Entity GetPiEntityByPiRowId(int PIRowId)
		{
			PersonInvolved objPI = this[PIRowId];
			if(objPI != null)
				return objPI.PiEntity;
			else
				return null;
		}
		public PersonInvolved GetPiByEID(int EID)
		{
			foreach(PersonInvolved objPI in this)
				if(objPI.PiEid == EID)
					return objPI;

			return null;
		}

        /// <summary>
        /// Gets the index of the pi entity identifier by.Added for Froi Migration- Mits 33585,33586,33587
        /// </summary>
        /// <param name="index">The index.</param>
        /// <returns></returns>
        public int GetPiEntityIdByIndex(int index)
        {
            int count = 1;
            foreach (PersonInvolved objPI in this)
            {
                if (count == index)
                {
                    return objPI.PiEid;
                }
                count++;
            }
            return 0;
        }

        // akaushik5 Added for JIRA 1108 Starts
        #region FROI Functions
        /// <summary>
        /// Gets the pi entity.
        /// </summary>
        /// <param name="objPersonInvolved">The object person involved.</param>
        /// <returns></returns>
        public Entity GetPiEntity(object objPersonInvolved)
        {
            return GetPiEntityByPiRowId((objPersonInvolved as PersonInvolved).PiRowId);
        }
        #endregion
        // akaushik5 Added for JIRA 1108 Ends
    }
}

