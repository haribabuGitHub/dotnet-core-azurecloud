
namespace Claims.Schduler.DaLegacyCommon
{
    using Microsoft.Extensions.Configuration;

    public interface IDIJob
    {
        void ExecuteJob(IConfiguration configuration);

        JobStatus QueryJobStatus();

        string QueryJobMonitor();
        string QueryJobTrace();
        string QueryJobError();
    }
}