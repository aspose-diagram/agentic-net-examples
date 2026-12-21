using System;
using System.IO;
using Aspose.Diagram;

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
                // Determine the maximum existing page ID
                int maxPageId = 0;
                foreach (Page p in diagram.Pages)
                {
                    if (p.ID > maxPageId)
                        maxPageId = p.ID;
                }

                // Create a new background page
                Page backgroundPage = new Page();
                backgroundPage.ID = maxPageId + 1;
                backgroundPage.Name = "BackgroundPage";
                backgroundPage.Background = BOOL.True; // Mark as background page

                // Add the new page to the diagram
                diagram.Pages.Add(backgroundPage);

                // Create a style sheet for the background fill
                StyleSheet bgStyle = new StyleSheet();
                bgStyle.ID = diagram.StyleSheets.Count + 1;
                bgStyle.Fill.FillPattern.Value = 1;               // Solid fill
                bgStyle.Fill.FillForegnd.Value = "#FFCC00";       // Example background color

                // Add the style sheet to the diagram
                diagram.StyleSheets.Add(bgStyle);

                // Apply the style to the newly created background page
                backgroundPage.ApplyStyle(bgStyle.ID, bgStyle.ID, bgStyle.ID);

                // Create a SolutionXML element that references the new page
                SolutionXML solXml = new SolutionXML();
                solXml.Name = "PageInfo";
                solXml.XmlValue = $"<Page ID=\"{backgroundPage.ID}\" Name=\"{backgroundPage.Name}\"/>";

                // Add the SolutionXML element to the diagram
                diagram.SolutionXMLs.Add(solXml);

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}