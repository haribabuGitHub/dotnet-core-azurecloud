using Claims.Models;
using System.Collections.Generic;

namespace Claims.Scheduler
{
    public interface ISchedulerConnectionStringProvider
    {
        Dictionary<int, ConnectionStrings> GetConnectionStrings();
    }
}