namespace myshop.DataAccess.Repositories.IRepositories
{
    public interface IUnitOfWork
    {
        ICategoryRepository Category { get; }
        
        IProductRepository Product { get; }

        void Save();
    }
}