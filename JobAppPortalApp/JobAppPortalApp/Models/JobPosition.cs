using JobAppPortalApp.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace JobAppPortalApp.Models
{
    public class JobPosition
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; }

        public string Description { get; set; }

        [DataType(DataType.Currency)]
        public decimal Salary { get; set; }
        [ValidateNever]
        public ICollection<Applicant> Applicants { get; set; }
    }

}