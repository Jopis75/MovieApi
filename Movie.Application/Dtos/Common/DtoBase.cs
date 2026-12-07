using Movie.Application.Dtos.Interfaces;
using System.Text.Json.Serialization;

namespace Movie.Application.Dtos.Common
{
    public abstract record class DtoBase : IDtoBase
    {
        public int Id { get; set; }

        [JsonIgnore]
        public bool IsNullObject => Id == 0;
    }
}
