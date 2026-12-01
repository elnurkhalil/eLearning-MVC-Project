namespace eLearning_MVC.Models;
public class AboutHighlight : BaseEntity
{

public int AboutSectionId { get; set; }
    public int SortOrder { get; set; }
    public string Text { get; set; } = string.Empty;
}
