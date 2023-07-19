// <copyright file="ExceptionHandler.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Core.Handlers
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Dynamic;
    using System.IO;
    using System.Net;
    using System.Text;
    using System.Threading.Tasks;
    using Claims.ExceptionTypes;
    using Claims.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using TextJsonFormatter = System.Text.Json;

    /// <summary>
    /// Custom Exception Handler.
    /// </summary>
    public class ExceptionHandler
    {
        private readonly RequestDelegate next;
        private readonly ILogger<ExceptionHandler> logger;
        private readonly IWebHostEnvironment env;

        /// <summary>
        /// Initializes a new instance of the <see cref="ExceptionHandler"/> class.
        /// </summary>
        /// <param name="next">Request Delegate.</param>
        /// <param name="logger">Logger.</param>
        /// <param name="env">Hosting Environment.</param>
        public ExceptionHandler(RequestDelegate next, ILogger<ExceptionHandler> logger, IWebHostEnvironment env)
        {
            this.next = next;
            this.logger = logger;
            this.env = env;
        }

        /// <summary>
        /// Invoke Async Call.
        /// </summary>
        /// <param name="context">HttpContext.</param>
        /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            var originalBodyStream = context.Response.Body;
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;
            try
            {
                await this.next(context);
                List<int> statusCodes = new List<int>() { (int)HttpStatusCode.NotFound, (int)HttpStatusCode.Forbidden, (int)HttpStatusCode.Unauthorized, (int)HttpStatusCode.NoContent };
                if (statusCodes.Contains(context.Response.StatusCode))
                {
                    var body = await FormatResponse(context.Response);
                    await this.HandleNotSuccessRequestAsync(context, context.Response.StatusCode, body);
                }
            }
            catch (System.Exception ex)
            {
                await this.HandleExceptionAsync(context, ex).ConfigureAwait(false);
            }
            finally
            {
                responseBody.Seek(0, SeekOrigin.Begin);
                await responseBody.CopyToAsync(originalBodyStream).ConfigureAwait(false);
            }
        }

        private Task HandleNotSuccessRequestAsync(HttpContext context, int code, string body)
        {
            Type type;
            context.Response.ContentType = context.Request.ContentType;
            string message = "You don't have authority to perform the requested operation. Please contact your system Administrator to enable the permission in Security Management System.";
            HttpStatusCode statusText = HttpStatusCode.Forbidden;

            switch (code)
            {
                case (int)HttpStatusCode.NotFound:
                    message = "The specified URI does not exist. Please verify and try again."; 
                    statusText = HttpStatusCode.NotFound; 
                    break;
                case (int)HttpStatusCode.NoContent:
                    message = "The specified URI does not contain any content.";
                    statusText = HttpStatusCode.NoContent;
                    break;
                case (int)HttpStatusCode.Unauthorized:
                    message = "Unauthorized Access.";
                    statusText = HttpStatusCode.Unauthorized;
                    break;
            }

            string bodyText;
            try
            {
                JContainer.Parse(body);
                bodyText = body;
            }
            catch (Exception)
            {
                bodyText = JsonConvert.SerializeObject(body);
            }

            dynamic bodyContent = JsonConvert.DeserializeObject<dynamic>(bodyText);
            type = bodyContent?.GetType();

            ApiMessage apiResponse;
            if (type is object && type.Equals(typeof(Newtonsoft.Json.Linq.JObject)))
            {
                apiResponse = JsonConvert.DeserializeObject<ApiMessage>(bodyText);
            }
            else
            {
                apiResponse = new ApiMessage { Message = message, Type = MessageType.ERROR };
            }

            apiResponse.StatusCode = code;
            apiResponse.StatusText = statusText.ToString();
            apiResponse.Message = string.IsNullOrEmpty(apiResponse.Message) ? message : apiResponse.Message;

            context.Response.StatusCode = code;
            this.logger.LogError("{apiResponse.Message}", apiResponse.Message);
            return context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(apiResponse));
        }

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            dynamic exceptionInfo = new ExpandoObject();
            HttpStatusCode status = HttpStatusCode.InternalServerError;
            string message = exception.Message;
            var exceptionType = exception.GetType();

            // Get stack trace and frame for the exception with source file information
            var st = new StackTrace(exception, true);
            var frame = st.GetFrame(0);

            // Get the Class Name, Method name and line number from the stack frame
            exceptionInfo.ClassName = frame.GetMethod().DeclaringType.FullName;
            exceptionInfo.MethodName = frame.GetMethod().Name;
            exceptionInfo.LineNumber = frame.GetFileLineNumber();

            // Log error in File or in Database
            object[] exInfo = new object[3] { exceptionInfo.ClassName, exceptionInfo.MethodName, exceptionInfo.LineNumber };
            this.logger.LogError(exception, "{ exception.Message} {ClassName} {MethodName} {LineNumber}", exception.Message, exInfo[0], exInfo[1], exInfo[2]);

            if (exceptionType == typeof(UnauthorizedAccessException))
            {
                message = "Unauthorized Access";
                status = HttpStatusCode.Unauthorized;
            }
            else if (exceptionType == typeof(NotImplementedException))
            {
                message = "A server error occurred.";
                status = HttpStatusCode.NotImplemented;
            }
            else if (exceptionType == typeof(RMAppException))
            {
                message = exception.Message;
                status = HttpStatusCode.InternalServerError;
            }

            // Serialise using the settings provided
            context.Response.ContentType = context.Request.ContentType;
            context.Response.StatusCode = (int)status;
            if (this.env.IsDevelopment())
            {
                return context.Response.WriteAsync(TextJsonFormatter.JsonSerializer.Serialize(new ApiMessage { StatusCode = (int)status, Message = message, StatusText = status.ToString(), Type = MessageType.ERROR, ExceptionInfo = exceptionInfo, StackTrace = exception.StackTrace }), Encoding.UTF8);
            }
            else
            {
                return context.Response.WriteAsync(TextJsonFormatter.JsonSerializer.Serialize(new ProdApiMessage { StatusCode = (int)status, Message = message, StatusText = status.ToString() }), Encoding.UTF8);
            }
        }

        private static async Task<string> FormatResponse(HttpResponse response)
        {
            response.Body.Seek(0, SeekOrigin.Begin);
            var plainBodyText = await new StreamReader(response.Body).ReadToEndAsync().ConfigureAwait(false);
            response.Body.Seek(0, SeekOrigin.Begin);
            return plainBodyText;
        }
    }
}