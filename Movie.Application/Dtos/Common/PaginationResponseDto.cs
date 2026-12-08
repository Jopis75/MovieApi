namespace Movie.Application.Dtos.Common
{
    public record class PaginationResponseDto<T>
    {
        public PaginationResponseDto(IEnumerable<T> items, int pageIndex, int pageSize, int totalCount)
        {
            Items = items;
            PageIndex = pageIndex;
            PageSize = pageSize;
            TotalCount = totalCount;
        }

        public bool HasNextPage => PageIndex < TotalPages;

        public bool HasPreviousPage => PageIndex > 1;

        public IEnumerable<T> Items { get; }

        public int PageIndex { get; }

        public int PageSize { get; }

        public int TotalCount { get; }

        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);
    }
}
