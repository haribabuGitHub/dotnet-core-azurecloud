namespace Claims.Scheduler.Logger
{
    interface IJobLogProvider
    {
        IJobLogger GetJobLogger();
    }
}
