using Claims.Common;
using ImportTools.Interfaces;
using ImportTools.Models;
using System;
using System.Collections.Generic;
using System.IO;
using Claims.Models;
using Claims.Db;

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
        public void CreateDiaryDataVerification(Globals Globals)
        {
            //psable added for RMA-102437
            string sdiarynotes;
            
            try
            {
                if (Globals.PerformDataVerification)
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
                        sdiarynotes = @" Total processed input records:" + importcount
        + ", valid records:" + validrecord.ToString()
        + ", invalid records:" + Globals.validationerrorcount.ToString()
        + ", Records imported with error:" + Globals.importerrorcount.ToString()
        + ", Records imported:" + recorimported.ToString();

                        SendDairy(Globals, sdiarynotes, Globals.ImportType + " IMPORT TOOL", Globals.JobId, Globals.OptionsetName, Globals.UserName);
                }
            }
            catch (Exception)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.DiaryCreationError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }
        //psable added for dairy send changes
        public void CreateDiaryForValidation(Globals Globals, ConnectionStrings connectionStrings)
        {
            string sdiarynotes;
            string AttachTableId;
            string entryName;

            try
            {
                if (Globals.DiaryNotification)
                {
                    List<ImportToolDataModel> importcountlist = _DbLayer.GetStagingRecordsForJobId(Globals);

                    foreach (ImportToolDataModel list in importcountlist)
                    {
                        if (list.Errors.ContainsKey(Globals.ValidationErrors) && (list.Errors[Globals.ValidationErrors].Count > 0) && (((IDictionary<string, object>)list.InputObject).ContainsKey("dairyRecordId") && ((IDictionary<string, object>)list.InputObject).ContainsKey((string)((IDictionary<string, object>)list.InputObject)["dairyRecordId"])))
                        {
                            AttachTableId = (string)((IDictionary<string, object>)list.InputObject)[(string)((IDictionary<string, object>)list.InputObject)["dairyRecordId"]];

                            sdiarynotes = String.Join(Environment.NewLine, list.Errors[Globals.ValidationErrors].ToArray());

                            entryName = (string)((IDictionary<string, object>)list.InputObject)["diaryEntryName"];
                            if (string.IsNullOrEmpty(entryName))
                            {
                                entryName = Globals.ImportTaskType + " Job for Job Id " + Globals.JobId + "  failed.";
                            }
                            if (Globals.DiaryNotificationToAdj)
                            {
                                string rmUserID = (string)((IDictionary<string, object>)list.InputObject)["rmUserID"];
                                if (rmUserID != "0")
                                {
                                    string loginName = GetUserName(connectionStrings, Convert.ToInt32(rmUserID));
                                    SendDairy(Globals, sdiarynotes, Globals.Metadata.AttachTableToDiary, Convert.ToInt32(AttachTableId), entryName, loginName);
                                }
                            }
                        }
                    }
                }
                

            }
            catch (Exception)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.DiaryCreationError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }

        }

        public void SendDairy(Globals Globals, string sdiarynotes, string table, int recordId, string entryName, string AssignedUser)
        {
            CommonService Common = null;
            Common = new CommonService();

            
            SysExData sysExData = new SysExData
            {
                AttachTable = table,
                attachRecordid = recordId,
            };

            WpaDiaryEntry wpaDiaryEntry = new WpaDiaryEntry
            {
                EntryName = entryName,
                EntryNotes = sdiarynotes,
                CompleteDate = DateTime.Now.ToShortDateString(),
                CompleteTime = DateTime.Now.ToShortTimeString(),
                Priority = 1,
                StatusOpen = true,
                AutoConfirm = false,
                AssignedUser = AssignedUser,
                AssigningUser = Globals.ImportTaskType + " " + Globals.FileFormat + " IMPORT TOOL",
                IsAttached = true,
                AttachTable = table,
                AttachRecordid = recordId,
                Regarding = Globals.ImportTaskType + " " + Globals.FileFormat + " Import Tool job",
                TeTracked = false,
                AttFormCode = 0,
                AttSecRecId = 0,
                AttParentCode = 0,
                DiaryVoid = false,
                DiaryDeleted = false,
                AttFormScrty = 0,
                AutoId = 0,
                RouteFlag = false,
                NotifyFlag = false,
                sysExData = sysExData
            };
            string sURL = Globals.appsettingsConfig.rmAApiUrl + Path.AltDirectorySeparatorChar + "DiaryEntry/diaryrecord";
            Common.CallAPI(sURL, "POST", wpaDiaryEntry, Globals);
        }

        public string GetUserName(ConnectionStrings connectionStrings, int rmUserID)
        {
            string sSQL = "SELECT DISTINCT LOGIN_NAME FROM USER_DETAILS_TABLE WHERE USER_ID = " + rmUserID;
            string loginName = Convert.ToString(DbFactory.ExecuteScalar(connectionStrings.RMXSecurity, sSQL));

            return loginName;
        }
    }
}
