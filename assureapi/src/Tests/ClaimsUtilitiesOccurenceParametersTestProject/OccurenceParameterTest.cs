// <copyright file="OccurenceParameterTest.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesOccurenceParametersTestProject
{
    using System.Collections.Generic;
    using Claims.Cache;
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
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// The occurence parameter test.
    /// </summary>
    public class OccurenceParameterTest
    {
        private readonly string returnResponse = "<ResultMessage><MsgStatus><MsgStatusCd>Success</MsgStatusCd></MsgStatus><Document><form><group><displaycolumn><control type=\"\" name=\"FacilityName\">kiran</control><control type =\"\" name=\"FacilityAddress\">maharastra</control><control type =\"\" name=\"Address2\">andapura</control><control type =\"\" name=\"City\">abc</control><control type =\"\" name=\"StateZip\">raichur</control><control type =\"\" name=\"HCFANumber\">hussian</control><control type =\"\" name=\"ContactPerson\">afzalmohammed</control><control type =\"\" name=\"FacilityPhone\">9945020280</control><control type =\"\" name=\"FallEventCategId\">106</control><control type =\"\" name=\"MedicationId\">107</control><control type =\"\" name=\"SentinelId\"> 9533 9629</control><control type =\"\" name=\"EquipmentId\">109</control></displaycolumn></group></form></Document></ResultMessage>";

        /// <summary>
        ///  The  OccurenceParamController controller.
        /// </summary>
        private OccurenceParamController controller;

        /// <summary>
        ///  The  IOccurenceParameterAdaptor.</summary>
        /// </summary>
        private Mock<IOccurenceParameter> occurenceParameterhelper;

        /// <summary>
        ///  The  IConfiguration.</summary>
        /// </summary>
        private Mock<IConfiguration> mockConfiguration;

        /// <summary>
        ///  The  IHttpContextAccessor.</summary>
        /// </summary>
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;

        /// <summary>
        ///  The  IConnectionStringProvider.</summary>
        /// </summary>
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;

        /// <summary>
        ///  The  IWebHostEnvironment.</summary>
        /// </summary>
        private Mock<IWebHostEnvironment> hostingEnv;

        /// <summary>
        ///  The  IActionDescriptorCollectionProvider.</summary>
        /// </summary>
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;

        /// <summary>
        /// context.
        /// </summary>
        private DefaultHttpContext context;

        /// <summary>
        /// The setup for controller object.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            commonServiceMock.Setup(a => a.ProcessRequest(It.IsAny<string>(), It.IsAny<UserLogin>())).Returns(this.returnResponse);
            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            this.mockConfiguration = new Mock<IConfiguration>();
            Mock<IConfigurationSection> mockSection = new Mock<IConfigurationSection>();
            mockSection.Setup(x => x.Value).Returns("false");
            this.mockConfiguration = new Mock<IConfiguration>();
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "CloudDeployed"))).Returns(mockSection.Object);
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            this.context = new DefaultHttpContext();
            context.Request.Headers["userName"] = string.Empty;
            context.Request.Headers["dsnName"] = string.Empty;
            context.Request.Headers["clientId"] = string.Empty;

            this.mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(context);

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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "occurenceparam" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "occurenceparam_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.occurenceParameterhelper = new Mock<IOccurenceParameter>();
            this.occurenceParameterhelper.Setup(a => a.LoadEventConfiguartion(It.IsAny<LocalCache>(), null));
            UserLogin userLoginMock = new UserLogin(0, mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);
            this.controller = new OccurenceParamController(this.occurenceParameterhelper.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                }
            };

            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "occurenceparam" };
            var actionContext = new ActionContext
            {
                HttpContext = this.context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "occurenceparam" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetOccurenceParameter");
            routeData.Values.Add("controller", "occurenceparam");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("occurenceparam", null)).Returns("http://localhost/occurenceparam");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// The Testcase for Get OccurenceParams.
        /// </summary>
        [Test]
        public void Test_GetOccurenceParameter()
        {
            OkObjectResult result = this.controller.GetOccurenceParameter() as OkObjectResult;
            OccurenceParameter occurenceParameter = result.Value as OccurenceParameter;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(occurenceParameter, "the response is not null.");
            Assert.AreEqual("kiran", occurenceParameter.FacilityName);
            Assert.AreEqual("afzalmohammed", occurenceParameter.ContactPerson);
        }

        /// <summary>
        /// The Testcase for Save OccurenceParams.
        /// </summary>
        [Test]
        public void Test_SaveOccurenceParam()
        {
            OccurenceParameter occurenceParameter = new OccurenceParameter();
            OkObjectResult result = this.controller.SaveOccurenceParam(occurenceParameter) as OkObjectResult;
            OccurenceParameter occurenceParametersetup = result.Value as OccurenceParameter;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.IsNotNull(occurenceParametersetup.EquipmentIds, "the equipment Id is not null.");
            Assert.IsNotNull(occurenceParametersetup.SentinelIds, "the Sentinel Id is not null.");
            Assert.AreEqual("abc", occurenceParametersetup.City);
            Assert.AreEqual("9945020280", occurenceParametersetup.FacilityPhone);
        }
    }
}
