using System.Collections.Generic;
using System.Linq;
using DG.Entities;

namespace DG.Repo
{
    public class WebsiteInquiryRepository : Repository<WebsiteInquiry>
    {
        private readonly SCHMDbContext _context;

        public WebsiteInquiryRepository(SCHMDbContext context) : base(context)
        {
            _context = context;
        }

        public IEnumerable<WebsiteInquiry> GetRecent(int take = 200)
        {
            return _context.WebsiteInquiries
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Take(take)
                .ToList();
        }
    }
}
