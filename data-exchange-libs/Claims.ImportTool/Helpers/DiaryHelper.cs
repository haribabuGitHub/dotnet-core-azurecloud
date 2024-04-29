using Claims.Common;
using Claims.ImportExtract.Models;
using Claims.Models;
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

                        SendDairy(Globals, sdiarynotes, Globals.ImportType + " IMPORT TOOL", Globals.JobId, Globals.OptionsetName, Globals.UserName,true);
                }
            }
            catch (Exception)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.DiaryCreationError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }
        }
        //psable added for dairy send changes
        public void CreateDiaryForValidation(Globals Globals)
        {
            

            try
            {
                if (Globals.DiaryNotificationToAdj || Globals.DiaryNotificationToUser)
                {
                    List<ImportToolDataModel> importcountlist = _DbLayer.GetStagingRecordsForJobId(Globals);

                    foreach (ImportToolDataModel list in importcountlist)
                    {
                        CreateDairy(Globals, list);
                    }
                }
                

            }
            catch (Exception)
            {
                LoggingProcess.ProcessLogger(Globalization.GetString("Claims.Scheduler.ImportTool.DiaryCreationError", Convert.ToInt32(Globals.ClientId), Globals.LanguageCode.ToString()), (int)LoggingProcess.LogType.Error, Globals);
                throw;
            }

        }

        public static void CreateDairy(Globals Globals, ImportToolDataModel list)
        {
            string sdiarynotes;
            ((IDictionary<string, object>)list.InputObject).TryGetValue("validationEntryName", out object validationEntryName);
            ((IDictionary<string, object>)list.InputObject).TryGetValue("warningEntryName", out object warningEntryName);

            if (!string.IsNullOrEmpty(Globals.Metadata.AttachTableToDiary))
            {
                if (list.Errors.TryGetValue(Globals.ValidationErrors, out List<string> value) && (value.Count > 0) && (((IDictionary<string, object>)list.InputObject).TryGetValue("dairyRecordId", out object dairyRecordId) && ((IDictionary<string, object>)list.InputObject).TryGetValue((string)dairyRecordId, out object RecordId)))
                {
                    sdiarynotes = String.Join(Environment.NewLine, list.Errors[Globals.ValidationErrors].ToArray());
                    SendDiaryForValidationWarning(Globals, list, RecordId, sdiarynotes, (string)validationEntryName,true);
                }
                if (list.Errors.TryGetValue(Globals.ValidationWarnings, out List<string> Warningvalue) && (Warningvalue.Count > 0) && (((IDictionary<string, object>)list.InputObject).TryGetValue("dairyRecordId", out object WarningdairyRecordId) && ((IDictionary<string, object>)list.InputObject).TryGetValue((string)WarningdairyRecordId, out object WarningRecordId)))
                {
                    sdiarynotes = String.Join(Environment.NewLine, list.Errors[Globals.ValidationWarnings].ToArray());
                    SendDiaryForValidationWarning(Globals, list, WarningRecordId, sdiarynotes, (string)warningEntryName,true);
                }
            }
            else
            {
                if (list.Errors.TryGetValue(Globals.ValidationErrors, out List<string> value) && (value.Count > 0))
                {
                    sdiarynotes = String.Join(Environment.NewLine, list.Errors[Globals.ValidationErrors].ToArray());
                    SendDiaryForValidationWarning(Globals, list, "", sdiarynotes, (string)validationEntryName);
                }
                if (list.Errors.TryGetValue(Globals.ValidationWarnings, out List<string> Warningvalue) && (Warningvalue.Count > 0))
                {
                    sdiarynotes = String.Join(Environment.NewLine, list.Errors[Globals.ValidationWarnings].ToArray());
                    SendDiaryForValidationWarning(Globals, list, "", sdiarynotes, (string)warningEntryName);
                }
            }
            
        }

        public static void SendDiaryForValidationWarning(Globals Globals, ImportToolDataModel list, object RecordId, string sdiarynotes, string entryName, bool IsAttached = false)
        {
            int AttachTableId =0;

            if (!string.IsNullOrEmpty((string)RecordId))
            {
                AttachTableId = Convert.ToInt32((string)RecordId);
            }


            if (string.IsNullOrEmpty(entryName))
            {
                entryName = Globals.ImportTaskType + " Job for Job Id " + Globals.JobId + "  failed.";
            }

            ((IDictionary<string, object>)list.InputObject).TryGetValue("rmUserID", out object rmUserID);

            SendDairy(Globals, sdiarynotes, Globals.Metadata.AttachTableToDiary, AttachTableId, entryName, (string)rmUserID, IsAttached);
            
        }

        public static dynamic SendDairy(Globals Globals, string sdiarynotes, string table, int recordId, string entryName, string AssignedUser, bool IsAttached = false)
        {
            CommonService Common = null;
            Common = new CommonService();

            
            SysExData sysExData = new SysExData
            {
                AttachTable = table,
                AttachRecordid = recordId,
            };
            sysExData.AssignedUserList = new List<LookupAssignedUser>();
            if (Globals.DiaryNotificationToUser)
            {
                sysExData.AssignedUserList = GetUserList(Globals, AssignedUser);
            }
            if (Globals.DiaryNotificationToAdj && AssignedUser != "0")
            {
                sysExData.AssignedUserList.Add(GetAssignedUser(AssignedUser));
            }

            sysExData.ActivityList = new List<LookupValue>();
            LookupValue lookupWorkActivity = new LookupValue();
            lookupWorkActivity.Id = "0";
            lookupWorkActivity.Desc = Globals.Metadata.DiaryActivityDesc;
            sysExData.ActivityList.Add(lookupWorkActivity);
            sysExData.CalledBy = "creatediary";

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
                IsAttached = IsAttached,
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
            return Common.CallAPI(sURL, "POST", wpaDiaryEntry, Globals).Result;
        }

        public static LookupAssignedUser GetAssignedUser(string AssignedUser)
        {
            LookupAssignedUser objuser = new LookupAssignedUser();
            objuser.UserID = AssignedUser;
            objuser.Type = "U";

            return objuser; 
        }

        public static List<LookupAssignedUser> GetUserList(Globals Globals, string AssignedUser)
        {
            List<LookupAssignedUser> AssignedUserList = new List<LookupAssignedUser>();
            
            foreach (UserGroup user in Globals.DiaryUser)
            {
                    LookupAssignedUser objuser = new LookupAssignedUser();
                    
                    if (user.Type == "user")
                    {
                        objuser.UserID = user.Id.ToString();
                        objuser.Type = "U";
                    }
                    else
                    {
                        objuser.GroupID = user.Id.ToString();
                        objuser.Type = "G";
                    }
                    AssignedUserList.Add(objuser);
            }

            return AssignedUserList;
        }

    }
}
