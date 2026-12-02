using Interfaces.DTO;
using Interfaces.Repository;
using Interfaces.Services;

namespace BLL.Services
{
    public class ReportService : IReportService
    {
        private IDbRepos rp;

        public ReportService(IDbRepos repos)
        {
            rp = repos;
        }

        public List<EntityDto> Report1()
        {
            return rp.Reports.Report1();
            // throw new NotImplementedException();
        }

        public List<EntityDto> Report2(int num1, int num2)
        {
            return rp.Reports.Report2(num1, num2);
            // throw new NotImplementedException();
        }
    }
}