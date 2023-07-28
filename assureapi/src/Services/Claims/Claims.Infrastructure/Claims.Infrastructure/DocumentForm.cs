namespace Claims.Infrastructure
{
    public class DocumentForm : DataEntryFormBase
    {
        const string CLASS_NAME = "Document";
        public DocumentForm(FormDataAdaptor fda) : base(fda)
        {
            base.m_ClassName = CLASS_NAME;
        }
    }
}
