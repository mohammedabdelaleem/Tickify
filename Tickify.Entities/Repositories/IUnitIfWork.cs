namespace Tickify.Entities.Repositories
{
    public interface IUnitIfWork : IDisposable
    {
        IActorRepository Actor { get; }
        int Complete(); // save changes
    }
}
