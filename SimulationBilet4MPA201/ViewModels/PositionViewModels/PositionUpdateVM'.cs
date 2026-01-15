using System.ComponentModel.DataAnnotations;

namespace SimulationBilet4MPA201.ViewModels.PositionViewModels;

public class PositionUpdateVM
{
    public int Id { get; set; }
    [Required]
    public string Name { get; set; }
}
