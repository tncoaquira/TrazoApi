namespace TrazoApi.Common.Dtos
{
    public class PaginatedResponse<T>
    {
        public List<T> Items { get; set; }
        public PaginationHeader Pagination { get; set; }
    }
    public class PaginationHeader
    {
        public int CurrentPage { get; set; }
        public int PageSize { get; set; }
        public int TotalItems { get; set; }
        public int TotalPages { get; set; }
        public PaginationHeader() { }
        public PaginationHeader(int currentPage, int pageSize, int totalItems, int totalPages)
        {
            CurrentPage = currentPage;
            PageSize = pageSize;
            TotalItems = totalItems;
            TotalPages = totalPages;
        }
    }
}