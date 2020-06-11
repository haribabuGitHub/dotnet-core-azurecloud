namespace LookUpAPI.Models
{
    public class PageNavigationLinks
    {
        public Self self { get; set; }
        public First first { get; set; }
        public Prev prev { get; set; }
        public Next next { get; set; }
        public Last last { get; set; }
    }

    /// <summary>
    /// Get set Self Page URL
    /// </summary>
    public class Self
    {
        public string href { get; set; }
    }

    /// <summary>
    /// Get set First Page URL
    /// </summary>
    public class First
    {
        public string href { get; set; }
    }

    /// <summary>
    /// Get set Prev Page URL
    /// </summary>
    public class Prev
    {
        public string href { get; set; }
    }

    /// <summary>
    /// Get set Next Page URL
    /// </summary>
    public class Next
    {
        public string href { get; set; }
    }

    /// <summary>
    /// Get set Last Page URL
    /// </summary>
    public class Last
    {
        public string href { get; set; }
    }


}
