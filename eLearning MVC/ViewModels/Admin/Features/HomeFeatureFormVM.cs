using System.ComponentModel.DataAnnotations;
using eLearning_MVC.Models;
namespace eLearning_MVC.ViewModels.Admin.Features;
public class HomeFeatureFormVM
{
    public int Id { get; set; }
    [Required, StringLength(100)]
    public string Title { get; set; } = string.Empty;
    [Required, StringLength(500)]
    public string Description { get; set; } = string.Empty;
    [Required, StringLength(100)]
    public string IconCssClass { get; set; } = "fas fa-graduation-cap";
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
    public HomeFeature ToEntity() => new() { Id = Id, Title = Title, Description = Description, IconCssClass = IconCssClass, SortOrder = SortOrder, IsActive = IsActive };
}
