// <copyright file="CodeListType.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
//-----------------------------------------------------------------------

namespace Claims.Models
{
    using System.Collections.Generic;
    
    public class CodeListType : RMServiceType
    {
        public List<CodeType> Codes { get; set; }
        public List<QuickCodeType> QuickCodes { get; set; }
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
