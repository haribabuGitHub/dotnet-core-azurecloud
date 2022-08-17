using Claims.ExtractTool.Interfaces;
using Claims.ExtractTool.Models;
using Microsoft.Extensions.Options;


namespace Claims.ExtractTool.Services
{
    public class FixedLengthFormtterService : FormatterBaseService
    {
        public FixedLengthFormtterService(Mapping mapping, IHelperService helper, IAssureClaimsService assureService, LogService logService, IOptions<ModificationProfile> profile, IFileService fileService, Globals globals) : base(mapping, helper, assureService, logService, profile, fileService, globals)
        {

        }
    }
}
