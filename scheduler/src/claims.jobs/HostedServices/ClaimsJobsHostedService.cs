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
        private readonly CancellationTokenSource _shutdown = new CancellationTokenSource();
        private Task _backgroundTask;
        private readonly IClaimsJob claimsJob;

        private bool disposedValue;
        private readonly ILogger<ClaimsJobsHostedService> _logger;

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

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _backgroundTask = Task.Run(BackgroundProceessing);
            return Task.CompletedTask;
        }

        private async Task BackgroundProceessing()
        {
            try
            {
                while (!_shutdown.IsCancellationRequested)
                {
                    TaskQueue.QueueBackgroundWorkItem(async token =>
                    {
                        _logger.LogInformation($"Worker running at: {DateTimeOffset.Now}");
                        await ProcessClaimsJob(token);
                    });

                    var workItem = await TaskQueue.DequeueAsync(_shutdown.Token);

                    try
                    {
                        await workItem(_shutdown.Token);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"An error occured - {ex.StackTrace}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"An error occured - {ex.StackTrace}");
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="token"></param>
        /// <returns></returns>
        public async Task<string> ProcessClaimsJob(CancellationToken token)
        {
            string response = "success";
            await Task.Run(() => this.claimsJob.ProcessClaimsJob());
            return response;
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
                    // TODO: dispose managed state (managed objects)
                }

                // TODO: free unmanaged resources (unmanaged objects) and override finalizer
                // TODO: set large fields to null
                disposedValue = true;
            }
        }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in 'Dispose(bool disposing)' method
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}