namespace WebApiDocker.Models;

public class JunkFood
{
	public int Id { get; set; }
	public string? Name { get; set; }
	public string Description { get; set; } = string.Empty;
	public int Price { get; set; } = 0;
	public int Quantity { get; set; } = 0;
}
