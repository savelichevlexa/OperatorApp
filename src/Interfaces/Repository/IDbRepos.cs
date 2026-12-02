using DomainModel;

namespace Interfaces.Repository
{
    // паттерн UnitOfWork: все репозитории работают через одно подключение к БД,
    // а изменения сохраняются одним вызовом Save(), в реализации добавляется контекст
    public interface IDbRepos
    {
        IRepository<Entity> Entities { get; }

        IReportsRepository Reports { get; }


        int Save();
    }
}
