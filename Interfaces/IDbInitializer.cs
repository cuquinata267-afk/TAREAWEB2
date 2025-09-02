namespace PaginasRazorDB.Interfaces
{
    public abstract class IDbInitializer //Trabajamos con una clase abstracta
    {
        public abstract void Initialize(IServiceProvider serviceProvider);
    }
}
