using System.ComponentModel.DataAnnotations;

namespace MVCDemoD04.Models
{
    public class Department
    {
        /*------------------------------------------------------------------*/
        [Key]
        public int DeptId { get; set; }
        public string DeptName { get; set; }
        /*------------------------------------------------------------------*/
        public virtual ICollection<Employee> Employees { get; set; } =new List<Employee>();
        /*------------------------------------------------------------------*/
    }
}
