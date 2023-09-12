using Claims.DataModel;

namespace Claims.Infrastructure
{
    public class DocumentListForm : ListFormBase
    {
        public DocumentListForm(FormDataAdaptor formDataAdaptor) : base(formDataAdaptor)
        {
            this.ClassName = "DocumentList";
            this.DataList = formDataAdaptor.Factory.GetDataModelObject(ClassName, false) as DataCollection;
        }

        public override void Init()
        {
            DataList.BulkLoadFlag = true;
            DataList.SQLFilter = $"USER_ID='{Adaptor.UserLogin.LoginName}'";
            OnUpdateForm();
        }
    }
}
