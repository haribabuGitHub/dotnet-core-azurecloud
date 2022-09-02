using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using System.Collections.Generic;

namespace Claims.ExtractTool.Services
{
    public class FormatterHelperService : IFormatterHelperService
    {
        private readonly Mapping _mapping;
        private readonly IHelperService _helper;

        public FormatterHelperService(IHelperService helpservice, Mapping mapping)
        {
            _helper = helpservice;
            _mapping = mapping;
        }

        public bool GenerateRowForExtract(Dictionary<string, object> obj, ModificationProfile _profile, List<string> _headers, List<string> missingValues, List<string> values)
        {
            bool addRow = true;
            bool addValue = true;
            bool isValidRecord = true;
            _mapping.DisplayFields.ForEach(x =>
            {
                addValue = true;
                Profile profile = null;
                var value = "";

                if (string.IsNullOrEmpty(x.Profile))
                {
                    profile = new Profile();
                    value = _helper.GetPropertryValue(obj, x, profile);
                    profile.Length = value.Length;
                }
                else if (_profile.Profiles.ContainsKey(x.Profile))
                {
                    profile = _profile.Profiles[x.Profile];
                    value = _helper.GetPropertryValue(obj, x, profile);
                }

                addRow = _helper.CheckForRequiredField(x, value, missingValues);

                if (addRow && profile != null)
                {
                    addValue = !profile.IgnoreInExtract;
                    var pvalue = _helper.ProcessProfile(profile, value);
                    value = string.IsNullOrEmpty(pvalue) ? value : pvalue;
                }

                if (addValue)
                {
                    values.Add(value);
                    if (_mapping.DisplayColumnHeads && _headers != null)
                    {
                        _helper.ProcessHeaderProfile(_headers, x.Text, profile, _mapping.ApplyHeadingProfile);
                    }
                }
            });
            isValidRecord = _helper.GetPropertryValueForValidRecord(obj);
            ShouldAddRow(missingValues, ref addRow, isValidRecord);
            return addRow;
        }

        private void ShouldAddRow(List<string> missingValues, ref bool addRow, bool isValidRecord)
        {
            if (missingValues.Count > 0 && !isValidRecord)
            {
                addRow = false;
            }
        }

    }
}
