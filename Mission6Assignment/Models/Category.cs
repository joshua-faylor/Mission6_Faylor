using System.ComponentModel.DataAnnotations;

namespace Mission6Assignment.Models;


// model for the cateogry table in the database
public class Category
{
    [Key]
    public int CategoryId { get; set; }
    public string CategoryName { get; set; }
}