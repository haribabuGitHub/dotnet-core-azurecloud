// <copyright file="ActivityLogsTest.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace ClaimsUtilitiesActivityLogsTestProject
{
    using System.Collections.Generic;
    using Claims.Core;
    using Claims.Models;
    using Claims.Security;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Abstractions;
    using Microsoft.AspNetCore.Mvc.Controllers;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.AspNetCore.Mvc.Routing;
    using Microsoft.Extensions.Configuration;
    using Moq;
    using NUnit.Framework;
    using Utilities.API;
    using Utilities.API.Controllers;
    using Utilities.Application.Models.ActivityLogs;
    using Utilities.Application.Models.Common;

    /// <summary>
    /// Activity log test cases.
    /// </summary>
    public class ActivityLogsTest
    {
        private readonly string returnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><SearchResults><search TotalRows=\"46\" PageSize=\"100\" PageNumber=\"1\" TotalPages=\"1\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"09/21/2021\" time=\"3:59 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"csc\" accesstype=\"VW View\" date=\"09/21/2021\" time=\"12:44 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"09/21/2021\" time=\"12:35 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"09/21/2021\" time=\"12:35 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"9:05 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"9:05 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"9:00 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"8:59 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"5:19 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"5:15 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"5:15 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"5:08 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"5:07 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"3:32 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"3:32 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"3:21 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"3:20 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"2:34 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"2:34 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"2:23 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"2:23 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"2:09 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"2:09 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"2:05 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"2:05 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"1:59 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"1:59 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"1:53 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"1:52 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"1:47 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"1:47 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"1:44 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"1:43 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"1:33 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"1:33 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"1:25 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"1:25 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"1:04 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"1:01 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"1:00 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/24/2021\" time=\"12:53 AM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/23/2021\" time=\"5:45 PM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/23/2021\" time=\"5:45 PM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/23/2021\" time=\"3:29 PM\" /><row name=\"New patient\" operation=\"Search\" login=\"Client1\" accesstype=\"VW View\" date=\"06/23/2021\" time=\"3:29 PM\" /><row name=\"New patient\" operation=\"GC/Person Involved\" login=\"Client1\" accesstype=\"NW New\" date=\"06/23/2021\" time=\"3:27 PM\" /><operation><option value=\"\"></option><option value=\"Event Occurrence/Person Involved\">Event Occurrence/Person Involved</option><option value=\"Search\">Search</option><option value=\"GC/Person Involved\">GC/Person Involved</option><option value=\"Search/Event\">Search/Event</option></operation><accesstype><option value=\"\"></option><option value=\"4765\">NW New</option><option value=\"4766\">VW View</option><option value=\"4767\">UD Updated</option><option value=\"4768\">DL Deleted</option></accesstype><userlogin><option value=\"\"></option><option value=\"john\">john</option><option value=\"Client1\">Client1</option><option value=\"admindod\">admindod</option><option value=\"csc\">csc</option></userlogin></SearchResults></Document></ResultMessage>";
        private ActivityLogController controller;
        private DefaultHttpContext context;
        private IConfiguration mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;

        /// <summary>Sets up this instance.</summary>
        [SetUp]
        public void Setup()
        {
            Dictionary<string, string> configuration = new Dictionary<string, string>()
            {
                { "CloudDeployed", "false" },
                { "UseSslOnLoadBalancer", "false" },
            };
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            this.mockConfiguration = new ConfigurationBuilder().AddInMemoryCollection(configuration).Build();
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            this.context = new DefaultHttpContext();
            this.context.Request.Headers["userName"] = "client1";
            this.context.Request.Headers["dsnName"] = "CloudClient1";
            this.context.Request.Headers["clientId"] = "0";

            this.mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(this.context);
            ConnectionStrings connectionStrings = new ConnectionStrings()
            {
                SessionDataSource = string.Empty,
                RMXSecurity = string.Empty,
                TaskManagerDataSource = string.Empty,
                ViewDataSource = string.Empty,
            };

            commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.returnResponse);
            this.mockConnectionStringsProvider = new Mock<IConnectionStringProvider>();
            this.mockConnectionStringsProvider.Setup(x => x.GetConnectionStrings()).Returns(connectionStrings);
            this.hostingEnv = new Mock<IWebHostEnvironment>();
            this.hostingEnv.Setup(x => x.ContentRootPath).Returns("..\\netcoreapp3.1");

            this.actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            List<ActionDescriptor> actionDescriptors = new List<ActionDescriptor>();
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "activitylogs" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "activitylogs_search",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            UserLogin userLoginMock = new UserLogin(1, this.mockConfiguration, connectionStrings);
            this.context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new ActivityLogController(mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = this.context,
                },
            };

            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "activitylogs" };
            var actionContext = new ActionContext
            {
                HttpContext = this.context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "activitylogs" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "ActivityLogsSearch");
            routeData.Values.Add("controller", "activitylogs");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("activitylogs/search", null)).Returns("http://localhost/activitylogs/search");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// GetNCCIStateMappings test.
        /// </summary>
        [Test]
        public void Test_ActivityLogsSearch()
        {
            ActivityLogSearch activityLogSearch = new ActivityLogSearch();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.QueryString = new QueryString(string.Empty);
            OkObjectResult result = this.controller.ActivityLogsSearch(activityLogSearch) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is ok");
        }
    }
}
