namespace Cracker.Storage
{
    public interface IObjectStorageFactory
    {
        IObjectStorageService GetService(StorageType storageType, StorageOptions? options = null);
    }
}