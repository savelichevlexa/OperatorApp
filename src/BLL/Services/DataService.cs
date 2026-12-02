using DomainModel;
using Interfaces.DTO;
using Interfaces.Repository;
using Interfaces.Services;

namespace BLL.Services
{
    // реализация сервиса
    public class DataService : IDataService
    {
        private IDbRepos rp;

        public DataService(IDbRepos repos)
        {
            rp = repos;
        }

        public decimal CalculateSum(List<EntityDto> selEntities)
        {
            throw new NotImplementedException();
        }

        public List<DataDto> GetDatas()
        {
            throw new NotImplementedException();
        }

        public decimal GetDiscount(int count)
        {
            throw new NotImplementedException();
        }

        public bool MakeData(DataDto dDto)
        {
            throw new NotImplementedException();
        }
    }
}
