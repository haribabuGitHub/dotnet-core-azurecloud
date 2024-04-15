namespace Claims.Core.Middleware
{
    using Claims.Common;
    using Claims.ExceptionTypes;
    using Microsoft.AspNetCore.Builder;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.StaticFiles;
    using Microsoft.Extensions.Configuration;
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using Jil;
    using System.Threading.Tasks;

    public static class OpenConnectionLogsMiddleware
    {
        public static IApplicationBuilder UseOpenConnectionLogs(this IApplicationBuilder app, IConfiguration configuration)
        {
            if (app == null)
            {
                throw new ArgumentNullException(nameof(app));
            }
            app.Map("/openconlogs", nextAction =>
            {
                nextAction.MapWhen(context => context.Request.Method.Equals("GET") && string.IsNullOrEmpty(context.Request.Path.Value),
                    performAction =>
                    {
                        performAction.Run(async context =>
                        {
                            await GetFiles(configuration, context);
                        });
                    });

                nextAction.MapWhen(context => context.Request.Method.Equals("GET") && !context.Request.Path.Value.EndsWith("/openconlogs"),
                    performAction =>
                    {
                        performAction.Run(async context =>
                        {
                            await GetFile(configuration, context);
                        });
                    });

                nextAction.MapWhen(context => context.Request.Method.Equals("DELETE"),
                    performAction =>
                    {
                        performAction.Run(async context =>
                        {
                            await DeleteFiles(configuration, context);
                        });
                    });
            });
            return app;
        }

        private static async Task DeleteFiles(IConfiguration configuration, HttpContext context)
        {
            string key = CommonFunctions.GetQueryString(context.Request, "skey");
            if (key != "A$$ureDelete")
            {
                throw new RMAppException("Unauthorized Access.");
            }

            string loggingPath = configuration.GetValue<string>("openconlogpath");
            if (string.IsNullOrEmpty(loggingPath))
            {
                loggingPath = AppDomain.CurrentDomain.BaseDirectory;
            }
            loggingPath = Path.Combine(loggingPath, "openconnlogs");
            List<string> files = Directory.GetFiles(loggingPath).Where(x => x.EndsWith(".log")).ToList();
            files.ForEach(file => System.IO.File.Delete(file));
            await context.Response.WriteAsync("Logs deleted successfully.");
        }

        private static async Task GetFile(IConfiguration configuration, HttpContext context)
        {
            string key = CommonFunctions.GetQueryString(context.Request, "skey");
            if (key != "A$$ureD0wnl0ad")
            {
                throw new RMAppException("Unauthorized Access.");
            }

            string loggingPath = configuration.GetValue<string>("openconlogpath");
            if (string.IsNullOrEmpty(loggingPath))
            {
                loggingPath = AppDomain.CurrentDomain.BaseDirectory;
            }
            loggingPath = Path.Combine(loggingPath, "openconnlogs");
            string filename = context.Request.Path.Value.Replace("/", string.Empty);
            string logFilesPath = Path.Combine(loggingPath, $"{filename}.log");
            if (!File.Exists(logFilesPath))
            {
                throw new RMAppException("File not found.");
            }

            FileInfo fileInfo = new FileInfo(logFilesPath);
            context.Response.Clear();
            context.Response.Headers.Add("Content-Disposition", "attachment;filename=" + fileInfo.Name);
            context.Response.Headers.Add("Content-Length", fileInfo.Length.ToString());
            context.Response.Headers.Add("Content-Transfer-Encoding", "binary");
            new FileExtensionContentTypeProvider().Mappings.TryGetValue(fileInfo.Extension, out var contenttype);
            context.Response.ContentType = contenttype ?? "application/octet-stream";
            await context.Response.SendFileAsync(fileInfo.FullName);
        }

        private static async Task GetFiles(IConfiguration configuration, HttpContext context)
        {
            string key = CommonFunctions.GetQueryString(context.Request, "skey");
            if (key != "A$$ureD0wnl0ad")
            {
                throw new RMAppException("Unauthorized Access.");
            }

            string loggingPath = configuration.GetValue<string>("openconlogpath");
            if (string.IsNullOrEmpty(loggingPath))
            {
                loggingPath = AppDomain.CurrentDomain.BaseDirectory;
            }
            loggingPath = Path.Combine(loggingPath, "openconnlogs");
            List<string> files = Directory.GetFiles(loggingPath).Where(x => x.EndsWith(".log")).ToList();
            List<string> logFiles = new List<string>();
            files.ForEach(file => logFiles.Add(Path.GetFileName(file)));
            context.Response.ContentType = "application/json";
            await context.Response.WriteAsync(JSON.Serialize<List<string>>(logFiles));
        }
    }
}