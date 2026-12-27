using System.Collections.Generic;

namespace ArtemisBanking.Core.Application.Dtos.Common
{
    public class PagedResultDto<T>
    {
        public int Page { get; set; }
        public int Size { get; set; }
        public int Total { get; set; }
        public IEnumerable<T> Items { get; set; }
        public PagedResultDto(int page, int size, int total, IEnumerable<T> items)
        {
            Page = page; Size = size; Total = total; Items = items;
        }
    }
}
