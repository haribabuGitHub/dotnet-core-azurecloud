// <copyright file="CustomTaskTests.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace Utilities.API.Tests
{
    using System;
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
    using Utilities.API.Controllers.Taskmanager;
    using Utilities.Application;
    using Utilities.Application.Models.TaskManager;

    /// <summary>
    /// CustomTask Tests.
    /// </summary>
    public class CustomTaskTests
    {
        private readonly string returnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><Details><TaskType value=\"\"></TaskType><TaskType value=\"4\" systemmodulename=\"BES\">BES Scheduler</TaskType><TaskType value=\"47\" systemmodulename=\"DAPageAPIRedirection\">1099-MISC And NEC</TaskType><SubTaskName value=\"\"></SubTaskName><SubTaskName value=\"1\">Setup and Populate Data</SubTaskName><SubTaskName value=\"2\">Purge Data</SubTaskName><SubTaskName value=\"3\">Setup;Populate and Purge</SubTaskName><ScheduleType value=\"\"></ScheduleType><DisableDetailedStatus>0^*^*^-1</DisableDetailedStatus><SystemModuleName>BES^*^*^DAPageAPIRedirection</SystemModuleName><IsMultiCovOn>0</IsMultiCovOn><txtaEmailToAddr>ajain289@dxc.com</txtaEmailToAddr><chkAdd_EmailNotification>1</chkAdd_EmailNotification><rbStatus_TMEmailNotification>0</rbStatus_TMEmailNotification><chkRemove_JobFiles>0</chkRemove_JobFiles><SystemTimeZone>India Standard Time</SystemTimeZone><TimeZoneOffset>330</TimeZoneOffset></Details></Document></ResultMessage>";
        private CustomTasksController controller;
        private IConfiguration mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;
        private DefaultHttpContext context;
        private Mock<ITaskManager> taskManager;
        private Mock<ICustomTaskManager> customTaskManager;


        /// <summary>
        /// Sets up this instance.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            Dictionary<string, string> configuration = new Dictionary<string, string>()
            {
                { "CloudDeployed", "false" },
            };
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.returnResponse);
            this.taskManager = new Mock<ITaskManager>();
            this.customTaskManager = new Mock<ICustomTaskManager>();

            this.mockConfiguration = new ConfigurationBuilder().AddInMemoryCollection(configuration).Build();
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            this.context = new DefaultHttpContext();
            this.context.Request.Headers["userName"] = "dxc";
            this.context.Request.Headers["dsnName"] = "RMA";
            this.context.Request.Headers["clientId"] = "0";

            this.mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(this.context);
            ConnectionStrings connectionStrings = new ConnectionStrings()
            {
                SessionDataSource = string.Empty,
                RMXSecurity = string.Empty,
                TaskManagerDataSource = string.Empty,
                ViewDataSource = string.Empty,
            };

            this.mockConnectionStringsProvider = new Mock<IConnectionStringProvider>();
            this.mockConnectionStringsProvider.Setup(x => x.GetConnectionStrings()).Returns(connectionStrings);
            this.hostingEnv = new Mock<IWebHostEnvironment>();
            this.hostingEnv.Setup(x => x.ContentRootPath).Returns("..\\netcoreapp3.1");
            this.actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            List<ActionDescriptor> actionDescriptors = new List<ActionDescriptor>();
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "customtasks" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "customtasks_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration, connectionStrings);
            this.context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);
            List<TaskTypeOption> taskTypeOptions = new List<TaskTypeOption>();
            List<TaskType> lstTaskType = new List<TaskType>();
            this.taskManager.Setup(a => a.GetTaskList(It.IsAny<UserLogin>(), It.IsAny<IConfiguration>(), It.IsAny<ConnectionStrings>(), false)).Returns(taskTypeOptions);
            this.taskManager.Setup(a => a.GetTMNotificationStatusList(It.IsAny<ConnectionStrings>(), It.IsAny<IConfiguration>(), It.IsAny<UserLogin>())).Returns(lstTaskType);
            this.controller = new CustomTasksController(
                this.taskManager.Object,
                mockSharedservices.Object,
                commonServiceMock.Object,
                this.customTaskManager.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = this.context,
                },
            };

            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "customtasks" };
            var actionContext = new ActionContext
            {
                HttpContext = this.context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "customtasks" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", string.Empty);
            routeData.Values.Add("controller", "customtasks");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("customtasks", null)).Returns("http://localhost/customtasks");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// Test_CreateTasks_NullResponse.
        /// </summary>
        [Test]
        public void Test_CustomTasks_NullResponse()
        {
            Tasks tasks = new Tasks
            {
                TaskName = "test",
                TaskId = 1,
            };
            this.customTaskManager.Setup(a => a.CreateTaskType(tasks, null, null)).Returns(true);
            OkObjectResult result = this.controller.CreateTasks(tasks) as OkObjectResult;
            Tasks listResponse = result.Value as Tasks;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is ok");
            Assert.AreEqual("test", listResponse.TaskName);
            Assert.AreEqual(1, listResponse.TaskId);
            Assert.Pass();
        }

        /// <summary>
        /// Test_UpdateTaskType_NullResponse.
        /// </summary>
        [Test]
        public void Test_UpdateCustomTask_NullResponse()
        {
            Tasks tasks = new Tasks
            {
                TaskName = "test_up",
                TaskId = 1,
            };
            this.customTaskManager.Setup(a => a.UpdateTaskType(tasks, null, null)).Returns(true);
            OkObjectResult result = this.controller.CreateTasks(tasks) as OkObjectResult;
            Tasks listResponse = result.Value as Tasks;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is ok");
            Assert.AreEqual("test_up", listResponse.TaskName);
            Assert.AreEqual(1, listResponse.TaskId);
            Assert.Pass();
        }

        /// <summary>
        /// Test_TaskManager_DeleteCustomTask_NullResponse.
        /// </summary>
        [Test]
        public void Test_DeleteCustomTask_NullResponse()
        {
            this.taskManager.Setup(a => a.DeleteCustomTask(0, " ")).Returns(false);
            OkObjectResult result = this.controller.DeleteCustomTask(0) as OkObjectResult;
            bool response = Convert.ToBoolean(result.Value);
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not ok");
            Assert.IsTrue(!response, "the expected result met.");
            Assert.Pass();
        }
    }
}