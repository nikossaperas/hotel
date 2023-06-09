using Autofac;

namespace Api.Interfaces
{
    public interface IServiceDependentJob
    {
        ILifetimeScope ChildLifeTimeScope { get; set; }
    }
}
