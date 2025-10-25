using System.ComponentModel.DataAnnotations;

namespace MVC_PL.View_Models.DepartmentVms
{
    public class DepartmentViewModel
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is Required!")]
        public string Name { get; set; }
        public string? Description { get; set; }
        [Required(ErrorMessage = "Code is Required!")]
        public string Code { get; set; }
    }
}
