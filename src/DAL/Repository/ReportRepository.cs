using Interfaces.DTO;
using Interfaces.Repository;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Microsoft.Data.SqlClient;

namespace DAL.Repository
{
    // Репозиторий отчетов
    public class ReportRepository : IReportsRepository
    {
        private Context db;

        public ReportRepository(Context dbcontext)
        {
            db = dbcontext;
        }

        public List<EntityDto> Report1()
        {
            throw new NotImplementedException();
        }

        public List<EntityDto> Report2(int num1, int num2)
        {
            throw new NotImplementedException();
        }
    }
}
