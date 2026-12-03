using Movie.Domain.Entities.Interfaces;

namespace Movie.Domain.Entities
{
    public abstract class EntityBase : IEntityBase
    {
        public int Id { get; set; }
    }
}
