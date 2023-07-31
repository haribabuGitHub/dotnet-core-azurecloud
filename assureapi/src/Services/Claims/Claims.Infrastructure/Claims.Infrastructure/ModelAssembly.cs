using Claims.ExceptionTypes;
using System;
using System.Reflection;

namespace Claims.Infrastructure
{
    internal sealed class ModelAssembly
    {
        internal const string DefaultAssemblyName = "Claims.Application";
        internal const string DefaultNameSpace = "Claims.Application";
        private static Assembly modelAssembly;
        private static readonly object lockObject = new();
        private ModelAssembly()
        {
        }

        public static Assembly Instance
        {
            get
            {
                lock (lockObject)
                {
#pragma warning disable S3885 // "Assembly.Load" should be used
                    modelAssembly ??= Assembly.LoadFrom($"{AppDomain.CurrentDomain.BaseDirectory}{DefaultAssemblyName}.dll") ?? throw new RMAppException("Can not load assembly");
#pragma warning restore S3885 // "Assembly.Load" should be used
                }

                return modelAssembly;
            }
        }
    }
}