namespace DI_Lifetime_NET_CORE_MVC.Services
{
    public class LifetimeService :
     ISingletonService,
     IScopedService,
     ITransientService
    {
        private static int _counter = 0;
        private readonly int _instanceId;
        private readonly DateTime _createdAt;

        public LifetimeService()
        {
            _counter++;
            _instanceId = _counter;
            _createdAt = DateTime.Now;
        }

        public string GetInstanceInfo()
        {
            return $"Instance ID: {_instanceId} | Created At: {_createdAt:HH:mm:ss.fff}";
        }
    }
}
