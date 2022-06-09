using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Microsoft.Extensions.Options;


namespace Claims.ExtractTool.Services
{
    public class FixedLengthFormtterService : FormatterBaseService
    {
        public FixedLengthFormtterService(IOptions<Mapping> mapping, IHelperService helper, IOptions<ModificationProfile> profile, IFileService fileService, Globals globals) : base(mapping, helper, profile, fileService, globals)
        {

        }
    }
}
