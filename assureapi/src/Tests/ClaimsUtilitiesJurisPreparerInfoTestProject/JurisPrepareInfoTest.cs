// <copyright file="JurisPreparerInfoTest.cs" company="DXC">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>
namespace ClaimsUtilitiesJurisPreparerInfoTestProject
{
    using Claims.Models;
    using Claims.Security;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;
    using Moq;
    using NUnit.Framework;
    using System.Xml;
    using Utilities.API.Controllers;
    using Utilities.Application.Models;
    using Utilities.Infrastructure.Common;
    using Utilities.Infrastructure.Interfaces;

    /// <summary>Juris Preparer Info Test Class.</summary>
    public class JurisPreparerInfoTest
    {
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

        readonly XmlDocument outXmlDocument = new XmlDocument
        {
            InnerXml = "<JurisPreparer><preparerName>mockName</preparerName><preparerTitle>title</preparerTitle><preparerPhone>(123) 456-7890</preparerPhone><rememberInfo>true</rememberInfo></JurisPreparer>"
        };

        /// <summary>
        /// Sets up this insatance.
        /// </summary>
        [SetUp]
        public void Setup()
        {
            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            Mock<IConfigurationSection> mockSection = new Mock<IConfigurationSection>();
            mockSection.Setup(x => x.Value).Returns("false");
            mockConfiguration = new Mock<IConfiguration>();
            mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "CloudDeployed"))).Returns(mockSection.Object);
            mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var context = new DefaultHttpContext();
            context.Request.Headers["userName"] = "csc";
            context.Request.Headers["dsnName"] = "RMA154_ER_POLICY_Aarti";
            context.Request.Headers["clientId"] = "0";
            mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(context);
            ConnectionStrings connectionStrings = new ConnectionStrings()
            {
                SessionDataSource = string.Empty,
                RMXSecurity = string.Empty,
                TaskManagerDataSource = string.Empty,
                ViewDataSource = string.Empty,
            };

            mockConnectionStringsProvider = new Mock<IConnectionStringProvider>();
            mockConnectionStringsProvider.Setup(x => x.GetConnectionStrings()).Returns(connectionStrings);
            hostingEnv = new Mock<IWebHostEnvironment>();
            actionDescriptorProvider = new Mock<IActionDescriptorCollectionProvider>();
            jurisPreparerInfoAdaptor = new Mock<IJurisPreparerInfoAdaptor>();
            UserLogin userLoginMock = new UserLogin(0, mockConfiguration.Object, connectionStrings);
            context.Items.Add("UserLogin", userLoginMock);            
            controller = new JurisPreparerInfoController(
                jurisPreparerInfoAdaptor.Object,
                mockIHttpContextAccessor.Object,
                mockConfiguration.Object,
                mockConnectionStringsProvider.Object,
                hostingEnv.Object,
                actionDescriptorProvider.Object,
                null
                )
            {
                ControllerContext = new ControllerContext()
                {
                    HttpContext = context,
                }
            };
        }

        /// <summary>
        /// Tests the get Juris preparerinfo.
        /// </summary>
        [Test]
        public void Test_GetPreparerDetails_CheckForNullResponse()
        {
            jurisPreparerInfoAdaptor.Setup(a => a.Get(It.IsAny<XmlDocument>(), ref It.Ref<BusinessAdaptorErrors>.IsAny, It.IsAny<UserLogin>(), mockConfiguration.Object,
                mockConnectionStringsProvider.Object.GetConnectionStrings())).Returns(outXmlDocument);
            OkObjectResult result = controller.GetPreparerDetails() as OkObjectResult;
            JurisPreparerDetails jurisPreparerDetails = result.Value as JurisPreparerDetails;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(jurisPreparerDetails.Name, "the name property is not null.");
            Assert.IsNotNull(jurisPreparerDetails.Phone, "the phone property is not null.");
            Assert.IsNotNull(jurisPreparerDetails.Title, "the title property is not null.");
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
            OkObjectResult result = controller.SavePreparerDetails(objPreparerdetails) as OkObjectResult;
            JurisPreparerDetails listResponse = result.Value as JurisPreparerDetails;
            Assert.AreEqual(200, result.StatusCode);
            Assert.IsNotNull(result, "the response is not null.");
            Assert.AreEqual(string.Empty, listResponse.Name);
        }
    }
}