using System.ComponentModel.DataAnnotations;

namespace test_C_.Models;

public class Doctor
{
    [Key]
    public int Id { get; set; }
    
    [Required]
    public string Name { get; set; }
    
    [Required]
    public string LastName { get; set; }
    
    [Required]
    [EmailAddress(ErrorMessage = "Email address format is not valid")]
    public string Email { get; set; }
    
    [Required]
    public string specialty { get; set; }
}