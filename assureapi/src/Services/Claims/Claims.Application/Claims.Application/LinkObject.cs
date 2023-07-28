namespace Claims.Application
{
    public class LinkObject
    {
        public LinkObject(string href)
        {
            Href = href;
        }

        public string Href { get; set; }
    }
}