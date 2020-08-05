using System;
using System.Collections.Generic;

namespace Claims.Models
{
    public class CodeListType : RMServiceType
    {
        private List<CodeType> objCodes = new List<CodeType>();
        public List<CodeType> Codes
        {
            get
            {
                return objCodes;
            }
            set
            {
                objCodes = value;
            }
        }
        public string SearchText
        {
            get;
            set;
        }
        public string RecordCount
        {
            get;
            set;
        }
        public string PageCount
        {
            get;
            set;
        }
        public string TableName
        {
            get;
            set;
        }
        public string TriggerDate
        {
            get;
            set;
        }
        public string FormName
        {
            get;
            set;
        }
        public string Displayname
        {
            get;
            set;
        }
        public string PreviousPage
        {
            get;
            set;
        }
        public string FirstPage
        {
            get;
            set;
        }
        public string NextPage
        {
            get;
            set;
        }
        public string ThisPage
        {
            get;
            set;
        }
        public string LastPage
        {
            get;
            set;
        }
        public bool IsEntityRoleEnabled
        {
            get;
            set;
        }
    }
}
