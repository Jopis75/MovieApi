using Movie.Application.Dtos.Interfaces;

namespace Movie.Application.Dtos
{
    public abstract record class DtoBase : IDtoBase
    {
        public int Id { get; set; }
    }
}
