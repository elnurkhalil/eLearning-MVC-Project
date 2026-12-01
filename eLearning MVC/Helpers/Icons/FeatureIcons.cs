namespace eLearning_MVC.Helpers.Icons;

public static class FeatureIcons
{
    public const string Default = "fas fa-graduation-cap";

    public static IReadOnlyDictionary<string, string> Options { get; } = new Dictionary<string, string>
    {
        ["fas fa-graduation-cap"] = "Graduation cap",
        ["fas fa-globe"] = "Globe",
        ["fas fa-home"] = "Home",
        ["fas fa-book-open"] = "Open book",
        ["fas fa-chalkboard-teacher"] = "Teacher",
        ["fas fa-users"] = "Students",
        ["fas fa-laptop-code"] = "Programming",
        ["fas fa-certificate"] = "Certificate",
        ["fas fa-book"] = "Book",
        ["fas fa-user-graduate"] = "Graduate",
        ["fas fa-clock"] = "Clock",
        ["fas fa-award"] = "Award",
        ["fas fa-university"] = "University",
        ["fas fa-pencil-alt"] = "Pencil",
        ["fas fa-lightbulb"] = "Ideas",
        ["fas fa-headphones"] = "Headphones",
    };

    public static bool IsValid(string? value)
    {
        return value != null && Options.ContainsKey(value);
    }

    public static string GetCssClass(string? value)
    {
        return IsValid(value) ? value! : Default;
    }
}
