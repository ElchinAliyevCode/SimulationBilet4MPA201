using System.ComponentModel.DataAnnotations;

namespace SimulationBilet4MPA201.ViewModels.EmployeeViewModels;

public class EmployeeCreateVM
{
    [Required]
    public string FullName { get; set; }
    [Required]
    public IFormFile Image { get; set; }
    [Required]
    public int PositionId { get; set; }
}
