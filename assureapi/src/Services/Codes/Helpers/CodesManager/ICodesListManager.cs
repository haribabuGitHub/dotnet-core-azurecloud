namespace Claims.CodesAPI.Helpers
{
    using Claims.Models;

    public interface ICodesListManager
    {
        CodeListType GetCodes(CodeTypeRequestParam p_objRequest, string p_sTableName,
                                    string p_sSessionDsnId, long p_lPageNumber, int iLangCode,
                                    bool bShowCodesInMultiplePages = true, string sysTableName = null);

    }
}
