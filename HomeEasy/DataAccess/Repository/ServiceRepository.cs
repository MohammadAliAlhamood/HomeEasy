 
namespace HomeEasy.DataAccess.Repository
{
    public class ServiceRepository : Repository<Service>, IServiceRepository
    {
        private ApplicationDbContext _db;
        public ServiceRepository(ApplicationDbContext db) : base(db)
        {
            _db = db;

        }
        public void Update(Service obj)
        {
            _db.Services.Update(obj);
        }
    }
}
