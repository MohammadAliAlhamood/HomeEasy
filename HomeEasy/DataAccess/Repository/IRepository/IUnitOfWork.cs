 
namespace HomeEasy.DataAccess.Repository.IRepository
{
    public interface IUnitOfWork
    {
        ICategoryRepository Category { get; }
        IBookingRepository booking{ get; }
        IServiceRepository service { get; }
        IReviewRepository review{ get; }
        void Save();
    }
}
