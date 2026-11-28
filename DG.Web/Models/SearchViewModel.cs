using PagedList;
using DG.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;

namespace DG.Web.Models
{
    public class UserSearchModel
    {
        [Display(Name = "Name")]
        public string SName { get; set; }
        public Int32 Page { get; set; }
        public Int32 PageSize { get; set; }
        public String Sort { get; set; }
        public String SortDir { get; set; }
        public Int32 TotalRecords { get; set; }

        public IPagedList<User> UserPagedList;
        public UserSearchModel()
        {
            Page = 1;
            PageSize = 20;
            Sort = "Id";
            SortDir = "ASC";
        }
    }

    public class DentalPatientOperationSearchModel
    {
        [Display(Name = "Date Range")]
        public String SDateFrom { get; set; }
        public String SDateTo { get; set; }

        [Display(Name = "Serial Number")]
        public string SSerialNumber { get; set; }

        [Display(Name = "Patient")]
        public int? SPatientId { get; set; }

        [Display(Name = "Patient Name")]
        public string SPatientName { get; set; }

        public IEnumerable<SelectListItem> PatientSelectLists { get; set; }

        public Int32 Page { get; set; }
        public Int32 PageSize { get; set; }
        public String Sort { get; set; }
        public String SortDir { get; set; }
        public Int32 TotalRecords { get; set; }
        public IPagedList<DentalPatientOperation> DentalPatientOperationPagedList;

        public DentalPatientOperationSearchModel()
        {
            Page = 1;
            PageSize = 50;
            Sort = "CreatedAt";
            SortDir = "DESC";
        }
    }
}
