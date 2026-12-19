using System.ComponentModel.DataAnnotations;
using JuliePro.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace JuliePro.ViewModels
{
    public class RecordViewModel
    {
        public Record Record { get; set; } = new Record();

        [Display(Name = "Disciplines")]
        [ValidateNever]
        public SelectList Disciplines { get; set; }

        [Display(Name = "Trainers")]
        [ValidateNever]
        public SelectList Trainers { get; set; }
    }
}