namespace Movie.Application.Dtos.Common
{
    public record class PaginationRequestDto(int PageIndex = 0, int PageSize = 10);
}
