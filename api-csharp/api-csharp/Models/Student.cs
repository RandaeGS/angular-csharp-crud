using System.ComponentModel.DataAnnotations;

namespace api_csharp.Models;

public class Student
{
    public long Id { get; set; }
    [StringLength(20, MinimumLength = 3)]
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public DateOnly BirthDate { get; set; }
}