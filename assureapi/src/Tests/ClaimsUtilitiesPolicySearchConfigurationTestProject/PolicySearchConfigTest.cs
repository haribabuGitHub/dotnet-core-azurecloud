// <copyright file="PolicySearchConfigTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesPolicySearchConfigurationTestProject
{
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
    using System.Collections.Generic;
    using Utilities.API;
    using Utilities.API.Controllers;
    using Utilities.Application.Models.PolicySearch;
    using Utilities.Infrastructure;

    public class PolicySearchConfigTest
    {
        private PolicySearchConfigController controller;
        private Mock<IPolicySearchConfigAdaptor> iPolicySearchConfigAdaptor;
        private Mock<IConfiguration> mockConfiguration;
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;
        private Mock<IWebHostEnvironment> hostingEnv;
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;

        /// <summary>
        /// Sets up this instance.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            Mock<IConfigurationSection> mockSection = new Mock<IConfigurationSection>();
            mockSection.Setup(x => x.Value).Returns("false");
            this.mockConfiguration = new Mock<IConfiguration>();
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "CloudDeployed"))).Returns(mockSection.Object);
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var context = new DefaultHttpContext();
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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "policysearchconfig" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "policysearchconfig_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));
            this.iPolicySearchConfigAdaptor = new Mock<IPolicySearchConfigAdaptor>();
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();

            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new PolicySearchConfigController(this.iPolicySearchConfigAdaptor.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                },
            };
            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "policysearchconfig" };
            var actionContext = new ActionContext
            {
                HttpContext = context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "policysearchconfig" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetPolicySearchConfigSetups");
            routeData.Values.Add("controller", "policysearchconfig");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("policysearchconfig", null)).Returns("http://localhost/policysearchconfig");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// GetPolicySearchConfigSetups.
        /// </summary>
        [Test]
        public void Test_GetPolicySearchConfigSetups()
        {
            OkObjectResult result = this.controller.GetPolicySearchConfigSetups() as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

        /// <summary>
        /// SavePolicySearchConfigSetups.
        /// </summary>
        [Test]
        public void Test_SavePolicySearchConfigSetups()
        {
            PolicySearch inputpolicysearchparams = new PolicySearch
            {
                SysName = true,
                PolSym = true,
                Module = true,
                Lob = true,
                PolNum = true,
                PolState = true,
                LocCmpny = true,
                LossDate = true,
                AgntNum = true,
                InsrdZip = true,
                CustNum = true,
                MstrCmpny = true,
                InsrdCity = true,
                InsrdSSN = true,
                GrpNum = true,
                InsrdLastName = true,
                InsrdFirstName = true,
                InsrdName = true,
                SysNameText = "System Name",
                PolSymText = "Policy Symbol",
                ModuleText = "Module",
                LobText = "Line of business",
                LocCmpnyText = "Location Company",
                LossDateText = "Loss of Date",
                AgntNumText = "Agent Number",
                InsrdZipText = "Insured Zip",
                CustNumText = "Customer Number",
                MstrCmpnyText = "Master Company",
                InsrdCityText = "Insured City",
                InsrdSSNText = "Insured SSN",
                GrpNumText = "Group Number",
                InsrdLastNameText = "InsuredLastName",
                InsrdFirstNameText = "InsuredFirstame",
                InsrdNameText = "InsuredName",
            };

            OkObjectResult result = this.controller.SavePolicySearchConfigSetups(inputpolicysearchparams) as OkObjectResult;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
        }

    }
}