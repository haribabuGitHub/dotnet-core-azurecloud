using Claims.FileStorage;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;

namespace Claims.Core.Installers
{
    public class TempFileStorageInstaller : IInstaller
    {
        #region Enumeration
        internal class FileStorageTypeEnumeration
        {
            /// <summary>
            /// Enumeration for File Storage Type. It will be used to Instantiate appropriate Class.
            /// </summary>
            public enum EFileStorageType
            {
                FileSystem = 0,
                Database = 1,
                S3Bucket = 2,
                Redis = 3
            }
        }
        #endregion

        /// <summary>
        /// This function retrieves the FileStorageType value from config and then instantiates appropriate class based on value from config.
        /// If this key is not available in config then it will instantiate FileSystem Type
        /// </summary>
        internal static FileStorageTypeEnumeration.EFileStorageType FileStorageType(IConfiguration configData)
        {
            FileStorageTypeEnumeration.EFileStorageType enumFileStorageType;
            string sFileStorageLocation = configData.GetValue<string>("TempFileStorageMode") ?? "FileSystem";
            enumFileStorageType = (FileStorageTypeEnumeration.EFileStorageType)Enum.Parse(typeof(FileStorageTypeEnumeration.EFileStorageType), sFileStorageLocation);
            return enumFileStorageType;
        }
       
        public void InstallServices(IServiceCollection services, IConfiguration configuration)
        {
            switch (FileStorageType(configuration))
            {
                case FileStorageTypeEnumeration.EFileStorageType.FileSystem:
                    services.AddSingleton<IFileStorage, FileSystemStorage>();
                    break;
                case FileStorageTypeEnumeration.EFileStorageType.Database:
                    services.AddSingleton<IFileStorage, DatabaseStorage>();
                    break;
                case FileStorageTypeEnumeration.EFileStorageType.S3Bucket:
                    services.AddSingleton<IFileStorage, S3BucketStorage>();
                    break;
                case FileStorageTypeEnumeration.EFileStorageType.Redis:
                    services.AddSingleton<IFileStorage, RedisStorage>();
                    break;
                default:
                    break;
            }
        }
    }
}
