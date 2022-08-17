using Claims.ExtractTool.Models;

namespace Claims.ExtractTool.Interfaces
{
    public interface IS3Service
    {       
        public int InitiateS3(string filepath, ExportDetails ExportDetails);
    }
}
