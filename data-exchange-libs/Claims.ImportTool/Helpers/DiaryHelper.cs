using Claims.Common;
using ImportTools.Interfaces;
using ImportTools.Models;
using System;
using System.Collections.Generic;
using System.IO;

namespace ImportTools.Helpers
{
    public class DiaryHelper : IDiary
    {
        readonly IdatabaseCommonLayer _DbLayer;
        public DiaryHelper(IdatabaseCommonLayer DbLayer)
        {
            _DbLayer = DbLayer;
        }

        //sbose34 added a paramter Globals class 
        public void CreateDiary(Globals Globals)
        {
            //sbose34 created common class object
            CommonService Common = null;
            Common = new CommonService();

            try
            {
                if (Globals.ImportToolsOptionset.GlobalTab.PerformDataVerification)
                {
                    List<ImportToolDataModel> importcountlist = _DbLayer.GetStagingRecordsForJobId(Globals);
                    int importcount = importcountlist.Count;
                    int validrecord = importcount - Globals.validationerrorcount;
                    int recorimported = importcount - Globals.validationerrorcount - Globals.importerrorcount;
                    if (validrecord < 0)
                    {
                        validrecord = 0;
                    }
                    if (recorimported < 0)
                    {
                        recorimported = 0;
                    }
                    string sdiarynotes = @" Total processed input records:" + importcount
    + ", valid records:" + validrecord.ToString()
    + ", invalid records:" + Globals.validationerrorcount.ToString()
    + ", Records imported with error:" + Globals.importerrorcount.ToString()
    + ", Records imported:" + recorimported.ToString();

                    WpaDiaryEntry wpaDiaryEntry = new WpaDiaryEntry
                    {
                        EntryName = Globals.ImportToolsOptionset.MainTab.OptionsetName,
                        EntryNotes = sdiarynotes,
                        CompleteDate = DateTime.Now.ToShortDateString(),
                        CompleteTime = DateTime.Now.ToShortTimeString(),
                        Priority = 1,
                        StatusOpen = true,
                        AutoConfirm = false,
                        AssignedUser = Globals.UserName,
                        AssigningUser = Globals.ImportToolsOptionset.MainTab.ImportTaskType.ShortCode + " " + Globals.FileFormat + " Import Tool",
                        IsAttached = true,
                        AttachTable = Globals.ImportType + " IMPORT TOOL",
                        AttachRecordid = Globals.JobId,
                        Regarding = Globals.ImportToolsOptionset.MainTab.ImportTaskType.ShortCode + " " + Globals.FileFormat + " Import Tool job",
                        TeTracked = false,
                        AttFormCode = 0,
                        AttSecRecId = 0,
                        AttParentCode = 0,
                        DiaryVoid = false,
                        DiaryDeleted = false,
                        AttFormScrty = 0,
                        AutoId = 0,
                        RouteFlag = false,
                        NotifyFlag = false
                    };
                    string sURL = Globals.appsettingsConfig.rmAApiUrl + Path.AltDirectorySeparatorChar + "DiaryEntry/diaryrecord";
                    Common.CallAPI(sURL, "POST", wpaDiaryEntry, Globals);
                }
            }
            catch (Exception)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.DiaryCreationError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }
    }
}
