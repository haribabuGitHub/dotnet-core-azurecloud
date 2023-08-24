namespace Claims.Infrastructure
{

    using Claims.Cache;
    using Claims.Common;
    using Claims.DataModel;
    using Claims.Db;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Claims.Security.RMApp;
    using System;
    using System.Collections;
    using System.Collections.Generic;

    /// <summary>
    /// The event form class.
    /// </summary>
    public class EventForm : DataEntryFormBase
    {
        /// <summary>
        /// The class name
        /// </summary>
        private const string CLASS_NAME = "Event";

        /// <summary>
        /// The rmo event osha
        /// </summary>
        private const int RMO_EVENT_OSHA = 12500;

        /// <summary>
        /// The rmo event psodata
        /// </summary>
        private const int RMO_EVENT_PSODATA = 1220400185;

        /// <summary>
        /// The object limits
        /// </summary>
        private readonly UserLoginLimits objLimits = null;

        /// <summary>
        /// The s language code
        /// </summary>
        private readonly string sLangCode;

        /// <summary>
        /// The close diaries
        /// </summary>
        private bool closeDiaries = false;

        /// <summary>
        /// The event identifier
        /// </summary>
        private int eventId = 0;

        /// <summary>
        /// The s user close diary
        /// </summary>
        private string sUserCloseDiary = "false";

        /// <summary>
        /// Initializes a new instance of the <see cref="EventForm"/> class.
        /// </summary>
        /// <param name="formDataAdaptor">The form data adaptor.</param>
        public EventForm(FormDataAdaptor formDataAdaptor)
            : base(formDataAdaptor)
        {
            base.m_ClassName = CLASS_NAME;
            objLimits = new UserLoginLimits(Adaptor.UserLogin);
            sLangCode = Convert.ToString(formDataAdaptor.UserLogin.objUser.NlsCode);
        }

        /// <summary>
        /// Gets the object cache.
        /// </summary>
        /// <value>
        /// The object cache.
        /// </value>
        private LocalCache Cache
        {
            get
            {
                return objData.Context.LocalCache;
            }
        }

        /// <summary>
        /// Gets the object event.
        /// </summary>
        /// <value>
        /// The object event.
        /// </value>
        private Event EventData
        {
            get
            {
                return objData as Event;
            }
        }

        /// <summary>
        /// After the delete.
        /// </summary>
        public override void AfterDelete()
        {
            base.AfterDelete();
            if (eventId != 0)
            {
                EventData.Context.DbConnLookup.ExecuteNonQuery(
                   string.Format(@"DELETE FROM COMMENTS_TEXT
                WHERE ATTACH_RECORDID = {0} AND ATTACH_TABLE = 'EVENT'", eventId));
                CreateSysExData("eventId", eventId);
            }
        }

        /// <summary>
        /// After the save.
        /// </summary>
        public override void AfterSave()
        {
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>
        {
            { "CompleteDate", Conversion.GetDate(Conversion.GetOverRideDate(base.ClientId, this.m_fda.UserLogin.Configuration, this.m_fda.UserLogin.ConnectionStrings).Date.ToShortDateString()) },
            { "EventId", EventData.EventId },
            { "DiaryStatus", EventData.Context.LocalCache.GetCodeId("O", "DIARY_STATUS") },
        };
            base.AfterSave();
            if (closeDiaries && sUserCloseDiary == "true")
                DbFactory.ExecuteNonQuery(EventData.Context.DbConn.ConnectionString,
                    "UPDATE WPA_DIARY_ENTRY SET STATUS_OPEN = 0 , COMPLETE_DATE = ~CompleteDate~  WHERE ATTACH_RECORDID = ~EventId~ AND ATTACH_TABLE = 'EVENT'  AND DIARY_STATUS = ~DiaryStatus~", sqlParameters);
            closeDiaries = false;
        }

        /// <summary>
        /// Before the delete.
        /// </summary>
        /// <param name="Cancel">if set to <c>true</c> [cancel].</param>
        public override void BeforeDelete(ref bool Cancel)
        {
            eventId = EventData.EventId;
        }

        /// <summary>
        /// Before the save.
        /// </summary>
        /// <param name="Cancel">if set to <c>true</c> [cancel].</param>
        public override void BeforeSave(ref bool Cancel)
        {
            Dictionary<string, object> sqlParameters = new Dictionary<string, object>
        {
            { "eventId", EventData.EventId },
        };
            base.BeforeSave(ref Cancel);

            if (EventData.Context.InternalSettings.SysSettings.EVTypeAccFlag && objLimits != null && !objLimits.EventTypeCreateAllowed(EventData.EventTypeCode))//If UserLimits Enabled...
            {
                Errors.Add(Globalization.GetString("SaveError", base.ClientId, sLangCode),
                    string.Format(Globalization.GetString("Save.UserLimitFailed", base.ClientId, sLangCode), Cache.GetCodeDesc(EventData.EventTypeCode), base.Adaptor.UserLogin.objUser.NlsCode),
                    BusinessAdaptorErrorType.Error);
                Cancel = true;
                return;
            }

            if (m_fda.UserLogin.objRiskmasterDatabase.Status && this.EventData.EventId != 0 && this.EventData.DeptEid != Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(this.EventData.Context.DbConn.ConnectionString, "SELECT DEPT_EID FROM EVENT WHERE EVENT_ID=~eventId~", sqlParameters), base.ClientId) && !m_fda.UserLogin.IsAllowedEx(this.SecurityId, FormBase.RMO_EVENT_CHANGE_DEPARTMENT))//Is Security Enabled
            {
                Errors.Add(Globalization.GetString("SaveError", base.ClientId, sLangCode),
                string.Format(Globalization.GetString("Save.DeptChangeFailed", base.ClientId, sLangCode)),
                BusinessAdaptorErrorType.Error);
                Cancel = true;
                return;
            }

            if (EventData.TimeOfEvent == "" && EventData.Context.InternalSettings.SysSettings.DefaultTimeFlag != -1)
            {
                EventData.TimeOfEvent = "12:00 AM";
            }
            if (EventData.TimeReported == "" && EventData.Context.InternalSettings.SysSettings.DefaultTimeFlag != -1)
            {
                EventData.TimeReported = "12:00 AM";
            }

            closeDiaries = (EventData.EventId != 0
                            && EventData.EventStatusCode != Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(EventData.Context.DbConn.ConnectionString, "SELECT EVENT_STATUS_CODE FROM EVENT WHERE EVENT_ID=~eventId~", sqlParameters), base.ClientId)
                            && Cache.GetRelatedCodeId(EventData.EventStatusCode) == 8);
            sUserCloseDiary = GetSysExDataNodeText("CloseDiary");
            if (Adaptor.UserLogin.objRiskmasterDatabase.OrgSecFlag && Adaptor.UserLogin.objRiskmasterDatabase.ConfClaimFlag == -1)
            {
                this.UpdateConfidentialRecordUsers();
            }
        }

        /// <summary>
        /// Gets the trim hash table.
        /// </summary>
        /// <returns>The trim hash table.</returns>
        public override Hashtable GetTrimHashTable()
        {
            Hashtable ht = new Hashtable
        {
            { "Comments", "Comments" },
            { "HTMLComments", "HTMLComments" },
            { "PiList", "PiList" },
            { "ProgressNoteList", "ProgressNoteList" },
            { "EventOsha", "EventOsha" },
            { "EventFallIndicator", "EventFallIndicator" },
            { "EventMedwatch", "EventMedwatch" },
            { "EventSentinel", "EventSentinel" },
            { "ClaimList", "ClaimList" },
        };
            return ht;
        }

        /// <summary>
        /// Called when [update form].
        /// </summary>
        public override void OnUpdateForm()
        {
            if (!Adaptor.UserLogin.IsAllowedEx(RMBEventNotesEvent) && !KillNodes.Contains("comments"))
            {
                AddKillNode("comments");
            }

            base.OnUpdateForm();
            AddKillNode("medwatch");
            string sCaption = string.Empty;
            string sTmp = string.Empty;
            if (EventData.Context.InternalSettings.SysSettings.DefaultTimeFlag == -1)
            {
                ModifyControlProperties("SysNotReqNew", "value", "eventnumber");
            }

            if (this.CurrentAction == EnumFormActionType.AddNew)
            {
                ResetSysExData("NewEvent", "1");
            }

            CodeType eventCat = new CodeType
            {
                Id = Convert.ToInt32(DbFactory.ExecuteScalar(EventData.Context.DbConn.ConnectionString,
                    $"SELECT C2.CODE_ID FROM CODES C1 JOIN CODES C2 ON C1.RELATED_CODE_ID = C2.CODE_ID WHERE C1.CODE_ID = {this.EventData.EventIndCode}")),
            };

            int eventDisplayId = Convert.ToInt32(DbFactory.ExecuteScalar(EventData.Context.DbConn.ConnectionString,
                        string.Format("SELECT SYS_EVENT_CAT.DISPLAY_ID FROM SYS_EVENT_CAT JOIN CODES ON SYS_EVENT_CAT.EVENT_CAT_CODE = CODES.RELATED_CODE_ID WHERE CODES.CODE_ID = {0}", this.EventData.EventIndCode)));

            string catShortCode = string.Empty;
            string catCodeDesc = string.Empty;
            bool bIsAnyClaimHavePolicy = false;
            Cache.GetCodeInfo(eventCat.Id, ref catShortCode, ref catCodeDesc);
            eventCat.ShortCode = catShortCode;
            eventCat.Desc = catCodeDesc;

            ResetSysExData("eventCat", eventCat);
            string sNewEvent = GetSysExDataNodeText("NewEvent");
            if (EventData.Context.InternalSettings.SysSettings.EVTypeAccFlag && objLimits != null && !EventData.IsNew && !objLimits.EventTypeAccessAllowed(EventData.EventTypeCode) && sNewEvent != "1")
            {
                ResetSysExData("NewEvent", "0");
                Errors.Add("LimitError",
                string.Format(Globalization.GetString("Access.Event.UserLimitFailed", base.ClientId, sLangCode), Cache.GetCodeDesc(EventData.EventTypeCode), base.Adaptor.UserLogin.objUser.NlsCode),
                BusinessAdaptorErrorType.SystemError);
                return;
            }

            switch (eventDisplayId)
            {
                case (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Medication:
                case (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Equipment: //Medication or Equipment
                    AddKillNode("btnFallInfo");
                    AddKillNode("btnUXFallInfo");
                    AddDisplayNode("btnMedWatch");
                    AddDisplayNode("medwatch");
                    break;

                case (int)Constants.EVENT_CATEGORY_DISPLAY_ID.Fall:
                    AddKillNode("btnMedWatch");
                    AddDisplayNode("btnFallInfo");
                    AddDisplayNode("btnUXFallInfo");
                    break;

                default:
                    AddKillNode("btnFallInfo");
                    AddKillNode("btnUXFallInfo");
                    AddKillNode("btnMedWatch");
                    break;
            }

            int eventIndCode = Convert.ToInt32(DbFactory.ExecuteScalar(EventData.Context.DbConnLookup.ConnectionString,
                               string.Format("SELECT EVENT_IND_CODE FROM SYS_SENT_EVENT WHERE EVENT_IND_CODE ={0}", this.EventData.EventIndCode)));

            if (eventIndCode.Equals(0))
            {
                AddKillNode("btnSentinel");
            }
            else
            {
                AddDisplayNode("btnSentinel");
            }

            this.OnUpdateFormBreak1(ref sCaption, ref sTmp);

            ResetSysExData("SubTitle", sCaption);
            ModifyControlProperties("formsubtitle", "title", sCaption);
            AddKillNode("physicianadvisorreview");
            AddKillNode("committeedepartmentreview");
            AddKillNode("qualitymanagerreview");
            AddKillNode("initialreviewlight");
            AddKillNode("physicianadvisorreviewlight");
            AddKillNode("committeedepartmentreviewlight");
            AddKillNode("qualitymanagerreviewlight");
            ResetSysExData("AllCodes", m_fda.Factory.Context.LocalCache.GetAllParentCodesForClosedEvents(241, m_fda.Factory.Context.RMDatabase.DataSourceId)); //Done changes in Application.cs
            ResetSysExData("closeDiary", "false");
            int iNumDiary = Conversion.CastToType<int>(DbFactory.ExecuteScalar(EventData.Context.DbConnLookup.ConnectionString,
                               string.Format("SELECT COUNT(1) FROM WPA_DIARY_ENTRY WHERE STATUS_OPEN<>0 AND ATTACH_RECORDID = {0} AND ATTACH_TABLE = 'EVENT'", this.EventData.EventId)).ToString(), out _);
            ResetSysExData("containsOpenDiaries", iNumDiary > 0);

            this.OnUpdateFormBreak2();
            this.OnUpdateFormBreak3(ref bIsAnyClaimHavePolicy);
            this.OnUpdateFormBreak4();
            CreateSysExData("UseLegacyComments", Convert.ToString(EventData.Context.InternalSettings.SysSettings.UseLegacyComments));
            CreateSysExData("hdnselectedpermsusers");
            this.OnUpdateFormBreak5();
            this.OnUpdateFormBreak6(ref bIsAnyClaimHavePolicy);

            int Attachment = RMO_ATTACHMENT;
            int Annotate = RMO_ATTACHMENT_ANNOTATE;
            int addAttachment = RMO_ATTACHMENT_ADD;
            if (EventData.Context.InternalSettings.SysSettings.UseXybionDocumentInterface || !Adaptor.UserLogin.IsAllowedEx(this.m_SecurityId, Attachment) || !Adaptor.UserLogin.IsAllowedEx((this.m_SecurityId + Attachment) * 100 + Annotate) || !Adaptor.UserLogin.IsAllowedEx((this.m_SecurityId + Attachment) * 100 + addAttachment))
            {
                AddKillNode("annotate");
            }

            if (EventData.Context.InternalSettings.SysSettings.DeleteAllClaimDiaries == 0)
            {
                ResetSysExData("DeleteAllClaimDiaries", "false");
            }
            else
            {
                ResetSysExData("DeleteAllClaimDiaries", "true");
            }
        }

        public override void OnUpdateObject()
        {
            base.OnUpdateObject();
            string userid = GetSysExDataNodeText("hdnselectedpermsusers");
            if (Adaptor.UserLogin.objRiskmasterDatabase.OrgSecFlag && Adaptor.UserLogin.objRiskmasterDatabase.ConfClaimFlag < 0 && userid != "0")
            {
                base.m_DataChanged = true;
            }
        }

        /// <summary>
        /// Called when [validate].
        /// </summary>
        /// <param name="Cancel">if set to <c>true</c> [cancel].</param>
        public override void OnValidate(ref bool Cancel)
        {
            bool bError = false;
            string sToday = Conversion.ToDbDate(this.SystemDate);
            string sTime = Conversion.GetTime(System.DateTime.Now.ToShortTimeString());
            string sOrgLevelToday = Conversion.ToDbDate(this.SystemDate);
            int iFacilityID = 0;
            DateTime dtOrgLevelCurrentDateTime = this.SystemDate;
            string sOrgLevelCurrentTime = string.Empty;
            DateTime dtTemp = this.SystemDate.ToUniversalTime();
            int iTimeZoneTracking = 0;
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            string sSQL;
            if (!EventData.EventNumber.Equals(""))
            {
                if (EventData.EventId == 0)
                {
                    sSQL = string.Format("SELECT EVENT_ID FROM EVENT WHERE EVENT_NUMBER = {0}", "~EVENTNUMBER~");
                    dictParams.Add("EVENTNUMBER", EventData.EventNumber);
                }
                else
                {
                    sSQL = string.Format("SELECT EVENT_ID FROM EVENT WHERE EVENT_NUMBER = {0} and EVENT_ID <> {1} ", "~EVENTNUMBER~", "~EVENTID~");
                    dictParams.Add("EVENTNUMBER", EventData.EventNumber);
                    dictParams.Add("EVENTID", EventData.EventId.ToString());
                }

                object oEvent = DbFactory.ExecuteScalar(EventData.Context.DbConn.ConnectionString, sSQL, dictParams);
                if (oEvent != null)
                {
                    int iEventId = Conversion.CastToType<int>(oEvent.ToString(), out _);
                    if (iEventId != 0)
                    {
                        Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                                    string.Format(Globalization.GetString("Validation.EventAlreadyExists", base.ClientId, sLangCode), EventData.EventNumber.ToString()),
                                    BusinessAdaptorErrorType.Error);
                        bError = true;
                    }
                }
            }

            if (EventData.DeptEid == 0)
            {
                if (EventData.Context.InternalSettings.SysSettings.AutoPopulateDpt == -1)
                {
                    EventData.DeptEid = EventData.Context.InternalSettings.SysSettings.AutoFillDpteid;
                }
                else
                {
                    throw new RMAppException(string.Format(Globalization.GetString("Event.MandatoryField.Error", base.ClientId, sLangCode), "Department"));
                }
            }

            int orgTimeZoneLevel = EventData.Context.InternalSettings.SysSettings.OrgTimeZoneLevel;
            Tuple<int, DateTime, string, string> parameterTuple = new Tuple<int, DateTime, string, string>(orgTimeZoneLevel, dtTemp, sToday, sTime);
            OnValidateForm1(ref iFacilityID, ref iTimeZoneTracking, ref sOrgLevelToday, ref dtOrgLevelCurrentDateTime, ref sOrgLevelCurrentTime, ref bError, parameterTuple);
            OnValidateForm2(ref bError, ref iTimeZoneTracking, ref sOrgLevelToday, ref dtOrgLevelCurrentDateTime, parameterTuple);
            OnValidateForm3(ref bError, ref iTimeZoneTracking, ref sOrgLevelToday, sOrgLevelCurrentTime, dtOrgLevelCurrentDateTime, parameterTuple);
            OnValidateForm4(ref bError, ref iTimeZoneTracking, orgTimeZoneLevel, sOrgLevelToday, dtOrgLevelCurrentDateTime, parameterTuple);
            Cancel = OnValidateForm5(ref bError);
        }

        protected override void UpdateRecentRecords()
        {
            CommonHelper.UpdateRecentRecords(this.Adaptor.ConnectionString
                , this.Adaptor.UserLogin.UserId.ToString()
                , "event"
                , this.EventData.EventId
                , this.EventData.EventNumber, base.ClientId);
        }

        private void OnUpdateFormBreak1(ref string sCaption, ref string sTmp)
        {
            if (EventData.EventId != 0)
            {
                int captionLevel = EventData.Context.InternalSettings.SysSettings.EvCaptionLevel != 0
                    ? EventData.Context.InternalSettings.SysSettings.EvCaptionLevel
                    : 0;

                if (captionLevel < 1005 || captionLevel > 1012)
                {
                    captionLevel = 0;
                }

                if (captionLevel == 0)
                {
                    sCaption = "";
                }
                else if (captionLevel != 1012)
                {
                    sCaption = EventData.Context.InternalSettings.CacheFunctions.GetOrgParent(EventData.DeptEid, captionLevel, 0, ref captionLevel);//captionLevel discarded
                }
                else
                {
                    EventData.Context.InternalSettings.CacheFunctions.GetOrgInfo(EventData.DeptEid, ref sCaption, ref sTmp);
                    sCaption += " " + sTmp;
                }

                sCaption = sCaption[..Math.Min(sCaption.Length, 25)];
                PersonInvolved objPersonInvoled = EventData.PiList.GetPrimaryPi();

                sCaption = EventData.EventId != 0 && (objPersonInvoled is not null)
                    ? $" [{EventData.EventNumber} * {sCaption} * {objPersonInvoled.PiEntity.GetLastFirstName()}]"
                    : $" [{EventData.EventNumber} * {sCaption} * - ]";
            }
        }

        private void OnUpdateFormBreak2()
        {
            if (EventData.EventQM.IrDetermCode != 0)
            {
                KillNodes.Remove("initialreviewk");
                KillNodes.Remove("physicianadvisorreviewk");
                AddDisplayNode("initialreview");
                AddDisplayNode("physicianadvisorreview");
            }
            else if (EventData.EventQM.PaDetermCode == 0 && EventData.EventQM.CdDetermCode == 0 && EventData.EventQM.QmDetermCode == 0)
            {
                KillNodes.Remove("physicianadvisorreviewlightk");
                KillNodes.Remove("committeedepartmentreviewlightk");
                KillNodes.Remove("qualitymanagerreviewlightk");
                AddDisplayNode("physicianadvisorreviewlight");
                AddDisplayNode("committeedepartmentreviewlight");
                AddDisplayNode("qualitymanagerreviewlight");
            }

            if (EventData.EventQM.PaDetermCode != 0)
            {
                KillNodes.Remove("initialreviewk");
                KillNodes.Remove("physicianadvisorreviewk");
                KillNodes.Remove("committeedepartmentreviewk");
                AddDisplayNode("initialreview");
                AddDisplayNode("physicianadvisorreview");
                AddDisplayNode("committeedepartmentreview");
            }
            else
            {
                if (EventData.EventQM.QmDetermCode == 0 && EventData.EventQM.CdDetermCode == 0)
                {
                    KillNodes.Remove("committeedepartmentreviewlight");
                    KillNodes.Remove("qualitymanagerreviewlight");
                    AddDisplayNode("committeedepartmentreviewlight");
                    AddDisplayNode("qualitymanagerreviewlight");
                }
            }

            if (EventData.EventQM.CdDetermCode != 0)
            {
                KillNodes.Remove("initialreviewk");
                KillNodes.Remove("physicianadvisorreviewk");
                KillNodes.Remove("committeedepartmentreviewk");
                KillNodes.Remove("qualitymanagerreviewk");
                AddDisplayNode("initialreview");
                AddDisplayNode("physicianadvisorreview");
                AddDisplayNode("committeedepartmentreview");
                AddDisplayNode("qualitymanagerreview");
            }
            else
            {
                if (EventData.EventQM.QmDetermCode == 0)
                {
                    KillNodes.Remove("qualitymanagerreviewlightk");
                    AddDisplayNode("qualitymanagerreviewlight");
                }
            }

            if (EventData.EventQM.QmDetermCode != 0)
            {
                KillNodes.Remove("initialreviewk");
                KillNodes.Remove("physicianadvisorreviewk");
                KillNodes.Remove("committeedepartmentreviewk");
                KillNodes.Remove("qualitymanagerreviewk");
                AddDisplayNode("initialreview");
                AddDisplayNode("physicianadvisorreview");
                AddDisplayNode("committeedepartmentreview");
                AddDisplayNode("qualitymanagerreview");
            }

        }

        private void OnUpdateFormBreak3(ref bool bIsAnyClaimHavePolicy)
        {
            if ((EventData.EventId == 0 && !EventData.Context.RMUser.IsAllowedEx(this.SecurityId, RMO_ALLOW_ENTRY_EVENT_NUM)) || (EventData.EventId != 0 && !EventData.Context.RMUser.IsAllowedEx(this.SecurityId, RMO_ALLOW_EDIT_EVENT_NUM)))
            {
                AddReadOnlyNode("eventnumber");
            }

            bIsAnyClaimHavePolicy = Convert.ToInt64(objData.Context.DbConnLookup.ExecuteScalar(string.Format("SELECT COUNT(1) FROM CLAIM_X_POLICY INNER JOIN CLAIM ON CLAIM_X_POLICY.CLAIM_ID = CLAIM.CLAIM_ID WHERE EVENT_ID = {0}", EventData.EventId))) > 0;
            CreateSysExData("IsAnyClaimHavePolicy", Convert.ToString(bIsAnyClaimHavePolicy));
            if (!EventData.Context.RMUser.IsAllowedEx(this.SecurityId, FormBase.RMO_SHOW_QUALITY_MANAGEMENT_TAB))
            {
                AddKillNode("qualitymanagement");
            }

            if (!EventData.Context.RMUser.IsAllowedEx(this.SecurityId, FormBase.RMO_LAUNCH_CLAIM_FROM_EVENT_SCREEN))
            {
                AddKillNode("btnClaim");
            }

            if (base.ModuleSecurityEnabled)
            {
                if (!EventData.Context.RMUser.IsAllowedEx(RMO_EVENT_OSHA))
                {
                    AddKillNode("btnOSHA");
                }

                if (!EventData.Context.RMUser.IsAllowedEx(RMO_EVENT_MEDWATCH))
                {
                    AddKillNode("btnMedWatch");
                }

                if (!EventData.Context.RMUser.IsAllowedEx(RMO_PERSONS_INVOLVED))
                {
                    AddKillNode("associated-personinvolvedlist");
                }
            }

            if (EventData.EventQM.EventId == 0)
            {
                EventData.EventQM.EventId = EventData.EventId;
            }

            if (EventData.EventMedwatch.EventId == 0)
            {
                EventData.EventMedwatch.EventId = EventData.EventId;
            }
            CreateSysExData("EventOnPremiseChecked", "false");
        }

        private void OnUpdateFormBreak4()
        {
            if (GetSysExDataNodeText("EventOnPremiseChecked").Equals("true", StringComparison.InvariantCultureIgnoreCase))
            {
                PopulateEventDetailLocation(EventData);
                ResetSysExData("EventOnPremiseChecked", "false");
            }
            int iDbData = EventData.Context.InternalSettings.SysSettings.QualityMgtFlag;
            if (iDbData == 0)
            {
                AddKillNode("qualitymanagement");
            }

            bool isOhSet = false;
            if (EventData.DeptEid > 0)
            {
                using DbReader rdr = DbFactory.ExecuteReader(EventData.Context.DbConn.ConnectionString, string.Format("SELECT * FROM ORG_HIERARCHY WHERE DEPARTMENT_EID = {0}", this.EventData.DeptEid.ToString()));
                while (rdr.Read())
                {
                    isOhSet = true;
                    ResetSysExData("OH_FACILITY_EID", rdr.GetInt("FACILITY_EID").ToString());
                    ResetSysExData("OH_LOCATION_EID", rdr.GetInt("LOCATION_EID").ToString());
                    ResetSysExData("OH_DIVISION_EID", rdr.GetInt("DIVISION_EID").ToString());
                    ResetSysExData("OH_REGION_EID", rdr.GetInt("REGION_EID").ToString());
                    ResetSysExData("OH_OPERATION_EID", rdr.GetInt("OPERATION_EID").ToString());
                    ResetSysExData("OH_COMPANY_EID", rdr.GetInt("COMPANY_EID").ToString());
                    ResetSysExData("OH_CLIENT_EID", rdr.GetInt("CLIENT_EID").ToString());
                }
            }

            if (!isOhSet)
            {
                ResetSysExData("OH_FACILITY_EID", "0");
                ResetSysExData("OH_LOCATION_EID", "0");
                ResetSysExData("OH_DIVISION_EID", "0");
                ResetSysExData("OH_REGION_EID", "0");
                ResetSysExData("OH_OPERATION_EID", "0");
                ResetSysExData("OH_COMPANY_EID", "0");
                ResetSysExData("OH_CLIENT_EID", "0");
            }
        }

        private void OnUpdateFormBreak5()
        {
            if (!(Adaptor.UserLogin.objRiskmasterDatabase.OrgSecFlag && Adaptor.UserLogin.objRiskmasterDatabase.ConfClaimFlag == -1))
            {
                AddKillNode("confrecflag");
            }

            if ((EventData.Context.InternalSettings.SysSettings.UsePSOReportingSys))
            {
                if (!EventData.Context.RMUser.IsAllowedEx(RMO_EVENT_PSODATA))
                {
                    AddKillNode("psodata");
                }

                List<string> eventTypeValues = new List<string>();
                using (DbReader objReader = DbFactory.ExecuteReader(EventData.Context.DbConn.ConnectionString, "SELECT EVENT_TYPE_CODE FROM SYS_EVENT_TYPE_PSO"))
                {
                    while (objReader.Read())
                    {
                        eventTypeValues.Add(Convert.ToString(objReader.GetValue("EVENT_TYPE_CODE")));
                    }
                }

                string sEvtTypeValues = string.Join(" ", eventTypeValues);
                ResetSysExData("PSO_EVENT_TYPES", sEvtTypeValues);
                SetPSORowIDs();
            }
            else
            {
                AddKillNode("psodata");
            }

            ResetSysExData("hdnselectedpermsusers", "0");

            if (EventData.ConfRecFlag && (!base.Adaptor.UserLogin.IsOrgSecAdmin))
            {
                AddReadOnlyNode("confrecflag");
            }

            ResetSysExData("isAutoPopulateDpt", EventData.Context.InternalSettings.SysSettings.AutoPopulateDpt.ToString());
            AddKillNode("eventexplorer");

            if (EventData.Context.InternalSettings.SysSettings.AutoPopulateDpt == 0)
            {
                ModifyControlProperties("depteid", "required", "yes");
            }
        }

        private void OnUpdateFormBreak6(ref bool bIsAnyClaimHavePolicy)
        {
            if (bIsAnyClaimHavePolicy)
            {
                Dictionary<string, object> sqlParameters = new Dictionary<string, object>();
                int iClaimId = 0;
                int iPrimaryPolicyId = 0;
                sqlParameters.Add("PrimaryPolicyId", iPrimaryPolicyId);
                sqlParameters.Add("ClaimId", iClaimId);
                string sTransStatus = "false";

                using DbReader rdr = DbFactory.ExecuteReader(EventData.Context.DbConn.ConnectionString, string.Format("SELECT * FROM CLAIM WHERE EVENT_ID={0}", this.EventData.EventId.ToString()));
                while (rdr.Read())
                {
                    iClaimId = rdr.GetInt("CLAIM_ID");
                    iPrimaryPolicyId = rdr.GetInt("PRIMARY_POLICY_ID");
                    if (iPrimaryPolicyId == 0)
                    {
                        break;
                    }
                    else
                    {
                        this.OnUpdateFormBreak7(iClaimId, ref sTransStatus);
                        CreateSysExData("TransStatus", sTransStatus);
                        if (string.Compare(sTransStatus, "true", true) == 0 && !EventData.Context.InternalSettings.SysSettings.EditclaimEvtDate && !EventData.IsNew)
                        {
                            AddReadOnlyNode("dateofevent");
                        }
                    }
                }
            }
        }

        private void OnUpdateFormBreak7(int iClaimId, ref string sTransStatus)
        {
            int iTransCount = Convert.ToInt32(DbFactory.ExecuteScalar(EventData.Context.DbConn.ConnectionString, string.Format("SELECT COUNT(1) FROM RESERVE_CURRENT WHERE CLAIM_ID ={0}", iClaimId.ToString())));
            if (iTransCount > 0 && EventData.Context.InternalSettings.SysSettings.UsePolicyInterface)
            {
                sTransStatus = "true";
            }
            if (sTransStatus == "false")
            {
                iTransCount = Convert.ToInt32(DbFactory.ExecuteScalar(EventData.Context.DbConn.ConnectionString, string.Format("SELECT COUNT(1) FROM FUNDS WHERE FUNDS.CLAIM_ID ={0}", iClaimId.ToString())));
                if (iTransCount > 0 && EventData.Context.InternalSettings.SysSettings.UsePolicyInterface)
                {
                    sTransStatus = "true";
                }
            }
            if (sTransStatus == "false")
            {
                iTransCount = Convert.ToInt32(DbFactory.ExecuteScalar(EventData.Context.DbConn.ConnectionString, string.Format("SELECT COUNT(1) FROM FUNDS_AUTO WHERE FUNDS_AUTO.CLAIM_ID  ={0}", iClaimId.ToString())));
                if (iTransCount > 0 && EventData.Context.InternalSettings.SysSettings.UsePolicyInterface)
                {
                    sTransStatus = "true";
                }
            }
        }

        private void OnValidateForm1(ref int iFacilityID, ref int iTimeZoneTracking, ref string sOrgLevelToday, ref DateTime dtOrgLevelCurrentDateTime, ref string sOrgLevelCurrentTime, ref bool bError, Tuple<int, DateTime, string, string> parameterTuple)
        {
            string sSQL;
            int orgTimeZoneLevel = parameterTuple.Item1;
            DateTime dtTemp = parameterTuple.Item2;
            Dictionary<string, string> dictParams = new Dictionary<string, string>();
            if (orgTimeZoneLevel != 0)
            {
                sSQL = @"SELECT ";

                sSQL = orgTimeZoneLevel switch
                {
                    1005 => sSQL + "CLIENT_EID",
                    1006 => sSQL + "COMPANY_EID",
                    1007 => sSQL + "OPERATION_EID",
                    1008 => sSQL + "REGION_EID",
                    1009 => sSQL + "DIVISION_EID",
                    1010 => sSQL + "LOCATION_EID",
                    1011 => sSQL + "FACILITY_EID",
                    _ => sSQL + "DEPARTMENT_EID",
                };
                sSQL += " FROM ORG_HIERARCHY WHERE DEPARTMENT_EID =~deptEid~";

                dictParams.Add("deptEid", EventData.DeptEid.ToString());
                if (DbFactory.ExecuteScalar(EventData.Context.DbConn.ConnectionString, sSQL, dictParams) != null)
                {
                    iFacilityID = Conversion.ConvertStrToInteger(DbFactory.ExecuteScalar(EventData.Context.DbConn.ConnectionString, sSQL, dictParams).ToString());
                }

                sSQL = @"SELECT TIME_ZONE_TRACKING FROM ENTITY WHERE ENTITY_ID =~facilityID~ ";
                dictParams.Clear();
                dictParams.Add("facilityID", iFacilityID.ToString());
                iTimeZoneTracking = Conversion.ConvertObjToInt(DbFactory.ExecuteScalar(EventData.Context.DbConn.ConnectionString, sSQL, dictParams), base.ClientId);
                if (iTimeZoneTracking != 0 && orgTimeZoneLevel != 0)
                {
                    sSQL = @"SELECT SHORT_CODE FROM CODES WHERE CODE_ID=
                        (SELECT TIME_ZONE_CODE FROM ENTITY WHERE ENTITY_ID=~facilityID~" + ")";
                    string sTimeZone = DbFactory.ExecuteScalar(EventData.Context.DbConn.ConnectionString, sSQL, dictParams).ToString();
                    dtOrgLevelCurrentDateTime = Conversion.ConvertGMTToOrgHierarchyTime(sTimeZone, dtTemp);
                    sOrgLevelToday = Conversion.ToDbDate(dtOrgLevelCurrentDateTime);
                    sOrgLevelCurrentTime = Conversion.ToDbTime(dtOrgLevelCurrentDateTime);
                }
            }

            OnValidateFormErrorMethod(ref bError, ref iTimeZoneTracking, sOrgLevelToday, orgTimeZoneLevel, sOrgLevelCurrentTime, dtOrgLevelCurrentDateTime, parameterTuple);
        }

        private void OnValidateForm2(ref bool bError, ref int iTimeZoneTracking, ref string sOrgLevelToday, ref DateTime dtOrgLevelCurrentDateTime, Tuple<int, DateTime, string, string> parameterTuple)
        {
            string sToday = parameterTuple.Item3;
            int orgTimeZoneLevel = parameterTuple.Item1;
            if (iTimeZoneTracking != 0 && orgTimeZoneLevel != 0)
            {
                if (EventData.DateOfEvent.CompareTo(sOrgLevelToday) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                    string.Format(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId, sLangCode), Globalization.GetString("Field.EventDate", base.ClientId, sLangCode), dtOrgLevelCurrentDateTime.ToShortDateString()),
                    BusinessAdaptorErrorType.Error);
                    bError = true;
                }
            }
            else
            {
                if (EventData.DateOfEvent.CompareTo(sToday) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                    string.Format(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId, sLangCode), Globalization.GetString("Field.EventDate", base.ClientId, sLangCode), this.SystemDate.ToShortDateString()),
                    BusinessAdaptorErrorType.Error);
                    bError = true;
                }
            }

            if (EventData.InjuryFromDate != "" && EventData.InjuryToDate != "" && EventData.InjuryFromDate.CompareTo(EventData.InjuryToDate) > 0)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                string.Format(Globalization.GetString("Validation.MustBeLessThanInjuryToDate", base.ClientId, sLangCode), Globalization.GetString("Field.InjuryFromDate", base.ClientId, sLangCode), Conversion.ToDate(EventData.InjuryToDate).ToShortDateString()),
                BusinessAdaptorErrorType.Error);
                bError = true;
            }
        }

        private void OnValidateFormErrorMethod(ref bool bError, ref int iTimeZoneTracking, string sOrgLevelToday, int orgTimeZoneLevel, string sOrgLevelCurrentTime, DateTime dtOrgLevelCurrentDateTime, Tuple<int, DateTime, string, string> parameterTuple)
        {
            string sToday = parameterTuple.Item3;
            string sTime = parameterTuple.Item4;
            if (iTimeZoneTracking != 0 && orgTimeZoneLevel != 0)
            {
                if (EventData.DateOfEvent.CompareTo(sOrgLevelToday) == 0 && EventData.TimeOfEvent.CompareTo(sOrgLevelCurrentTime) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                    string.Format(Globalization.GetString("Field.TimeOfEvent", base.ClientId, sLangCode), dtOrgLevelCurrentDateTime.ToLongTimeString()),
                    BusinessAdaptorErrorType.Error);
                    bError = true;
                }
            }
            else
            {
                if (EventData.DateOfEvent.CompareTo(sToday) == 0 && EventData.TimeOfEvent.CompareTo(sTime) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                    string.Format(Globalization.GetString("Field.TimeOfEvent", base.ClientId, sLangCode), DateTime.Now.ToLongTimeString()),
                    BusinessAdaptorErrorType.Error);
                    bError = true;
                }
            }
        }

        private void OnValidateForm3(ref bool bError, ref int iTimeZoneTracking, ref string sOrgLevelToday, string sOrgLevelCurrentTime, DateTime dtOrgLevelCurrentDateTime, Tuple<int, DateTime, string, string> parameterTuple)
        {
            string sToday = parameterTuple.Item3;
            string sTime = parameterTuple.Item4;
            int orgTimeZoneLevel = parameterTuple.Item1;
            if (iTimeZoneTracking != 0 && orgTimeZoneLevel != 0)
            {
                if (EventData.DateReported.CompareTo(sOrgLevelToday) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        string.Format(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId, sLangCode), Globalization.GetString("Field.DateReported", base.ClientId, sLangCode), dtOrgLevelCurrentDateTime.ToShortDateString()),
                        BusinessAdaptorErrorType.Error);
                    bError = true;
                }

                if (EventData.DateReported.CompareTo(sOrgLevelToday) == 0 && EventData.TimeReported.CompareTo(sOrgLevelCurrentTime) > 0)//rsushilaggar MITS 24073 Date 03/11/2011
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                      string.Format(Globalization.GetString("Validation.MustBeLessThan", base.ClientId, sLangCode), Globalization.GetString("Field.EventTimeReported", base.ClientId, sLangCode), dtOrgLevelCurrentDateTime.ToLongTimeString()),
                      BusinessAdaptorErrorType.Error);
                    bError = true;
                }
            }
            else
            {
                if (EventData.DateReported.CompareTo(sToday) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        string.Format(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId, sLangCode), Globalization.GetString("Field.DateReported", base.ClientId, sLangCode), this.SystemDate.ToShortDateString()),
                        BusinessAdaptorErrorType.Error);
                    bError = true;
                }

                if (EventData.DateReported.CompareTo(sToday) == 0 && EventData.TimeReported.CompareTo(sTime) > 0)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        string.Format(Globalization.GetString("Validation.MustBeLessThan", base.ClientId, sLangCode), Globalization.GetString("Field.EventTimeReported", base.ClientId, sLangCode), System.DateTime.Now.ToLongTimeString()),
                        BusinessAdaptorErrorType.Error);

                    bError = true;
                }
            }
        }

        private void OnValidateForm4(ref bool bError, ref int iTimeZoneTracking, int orgTimeZoneLevel, string sOrgLevelToday, DateTime dtOrgLevelCurrentDateTime, Tuple<int, DateTime, string, string> parameterTuple)
        {
            string sToday = parameterTuple.Item3;
            if (EventData.DateReported.CompareTo(EventData.DateOfEvent) < 0)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                    string.Format(Globalization.GetString("Validation.MustBeGreaterThanEventDate", base.ClientId, sLangCode), Globalization.GetString("Field.DateReported", base.ClientId, sLangCode), Conversion.ToDate(EventData.DateOfEvent).ToShortDateString()),
                    BusinessAdaptorErrorType.Error);

                bError = true;
            }

            if (EventData.DateOfEvent.CompareTo(EventData.DateReported) == 0 && EventData.TimeReported.CompareTo(EventData.TimeOfEvent) < 0)
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                    string.Format(Globalization.GetString("Validation.MustBeGreaterThanEventTime", base.ClientId, sLangCode), Globalization.GetString("Field.EventTimeReported", base.ClientId, sLangCode), Conversion.ToDate(EventData.DateOfEvent + EventData.TimeOfEvent).ToLongTimeString()),
                    BusinessAdaptorErrorType.Error);

                bError = true;
            }

            if (EventData.DateCarrierNotif.CompareTo(EventData.DateOfEvent) < 0 && EventData.DateCarrierNotif != "")
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                    string.Format(Globalization.GetString("Validation.MustBeGreaterThanEventDate", base.ClientId, sLangCode), Globalization.GetString("Field.DateCarrierNotif", base.ClientId, sLangCode), Conversion.ToDate(EventData.DateOfEvent).ToShortDateString()),
                    BusinessAdaptorErrorType.Error);
                bError = true;
            }

            if (iTimeZoneTracking != 0 && orgTimeZoneLevel != 0)
            {
                if (EventData.DateCarrierNotif.CompareTo(sOrgLevelToday) > 0 && EventData.DateCarrierNotif != "")
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                       string.Format(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId, sLangCode), Globalization.GetString("Field.DateCarrierNotif", base.ClientId, sLangCode), dtOrgLevelCurrentDateTime.ToLongTimeString()),
                       BusinessAdaptorErrorType.Error);
                    bError = true;
                }
            }
            else
            {
                if (EventData.DateCarrierNotif.CompareTo(sToday) > 0 && EventData.DateCarrierNotif != "")
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        string.Format(Globalization.GetString("Validation.MustBeLessThanTodaysDate", base.ClientId, sLangCode), Globalization.GetString("Field.DateCarrierNotif", base.ClientId, sLangCode), SystemDate.ToShortDateString()),
                        BusinessAdaptorErrorType.Error);
                    bError = true;
                }
            }
        }

        private bool OnValidateForm5(ref bool bError)
        {
            if (EventData.DateCarrierNotif.CompareTo(EventData.DateReported) < 0 && EventData.DateCarrierNotif != "")
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                    string.Format(Globalization.GetString("Validation.MustBeGreaterThanReportedDate", base.ClientId, sLangCode), Globalization.GetString("Field.DateCarrierNotif", base.ClientId, sLangCode), Conversion.ToDate(EventData.DateReported).ToShortDateString()),
                    BusinessAdaptorErrorType.Error);
                bError = true;
            }

            if (EventData.DatePhysAdvised.CompareTo(EventData.DateOfEvent) < 0 && EventData.DatePhysAdvised != "")
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                    string.Format(Globalization.GetString("Validation.MustBeGreaterThanEventDate", base.ClientId, sLangCode), Globalization.GetString("Field.DatePhysAdvised", base.ClientId, sLangCode), Conversion.ToDate(EventData.DateOfEvent).ToShortDateString()),
                    BusinessAdaptorErrorType.Error);
                bError = true;
            }

            if (EventData.DateToFollowUp.CompareTo(EventData.DateOfEvent) < 0 && EventData.DateToFollowUp != "")
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                    string.Format(Globalization.GetString("Validation.MustBeGreaterThanEventDate", base.ClientId, sLangCode), Globalization.GetString("Field.DateToFollowUp", base.ClientId, sLangCode), Conversion.ToDate(EventData.DateOfEvent).ToShortDateString()),
                    BusinessAdaptorErrorType.Error);
                bError = true;
            }

            if (EventData.DateToFollowUp.CompareTo(EventData.DateReported) < 0 && EventData.DateToFollowUp != "")
            {
                Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                    string.Format(Globalization.GetString("Validation.MustBeGreaterThanReportedDate", base.ClientId, sLangCode), Globalization.GetString("Field.DateToFollowUp", base.ClientId, sLangCode), Conversion.ToDate(EventData.DateReported).ToShortDateString()),
                    BusinessAdaptorErrorType.Error);
                bError = true;
            }

            if (EventData.DeptEid > 0)
            {
                bool bValerror = IsValidOrganizationHierarchy();
                if (bValerror)
                {
                    Errors.Add(Globalization.GetString("ValidationError", base.ClientId, sLangCode),
                        "Selected Department Not Within Effective Date Range",
                        BusinessAdaptorErrorType.Error);
                    bError = true;
                }
            }
            return bError;
        }

        /// <summary>
        /// Determines whether [is valid organization hierarchy].
        /// </summary>
        /// <returns>
        ///   <c>true</c> if [is valid organization hierarchy]; otherwise, <c>false</c>.
        /// </returns>
        private bool IsValidOrganizationHierarchy()
        {
            string sSql = "SELECT TRIGGER_DATE_FIELD,EFF_START_DATE,EFF_END_DATE FROM "
    + "ENTITY E, ORG_HIERARCHY OH WHERE (E.ENTITY_ID = OH.CLIENT_EID OR E.ENTITY_ID = OH.COMPANY_EID "
    + "OR E.ENTITY_ID = OH.REGION_EID OR E.ENTITY_ID = OH.OPERATION_EID "
    + "OR E.ENTITY_ID = OH.DIVISION_EID OR E.ENTITY_ID = OH.LOCATION_EID "
    + "OR E.ENTITY_ID = OH.FACILITY_EID OR E.ENTITY_ID = OH.DEPARTMENT_EID) "
    + "AND OH.DEPARTMENT_EID="
    + EventData.DeptEid;
            using DbReader objReader = DbFactory.GetDbReader(EventData.Context.DbConn.ConnectionString, sSql);
            while (objReader.Read())
            {
                string sOrg_Trig = objReader.GetValue("TRIGGER_DATE_FIELD").ToString();
                if (!string.IsNullOrEmpty(sOrg_Trig))
                {
                    string sEff_start_dt = objReader.GetValue("EFF_START_DATE").ToString();
                    string sEff_end_dt = objReader.GetValue("EFF_END_DATE").ToString();
                    if (!(string.IsNullOrEmpty(sEff_start_dt) && string.IsNullOrEmpty(sEff_end_dt)))
                    {
                        return IsValidOrgHierarchy(sOrg_Trig, sEff_start_dt, sEff_end_dt);
                    }
                }
            }

            return (false);
        }

        private bool IsValidOrgHierarchy(string sOrg_Trig, string sEff_start_dt, string sEff_end_dt)
        {
            switch (sOrg_Trig)
            {
                case "EVENT.DATE_OF_EVENT":
                    if (!string.IsNullOrEmpty(sEff_start_dt) && EventData.DateOfEvent.CompareTo(sEff_start_dt) < 0)
                        return (true);
                    else if (!string.IsNullOrEmpty(sEff_end_dt) && EventData.DateOfEvent.CompareTo(sEff_end_dt) > 0)
                        return (true);
                    else
                        return false;

                case "SYSTEM_DATE":
                    string sSys_dt = Conversion.GetDate(Conversion.GetOverRideDate(base.ClientId, this.m_fda.UserLogin.Configuration, this.m_fda.UserLogin.ConnectionStrings).ToShortDateString());
                    if (!string.IsNullOrEmpty(sEff_start_dt) && sSys_dt.CompareTo(sEff_start_dt) < 0)
                        return (true);
                    else if (!string.IsNullOrEmpty(sEff_end_dt) && sSys_dt.CompareTo(sEff_end_dt) > 0)
                        return (true);
                    else
                        return false;
                default: return false;
            }
        }

        /// <summary>
        /// Added to set the PSO row ids
        /// </summary>
        private void SetPSORowIDs()
        {
            string sSQL = "SELECT EVT_PSO_ROW_ID FROM EVENT_PSO WHERE EVENT_ID = " + EventData.EventId;
            int iEventPsoRowId = EventData.Context.DbConnLookup.ExecuteInt(sSQL);
            ResetSysExData("EvtPsoRowId", Convert.ToString(iEventPsoRowId));
            sSQL = "SELECT PAT_PSO_ROW_ID FROM PATIENT_PSO WHERE EVENT_ID = " + EventData.EventId;
            int iPatPsoRowId = EventData.Context.DbConnLookup.ExecuteInt(sSQL);
            ResetSysExData("PatPsoRowId", Convert.ToString(iPatPsoRowId));
        }

        /// <summary>
        /// Updates the confidential record users.
        /// </summary>
        private void UpdateConfidentialRecordUsers()
        {
            string sUserID = GetSysExDataNodeText("hdnselectedpermsusers");
            sUserID = sUserID.TrimStart(',');
            sUserID = sUserID.Trim();
            string[] ArrUser = sUserID.Split(',');
            int iEventID = EventData.EventId;

            try
            {
                if ((sUserID != "0" && sUserID != "") || (!EventData.ConfRecFlag && EventData.EventId != 0))
                {
                    string sSql = "UPDATE CONF_EVENT_PERM SET DELETED_FLAG=-1 WHERE EVENT_ID=" + iEventID;
                    EventData.Context.DbConnLookup.ExecuteNonQuery(sSql);

                    this.UpdateConfidentialRecordUserConfigEvent(iEventID, ArrUser);

                    EventData.Context.DbConnLookup.ExecuteNonQuery("UPDATE DOCUMENT_ATTACH SET INDEXED = -2 WHERE TABLE_NAME='EVENT' AND  INDEXED=-1 AND RECORD_ID=" + EventData.EventId);
                    sSql = "SELECT COUNT(*) FROM CONF_EVENT_PERM WHERE DELETED_FLAG = 0 AND EVENT_ID = " + iEventID;
                    int iCount = Conversion.ConvertObjToInt(EventData.Context.DbConnLookup.ExecuteScalar(sSql), base.ClientId);
                    if (iCount > 0)
                    {
                        sSql = "UPDATE EVENT SET CONF_EVENT_ID = " + iEventID + " WHERE EVENT_ID = " + iEventID;
                        EventData.Context.DbConnLookup.ExecuteNonQuery(sSql);
                        sSql = "UPDATE CLAIM SET CONF_FLAG = -1 WHERE EVENT_ID = " + iEventID;
                        EventData.Context.DbConnLookup.ExecuteNonQuery(sSql);
                        sSql = "UPDATE PERSON_INVOLVED SET CONF_FLAG = -1 WHERE EVENT_ID = " + iEventID;
                        EventData.Context.DbConnLookup.ExecuteNonQuery(sSql);
                    }
                    else
                    {
                        sSql = "UPDATE EVENT SET CONF_EVENT_ID = 0 WHERE EVENT_ID = " + iEventID;
                        EventData.Context.DbConnLookup.ExecuteNonQuery(sSql);
                        sSql = "UPDATE CLAIM SET CONF_FLAG = 0 WHERE EVENT_ID = " + iEventID;
                        EventData.Context.DbConnLookup.ExecuteNonQuery(sSql);
                        sSql = "UPDATE PERSON_INVOLVED SET CONF_FLAG = 0 WHERE EVENT_ID = " + iEventID;
                        EventData.Context.DbConnLookup.ExecuteNonQuery(sSql);
                    }
                }
            }
            catch (Exception e)
            {
                Errors.Add(e, Globalization.GetString("FormDataAdaptor.ScreenBase.ConfRecUsers.Exception", base.ClientId, sLangCode), BusinessAdaptorErrorType.Error);
                CurrentAction = EnumFormActionType.None;
            }
        }

        private void UpdateConfidentialRecordUserConfigEvent(int iEventID, string[] ArrUser)
        {
            for (int i = 0; i < ArrUser.Length; i++)
            {
                if (ArrUser[i] != "" && ArrUser[i] != "0")
                {
                    string sSql = "SELECT USER_ID FROM CONF_EVENT_PERM WHERE EVENT_ID=" + iEventID + " AND USER_ID=" + ArrUser[i];
                    int iUserID = Conversion.ConvertObjToInt(EventData.Context.DbConnLookup.ExecuteScalar(sSql), base.ClientId);
                    if (iUserID == 0)
                    {
                        sSql = "INSERT INTO CONF_EVENT_PERM (EVENT_ID,USER_ID,DELETED_FLAG,DTTM_ADDED,ADDED_BY_USER) VALUES (" + iEventID + "," + ArrUser[i] + ",0,'" + EventData.DttmRcdAdded + "','" + EventData.AddedByUser + "')";
                        EventData.Context.DbConnLookup.ExecuteNonQuery(sSql);
                    }
                    else
                    {
                        sSql = "UPDATE CONF_EVENT_PERM SET DELETED_FLAG=0,DTTM_RCD_LAST_UPD='" + EventData.DttmRcdLastUpd + "',UPDATED_BY_USER='" + EventData.UpdatedByUser + "' WHERE EVENT_ID=" + iEventID + " AND USER_ID=" + ArrUser[i];
                        EventData.Context.DbConnLookup.ExecuteNonQuery(sSql);
                    }
                }
            }
        }
    }
}