using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";
        // Output SVG file for the first page that contains a triangle.
        string outputPath = "output.svg";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block for proper disposal.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Locate the first page that contains a triangle shape.
                int targetPageIndex = -1;
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    Page page = diagram.Pages[i];
                    foreach (Shape shape in page.Shapes)
                    {
                        // Identify a triangle by checking the master name.
                        if (shape.Master != null && shape.Master.Name != null &&
                            shape.Master.Name.IndexOf("Triangle", StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            targetPageIndex = i;
                            break;
                        }
                    }
                    if (targetPageIndex != -1)
                        break;
                }

                // If no triangle was found, report and exit.
                if (targetPageIndex == -1)
                {
                    Console.Error.WriteLine("No triangle shape found in any page.");
                    return;
                }

                // Configure SVG save options to export only the identified page.
                SVGSaveOptions svgOptions = new SVGSaveOptions();
                svgOptions.PageIndex = targetPageIndex;
                // PageCount is optional; setting PageIndex alone exports a single page.

                // Save the selected page as an SVG file.
                diagram.Save(outputPath, svgOptions);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}
