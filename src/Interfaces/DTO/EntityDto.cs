using DomainModel;

namespace Interfaces.DTO
{
    // dto для сущности
    public class EntityDto
    {
        public int Id { get; set; }

        public string? Name { get; set; }


        public EntityDto() { }
        public EntityDto(Entity p) {
            Id = p.Id;
            Name = p.Name;
        }
    }
}
