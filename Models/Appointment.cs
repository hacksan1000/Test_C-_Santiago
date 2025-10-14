using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace test_C_.Models;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
public class Appointment
{
    [Key]
    public int Id { get; set; }

    [Required] public DateTime Date { get; set; } = DateTime.UtcNow;
    
    [Required]
    public TimeSpan Hour {get; set;}
    
    public string Observations { get; set; }
    
    [Required]
    [RegularExpression("^(Pendent|Seen|Canceled)$", ErrorMessage = "Invalid state")]
    public string State { get; set; }
    
    //RELATIONS Doctor with the patient
    public int PatientId { get; set; }
    [ValidateNever]
    
    public Patient? Patient { get; set; }
}