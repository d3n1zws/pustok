namespace Pustok.Models;

public class Slider : BaseEntity
{
    public string SliderImage { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ButtonUrl { get; set; } = string.Empty;
    public string ButtonText { get; set; } = string.Empty;
    public int Order { get; set; }
}
