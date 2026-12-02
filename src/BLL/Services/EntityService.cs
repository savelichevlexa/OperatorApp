using DomainModel;
using Interfaces.DTO;
using Interfaces.Repository;
using Interfaces.Services;
using System.Collections.Generic;
using System.Linq;

namespace BLL.Services
{
    // реализация из Interfaces.Services
    public class EntityService : IEntityService
    {
        private IDbRepos rp;

        public EntityService(IDbRepos repos)
        {
            rp = repos;
        }

        public List<EntityDto> GetAllEntitys()
        {
            return rp.Entities.GetList().Select(i => new EntityDto(i)).ToList();
        }


        public EntityDto GetEntity(int id)
        {
            return new EntityDto(rp.Entities.GetItem(id));
        }

       public void CreateEntity(EntityDto p)
        {
            rp.Entities.Create(new Entity() {Id = p.Id, Name = p.Name});
            Save();
        }

        public void UpdateEntity(EntityDto p)
        {
            Entity g = rp.Entities.GetItem(p.Id);
            g.Name = p.Name;
            rp.Entities.Update(g);
            Save();
        }

        public void DeleteEntity(int id)
        {
            if (rp.Entities.GetItem(id) != null)
            {
                rp.Entities.Delete(id);
                rp.Save();
            }
        }

        public bool Save()
        {
            if (rp.Save() > 0) return true;
            return false;
        }

        public List<EntityDto> GetAllEntities()
        {
            throw new NotImplementedException();
        }

        //public List<DataDto> GetDatas()
        //{
        //    return rp.Data.GetList().Select(i => new DataDto(i)).ToList();
        //}

        //public List<EntityDto> GetEntitys()
        //{
        //    return rp.Entities.GetList().Select(i => new EntityDto(i)).ToList();
        //}

    }
}