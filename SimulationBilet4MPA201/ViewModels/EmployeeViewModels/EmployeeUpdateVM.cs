using System.ComponentModel.DataAnnotations;

namespace SimulationBilet4MPA201.ViewModels.EmployeeViewModels;

public class EmployeeUpdateVM
{
    public int Id { get; set; }
    [Required]
    public string FullName { get; set; }
    public IFormFile? Image { get; set; }
    [Required]
    public int PositionId { get; set; }
}
