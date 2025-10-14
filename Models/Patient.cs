using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace test_C_.Models
{
    public class Patient
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "The name is required")]
        public string Name { get; set; }

        [Required(ErrorMessage = "The lastname is required")]
        public string Lastname { get; set; }

        [Required(ErrorMessage = "The birth date is required")]
        [DataType(DataType.Date)]
        [BirthDateValid] // Custom validation attribute
        public DateTime BirthDate { get; set; }
        
        [Required]
        public string symptom { get; set; }
        
        [Required(ErrorMessage = "The phone number is required")]
        [RegularExpression(@"^\d(10)$",ErrorMessage = "ONLY NUMBERS not letters")]
        [StringLength(10,MinimumLength = 10,ErrorMessage = "The phone number must be between 10 and 10 characters")]
        public string PhoneNumber { get; set; }
        
        public List<Appointment>  Appointments { get; set; }
    }

    // Custom attribute defined outside the Patient class
    public class BirthDateValid : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime birthDate)
            {
                var today = DateTime.Today;
                var age = today.Year - birthDate.Year;

                if (birthDate.Date > today.AddYears(-age))
                    age--;

                // Validation: must not be in the future and age > 0
                if (birthDate > today)
                {
                    return new ValidationResult("Birth date cannot be in the future.");
                }

                if (age <= 0)
                {
                    return new ValidationResult("The birth date is invalid.");
                }

                return ValidationResult.Success;
            }

            // Return a result if value is null or invalid
            return new ValidationResult("Invalid birth date format.");
        }
    }
}

