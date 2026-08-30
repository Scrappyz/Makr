using Makr.Engine;
using Makr.Engine.Diagnostic.Models;
using Makr.Engine.Shared.Utilities;

string templatePath = Path.GetFullPath(Path.Combine(FilesystemUtils.GetParentDirectory(Directory.GetCurrentDirectory(), 5), "templates", "python"));
string initPath = Path.GetFullPath(Path.Combine(FilesystemUtils.GetParentDirectory(Directory.GetCurrentDirectory(), 5), "init-test"));

Console.WriteLine($"Template Root: {templatePath}");
Console.WriteLine($"Init Root: {initPath}");

MakrTemplate template = await MakrTemplate.LoadAsync(templatePath);
template.SetParameter("project", "Cool Project");
template.SetParameter("author", "Michael");
template.SetParameter("withUnitTests", true);

//template.Generate(initPath);
//template.SetParameter("withUnitTests", false);
//template.Generate(initPath);


template.PrintDiagnostics();

// Makr
// Makr.Engine - C# Library
// Makr.CLI - Command line
// Makr.Desktop - Desktop application - Offline local
// Makr.Web - Web application - Online cloud
