namespace Claims.Scheduler
{
    using Claims.Scheduler.Interfaces;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Serilog;
    using System;
    using System.Threading;
    using System.Threading.Tasks;

    public class ClaimsJobsHostedService : IHostedService, IDisposable
    {
        private readonly ILogger<ClaimsJobsHostedService> _logger;
        private readonly CancellationTokenSource _shutdown = new CancellationTokenSource();
        private readonly IClaimsJob claimsJob;
        private Task _backgroundTask;
        private bool disposedValue;
        /// <summary>
        /// Initializes a new instance of the <see cref="ClaimsJobsHostedService"/> class.
        /// </summary>
        /// <param name="claimsJob">The claims job.</param>
        /// <param name="taskQueue">The task queue.</param>
        /// <param name="configuration">The configuration.</param>
        /// <param name="connectionStringProvider">The connection string provider.</param>
        /// <param name="logger">The logger.</param>
        /// <exception cref="ArgumentNullException">taskQueue</exception>
        public ClaimsJobsHostedService(IClaimsJob claimsJob,
            IBackgroundTaskQueue taskQueue,
            ILogger<ClaimsJobsHostedService> logger)
        {
            _logger = logger;
            this.claimsJob = claimsJob;
            TaskQueue = taskQueue ?? throw new ArgumentNullException(nameof(taskQueue));
        }

        public IBackgroundTaskQueue TaskQueue { get; }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<string> ProcessClaimsJob(CancellationToken token)
        {
            string response = "success";
            await Task.Run(() => this.claimsJob.ProcessClaimsJob(), token);
            return response;
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _backgroundTask = Task.Run(BackgroundProceessing, cancellationToken);
            return Task.CompletedTask;
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            Log.Logger.Information("Stop method called");
            _shutdown.Cancel();
            return Task.WhenAny(_backgroundTask, Task.Delay(Timeout.Infinite, cancellationToken));
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    //  dispose managed state (managed objects)
                }

                disposedValue = true;
            }
        }

        private async Task BackgroundProceessing()
        {
            try
            {
                while (!_shutdown.IsCancellationRequested)
                {
                    TaskQueue.QueueBackgroundWorkItem(async token =>
                    {
                        _logger.LogInformation("Worker running at: {DateTime}", DateTimeOffset.Now);
                        await ProcessClaimsJob(token);
                    });

                    var workItem = await TaskQueue.DequeueAsync(_shutdown.Token);

                    try
                    {
                        await workItem(_shutdown.Token);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError("An error occured - {StackTrace}", ex.StackTrace);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("An error occured - {StackTrace}", ex.StackTrace);
            }
        }
    }
}