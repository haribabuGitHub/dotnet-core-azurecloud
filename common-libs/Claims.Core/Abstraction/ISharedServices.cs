namespace Claims.Core
{
    using Claims.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;

    public interface ISharedServices
    {
        public IConfiguration Configuration { get; }
        public IConnectionStringProvider ConnectionStringProvider { get; }

        public IWebHostEnvironment WebHostEnvironment { get; }

        public IActionDescriptorCollectionProvider ActionDescriptorCollectionProvider { get; }

        public IHttpContextAccessor HttpContextAccessor { get; }
    }
}