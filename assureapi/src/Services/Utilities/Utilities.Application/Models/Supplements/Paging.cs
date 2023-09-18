
namespace Utilities.Application.Models.Supplements
{
    public class Paging
    {
        public int RowStart { get; set; }

        public int RowEnd { get; set; }

        public int TotalRecords { get; set; }

        public int PageSize { get; set; }

        public int PageNumber { get; set; }

        public int TotalPages { get; set; }
    }
}
