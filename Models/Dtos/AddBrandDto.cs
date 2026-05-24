public class AddBrandDto
{
    public int? Id { get; set; }
    public string Name { get; set; }
    public IFormFile Logo { get; set; }
    public string? Description { get; set; }

}
