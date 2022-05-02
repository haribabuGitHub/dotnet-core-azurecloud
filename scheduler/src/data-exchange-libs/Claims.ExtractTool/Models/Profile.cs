using System.Collections.Generic;

namespace Claims.ExtractTool.Models
{
    public class Profile
    {
        public int Length { get; set; }
        public char CharToAppend { get; set; }
        public string Position { get; set; }

        public List<Replace> Replace { get; set; }       
        public bool DisplayShortcodeOnly { get; set; }
        public bool DeptAbbrivationOnly { get; set; }    
        public bool IgnoreInExtract { get; set; }
        public string FallBackPropertyName { get; set; }
        public string DefaultValue { get; set; }
        public bool LeftTrim { get; set; }
        public int FractionLength { get; set; }
        public int WholeNumberLength { get; set; }
        public string DataType { get; set; }
		public string DateFormat { get; set; }
        public string InvalidNumberFormat { get; set; }
        public int MaxLength { get; set; }
        public string DateTimeFormat { get; set; }
    }

    public class Replace
    {
        public string ReplaceWhat { get; set; }
        public string ReplaceWith { get; set; }
    }
}
