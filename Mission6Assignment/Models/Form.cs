using System.ComponentModel.DataAnnotations;

namespace Mission6Assignment.Models;

public class Form
{
    [Key]
    [Required]
    public int FormID { get; set; }
    
    [Required]
    public string Category { get; set; }
    
    [Required]
    public string Title { get; set; }
    
    [Required]
    public string Year  { get; set; }
    
    [Required]
    public string Director { get; set; }
    
    [Required]
    public string Rating { get; set; }
    
    public bool? Edited { get; set; }
    
    public bool? Lent { get; set; }
    
    [StringLength(250)]
    public string? Notes { get; set; }
}