using Movie.Application.Dtos.Common;

namespace Movie.Application.Dtos.Reviews
{
    public record class ReviewDto : DtoBase
    {
        public string? ReviewerName { get; set; }

        public string? Comment { get; set; }

        public int Rating { get; set; }

        public int MovieId { get; set; }
    }
}
