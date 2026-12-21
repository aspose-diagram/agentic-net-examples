using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output folder for HTML files
        string outputFolder = "output";
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through each page and export as a separate HTML file
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    // HTMLSaveOptions does not provide a property to change the image format.
                    // PNG is the default image format for HTML export, which satisfies the requirement.
                    HTMLSaveOptions htmlOptions = new HTMLSaveOptions
                    {
                        PageIndex = i,
                        PageCount = 1
                    };

                    string pageOutputPath = Path.Combine(outputFolder, $"page_{i + 1}.html");
                    diagram.Save(pageOutputPath, htmlOptions);
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during HTML export: {ex.Message}");
        }
    }
}