using System.ComponentModel.DataAnnotations;

namespace Simulation4.Areas.Admin.ViewModels.Position
{
    public record UpdatePositionVM
    {
        [Required(ErrorMessage = "Name is required")]
        [StringLength(20, ErrorMessage = "Name can not exceed 20 characters")]
        [MinLength(3, ErrorMessage = "Name should contain 3 characters")]
        public string Name { get; set; }
        public int Id { get; set; }
    }
}
