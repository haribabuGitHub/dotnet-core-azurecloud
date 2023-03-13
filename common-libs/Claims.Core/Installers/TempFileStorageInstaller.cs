// <copyright file="TempFileStorageInstaller.cs" company="PlaceholderCompany">
// Copyright (c) PlaceholderCompany. All rights reserved.
// </copyright>

using Claims.TempFileStorage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using static Claims.Models.Enums;

namespace Claims.Core.Installers
{
    public class TempFileStorageInstaller : IInstaller
    {
        /// <summary>
        /// This function retrieves the FileStorageType value from config and then instantiates appropriate class based on value from config.
        /// If this key is not available in config then it will instantiate FileSystem Type
        /// </summary>
        internal static EFileStorageType FileStorageType(IConfiguration configData)
        {
            EFileStorageType enumFileStorageType;
            string sFileStorageLocation = configData.GetValue<string>("TempFileStorageMode") ?? "FileSystem";
            enumFileStorageType = (EFileStorageType)Enum.Parse(typeof(EFileStorageType), sFileStorageLocation);
            return enumFileStorageType;
        }
       
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            switch (FileStorageType(configuration))
            {
                case EFileStorageType.FileSystem:
                    services.AddSingleton<ITempFileStorage, TempFileSystemStorage>();
                    break;
                case EFileStorageType.Database:
                    services.AddSingleton<ITempFileStorage, TempDatabaseStorage>();
                    break;
                case EFileStorageType.S3Bucket:
                    services.AddSingleton<ITempFileStorage, TempS3BucketStorage>();
                    break;
                case EFileStorageType.Redis:
                    services.AddSingleton<ITempFileStorage, TempRedisStorage>();
                    break;
                default:
                    break;
            }
        }
    }
}
