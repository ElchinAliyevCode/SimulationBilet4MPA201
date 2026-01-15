namespace SimulationBilet4MPA201.Models;

public class Employee
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string ImagePath { get; set; }
    public Position Position { get; set; }
    public int PositionId { get; set; }
}
