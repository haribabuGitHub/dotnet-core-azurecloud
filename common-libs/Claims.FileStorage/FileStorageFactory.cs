using Claims.Common;
using Claims.ExceptionTypes;
using Claims.Security;

namespace Claims.FileStorage
{
    /// <summary>
    /// File storage factory.
    /// </summary>
    public static class FileStorageFactory
    {
        public static IFileStorage CreateInstance(UserLogin m_userLogin)
        {
            IFileStorage tempFileStorage;
            if ((StorageType)m_userLogin.objRiskmasterDatabase.DocPathType == StorageType.DatabaseStorage && m_userLogin.objRiskmasterDatabase.GlobalDocPath.Length > 0)
            {
                tempFileStorage = new DatabaseFileStorage();
            }
            else if ((StorageType)m_userLogin.objRiskmasterDatabase.DocPathType == StorageType.FileSystemStorage && (Directory.Exists(m_userLogin.objRiskmasterDatabase.GlobalDocPath)))
            {
                tempFileStorage = new FileSystemFileStorage();
            }
            else
            {
                throw new RMAppException(Globalization.GetString("FileStorageFactory.DocumentStorage.Error", m_userLogin.ClientId));
            }

            return tempFileStorage;
        }
    }
}