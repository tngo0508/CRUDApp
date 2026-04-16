namespace CRUDApp.Interface
{
    public class SingletonSvc : IServiceTest
    {
        public Guid Guid { get; set; } = Guid.NewGuid();
    }
}
