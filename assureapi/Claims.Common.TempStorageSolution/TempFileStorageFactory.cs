
namespace Claims.Common  
{
    public class TempFileStorageFactory
    {
        public static ITempFileInterface CreateInstance(StorageTypeEnumeration.TempStorageType enumStoageType)
        {
            ITempFileInterface objTempFileStorage = null;

            switch (enumStoageType)
            {
                case StorageTypeEnumeration.TempStorageType.Database:
                    objTempFileStorage = new TempDBStoragecs();
                    break;
                case StorageTypeEnumeration.TempStorageType.FileSystem:
                    objTempFileStorage = new TempFileStorageFS();
                    break;
                default:
                    break;
            }
            return objTempFileStorage;
        }
      
    }
}
