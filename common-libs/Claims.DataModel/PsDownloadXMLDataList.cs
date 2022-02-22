namespace Claims.DataModel
{
    public  class PsDownloadXmlDataList : DataCollection
    {
       internal PsDownloadXmlDataList(bool isLocked, Context context)
            : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "PS_ROW_ID";
            this.SQLFromTable = "PS_DOWNLOAD_DATA_XML";
            this.TypeName = "PsDownloadXMLData";
        }

       public new PsDownloadXmlData this[int keyValue] { get { return base[keyValue] as PsDownloadXmlData; } }
       public new PsDownloadXmlData AddNew() { return base.AddNew() as PsDownloadXmlData; }
       public PsDownloadXmlData Add(PsDownloadXmlData obj) { return base.Add(obj) as PsDownloadXmlData; }
       public new PsDownloadXmlData Add(int keyValue) { return base.Add(keyValue) as PsDownloadXmlData; }
    }
}