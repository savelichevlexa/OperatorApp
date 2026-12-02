using Interfaces.DTO;
using System.Collections.Generic;

namespace Interfaces.Services
{
    // сервис какого-либо dto, связанного с BLL
    public interface IDataService
    {
        bool MakeData(DataDto dDto);

        List<DataDto> GetDatas();

        decimal GetDiscount(int count);

        decimal CalculateSum(List<EntityDto> selEntities);
    }
}
