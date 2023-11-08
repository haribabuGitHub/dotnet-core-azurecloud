namespace Claims.Common
{
    public enum StorageType
    {
        Temporary = 1,
        Permanent = 2
    }

    public enum FileStorageType
    {
        FileSystemStorage = 0,
        DatabaseStorage = 1,
        S3BucketStorage = 2
    }
}