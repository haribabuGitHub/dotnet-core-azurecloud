
namespace Claims.UtilitiesAPI.Models
{
    public class ActivationCodeParams : ViewModel
    {
        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Label']")]
        public string ModuleName { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Password']")]
        public string ActivationCode { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Success']")]
        public bool IsValidCode { get; set; }

        public string LobShortCode { get; set; }
    }
}
