using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;
using System.Xml.Linq;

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

        // Desired new page dimensions (in inches)
        double newPageWidth = 11.0;
        double newPageHeight = 8.5;

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Update each page's canvas size
                foreach (Page page in diagram.Pages)
                {
                    page.PageSheet.PageProps.PageWidth.Value = newPageWidth;
                    page.PageSheet.PageProps.PageHeight.Value = newPageHeight;
                }

                // Update page dimensions stored in SolutionXML elements
                foreach (SolutionXML solutionXml in diagram.SolutionXMLs)
                {
                    if (string.IsNullOrWhiteSpace(solutionXml.XmlValue))
                        continue;

                    // Parse the XML content
                    XDocument xmlDoc = XDocument.Parse(solutionXml.XmlValue);

                    // Update <PageWidth> elements if present
                    foreach (XElement elem in xmlDoc.Descendants("PageWidth"))
                    {
                        elem.Value = newPageWidth.ToString();
                    }

                    // Update <PageHeight> elements if present
                    foreach (XElement elem in xmlDoc.Descendants("PageHeight"))
                    {
                        elem.Value = newPageHeight.ToString();
                    }

                    // Write the modified XML back to the SolutionXML object
                    solutionXml.XmlValue = xmlDoc.ToString();
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}