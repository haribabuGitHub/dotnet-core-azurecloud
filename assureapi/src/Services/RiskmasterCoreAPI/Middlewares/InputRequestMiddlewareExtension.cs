using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;

namespace ElasticSearchAPI.Middlewares
{
    public static class InputRequestMiddlewareExtension
    {
        public static IApplicationBuilder UseInputRequestInterceptor(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<InputRequestMiddleware>();
        }
    }
}
