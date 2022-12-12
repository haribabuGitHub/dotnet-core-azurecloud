// <copyright file="JobsTests.cs" company="PlaceholderCompany">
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
    /// Jobs Tests.
    /// </summary>
    public class JobsTests
    {
        /// <summary>
        /// returnResponse.
        /// </summary>
        private readonly string scheduledTaskreturnResponse = "<ResultMessage><MsgStatus><MsgStatusCd></MsgStatusCd></MsgStatus><Document><TaskDocument><TaskInfoList><listhead><taskname></taskname><description></description><taskstate></taskstate><startdttm></startdttm><enddttm></enddttm><jobstateid></jobstateid></listhead></TaskInfoList><ArchivedTaskInfoList ><option><taskname>BES Scheduler</taskname><description>Build BES groups</description><taskstate>Completed With Error</taskstate><status type=\"warning\" state=\"Completed With Error\" /><startdttm>01-13-2022 8:27 PM</startdttm><enddttm>01-13-2022 8:27 PM</enddttm><jobid>23019</jobid><dataintegratorjob>False</dataintegratorjob><jobstateid>4</jobstateid></option></ArchivedTaskInfoList></TaskDocument></Document></ResultMessage>";
        private readonly string jobsreturnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><TaskDocument><TaskInfoList><listhead><taskname></taskname><description></description><taskstate></taskstate><startdttm></startdttm><enddttm></enddttm><jobstateid>Job State Id</jobstateid></listhead></TaskInfoList><ArchivedTaskInfoList rowstart=\"0\" rowend=\"14\" totalrecords=\"14\" pagesize=\"50\" pagenumber=\"1\" totalpages=\"1\"><listhead><taskname></taskname><description></description><taskstate></taskstate><startdttm></startdttm><enddttm></enddttm><dataintegratorjob>Data Integrator Job</dataintegratorjob><jobstateid>Job State Id</jobstateid></listhead><option><taskname>BES Scheduler</taskname><description>Build BES groups</description><taskstate>Completed With Error</taskstate><status type=\"warning\" state=\"Completed With Error\" /><startdttm>01-11-2022 2:44 PM</startdttm><enddttm>01-11-2022 2:44 PM</enddttm><jobid>23017</jobid><dataintegratorjob>False</dataintegratorjob><jobstateid>4</jobstateid></option></ArchivedTaskInfoList></TaskDocument></Document></ResultMessage>";
        private readonly string reservebalancereturnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><Details><ScheduleTypeId></ScheduleTypeId><ScheduleTypeText></ScheduleTypeText><LangCode>1033</LangCode><CronExpression>0 4 20 28 4 ? 2022</CronExpression><CronType>-1</CronType><TaskTypeText>Reserve Balance</TaskTypeText><TaskNameLabel></TaskNameLabel><SubTaskNameLabel></SubTaskNameLabel><ScheduleId>0</ScheduleId><chkAdd_EmailNotification>False</chkAdd_EmailNotification><rbStatus_TMEmailNotification>1</rbStatus_TMEmailNotification><LoginUserNameToEmail></LoginUserNameToEmail><chkRemove_JobFiles>False</chkRemove_JobFiles><TaskType>14</TaskType><TaskName>Reserve Balance</TaskName><SubTaskValue>0</SubTaskValue><OptionsetId>0</OptionsetId><SystemModuleName>Resbal</SystemModuleName><IsDataIntegratorTask>0</IsDataIntegratorTask><ResbalOption>2</ResbalOption><ResbalClaimNumber>test</ResbalClaimNumber><CorrectReserveHistory>False</CorrectReserveHistory><FromDate></FromDate><ToDate></ToDate><saved>true</saved></Details></Document></ResultMessage>";
        private readonly string finhistoryreturnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><Details><ScheduleTypeId></ScheduleTypeId><ScheduleTypeText></ScheduleTypeText><LangCode>1033</LangCode><CronExpression>* 0 0 ? * * *</CronExpression><CronType></CronType><TaskTypeText>Financial History Processing</TaskTypeText><TaskNameLabel></TaskNameLabel><SubTaskNameLabel></SubTaskNameLabel><ScheduleId>0</ScheduleId><chkAdd_EmailNotification>False</chkAdd_EmailNotification><rbStatus_TMEmailNotification>1</rbStatus_TMEmailNotification><LoginUserNameToEmail></LoginUserNameToEmail><chkRemove_JobFiles>False</chkRemove_JobFiles><TaskType>2</TaskType><TaskName>Financial History Processing</TaskName><SubTaskValue>0</SubTaskValue><OptionsetId>0</OptionsetId><SystemModuleName>custom</SystemModuleName><IsDataIntegratorTask>0</IsDataIntegratorTask><ZeroBasedFinHistOptionValue>1</ZeroBasedFinHistOptionValue><UserArguments>-full</UserArguments><saved>true</saved></Details></Document></ResultMessage>";
        private readonly string claimbalancingreturnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><Details><ScheduleTypeId></ScheduleTypeId><ScheduleTypeText></ScheduleTypeText><LangCode>1033</LangCode><CronExpression>0 4 20 28 4 ? 2022</CronExpression><CronType>-1</CronType><TaskTypeText>Claim Balancing</TaskTypeText><TaskNameLabel></TaskNameLabel><SubTaskNameLabel></SubTaskNameLabel><ScheduleId>0</ScheduleId><chkAdd_EmailNotification>False</chkAdd_EmailNotification><rbStatus_TMEmailNotification>1</rbStatus_TMEmailNotification><LoginUserNameToEmail></LoginUserNameToEmail><chkRemove_JobFiles>False</chkRemove_JobFiles><TaskType>14</TaskType><TaskName>Claim Balancing</TaskName><SubTaskValue>0</SubTaskValue><OptionsetId>0</OptionsetId><SystemModuleName>ClaimBalancing</SystemModuleName><IsDataIntegratorTask>0</IsDataIntegratorTask><policySystem>2</policySystem><ClmBalanceDate>test</ClmBalanceDate><ClaimType>False</ClaimType><FromDate></FromDate><ToDate></ToDate><saved>true</saved></Details></Document></ResultMessage>";
        private readonly string jobStatusReturnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><Status><JobId>23018</JobId><StatusDetails>The system cannot find the file specified</StatusDetails></Status></Document></ResultMessage>";
        private JobsController controller;
        private IConfiguration mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;
        private DefaultHttpContext context;
        private Mock<ITaskManager> taskUtilities;
        private Mock<ICommonService> commonServiceMock;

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
            this.taskUtilities = new Mock<ITaskManager>();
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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "jobs" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "jobs_view",
            };
            actionDescriptors.Add(actionDescriptor);
            this.commonServiceMock = new Mock<ICommonService>();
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
            this.taskUtilities.Setup(a => a.GetTaskList(It.IsAny<UserLogin>(), It.IsAny<IConfiguration>(), It.IsAny<ConnectionStrings>(), false)).Returns(taskTypeOptions);
            this.controller = new JobsController(
                this.taskUtilities.Object,
                mockSharedservices.Object,
                this.commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = this.context,
                },
            };

            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "jobs" };
            var actionContext = new ActionContext
            {
                HttpContext = this.context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "jobs" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "jobs");
            routeData.Values.Add("controller", "jobs");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("jobsview", null)).Returns("http://localhost/jobs");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// Test_ScheduledJobs_CheckFor_NullResponse.
        /// </summary>
        [Test]
        public void Test_ScheduledJobs_CheckFor_NullResponse()
        {
            this.commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.scheduledTaskreturnResponse);
            OkObjectResult result = this.controller.Jobs() as OkObjectResult;
            ScheduledJobs listResponse = result.Value as ScheduledJobs;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not ok");
            Assert.IsNotNull(listResponse.Embedded, "the embedded property is not null");
            Assert.IsNotNull(listResponse.Embedded.Jobs, "the jobs property is not null");
            Assert.IsTrue(listResponse.Embedded.Jobs.Count.Equals(default), "the scheduled task count is not equal to zero.");
            Assert.IsNotNull(listResponse.Links, "the links property is not null");
            Assert.Pass();
        }

        /// <summary>
        /// Test_RunningJobs_CheckFor_NullResponse.
        /// </summary>
        [Test]
        public void Test_RunningJobs_CheckFor_NullResponse()
        {
            this.SetUpMockJob();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.QueryString = new QueryString("?type=running");
            OkObjectResult result = this.controller.Jobs() as OkObjectResult;
            Job listResponse = result.Value as Job;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not ok");
            Assert.IsNotNull(listResponse.Embedded, "the embedded property is not null");
            Assert.IsNotNull(listResponse.Embedded.Jobs, "the jobs property is not null");
            Assert.IsTrue(listResponse.Embedded.Jobs.Count.Equals(default), "the running jobs count is not equal to zero.");
            Assert.IsNotNull(listResponse.Links, "the links property is not null");
            Assert.Pass();
        }

        /// <summary>
        /// Test_JobsStatus_CheckFor_NullResponse.
        /// </summary>
        [Test]
        public void Test_JobsStatus_CheckFor_NullResponse()
        {
            this.commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.jobStatusReturnResponse);
            OkObjectResult result = this.controller.GetJobsStatus(0) as OkObjectResult;
            string[] listResponse = result.Value as string[];
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not ok");
            Assert.IsNotNull(listResponse, "the document property is not null");
            Assert.AreEqual("The system cannot find the file specified", listResponse[0]);
            Assert.Pass();
        }

        /// <summary>
        /// Test_ArchivedJobs_CheckFor_NullResponse.
        /// </summary>
        [Test]
        public void Test_ArchivedJobs_CheckFor_NullResponse()
        {
            this.SetUpMockJob();
            this.mockIHttpContextAccessor.Object.HttpContext.Request.QueryString = new QueryString("?type=archivejobs");
            OkObjectResult result = this.controller.Jobs() as OkObjectResult;
            Job listResponse = result.Value as Job;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not ok");
            Assert.IsNotNull(listResponse.Embedded, "the embedded property is not null");
            Assert.IsNotNull(listResponse.Embedded.Jobs, "the jobs property is not null");
            Assert.IsTrue(!listResponse.Embedded.Jobs.Count.Equals(default), "the jobs count is not equal to zero.");
            Assert.IsNotNull(listResponse.Links, "the links property is not null");
            Assert.Pass();
        }

        /// <summary>
        /// Test_DownloadJob_NullResponse.
        /// </summary>
        [Test]
        public void Test_DownloadJob_NullResponse()
        {
            this.SetUpMockDownloadJob();
            OkObjectResult result = this.controller.DownloadJob(0) as OkObjectResult;
            JobFile listResponse = result.Value as JobFile;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not ok");
            Assert.IsNotNull(listResponse.FileContents, "the FileContents property is not null");
            Assert.IsNotNull(listResponse.FileName, "the FileName property is not null");
            Assert.IsTrue(listResponse.JobId.Equals(default), "the expected result met.");
            Assert.Pass();
        }

        /// <summary>
        /// Test_CreateJob_NullResponse.
        /// </summary>
        [Test]
        public void Test_CreateJobBESScheduler_NullResponse()
        {
            this.SetUpMockJob();
            BesSchedular bESSchedular = new BesSchedular
            {
                AdminLogin = "test",
                AdminPassword = "password",
            };
            OkObjectResult result = this.controller.CreateJobBESScheduler(bESSchedular) as OkObjectResult;
            BesSchedular listResponse = result.Value as BesSchedular;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is ok");
            Assert.AreEqual("password", listResponse.AdminPassword);
            Assert.AreEqual("test", listResponse.AdminLogin);
            Assert.Pass();
        }

        /// <summary>
        /// Test_CreateJob_NullResponse.
        /// </summary>
        [Test]
        public void Test_SaveJobBESScheduler_NullResponse()
        {
            this.SetUpMockJob();
            BesSchedular bESSchedular = new BesSchedular
            {
                AdminLogin = "test",
                AdminPassword = "password",
            };
            OkObjectResult result = this.controller.SaveJobBESScheduler(bESSchedular) as OkObjectResult;
            BesSchedular listResponse = result.Value as BesSchedular;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is ok");
            Assert.AreEqual("password", listResponse.AdminPassword);
            Assert.AreEqual("test", listResponse.AdminLogin);
            Assert.Pass();
        }

        /// <summary>
        /// Test_DeleteJob_CheckResponse.
        /// </summary>
        [Test]
        public void Test_DeleteJob_CheckResponse()
        {
            this.SetUpMockDeleteJob();
            OkObjectResult result = this.controller.DeleteJob() as OkObjectResult;
            bool listResponse = Convert.ToBoolean(result.Value);
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is not ok");
            Assert.IsTrue(!listResponse, "the expected result met.");
            Assert.Pass();
        }

        /// <summary>
        /// Test_CreateCustomTask_NullResponse.
        /// </summary>
        [Test]
        public void Test_CreateCustomTask_NullResponse()
        {
            this.SetUpMockJob();
            Dictionary<string, string> valuePairs = new Dictionary<string, string>
            {
                { "test", "test" },
            };
            CustomTask customTask = new CustomTask
            {
                CustomParameter = valuePairs,
            };
            OkObjectResult result = this.controller.CreateCustomTask(customTask) as OkObjectResult;
            CustomTask listResponse = result.Value as CustomTask;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is ok");
            Assert.AreEqual(true, listResponse.CustomParameter.ContainsKey("test"));
            Assert.Pass();
        }

        /// <summary>
        /// Test_SaveCustomTask_NullResponse.
        /// </summary>
        [Test]
        public void Test_SaveCustomTask_NullResponse()
        {
            this.SetUpMockJob();
            Dictionary<string, string> valuePairs = new Dictionary<string, string>
            {
                { "test_up", "test_up" },
            };
            CustomTask customTask = new CustomTask
            {
                CustomParameter = valuePairs,
            };
            OkObjectResult result = this.controller.SaveCustomTask(customTask) as OkObjectResult;
            CustomTask listResponse = result.Value as CustomTask;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is ok");
            Assert.AreEqual(true, listResponse.CustomParameter.ContainsKey("test_up"));
            Assert.Pass();
        }

        /// <summary>
        /// Test_CreateJobReserveBalance.
        /// </summary>
        [Test]
        public void Test_CreateJobReserveBalance_NullResponse()
        {
            this.SetUpMockReservebalanceJob();
            ReserveBalance reserveBalance = new ReserveBalance
            {
                ResbalClaimNumber = "test",
                ResbalOption = "2",
            };
            OkObjectResult result = this.controller.CreateJobReserveBalance(reserveBalance) as OkObjectResult;
            ReserveBalance listResponse = result.Value as ReserveBalance;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is ok");
            Assert.AreEqual("2", listResponse.ResbalOption);
            Assert.AreEqual("test", listResponse.ResbalClaimNumber);
            Assert.Pass();
        }

        /// <summary>
        /// Test_SaveJobReserveBalance.
        /// </summary>
        [Test]
        public void Test_SaveJobReserveBalance_NullResponse()
        {
            this.SetUpMockReservebalanceJob();
            ReserveBalance reserveBalance = new ReserveBalance
            {
                ResbalClaimNumber = "test",
                ResbalOption = "2",
            };
            OkObjectResult result = this.controller.SaveJobReserveBalance(reserveBalance) as OkObjectResult;
            ReserveBalance listResponse = result.Value as ReserveBalance;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is ok");
            Assert.AreEqual("2", listResponse.ResbalOption);
            Assert.AreEqual("test", listResponse.ResbalClaimNumber);
            Assert.Pass();
        }

        /// <summary>
        /// Test_CreateJobFinancialHistoryProcessing.
        /// </summary>
        [Test]
        public void Test_CreateJobFinancialHistoryProcessing_NullResponse()
        {
            this.SetUpMockFinHistoryJob();
            FinancialHistoryProcessing financialHistoryProcessing = new FinancialHistoryProcessing
            {
                ZeroBasedFinHistOptionValue = "1",
            };
            OkObjectResult result = this.controller.CreateJobFinancialHistoryProcessing(financialHistoryProcessing) as OkObjectResult;
            FinancialHistoryProcessing listResponse = result.Value as FinancialHistoryProcessing;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is ok");
            Assert.AreEqual("1", listResponse.ZeroBasedFinHistOptionValue);
            Assert.Pass();
        }

        /// <summary>
        /// Test_SaveJobFinancialHistoryProcessing.
        /// </summary>
        [Test]
        public void Test_SaveJobFinancialHistoryProcessing_NullResponse()
        {
            this.SetUpMockFinHistoryJob();
            FinancialHistoryProcessing financialHistoryProcessing = new FinancialHistoryProcessing
            {
                ZeroBasedFinHistOptionValue = "1",
            };
            OkObjectResult result = this.controller.SaveJobFinancialHistoryProcessing(financialHistoryProcessing) as OkObjectResult;
            FinancialHistoryProcessing listResponse = result.Value as FinancialHistoryProcessing;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is ok");
            Assert.AreEqual("1", listResponse.ZeroBasedFinHistOptionValue);
            Assert.Pass();
        }

        /// <summary>
        /// Test_CreateJobClaimBalancing.
        /// </summary>
        [Test]
        public void Test_CreateJobClaimBalancing_NullResponse()
        {
            this.SetUpMockClaimBalancingJob();
            ClaimBalancing claimBalancing = new ClaimBalancing
            {
                PolicySystemsClaimsBalancing = "test",
            };
            OkObjectResult result = this.controller.CreateJobClaimBalancing(claimBalancing) as OkObjectResult;
            ClaimBalancing listResponse = result.Value as ClaimBalancing;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is ok");
            Assert.AreEqual("test", listResponse.PolicySystemsClaimsBalancing);
            Assert.Pass();
        }

        /// <summary>
        /// Test_SaveJobClaimBalancing.
        /// </summary>
        [Test]
        public void Test_SaveJobClaimBalancing_NullResponse()
        {
            this.SetUpMockClaimBalancingJob();
            ClaimBalancing claimBalancing = new ClaimBalancing
            {
                PolicySystemsClaimsBalancing = "test",
            };
            OkObjectResult result = this.controller.SaveJobClaimBalancing(claimBalancing) as OkObjectResult;
            ClaimBalancing listResponse = result.Value as ClaimBalancing;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result.Value, "the response is ok");
            Assert.AreEqual("test", listResponse.PolicySystemsClaimsBalancing);
            Assert.Pass();
        }

        /// <summary>
        /// Sets up mock delete job.
        /// </summary>
        private void SetUpMockDeleteJob()
        {
            this.taskUtilities.Setup(x => x.DeleteSchedule("0", null, string.Empty)).Returns(false);
        }

        /// <summary>
        /// Sets up mock delete job.
        /// </summary>
        private void SetUpMockJob()
        {
            this.commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.jobsreturnResponse);
        }

        /// <summary>
        /// Sets up mock reserve balance job.
        /// </summary>
        private void SetUpMockReservebalanceJob()
        {
            this.commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.reservebalancereturnResponse);
        }

        /// <summary>
        /// Sets up mock claim balancing job.
        /// </summary>
        private void SetUpMockClaimBalancingJob()
        {
            this.commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.claimbalancingreturnResponse);
        }

        /// <summary>
        /// SetUp Mock FinHistory Job.
        /// </summary>
        private void SetUpMockFinHistoryJob()
        {
            this.commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.finhistoryreturnResponse);
        }

        /// <summary>
        /// Sets up mock download job.
        /// </summary>
        private void SetUpMockDownloadJob()
        {
            JobFile objJobFile = new JobFile();
            this.taskUtilities.Setup(x => x.RetrieveJobFile(0, string.Empty, 0)).Returns(objJobFile);
        }
    }
}