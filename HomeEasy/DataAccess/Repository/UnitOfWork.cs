namespace HomeEasy.DataAccess.Repository
{
    public class UnitOfWork : IUnitOfWork
    {
        private ApplicationDbContext _db;
        public ICategoryRepository Category { get; private set; }
        public IBookingRepository booking { get; private set; }
        public IServiceRepository service { get; private set; }
        public IReviewRepository review { get; private set; }
        public UnitOfWork(ApplicationDbContext db)
        {
            _db = db;
            Category = new CategoryRepository(_db);
            booking = new BookingRepository(_db);
            service = new ServiceRepository(_db);
            review = new ReviewRepository(_db);
        }
        public void Save()
        {
            _db.SaveChanges();
        }
    }
}
