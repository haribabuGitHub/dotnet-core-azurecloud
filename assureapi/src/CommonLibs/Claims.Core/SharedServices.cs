namespace Claims.Core
{
    using Claims.Models;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.AspNetCore.Mvc.Infrastructure;
    using Microsoft.Extensions.Configuration;

    public class SharedServices : ISharedServices
    {
        private readonly IConfiguration configuration;
        private readonly IConnectionStringProvider connectionStringProvider;
        private readonly IWebHostEnvironment webHostEnvironment;
        public readonly IActionDescriptorCollectionProvider actionDescriptorCollectionProvider;
        public readonly IHttpContextAccessor httpContextAccessor;

        public IConfiguration Configuration => this.configuration;

        public IWebHostEnvironment WebHostEnvironment => this.webHostEnvironment;

        public IActionDescriptorCollectionProvider ActionDescriptorCollectionProvider => this.actionDescriptorCollectionProvider;

        public IHttpContextAccessor HttpContextAccessor => this.httpContextAccessor;

        public IConnectionStringProvider ConnectionStringProvider => this.connectionStringProvider;

        public SharedServices(IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IWebHostEnvironment webHostEnvironment, IActionDescriptorCollectionProvider actionDescriptorCollectionProvider, IHttpContextAccessor httpContextAccessor)
        {
            this.configuration = configuration;
            this.connectionStringProvider = connectionStringProvider;
            this.webHostEnvironment = webHostEnvironment;
            this.actionDescriptorCollectionProvider = actionDescriptorCollectionProvider;
            this.httpContextAccessor = httpContextAccessor;
        }
    }
}