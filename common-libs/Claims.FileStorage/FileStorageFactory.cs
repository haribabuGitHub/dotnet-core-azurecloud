using Claims.Security;

namespace Claims.FileStorage
{
    public class FileStorageFactory
    {

        public enum StorageType
        {
            FileSystemStorage,
            DatabaseStorage,
            S3BucketStorage
        }
        public static IFileStorage CreateInstance(UserLogin m_userLogin)
        {
            IFileStorage? objTempFileStorage =null;
            if ((StorageType)m_userLogin.objRiskmasterDatabase.DocPathType == StorageType.DatabaseStorage && m_userLogin.objRiskmasterDatabase.GlobalDocPath.Length > 0)
            {
                objTempFileStorage = new DatabaseFileStorage();
            }
            else if ((StorageType)m_userLogin.objRiskmasterDatabase.DocPathType == StorageType.FileSystemStorage && (Directory.Exists(m_userLogin.objRiskmasterDatabase.GlobalDocPath)))
            {
                objTempFileStorage = new FileSystemFileStorage();
            }
            return objTempFileStorage;
        }
    }
}
