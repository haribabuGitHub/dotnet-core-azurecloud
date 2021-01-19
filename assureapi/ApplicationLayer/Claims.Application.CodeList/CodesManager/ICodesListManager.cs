using Claims.Models;

namespace Claims.Application.CodeList.CodesManager
{
    public interface ICodesListManager
    {
        CodeListType GetCodes(CodeTypeRequestParam p_objRequest, string p_sTableName,
                                    string p_sSessionDsnId, long p_lRecordCount, int iLangCode,
                                    bool bShowCodesInMultiplePages = true, string sysTableName = null);

    }
}
