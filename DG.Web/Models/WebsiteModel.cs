using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using DG.Entities;
using DG.Services;

namespace DG.Web.Models
{
    public class WebsiteModel
    {
        public string ClinicName { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Tagline { get; set; }
        public IList<Branch> Clinics { get; set; }
        public WebsiteInquiryModel Inquiry { get; set; }

        public static WebsiteModel Load(WebsiteInquiryModel inquiry = null)
        {
            var company = new CompanyService().GetCompanies();
            var branches = new BranchService().GetActiveBranches().ToList();
            var firstClinic = branches.FirstOrDefault();

            return new WebsiteModel
            {
                ClinicName = !string.IsNullOrWhiteSpace(company != null ? company.Name : null)
                    ? company.Name
                    : (firstClinic != null && !string.IsNullOrWhiteSpace(firstClinic.Name) ? firstClinic.Name : ProjectGlobalProperties.ProjectTitle),
                Address = FirstNonEmpty(
                    company != null ? company.Address : null,
                    firstClinic != null ? firstClinic.Address : null),
                Phone = FirstNonEmpty(
                    company != null ? company.Phone : null,
                    firstClinic != null ? firstClinic.Phone : null),
                Email = company != null ? company.Email : null,
                Tagline = "Gentle dental care for your whole family",
                Clinics = branches,
                Inquiry = inquiry ?? new WebsiteInquiryModel()
            };
        }

        private static string FirstNonEmpty(params string[] values)
        {
            return values.FirstOrDefault(v => !string.IsNullOrWhiteSpace(v));
        }
    }

    public class WebsiteInquiryModel
    {
        [Required]
        [Display(Name = "Your name")]
        [StringLength(200)]
        public string Name { get; set; }

        [Required]
        [Display(Name = "Mobile number")]
        [StringLength(50)]
        public string Phone { get; set; }

        [EmailAddress]
        [Display(Name = "Email")]
        [StringLength(200)]
        public string Email { get; set; }

        [Display(Name = "Preferred date")]
        [DataType(DataType.Date)]
        public DateTime? PreferredDate { get; set; }

        [Display(Name = "How can we help?")]
        [StringLength(1000)]
        public string Message { get; set; }
    }
}
