using Comments.Application.Comments.Interfaces;
using Comments.Application.Comments.Models;

namespace Comments.Application.Comments.Services;

public class CommentReadService(
    ICommentRepository commentRepository,
    IRootCommentsCache rootCommentsCache) : ICommentReadService
{
    private const int PageSize = 25;
    private const int MaxPage = int.MaxValue / PageSize + 1;

    public async Task<RootCommentsPage> GetRootCommentsAsync(int page, CancellationToken cancellationToken,
        CommentSort sort = CommentSort.CreatedAtDescending)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(page, MaxPage);

        var cacheSnapshot = await rootCommentsCache.GetAsync(page, sort);

        if (cacheSnapshot?.Page is not null)
        {
            return cacheSnapshot.Page;
        }

        var offset = (page - 1) * PageSize;

        var items = await commentRepository.GetRootCommentsAsync(
            offset,
            PageSize + 1,
            sort,
            cancellationToken);

        var result = new RootCommentsPage(
            items.Take(PageSize).ToArray(),
            HasNextPage: items.Count > PageSize);

        if (cacheSnapshot is not null)
        {
            await rootCommentsCache.SetAsync(page, sort, cacheSnapshot.Version, result);
        }

        return result;
    }

    public async Task<RepliesPage> GetRepliesAsync(long parentId, int page, CancellationToken cancellationToken)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(parentId, 1L);
        ArgumentOutOfRangeException.ThrowIfLessThan(page, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(page, MaxPage);

        var offset = (page - 1) * PageSize;

        var items = await commentRepository.GetRepliesAsync(
            parentId,
            offset,
            PageSize + 1,
            cancellationToken);

        return new RepliesPage(
            items.Take(PageSize).ToArray(),
            HasNextPage: items.Count > PageSize);
    }
}