namespace Utilities.Application.Models.PowerView
{
    public class Template
    {
        /// <summary>
        /// Template Id.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Template Name.
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Template Body.
        /// </summary>
        public string TemplateBody { get; set; }

        public string TemplateType { get; set; }

        public string FormName { get; set; }

        public bool IsLocked { get; set; }

        public string FormType { get; set; }
    }
}