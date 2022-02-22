namespace Claims.DataModel
{   /// <summary>
    /// Summary description forCmXMedicalCertificateList.
    /// </summary>
    public class CmXMedicalCertificateList : DataCollection
    {
      internal CmXMedicalCertificateList(bool isLocked,Context context):base(isLocked, context)
		{
			(this as IDataModel).Initialize(isLocked, context);
			this.SQLKeyColumn =	"MED_CERT_ID";
			this.SQLFromTable =	"CM_X_MED_CERT";
			this.TypeName = "CmXMedicalCertificate";
		}
		public new CmXMedicalCertificate this[int keyValue]{get{return base[keyValue] as CmXMedicalCertificate;}}
		public new CmXMedicalCertificate AddNew(){return base.AddNew() as CmXMedicalCertificate;}
		public  CmXMedicalCertificate Add(CmXMedicalCertificate obj){return base.Add(obj) as CmXMedicalCertificate;}
		public new CmXMedicalCertificate Add(int keyValue){return base.Add(keyValue) as CmXMedicalCertificate;}
    }
}