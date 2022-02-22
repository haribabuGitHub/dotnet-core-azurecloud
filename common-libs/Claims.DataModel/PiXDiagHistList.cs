using System;
namespace Claims.DataModel
{
    /// <summary>
    /// Summary description forPiXDiagHistList.
    /// </summary>
    public class PiXDiagHistList : DataCollection
    {
        internal PiXDiagHistList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "PI_X_DIAGROW_ID";
            this.SQLFromTable = "PI_X_DIAG_HIST";
            this.TypeName = "PiXDiagHist";
        }
        public new PiXDiagHist this[int keyValue] { get { return base[keyValue] as PiXDiagHist; } }
        public new PiXDiagHist AddNew() { return base.AddNew() as PiXDiagHist; }
        public PiXDiagHist Add(PiXDiagHist obj) { return base.Add(obj) as PiXDiagHist; }
        public new PiXDiagHist Add(int keyValue) { return base.Add(keyValue) as PiXDiagHist; }

        //BSB To support "Journal" style make a routine that gets the "most recent" collection entry.
        public PiXDiagHist GetMostRecentlyCommittedPiXDiagHist()
        {
            this.SQLFilter = "((IS_ICD10 is null) or (IS_ICD10 <> -1)) and ((IS_VCODES is null) or (IS_VCODES <> -1))"; // MITS 32423 : prashbiharis ICD10 Changes
            if (this.Count == 0)
                return null;
            int[] keys = new int[m_keySet.Keys.Count];
            m_keySet.Keys.CopyTo(keys, 0);
            Array.Sort(keys); // arrange from smallest to largest
            return this[keys[^1]];
        }

        public PiXDiagHist GetMostRecentlyCommittedPiXDiagHistICD10()
        {
            this.SQLFilter = "(IS_ICD10 = -1)";
            if (this.Count == 0)
                return null;
            int[] keys = new int[m_keySet.Keys.Count];
            m_keySet.Keys.CopyTo(keys, 0);
            Array.Sort(keys); // arrange from smallest to largest
            return this[keys[^1]];
        }

        public PiXDiagHist GetMostRecentlyCommittedPiXDiagHistVCodes()//nagarwal42 RMA-42769
        {
            this.SQLFilter = "(IS_VCODES = -1)";
            if (this.Count == 0)
                return null;
            int[] keys = new int[m_keySet.Keys.Count];
            m_keySet.Keys.CopyTo(keys, 0);
            Array.Sort(keys);
            return this[keys[^1]];
        }

        public PiXDiagHist GetMostRecentlyCommittedPiXDiagHistbyPiRowId(string pirowid)
        {
            this.SQLFilter = "(((IS_ICD10 is null) or (IS_ICD10 <> -1)) and ((IS_VCODES is null) or (IS_VCODES <> -1)) and (PI_ROW_ID = " + pirowid + "))";
            if (this.Count == 0)
                return null;
            int[] keys = new int[m_keySet.Keys.Count];
            m_keySet.Keys.CopyTo(keys, 0);
            Array.Sort(keys); // arrange from smallest to largest
            return this[keys[^1]];
        }

        public PiXDiagHist GetMostRecentlyCommittedPiXDiagHistICD10byPiRowId(string pirowid)
        {
            this.SQLFilter = "((IS_ICD10 = -1) and (PI_ROW_ID = " + pirowid + ") and DIAGNOSIS_CODE <> 0)";
            if (this.Count == 0)
                return null;
            int[] keys = new int[m_keySet.Keys.Count];
            m_keySet.Keys.CopyTo(keys, 0);
            Array.Sort(keys); // arrange from smallest to largest
            return this[keys[^1]];
        }

        public PiXDiagHist GetMostRecentlyCommittedPiXDiagHistVCodesbyPiRowId(string pirowid)//nagarwal42 RMA-42769
        {
            this.SQLFilter = "((IS_VCODES = -1) and (PI_ROW_ID = " + pirowid + "))";
            if (this.Count == 0)
                return null;
            int[] keys = new int[m_keySet.Keys.Count];
            m_keySet.Keys.CopyTo(keys, 0);
            Array.Sort(keys);
            return this[keys[^1]];
        }
    }
}