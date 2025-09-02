using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCDemoD04.Models
{
    public class Employee
    {
        /*------------------------------------------------------------------*/
        public int Id { get; set; }

        [Required(ErrorMessage = "Employee Name Is Mandatory")]
        [StringLength(12, ErrorMessage = "Name Between 3 and 12", MinimumLength = 3)]
        [DisplayName("Employee Name")] // Display Name Not Affect DB
        //[MinLength(3, ErrorMessage = "Min Length Is 3")]
        [MaxLength(12)] // Migration nvahcahr(max) => (12)
        public required string Name { get; set; }

        [Required(ErrorMessage = "*")]
        [Range(18, 40, ErrorMessage = "Age Between 18, 40")]
        public int Age { get; set; }

        [Range(1800, 4000, ErrorMessage = "Salary Between 1800, 4000")]
        public decimal Salary { get; set; }

        [StringLength(100, ErrorMessage = "Address Between 3 and 100", MinimumLength = 3)]
        public string Address { get; set; } = "Ismailia";

        [EmailAddress]
        public string Email { get; set; } = "mail@example.com";

        [Required(ErrorMessage = "*")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = "123456";

        [NotMapped]
        [Compare("Password")]
        [Required(ErrorMessage = "*")]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; }
        /*------------------------------------------------------------------*/
        //[ForeignKey("Department")]
        [DisplayName("Department")]
        [ForeignKey(nameof(Department))]
        public int DeptId { get; set; }
        public virtual Department Department { get; set; }
        /*------------------------------------------------------------------*/
    }
}
