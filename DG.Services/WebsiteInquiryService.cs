using System;
using System.Collections.Generic;
using DG.Entities;
using DG.Repo;

namespace DG.Services
{
    public class WebsiteInquiryService
    {
        private readonly SCHMDbContext _context;
        private readonly WebsiteInquiryUnitOfWork _unitOfWork;

        public WebsiteInquiryService()
        {
            _context = new SCHMDbContext();
            _unitOfWork = new WebsiteInquiryUnitOfWork(_context);
        }

        public void Add(string name, string phone, string email, DateTime? preferredDate, string message)
        {
            _unitOfWork.WebsiteInquiryRepository.Add(new WebsiteInquiry
            {
                Name = name,
                Phone = phone,
                Email = email,
                PreferredDate = preferredDate,
                Message = message,
                Status = 1
            });
            _unitOfWork.Save();
        }

        public IEnumerable<WebsiteInquiry> GetRecent(int take = 200)
        {
            return _unitOfWork.WebsiteInquiryRepository.GetRecent(take);
        }
    }
}
