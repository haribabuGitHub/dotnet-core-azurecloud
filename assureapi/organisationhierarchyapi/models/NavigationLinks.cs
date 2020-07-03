namespace OrganisationHierarchyAPI.Models
{
    public class PageNavigationLinks
    {
        public Self Self { get; set; }
        public First First { get; set; }
        public Prev Prev { get; set; }
        public Next Next { get; set; }
        public Last Last { get; set; }
    }

    /// <summary>
    /// Get set Self Page URL
    /// </summary>
    public class Self
    {
        public string Href { get; set; }
    }

    /// <summary>
    /// Get set First Page URL
    /// </summary>
    public class First
    {
        public string Href { get; set; }
    }

    /// <summary>
    /// Get set Prev Page URL
    /// </summary>
    public class Prev
    {
        public string Href { get; set; }
    }

    /// <summary>
    /// Get set Next Page URL
    /// </summary>
    public class Next
    {
        public string Href { get; set; }
    }

    /// <summary>
    /// Get set Last Page URL
    /// </summary>
    public class Last
    {
        public string Href { get; set; }
    }


}
