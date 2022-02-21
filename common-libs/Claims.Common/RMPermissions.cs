namespace Claims.Common
{
    public static class RMPermissions
    {
        #region Public Constants
        public const int RMO_ACCESS = 0;
        public const int RMO_VIEW = 1;
        public const int RMO_UPDATE = 2;
        public const int RMO_CREATE = 3;
        public const int RMO_DELETE = 4;
        public const int RMO_DIARY_ROUTE = 5;
        public const int RMO_DIARY_ROLL = 6;
        public const int RMO_DIARY_COMPLETE = 7;
        public const int RMO_DIARY_PEEK = 8;
        public const int RMO_DIARY_VOID = 9;
        public const int RMO_DIARY_HISTORY = 10;
        public const int RMO_ALLOW_PAYMENT_CLOSED_CLM = 11;
        public const int RMO_ALLOW_CHANGE_CHECK_NUMBER = 12;
        public const int RMO_FUNDS_PRINTCHK = 13;
        public const int RMO_PRINT_CHK = 14;
        public const int RMO_IMPORT = 15;
        public const int RMO_PAYMENT_HISTORY = 16;
        public const int RMO_FUNDS_APPPAYCOV = 17;
        public const int RMO_FUNDS_CLEARCHK = 18;
        public const int RMO_FUNDS_VOID_PRINTED_CHECK = 19;
        public const int RMO_USERDOC_COPY = 20;
        public const int RMO_USERDOC_TRANSFER = 21;
        public const int RMO_ATTACHMENT = 22;
        public const int RMO_FUNDS_SUP_APPROVE_PAYMENTS = 23;
        public const int RMO_CLAIM_LOOKUP = 24;
        public const int RMO_EVENT_LOOKUP = 25;
        public const int RMO_EMPLOYEE_LOOKUP = 26;
        public const int RMO_ENTITY_LOOKUP = 27;
        public const int RMO_VEHICLE_LOOKUP = 28;
        public const int RMO_POLICY_LOOKUP = 29;
        public const int RMO_PAYMENT_LOOKUP = 30;
        public const int RMO_PATIENT_LOOKUP = 31;
        public const int RMO_PHYSICIAN_LOOKUP = 32;
        public const int RMO_MED_STAFF_LOOKUP = 33;
        public const int RMO_DIS_PLAN_LOOKUP = 34;
        public const int RMO_AT_LOOKUP = 35;
        public const int RMO_BANK_ACCT_LOOKUP = 36;
        public const int RMO_BANK_ACCT_DEP_LOOKUP = 37;
        public const int RMO_SEARCH_EVENT = 38;
        public const int RMO_SEARCH_CLAIM = 39;
        public const int RMO_SEARCH_EMPLOYEE = 40;
        public const int RMO_SEARCH_PEOPLE_ENTITY = 41;
        public const int RMO_SEARCH_PEOPLE_OTHER_PERSON = 82;
        public const int RMO_SEARCH_PEOPLE_WITNESS = 83;
        public const int RMO_SEARCH_VEHICLE = 42;
        public const int RMO_SEARCH_POLICY = 43;
        public const int RMO_SEARCH_PAYMENT = 44;
        public const int RMO_SEARCH_PATIENT = 45;
        public const int RMO_SEARCH_PHYSICIAN = 46;
        public const int RMO_SEARCH_MED_STAFF = 47;
        public const int RMO_SEARCH_DISABILITY_PLAN = 48;
        public const int RMO_SEARCH_ADMIN_TRACKING = 49;
        public const int RMO_SEARCH_ENH_POLICY = 50;
        public const int RMO_SEARCH_ENH_POLICY_BILLING = 51;
        public const int RMO_SEARCH_LEAVE_PLAN = 70;
        public const int RMO_SEARCH = 52;
        public const int RMO_SEARCH_DIARY = 8000024;
        public const int RMO_SEARCH_DRIVER = 8000025;
        public const int RMO_ClaimNotes_Access_GC = 53;
        public const int RMO_ClaimNotes_Access_WC = 54;
        public const int RMO_ClaimNotes_Access_VA = 55;
        public const int RMO_ClaimNotes_Access_DI = 56;
        public const int RMO_EventNotes_Access_Event = 57;
        public const int RMO_ATT_VIEWPLAYPRINT = 58;		//Ref:RMO_ATTACHMENT=22
        public const int RMO_ATT_ATTACHTO = 59;				//Ref:RMO_ATTACHMENT=22
        public const int RMO_ATT_DETACHFROM = 60;			//Ref:RMO_ATTACHMENT=22
        public const int RMO_ATT_EXPORT = 61;				//Ref:RMO_ATTACHMENT=22
        public const int RMO_UD_VIEWPLAY = 62;
        public const int RMO_UD_PRINT = 63;
        public const int RMO_UD_DELETE = 64;
        public const int RMO_SEARCH_PROPERTY = 85;
        public const int RMO_ALLOW_MANUAL_CHECKS = 65;
        public const int RMO_DISPLAY_QUICK_SUMMARY = 66;
        public const int RMO_NoProgressNotes = 67;
        public const int RMO_NoProgressNotesCreate = 68;
        public const int RMO_NoProgressNotesPrint = 69;
        public const int RMO_NOPROGRESS_NOTES_DELETE = 84;
        public const int RMO_NoProgressNotesEdit = 81;
        public const int RMO_BATCHES_CLOSE = 71;
        public const int RMO_BATCHES_REVERSE = 72;
        public const int RMO_BATCHES_ABORT = 73;
        public const int RMO_BILLING_RECEIPTS = 74;
        public const int RMO_BILLING_ADJUSTMENTS = 75;
        public const int RMO_BILLING_DISBURSEMENTS = 76;
        public const int RMO_BILLING_SELECT = 77;
        public const int RMO_BILLING_UNSELECT = 78;
        public const int RMO_BILLING_RECOCNILE = 79;
        public const int RMO_BILLING_PRINT_DISBURSEMENTS = 80;
        public const int RMO_FUNDS_VOIDCHK = 750;
        public const int RMO_FUNDS_TRANSACT = 150;
        public const int RMO_FUNDS_BNKACCT = 300;
        public const int RMO_FUNDS_AUTOCHK = 900;
        public const int RMO_FUNDS_DEPOSIT = 1150;
        public const int RMO_EMPLOYEE = 14500;
        public const int RMO_EMPLOYEE_VIEW_SSN = 5;
        public const int RMO_ClaimNotes_Access_PC = 0;
        public const int RMO_WC_MMSEA = 1900004;
        public const int RMO_GC_MMSEA = 1900000;
        public const int RMO_VA_MMSEA = 1900008;
        public const int RMO_ClaimActLog_Access_GC = 93;
        public const int RMO_ClaimActLog_Access_WC = 94;
        public const int RMO_ClaimActLog_Access_VA = 95;
        public const int RMO_ClaimActLog_Access_DI = 96;
        public const int RMO_ClaimActLog_Access_PC = 97;
        public const int RMO_GC_ADJUSTERDATEDTEXT = 1200;
        public const int RMO_WC_ADJUSTERDATEDTEXT = 4050;
        public const int RMO_VA_ADJUSTERDATEDTEXT = 7050;
        public const int RMO_PC_ADJUSTERDATEDTEXT = 41200;
        public const int RMO_DI_ADJUSTERDATEDTEXT = 61050;
        public const int RMO_HC_MMSEA = 4701820;
        public const int RMO_ClaimNotes_Access_HC = 100;
        public const int RMO_ClaimNotes_Access_LC = 1600;
        public const int RMO_HC_ADJUSTERDATEDTEXT = 4701050;
        public const int RMO_ClaimActLog_Access_HC = 101;
        public const int RMO_ClaimActLog_Access_LC = 1601;
        public const int RMO_ORG_SEARCH = 8000027;
        public const int RMO_CUSTOM_SEARCH = 8000028;
        public const int RMO_WC_EMPLOYEE_DEPENDENTS = 4950;
        public const int FUNDS_APPLY_OFFSET = 9697;
        public const int RMO_LC_DESIGNATION = 4800055;
        public const int RMO_LC_ADJUDICATE = 4800059;
        #endregion

        /// <summary>
        /// Generates a permission error message for a single permission violation. Use when
        /// checking for individual standard permissions on modules like whether or not to allow Update on a Claim Closure or not.
        /// </summary>
        /// <param name="accessType">The type of access that was requested in the permission check. Can be RMO_ACCESS (0), RMO_VIEW(1), etc.</param>
        /// <param name="module">The security module id that was requested in the permission check.</param>
        /// <returns>String message to display to user regarding permission violation.</returns>
        public static string FormatPermissionError(int accessType, int module, int p_iClientId)
        {
            string sPermission = accessType switch
            {
                RMO_ACCESS => Globalization.GetString("Permission.NoAccess", p_iClientId),
                RMO_VIEW => Globalization.GetString("Permission.NoView", p_iClientId),
                RMO_UPDATE => Globalization.GetString("Permission.NoUpdate", p_iClientId),
                RMO_CREATE => Globalization.GetString("Permission.NoCreate", p_iClientId),
                RMO_DELETE => Globalization.GetString("Permission.NoDelete", p_iClientId),
                RMO_DIARY_ROUTE => Globalization.GetString("Permission.NoDiaryRoute", p_iClientId),
                RMO_DIARY_ROLL => Globalization.GetString("Permission.NoDiaryRoll", p_iClientId),
                RMO_DIARY_COMPLETE => Globalization.GetString("Permission.NoDiaryComplete", p_iClientId),
                RMO_DIARY_PEEK => Globalization.GetString("Permission.NoDiaryPeek", p_iClientId),
                RMO_DIARY_VOID => Globalization.GetString("Permission.NoDiaryVoid", p_iClientId),
                RMO_DIARY_HISTORY => Globalization.GetString("Permission.NoDiaryHistory", p_iClientId),
                RMO_ALLOW_PAYMENT_CLOSED_CLM => Globalization.GetString("Permission.AllowPaymentClosedClm", p_iClientId),
                RMO_ALLOW_CHANGE_CHECK_NUMBER => Globalization.GetString("Permission.AllowChangeCheckNumber", p_iClientId),
                RMO_FUNDS_PRINTCHK => Globalization.GetString("Permission.NoFundsPrintCheck", p_iClientId),
                RMO_PRINT_CHK => Globalization.GetString("Permission.NoPrintCheckPermissions", p_iClientId),
                RMO_IMPORT => Globalization.GetString("Permission.NoImportPermission", p_iClientId),
                RMO_PAYMENT_HISTORY => Globalization.GetString("Permission.NoPaymentHistory", p_iClientId),
                RMO_FUNDS_APPPAYCOV => Globalization.GetString("Permission.NoAppPayCov", p_iClientId),
                RMO_FUNDS_CLEARCHK => Globalization.GetString("Permission.NoClearCheck", p_iClientId),
                RMO_FUNDS_VOID_PRINTED_CHECK => Globalization.GetString("Permission.NoVoidPrintedCheck", p_iClientId),
                RMO_USERDOC_COPY => Globalization.GetString("Permission.NoUserDocCopy", p_iClientId),
                RMO_USERDOC_TRANSFER => Globalization.GetString("Permission.NoUserDocTransfer", p_iClientId),
                RMO_ATTACHMENT => Globalization.GetString("Permission.NoAttachment", p_iClientId),
                RMO_FUNDS_SUP_APPROVE_PAYMENTS => Globalization.GetString("Permission.NoSuperVisoryApprovalPaymnt", p_iClientId),
                RMO_CLAIM_LOOKUP => Globalization.GetString("Permission.NoClaimLookup", p_iClientId),
                RMO_EVENT_LOOKUP => Globalization.GetString("Permission.NoEventLookup", p_iClientId),
                RMO_EMPLOYEE_LOOKUP => Globalization.GetString("Permission.NoEmployeeLookup", p_iClientId),
                RMO_ENTITY_LOOKUP => Globalization.GetString("Permission.NoEntityLookup", p_iClientId),
                RMO_VEHICLE_LOOKUP => Globalization.GetString("Permission.NoVehicleLookup", p_iClientId),
                RMO_POLICY_LOOKUP => Globalization.GetString("Permission.NoPolicyLookup", p_iClientId),
                RMO_PAYMENT_LOOKUP => Globalization.GetString("Permission.NoPaymentLookup", p_iClientId),
                RMO_PATIENT_LOOKUP => Globalization.GetString("Permission.NoPatientLookup", p_iClientId),
                RMO_PHYSICIAN_LOOKUP => Globalization.GetString("Permission.NoPhysicianLookup", p_iClientId),
                RMO_MED_STAFF_LOOKUP => Globalization.GetString("Permission.NoMedStaffLookup", p_iClientId),
                RMO_DIS_PLAN_LOOKUP => Globalization.GetString("Permission.NoDisPlanLookup", p_iClientId),
                RMO_AT_LOOKUP => Globalization.GetString("Permission.NoATLookup", p_iClientId),
                RMO_BANK_ACCT_LOOKUP => Globalization.GetString("Permission.NoBankAcctLookup", p_iClientId),
                RMO_BANK_ACCT_DEP_LOOKUP => Globalization.GetString("Permission.NoBankAcctDepLookup", p_iClientId),
                RMO_SEARCH_EVENT => Globalization.GetString("Permission.NoEventSearch", p_iClientId),
                RMO_SEARCH_CLAIM => Globalization.GetString("Permission.NoClaimSearch", p_iClientId),
                RMO_SEARCH_EMPLOYEE => Globalization.GetString("Permission.NoEmployeeSearch", p_iClientId),
                RMO_SEARCH_PEOPLE_ENTITY => Globalization.GetString("Permission.NoPeopleEntitySearch", p_iClientId),
                RMO_SEARCH_PEOPLE_OTHER_PERSON => Globalization.GetString("Permission.NoOtherPersonSearch", p_iClientId),
                RMO_SEARCH_PEOPLE_WITNESS => Globalization.GetString("Permission.NoWitnessSearch", p_iClientId),
                RMO_SEARCH_VEHICLE => Globalization.GetString("Permission.NoVehicleSearch", p_iClientId),
                RMO_SEARCH_POLICY => Globalization.GetString("Permission.NoPolicySearch", p_iClientId),
                RMO_SEARCH_PAYMENT => Globalization.GetString("Permission.NoPaymentSearch", p_iClientId),
                RMO_SEARCH_PATIENT => Globalization.GetString("Permission.NoPatientSearch", p_iClientId),
                RMO_SEARCH_PHYSICIAN => Globalization.GetString("Permission.NoPhysicianSearch", p_iClientId),
                RMO_SEARCH_MED_STAFF => Globalization.GetString("Permission.NoMedStaffSearch", p_iClientId),
                RMO_SEARCH_DISABILITY_PLAN => Globalization.GetString("Permission.NoDisPlanSearch", p_iClientId),
                RMO_SEARCH_ADMIN_TRACKING => Globalization.GetString("Permission.NoATSearch", p_iClientId),
                RMO_SEARCH_ENH_POLICY => Globalization.GetString("Permission.NoEPSearch", p_iClientId),
                RMO_SEARCH_ENH_POLICY_BILLING => Globalization.GetString("Permission.NoEPBSearch", p_iClientId),
                RMO_SEARCH_LEAVE_PLAN => Globalization.GetString("Permission.NoLPSearch", p_iClientId),
                RMO_SEARCH_DIARY => Globalization.GetString("Permission.NoDSearch", p_iClientId),
                RMO_SEARCH => Globalization.GetString("Permission.NoSearch", p_iClientId),
                RMO_ClaimNotes_Access_GC => Globalization.GetString("Permission.NoGCClaimNotes", p_iClientId),
                RMO_ClaimNotes_Access_WC => Globalization.GetString("Permission.NoWCClaimNotes", p_iClientId),
                RMO_ClaimNotes_Access_VA => Globalization.GetString("Permission.NoVAClaimNotes", p_iClientId),
                RMO_ClaimNotes_Access_DI => Globalization.GetString("Permission.NoDIClaimNotes", p_iClientId),
                RMO_ClaimNotes_Access_HC => Globalization.GetString("Permission.NoHCClaimNotes", p_iClientId),
                RMO_EventNotes_Access_Event => Globalization.GetString("Permission.NoEventNotes", p_iClientId),
                RMO_ATT_VIEWPLAYPRINT => Globalization.GetString("Permission.NoAttachmentView", p_iClientId),
                RMO_ATT_ATTACHTO => Globalization.GetString("Permission.NoAttachmentTo", p_iClientId),
                RMO_ATT_DETACHFROM => Globalization.GetString("Permission.NoDetachFrom", p_iClientId),
                RMO_UD_VIEWPLAY => Globalization.GetString("Permission.NoDocumentView", p_iClientId),
                RMO_UD_PRINT => Globalization.GetString("Permission.NoPrintView", p_iClientId),
                RMO_UD_DELETE => Globalization.GetString("Permission.NoDeleteDoc", p_iClientId),
                RMO_ALLOW_MANUAL_CHECKS => Globalization.GetString("Permission.SelectClaimFirst", p_iClientId),
                RMO_DISPLAY_QUICK_SUMMARY => Globalization.GetString("Permission.NoDisplayQuickSummary", p_iClientId),
                RMO_NoProgressNotes => Globalization.GetString("Permission.NoProgressNotes", p_iClientId),
                RMO_NoProgressNotesCreate => Globalization.GetString("Permission.NoProgressNotesCreate", p_iClientId),
                RMO_NoProgressNotesPrint => Globalization.GetString("Permission.NoProgressNotesPrint", p_iClientId),
                RMO_NOPROGRESS_NOTES_DELETE => Globalization.GetString("Permission.NoProgressNotesDelete", p_iClientId),
                RMO_NoProgressNotesEdit => Globalization.GetString("Permission.NoProgressNotesEdit", p_iClientId),
                RMO_BATCHES_CLOSE => Globalization.GetString("Permission.NoBatchesClose", p_iClientId),
                RMO_BATCHES_REVERSE => Globalization.GetString("Permission.NoBatchesReverse", p_iClientId),
                RMO_BATCHES_ABORT => Globalization.GetString("Permission.NoBatchesAbort", p_iClientId),
                RMO_BILLING_RECEIPTS => Globalization.GetString("Permission.NoBillingReceipt", p_iClientId),
                RMO_BILLING_ADJUSTMENTS => Globalization.GetString("Permission.NoBillingAdjustment", p_iClientId),
                RMO_BILLING_DISBURSEMENTS => Globalization.GetString("Permission.NoBillingDisbursement", p_iClientId),
                RMO_BILLING_SELECT => Globalization.GetString("Permission.NoBillingSelect", p_iClientId),
                RMO_BILLING_UNSELECT => Globalization.GetString("Permission.NoBillingUnselect", p_iClientId),
                RMO_BILLING_RECOCNILE => Globalization.GetString("Permission.NoBillingReconcile", p_iClientId),
                RMO_BILLING_PRINT_DISBURSEMENTS => Globalization.GetString("Permission.NoBillingPrintDisbursements", p_iClientId),
                RMO_ClaimActLog_Access_GC => Globalization.GetString("Permission.NoGCActLog", p_iClientId),
                RMO_ClaimActLog_Access_WC => Globalization.GetString("Permission.NOWCActLog", p_iClientId),
                RMO_ClaimActLog_Access_PC => Globalization.GetString("Permission.NoPCActLog", p_iClientId),
                RMO_ClaimActLog_Access_DI => Globalization.GetString("Permission.NoDIActLog", p_iClientId),
                RMO_ClaimActLog_Access_VA => Globalization.GetString("Permission.NoVAActLog", p_iClientId),
                RMO_ClaimActLog_Access_HC => Globalization.GetString("Permission.NoHCActLog", p_iClientId),
                RMO_ClaimActLog_Access_LC => Globalization.GetString("Permission.NoLCActLog", p_iClientId),
                RMO_SEARCH_PROPERTY => Globalization.GetString("Permission.NoSearch", p_iClientId),
                RMO_ORG_SEARCH => Globalization.GetString("Permission.NoOrgSearch", p_iClientId),
                RMO_CUSTOM_SEARCH => Globalization.GetString("Permission.NoCustomSearch", p_iClientId),
                _ => Globalization.GetString("Permission.NoPermission", p_iClientId),
            };

            return string.Format(Globalization.GetString("Permission.FullPermissionMsg", p_iClientId), sPermission, module, accessType);
        }
    }
}