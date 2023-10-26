using Claims.Models;
using System.Xml.Serialization;

namespace Utilities.Application.Models.FeeSchedule
{
    [XmlRoot(ElementName = "listrow")]
    public class BasicCptCode :ViewModel
    {
        [XmlElement(ElementName = "SpecialityCodeId")]
        public string SpecialityCodeId { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Cpt']")]
        public string Cpt { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Desc']")]
        public string Desc { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Amount']")]
        public string Amount { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ProfComp']")]
        public string ProfComp { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='FollowUp']")]
        public string FollowUp { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='Strrd']")]
        public string Strrd { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AsstAtSurgery']")]
        public string AsstAtSurgery { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AnsthValUnit']")]
        public string AnsthValUnit { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AnsthByRep']")]
        public string AnsthByRep { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='ByRep']")]
        public string ByRep { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='AnsthNotAppl']")]
        public string AnsthNotAppl { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='RowId']")]
        public string RowId { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='TableId']")]
        public string TableId { get; set; }

        [Mapping(rmARef = "/Instance/Document/form/group/displaycolumn/control[@name ='CptCodeComp']")]
        public string CptCodeComp { get; set; }

        public Codes SpecialityCode { get; set; }

    }
}
