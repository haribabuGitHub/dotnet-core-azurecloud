using Microsoft.Extensions.Logging;

namespace Claims.Scheduler.Logger
{
    interface IJobLogger
    {
        ILogger GenerateJobLogger(int jobId);
    }
}