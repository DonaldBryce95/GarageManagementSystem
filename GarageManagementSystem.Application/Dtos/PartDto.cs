namespace GarageManagementSystem.Application.Dtos
{
  public class PartDto
  {
    public int PartId { get; set; }

    public string ProductName { get; set; } = string.Empty;

    public string ProductNumber { get; set; } = string.Empty;

    public int StockQuantity { get; set; }
  }
}