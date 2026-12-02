using DomainModel;
using Interfaces.Repository;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repository
{
    public class EntityRepository : IRepository<Entity>
    {
        private Context db;

        public EntityRepository(Context dbcontext)
        {
            db = dbcontext;
        }

        public void Create(Entity item)
        {
            throw new NotImplementedException();
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public Entity GetItem(int id)
        {
            throw new NotImplementedException();
        }

        public List<Entity> GetList()
        {
            throw new NotImplementedException();
        }

        public void Update(Entity item)
        {
            throw new NotImplementedException();
        }
    }
}