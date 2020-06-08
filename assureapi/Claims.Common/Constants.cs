using System;
using System.Collections.Generic;
using System.Text;

namespace Claims.Common
{
    public class Constants
    {
        public class Views
        {
            public const int EXTENDED_SCREEN_VIEWID = -1;
            public const int BASE_VIEWID = 0;
        }

        public readonly List<string> UxViews = new List<string> { "sentinel.xml", "casemanagement.xml", "funds.xml", "split.xml", "reservecurrent.xml", "thirdpartypayments.xml", "futurepayments.xml", "entityxentityidtype.xml", "autoclaimchecks.xml", "policy.xml", "creatediary.xml", "admintracking.xml", "entitymaint.xml", "entityxaddresses.xml", "people.xml", "employee.xml", "orghierarchymaint.xml", "clientlimits.xml", "physician.xml", "staff.xml", "patient.xml", "vehicle.xml", "patientprocedure.xml", "entityxcontactinfo.xml", "entityxoperatingas.xml", "nonocc.xml", "leave.xml", "leavedetail.xml", "deductibledetail.xml", "timeandexpensedetails.xml", "claimantmmsea.xml", "planclasses.xml" };

        public const string DB_ORACLE = "DBMS_IS_ORACLE";
        public const string DB_SQLSRVR = "DBMS_IS_SQLSRVR";

        public enum ACCOUNT_STATUS
        {
            Default = 0,
            Locked = 1,
            UserPasswordExpired = 2,
            ForcedPasswordExpired = 3,
            PasswordExpiringSoon = 4
        }

        public enum EVENT_CATEGORY_DISPLAY_ID
        {
            Other = 0,
            Fall = 1,
            Medication = 2,
            Equipment = 3
        }

        public class RenderHints
        {
            public const string PREFIX_ENTITY_ABBR = "PREFIX_ENTITY_ABBR";
        }

        //Logical representation of Policy system Types to avoid hard coding
        public enum POLICY_SYSTEM_TYPE
        {
            ///<summary>Represents Policy System Type POINT</summary>
            POINT,
            ///<summary>Represents Policy System Type INTEGRAL</summary>
            INTEGRAL,
            ///<summary>Represents Staging Policy System</summary>
            STAGING,
            ///<summary>Represents Cyberlife Policy System</summary>
            CLCSA,
            ///<summary>Represents RMA internal Policy tracking</summary>
            RMA
        }
    }
}
