using SV22T1020704.Models.Common;

namespace SV22T1020704.Admin.Models
{
    public class PaginationSearchViewModel<T> where T : class
    {
        /// <summary>
        /// Đầu vào tìm kiếm
        /// </summary>
        public required PaginationSearchInput Input { get; set; }
        /// <summary>
        /// Đầu ra tìm kiếm
        /// </summary>
        public required PagedResult<T> Result { get; set; }
    }
}
