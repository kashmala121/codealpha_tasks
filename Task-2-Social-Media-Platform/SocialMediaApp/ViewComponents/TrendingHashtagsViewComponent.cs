using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SocialMediaApp.Data;
using SocialMediaApp.Helpers;

namespace SocialMediaApp.ViewComponents
{
    public class TrendingHashtagsViewComponent : ViewComponent
    {
        private readonly ApplicationDbContext _context;

        public TrendingHashtagsViewComponent(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync(int count = 8)
        {
            var recentContents = await _context.Posts
                .OrderByDescending(p => p.CreatedAt)
                .Take(200)
                .Select(p => p.Content)
                .ToListAsync();

            var trending = recentContents
                .SelectMany(PostViewModelMapper.ExtractHashtags)
                .GroupBy(h => h.ToLowerInvariant())
                .Select(g => new TrendingHashtag { Tag = g.Key, Count = g.Count() })
                .OrderByDescending(t => t.Count)
                .Take(count)
                .ToList();

            return View(trending);
        }
    }

    public class TrendingHashtag
    {
        public string Tag { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}
