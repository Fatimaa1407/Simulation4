using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Simulation4.Areas.Admin.ViewModels.Employee
{
    public record UpdateEmployeeVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Name is required")]
        [StringLength(20, ErrorMessage = "Name can not exceed 20 characters")]
        [MinLength(3, ErrorMessage = "Name should contain 3 characters")]
        public string Name { get; set; }
        [Required(ErrorMessage = "Surname is required")]
        [StringLength(20, ErrorMessage = "Surname can not exceed 20 characters")]
        [MinLength(3, ErrorMessage = "Surname should contain 3 characters")]
        public string Surname { get; set; }
        [Required(ErrorMessage = "Description is required")]
        [StringLength(200, ErrorMessage = "Description can not exceed 200 characters")]
        [MinLength(3, ErrorMessage = "Description should contain 3 characters")]
        public string Description { get; set; }
        public string? ImageUrl { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }
        public int PositionId { get; set; }
    }
}
