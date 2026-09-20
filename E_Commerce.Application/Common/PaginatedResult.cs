namespace E_Commerce.Application.Common
{
    public sealed class PaginatedResult<TEntity>
    {
        public PaginatedResult(int pageIndex, int pageSize, int count, IReadOnlyList<TEntity> data)
        {
            PageIndex = pageIndex;
            this.pageSize = pageSize;
            Count = count;
            Data = data;
        }

        public int PageIndex { get; }
        public int pageSize { get;  }
        public int Count { get;  }
        public IReadOnlyList<TEntity> Data { get; }
    }
}
