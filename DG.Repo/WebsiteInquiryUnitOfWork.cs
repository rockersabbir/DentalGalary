using System;

namespace DG.Repo
{
    public class WebsiteInquiryUnitOfWork : IDisposable
    {
        private readonly SCHMDbContext _context;
        private readonly WebsiteInquiryRepository _repository;

        public WebsiteInquiryUnitOfWork(SCHMDbContext context)
        {
            _context = context;
            _repository = new WebsiteInquiryRepository(context);
        }

        public WebsiteInquiryRepository WebsiteInquiryRepository { get { return _repository; } }

        public void Save()
        {
            _context.SaveChanges("");
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
