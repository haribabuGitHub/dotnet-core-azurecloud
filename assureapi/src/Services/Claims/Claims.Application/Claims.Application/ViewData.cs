namespace Claims.Application
{
    public class ViewData
    {
        public bool IsViewPermissionEnabled { get; set; }
        public string Method { get; set; }
        public RequestData RequestData { get; set; }
        public RequestData ResponseData { get; set; }
        public int ViewId { get; set; }
    }
}