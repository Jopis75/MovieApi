using Movie.Application.Dtos.Interfaces;

namespace Movie.Application.Dtos.Common
{
    public abstract record class DtoBase : IDtoBase
    {
        public int Id { get; set; }

        public bool IsNullObject => Id == 0;
    }
}
