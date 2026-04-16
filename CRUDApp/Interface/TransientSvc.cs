namespace CRUDApp.Interface
{
    public class TransientSvc : IServiceTest
    {
        public Guid Guid { get; set; } = Guid.NewGuid();
    }
}
