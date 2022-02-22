namespace Claims.DataModel
{
    /// <summary>
    /// Summary description for PostMortemInterestDetailList.
    /// </summary>
    public class PostMortemInterestDetailList : DataCollection
    {
        internal PostMortemInterestDetailList(bool isLocked, Context context) : base(isLocked, context)
        {
            (this as IDataModel).Initialize(isLocked, context);
            this.SQLKeyColumn = "PMI_DETAIL_ROW_ID";
            this.SQLFromTable = "POST_MORTEM_INTEREST_DETAIL";
            this.TypeName = "PostMortemInterestDetail";
        }

        public new PostMortemInterestDetail this[int keyValue] { get { return base[keyValue] as PostMortemInterestDetail; } }
        public new PostMortemInterestDetail AddNew() { return base.AddNew() as PostMortemInterestDetail; }
        public PostMortemInterestDetail Add(PostMortemInterestDetail obj) { return base.Add(obj) as PostMortemInterestDetail; }
        public new PostMortemInterestDetail Add(int keyValue) { return base.Add(keyValue) as PostMortemInterestDetail; }
    }
}
