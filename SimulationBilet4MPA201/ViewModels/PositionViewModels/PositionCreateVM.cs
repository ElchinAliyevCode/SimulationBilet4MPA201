using System.ComponentModel.DataAnnotations;

namespace SimulationBilet4MPA201.ViewModels.PositionViewModels;

public class PositionCreateVM
{
    [Required]
    public string Name { get; set; }
}
