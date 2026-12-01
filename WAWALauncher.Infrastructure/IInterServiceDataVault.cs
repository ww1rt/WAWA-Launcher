namespace WAWALauncher.Infrastructure
{
    public interface IInterServiceDataVault
    {
        void Clear<T>() where T : class;
        T? GetData<T>() where T : class;
        void PutData<T>(T data) where T : class;
    }
}