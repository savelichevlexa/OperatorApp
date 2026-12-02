using DomainModel;
using Interfaces.Repository;

namespace DAL.Repository
{
    // для транзакционности + добавили Context
    public class DbReposSQL : IDbRepos
    {
        private Context db;

        private EntityRepository entityRepository;
        private ReportRepository reportRepository;

        public DbReposSQL(Context dbContext)
        {
            db = dbContext;
        }

        public IRepository<Entity> Entities
        {
            get
            {
                if (entityRepository == null)
                    entityRepository = new EntityRepository(db);
                return entityRepository;
            }
        }

        public IReportsRepository Reports
        {
            get
            {
                if (reportRepository == null)
                    reportRepository = new ReportRepository(db);
                return reportRepository;
            }
        }

        public int Save()
        {
            throw new NotImplementedException();
        }
    }
}
