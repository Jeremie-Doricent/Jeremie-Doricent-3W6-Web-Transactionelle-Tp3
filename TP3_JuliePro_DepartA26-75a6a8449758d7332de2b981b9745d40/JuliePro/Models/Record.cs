using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace JuliePro.Models
{
    public class Record
    {
        [Display(Name = "Id")]
        public int Id { get; set; }

        [Display(Name = "Date")]
        public DateTime Date { get; set; }

        [ForeignKey("Discipline")]
        [Display(Name = "Discipline_Id")]
        public int? Discipline_Id { get; set; }

        [Display(Name = "Discipline")]
        [ValidateNever]
        public virtual Discipline Discipline { get; set; }

        [Display(Name = "Amount")]
        [Range(0, 10000, ErrorMessage = "{0} should be between {1} and {2}")]
        public Decimal Amount { get; set; }

        [Display(Name = "Unit")]
        [Required(ErrorMessage = "The {0} field is required")]
        [StringLength(50, MinimumLength = 1)]
        public string Unit { get; set; }

        [ForeignKey("Trainer")]
        [Display(Name = "Trainer_Id")]
        public int? Trainer_Id { get; set; }

        [Display(Name = "Trainer")]
        [ValidateNever]
        public virtual Trainer Trainer { get; set; }
    }
}