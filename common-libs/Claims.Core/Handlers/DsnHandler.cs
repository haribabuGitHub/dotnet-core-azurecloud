// <copyright file="DsnHandler.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Claims.Core.Handlers
{
    using System.Collections.Generic;
    using System.Linq;
    using System.Threading.Tasks;
    using Claims.Db;
    using Claims.Models;
    using Microsoft.AspNetCore.Http;

    /// <summary>
    /// Custom DSN Handler.
    /// </summary>
    public class DsnHandler
    {
        private readonly RequestDelegate next;
        private readonly ConnectionStrings connectionStrings;

        /// <summary>
        /// Initializes a new instance of the <see cref="DsnHandler"/> class.
        /// </summary>
        /// <param name="next">Request Delegate.</param>
        /// <param name="env">Hosting Environment.</param>
        /// <param name="connectionStringProvider">Connection String Provider</param>
        public DsnHandler(RequestDelegate next, IConnectionStringProvider connectionStringProvider)
        {
            this.next = next;
            this.connectionStrings = connectionStringProvider.GetConnectionStrings();
        }

        /// <summary>
        /// Invoke Async Call.
        /// </summary>
        /// <param name="context">HttpContext.</param>
        /// <returns>A <see cref="Task"/> representing the result of the asynchronous operation.</returns>
        public async Task InvokeAsync(HttpContext context)
        {
            if (context.Request.Path.HasValue && (!context.Request.Path.Value.Contains("/datasource") && !context.Request.Path.Value.Contains("/token")))
            {
                string dsnName = GetHeaderValue(context, "dsnname");
                string userName = GetHeaderValue(context, "username");

                if (string.IsNullOrEmpty(userName))
                {
                    ApiMessage apiResponse = new ApiMessage { Message = "Invalid User Name", Type = MessageType.ERROR };
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(apiResponse));
                }
                else
                {
                    if (this.GetUserDsnDetails(userName, ref dsnName, out string message))
                    {
                        RemoveHeaderKey(context, "dsnName");
                        context.Request.Headers["dsnName"] = dsnName;
                        await this.next(context);
                    }
                    else
                    {
                        if (string.IsNullOrEmpty(message))
                        {
                            message = "Invalid_DSN";
                        }

                        ApiMessage apiResponse = new ApiMessage { Message = message, Type = MessageType.ERROR };
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        await context.Response.WriteAsync(System.Text.Json.JsonSerializer.Serialize(apiResponse));
                    }
                }
            }
            else
            {
                await this.next(context);
            }
        }

        private static void RemoveHeaderKey(HttpContext context, string key)
        {
            if (context.Request.Headers.ContainsKey(key))
            {
                context.Request.Headers.Remove(key);
            }
        }

        private static string GetHeaderValue(HttpContext context, string key)
        {
            string value = string.Empty;
            if (context.Request.Headers.ContainsKey(key))
            {
                value = context.Request.Headers[key];
            }

            return value;
        }

        /// <summary>
        /// Get User DSN Details
        /// </summary>
        /// <param name="userName">User Name.</param>
        /// <param name="dsnName">DSN Name.</param>
        /// <returns>bool value.</returns>
        protected bool GetUserDsnDetails(string userName, ref string dsnName, out string message)
        {
            bool result = false;
            message = string.Empty;
            Dictionary<int, string> dsnList = new Dictionary<int, string>();
            
            PopulateDSNList(dsnList, userName);

            if (dsnList.Count <= 0)
            {
                message = "User don't have any DSN access permission.";
                result = false;
            }
            else if (dsnList.Count == 1)
            {
                if (string.IsNullOrEmpty(dsnName))
                {
                    if (!string.IsNullOrEmpty(dsnList.ElementAt(0).Value))
                    {
                        dsnName = dsnList.ElementAt(0).Value;
                        result = true;
                    }
                    else
                    {
                        message = "User don't have any DSN access permission.";
                    }
                }
                else if (dsnList.ContainsValue(dsnName))
                {
                    result = true;
                }
                else
                {
                    message = "Given DSN name is invalid.";
                }
            }
            else if (dsnList.Count > 1)
            {
                if (string.IsNullOrEmpty(dsnName))
                {
                    message = "Invalid_DSN";
                }
                else if (dsnList.ContainsValue(dsnName))
                {
                    result = true;
                }
                else
                {
                    message = "Invalid_DSN";
                }
            }

            return result;
        }

        private void PopulateDSNList(Dictionary<int, string> dsnList, string userName)
        {
            Dictionary<string, object> parameters = new Dictionary<string, object>
            {
                { "username", userName },
            };
            string queryString = "select DATA_SOURCE_TABLE.DSNID, DATA_SOURCE_TABLE.DSN from USER_DETAILS_TABLE INNER JOIN USER_TABLE on USER_DETAILS_TABLE.USER_ID = USER_TABLE.USER_ID" +
                                                " INNER JOIN DATA_SOURCE_TABLE on USER_DETAILS_TABLE.DSNID = DATA_SOURCE_TABLE.DSNID where USER_DETAILS_TABLE.LOGIN_NAME = ~username~";
            using DbReader reader = DbFactory.ExecuteReader(this.connectionStrings.RMXSecurity, queryString, parameters);
            while (reader.Read())
            {
                dsnList.Add(reader.GetInt("DSNID"), reader.GetString("DSN"));
            }
        }
    }
}