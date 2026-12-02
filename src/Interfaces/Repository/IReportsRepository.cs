using Interfaces.DTO;

namespace Interfaces.Repository
{
    // Репозиторий отчетов
    public interface IReportsRepository
    {

        List<EntityDto> Report1();

        List<EntityDto> Report2(int num1, int num2);

    }
}
