// <copyright file="JurisPreparerInfoTest.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

namespace ClaimsUtilitiesJurisPreparerInfoTestProject
{
    using System.Collections.Generic;
    using System.Xml;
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
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>
    /// Juris Preparer Info Test.
    /// </summary>
    public class JurisPreparerInfoTest
    {
        /// <summary>
        /// output XmlDocument.
        /// </summary>
        private readonly XmlDocument outXmlDocument = new XmlDocument
        {
            InnerXml = "<JurisPreparer><preparerName>mockName</preparerName><preparerTitle>title</preparerTitle><preparerPhone>(123) 456-7890</preparerPhone><rememberInfo>true</rememberInfo></JurisPreparer>",
        };

        /// <summary>The controller.</summary>
        private JurisPreparerInfoController controller;

        /// <summary>The i juris Preparer Info Adaptor.</summary>
        private Mock<IJurisPreparerInfoAdaptor> jurisPreparerInfoAdaptor;

        /// <summary>The mock configuration.</summary>
        private Mock<IConfiguration> mockConfiguration;

        /// <summary>The mock i HTTP context accessor.</summary>
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;

        /// <summary>
        /// The Mock connectionstringprovider.
        /// </summary>
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;

        /// <summary>
        /// hosting environment.
        /// </summary>
        private Mock<IWebHostEnvironment> hostingEnv;

        /// <summary>
        /// The mock actiondescriptor.
        /// </summary>
        private Mock<IActionDescriptorCollectionProvider> actionDescriptorProvider;

        /// <summary>
        /// context.
        /// </summary>
        private DefaultHttpContext context;

        /// <summary>
        /// Sets up this insatance.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            Mock<ICommonService> commonServiceMock = new Mock<ICommonService>();
            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            Mock<IConfigurationSection> mockSection = new Mock<IConfigurationSection>();
            mockSection.Setup(x => x.Value).Returns("false");
            this.mockConfiguration = new Mock<IConfiguration>();
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            this.mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "CloudDeployed"))).Returns(mockSection.Object);
            this.mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            this.context = new DefaultHttpContext();
            this.context.Request.Headers["userName"] = "csc";
            this.context.Request.Headers["dsnName"] = "RMA154_ER_POLICY_Aarti";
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
            ActionDescriptor actionDescriptor = new ControllerActionDescriptor { ControllerName = "jurispreparerinfo" };
            actionDescriptor.AttributeRouteInfo = new AttributeRouteInfo
            {
                Name = "jurispreparerinfo_view",
            };
            actionDescriptors.Add(actionDescriptor);

            this.actionDescriptorProvider.Setup(m => m.ActionDescriptors).Returns(new ActionDescriptorCollection(actionDescriptors, 0));

            this.jurisPreparerInfoAdaptor = new Mock<IJurisPreparerInfoAdaptor>();
            UserLogin userLoginMock = new UserLogin(0, this.mockConfiguration.Object, connectionStrings);
            this.context.Items.Add("UserLogin", userLoginMock);
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);
            mockSharedservices.Setup(x => x.ConnectionStringProvider).Returns(this.mockConnectionStringsProvider.Object);
            mockSharedservices.Setup(x => x.HttpContextAccessor).Returns(this.mockIHttpContextAccessor.Object);
            mockSharedservices.Setup(x => x.WebHostEnvironment).Returns(this.hostingEnv.Object);
            mockSharedservices.Setup(x => x.ActionDescriptorCollectionProvider).Returns(this.actionDescriptorProvider.Object);

            this.controller = new JurisPreparerInfoController(
                this.jurisPreparerInfoAdaptor.Object, mockSharedservices.Object, commonServiceMock.Object)
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = this.context,
                },
            };

            this.controller.ControllerContext.ActionDescriptor = new ControllerActionDescriptor { ControllerName = "jurispreparerinfo" };
            var actionContext = new ActionContext
            {
                HttpContext = this.context,
                ActionDescriptor = new ControllerActionDescriptor { ControllerName = "jurispreparerinfo" },
            };
            Microsoft.AspNetCore.Routing.RouteData routeData = new Microsoft.AspNetCore.Routing.RouteData();
            routeData.Values.Add("action", "GetPreparerDetails");
            routeData.Values.Add("controller", "jurispreparerinfo");
            actionContext.RouteData = routeData;
            Mock<IUrlHelper> urlHelper = new Mock<IUrlHelper>();
            urlHelper.Setup(x => x.ActionContext).Returns(actionContext);
            urlHelper.Setup(x => x.Link("jurispreparerinfo", null)).Returns("http://localhost/jurispreparerinfo");
            this.controller.Url = urlHelper.Object;
        }

        /// <summary>
        /// Tests the get Juris preparerinfo.
        /// </summary>
        [Test]
        public void Test_GetPreparerDetails_CheckForNullResponse()
        {
            this.jurisPreparerInfoAdaptor.Setup(a => a.Get(It.IsAny<XmlDocument>(), ref It.Ref<BusinessAdaptorErrors>.IsAny, It.IsAny<UserLogin>(), this.mockConfiguration.Object, this.mockConnectionStringsProvider.Object.GetConnectionStrings())).Returns(this.outXmlDocument);
            OkObjectResult result = this.controller.GetPreparerDetails() as OkObjectResult;
            JurisPreparerDetails jurisPreparerDetails = result.Value as JurisPreparerDetails;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(jurisPreparerDetails.Options.Links, "the links property is not null.");
            Assert.IsNotNull(jurisPreparerDetails.Name, "the name property is not null.");
            Assert.IsNotNull(jurisPreparerDetails.Phone, "the phone property is not null.");
            Assert.IsNotNull(jurisPreparerDetails.Title, "the title property is not null.");
            Assert.AreEqual(1, jurisPreparerDetails.Options.Links.Count);
            Assert.AreEqual("mockName", jurisPreparerDetails.Name);
            Assert.AreEqual("(123) 456-7890", jurisPreparerDetails.Phone);
            Assert.AreEqual("title", jurisPreparerDetails.Title);
            Assert.AreEqual("true", jurisPreparerDetails.Remember);
        }

        /// <summary>
        /// Tests the save Juris preparerinfo.
        /// </summary>
        [Test]
        public void Test_SavePreparerDetails_CheckForNullResponse()
        {
            JurisPreparerDetails objPreparerdetails = new JurisPreparerDetails();
            OkObjectResult result = this.controller.SavePreparerDetails(objPreparerdetails) as OkObjectResult;
            JurisPreparerDetails listResponse = result.Value as JurisPreparerDetails;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.AreEqual(string.Empty, listResponse.Name);
        }
    }
}