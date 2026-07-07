using Makr.Engine;
using Makr.Engine.Shared.Utilities;

string templatePath = Path.GetFullPath(Path.Combine(FilesystemUtils.GetParentDirectory(Directory.GetCurrentDirectory(), 5), "templates", "python"));

Console.WriteLine($"Template Root: {templatePath}");

MakrTemplate template = await MakrTemplate.LoadAsync(templatePath);
template.HasParameter("project_name");

Console.WriteLine(template.Name);
Console.WriteLine(template.Author);
Console.WriteLine(template.Description);

foreach (var item in template.GetAvailableParameters())
{
    Console.WriteLine($"Parameter: {item}");
}

// Makr
// Makr.Engine - C# Library
// Makr.CLI - Command line
// Makr.Desktop - Desktop application - Offline local
// Makr.Web - Web application - Online cloud
