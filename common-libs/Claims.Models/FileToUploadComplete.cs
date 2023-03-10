using System.Collections.Generic;

namespace Claims.Models
{
    public class FileToUploadComplete
    {
        public List<string> fileNames { get; set; }
        public string GUID { get; set; }
    }
}
