using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Microsoft.Extensions.Options;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace Claims.ExtractTool.Services
{
    public class JsonFormatterService : IFormatterService
    {
        private readonly Mapping _mapping;
        private readonly IHelperService _helper;
        private readonly ModificationProfile _profile;
        private readonly IFileService _fileService;

        public JsonFormatterService(IOptions<Mapping> mapping, IHelperService helper, IOptions<ModificationProfile> profile, IFileService fileService)
        {
            _mapping = mapping.Value;
            _helper = helper;
            _profile = profile.Value;
            _fileService = fileService;
        }

        public void FormatDocument(Dictionary<string, object> obj, ref bool IsValidRecord)
        {
            _mapping.DisplayFields.ForEach(x =>
            {
                var profile = _profile.Profiles[x.Profile];

                if (profile != null)
                {
                    obj.Add(x.Text, string.Empty);
                }
            });
        }
        public void FormatDocument(JObject obj)
        {
            _mapping.DisplayFields.ForEach(x =>
            {
                var profile = _profile.Profiles[x.Profile];
                
                if (profile != null)
                {              
                    
                    var property = obj.Property(x.Text);                    
                    if (property != null)
                    {
                        ProcessProperty(property, profile);
                    }  
                    else
                    {
                        obj.Add(x.Text, string.Empty);
                        property = obj.Property(x.Text);
                        ProcessProperty(property, profile);
                    }
                }
            });
        }

        public void WriteDocument(string content = "")
        {
            _fileService.WriteFile(content);
        }

        private void ProcessProperty(JProperty property, Profile profile)
        {            
            if (property != null)
            {
                var value = _helper.ProcessProfile(profile, property.Value);
                _helper.UpdateJsonProperty(property, value);
            }
        }

        public void FormatTrailer(JArray List)
        {
            //implement later
        }

        public void FormatTrailer(JArray List, bool IsGroupTrailor)
        {
            //implement later
        }
        public void FormatHeader(JArray List)
        {
            //implement later
        }
        public void FormatHeader(JArray List, bool IsGroupHeader)
        {
            //implement later
        }
        public void MergeHeader()
        {
            //implement later
        }

        public void MergeTrailer()
        {
            //implement later
        }

        public void MergeAllStrings()
        {
            //implement later
        }

        public void MergeStaticHeadersWithGroupedData()
        {
            //implement later
        }

        public void MergeStaticTrailorsWithGroupedData()
        {
            //implement later
        }
    }
}
