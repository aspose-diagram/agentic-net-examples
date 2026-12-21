using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Ensure there are at least two pages to clone
                if (diagram.Pages.Count < 2)
                {
                    Console.Error.WriteLine("The diagram does not contain a second page to clone.");
                    return;
                }

                // Retrieve the source page (second page, index 1)
                Page sourcePage = diagram.Pages[1];

                // Create a new page and copy the source page's content
                Page clonedPage = new Page();
                clonedPage.Copy(sourcePage);

                // Determine a unique ID for the new page
                int maxId = 0;
                foreach (Page p in diagram.Pages)
                {
                    if (p.ID > maxId)
                        maxId = p.ID;
                }
                clonedPage.ID = maxId + 1;

                // Rename the cloned page
                clonedPage.Name = "ClonedPage";

                // Add the cloned page to the diagram
                diagram.Pages.Add(clonedPage);

                // Create a new stylesheet with different visual settings
                StyleSheet newStyle = new StyleSheet();
                newStyle.ID = diagram.StyleSheets.Count + 1;
                newStyle.Name = "CustomStyle";

                // Example line style: red line color
                newStyle.Line.LineColor.Value = "#FF0000";

                // Example fill style: light blue background
                newStyle.Fill.FillForegnd.Value = "#ADD8E6";
                newStyle.Fill.FillPattern.Value = 1; // Solid fill

                // Add the stylesheet to the diagram
                diagram.StyleSheets.Add(newStyle);

                // Apply the new stylesheet to the cloned page
                clonedPage.ApplyStyle(newStyle.ID, newStyle.ID, newStyle.ID);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}