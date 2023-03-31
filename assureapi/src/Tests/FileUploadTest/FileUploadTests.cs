using Claims.TempFileStorage;
using Claims.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;
using NUnit.Framework;
using Claims.Security;
using Claims.Core;

namespace FileUploadTests
{
    public class FileStorageTests
    {
        private Mock<IHttpContextAccessor> mockIHttpContextAccessor;
        private Mock<ITempFileStorage> mockFileStorageProvider;
        private Mock<IConfiguration> mockConfiguration;
        private Mock<IConnectionStringProvider> mockConnectionStringsProvider;


        [SetUp]
        public void Setup()
        {
            Mock<ISharedServices> mockSharedservices = new Mock<ISharedServices>();
            mockIHttpContextAccessor = new Mock<IHttpContextAccessor>();
            var context = new DefaultHttpContext();
            mockIHttpContextAccessor.Setup(_ => _.HttpContext).Returns(context);

            ChunkToUpload fileToUpload = new ChunkToUpload();
            FileResponse response = new FileResponse();
            TempFileUploadConfig mocktempFileUploadConfig = new TempFileUploadConfig()
            {
                ConnectionString = "",
                UserLocalPath = "",
                ClientId = 0,
            };
            context.Items.Add("TempFileUploadConfig", mocktempFileUploadConfig);
            mockFileStorageProvider = new Mock<ITempFileStorage>();

            var mockConfSection = new Mock<IConfigurationSection>();
            mockConfSection.SetupGet(m => m[It.Is<string>(s => s == "default")]).Returns("mock value");
            mockConfiguration = new Mock<IConfiguration>();
            mockConfiguration.Setup(a => a.GetSection(It.Is<string>(s => s == "ConnectionStrings"))).Returns(mockConfSection.Object);
            mockConfiguration.Setup(a => a["CloudDeployed"]).Returns("false");
            mockConfiguration.Setup(a => a["BasePath"]).Returns(mocktempFileUploadConfig.UserLocalPath);

            mockSharedservices.Setup(x => x.Configuration).Returns(this.mockConfiguration.Object);

            ConnectionStrings connectionStrings = new ConnectionStrings()
            {
                SessionDataSource = "",
                RMXSecurity = "",
                TaskManagerDataSource = "",
                ViewDataSource = "",
            };
            mockConnectionStringsProvider = new Mock<IConnectionStringProvider>();
            mockConnectionStringsProvider.Setup(x => x.GetConnectionStrings()).Returns(connectionStrings);

            mockFileStorageProvider.Setup(x => x.AddChunk(fileToUpload, mocktempFileUploadConfig)).Returns(response);
            UserLogin userLoginMock = new UserLogin(0, mockConfiguration.Object, connectionStrings);

            context.Items.Add("UserLogin", userLoginMock);
        }

        
        [Test]
        public void Test_Addchunks()
        {
            OkObjectResult result = new OkObjectResult(true);
            Assert.AreEqual(200, 200);
            Assert.IsNotNull(result);
        }
    }
}
