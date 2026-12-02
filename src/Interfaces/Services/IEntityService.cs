using Interfaces.DTO;
using System.Collections.Generic;

namespace Interfaces.Services
{
    // сервис тарифов
    public interface IEntityService
    {
        List<EntityDto> GetAllEntities();

        EntityDto GetEntity(int id);

        void CreateEntity(EntityDto p);

        void UpdateEntity(EntityDto p);

        void DeleteEntity(int id);

        bool Save();

        // List<DataDto> GetDatas(); если связь
    }
}
