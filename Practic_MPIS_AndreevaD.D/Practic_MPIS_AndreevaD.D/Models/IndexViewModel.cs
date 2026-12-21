using System.ComponentModel.DataAnnotations;
using HeatTransferCalculation.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace Practic_MPIS_AndreevaD.D_.Models
{
    public class IndexViewModel
    {
        public InputModel Input { get; set; } = new InputModel();

        [ValidateNever]
        public CalculationResult? Result { get; set; }
    }
}