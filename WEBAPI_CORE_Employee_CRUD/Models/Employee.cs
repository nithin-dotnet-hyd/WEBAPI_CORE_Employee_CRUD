using System.ComponentModel.DataAnnotations;

namespace WEBAPI_CORE_Employee_CRUD.Models
{
    public class Employee
    {
        [Required]
        public int Id { get; set; }
        [StringLength(30,MinimumLength =3,ErrorMessage ="Name should be between 3 to 30 characters")]
        public string Name { get; set; }
        public string Department { get; set; }
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Mobile number must be exactly 10 digits.")]
        public string MobileNo {  get; set; }
        [EmailAddress(ErrorMessage ="Enter valid Email ID")]
        public string Email { get; set; }
    }
}
