using System;
using System.IO;
using System.Collections.Generic;
using System.Xml.Linq;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing SolutionXML elements.
        string inputPath = "input.vsdx";
        // Output Visio file after cleaning orphaned shape references.
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (Diagram implements IDisposable).
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Build a set of all existing shape IDs across all pages.
                HashSet<long> existingShapeIds = new HashSet<long>();
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        existingShapeIds.Add(shape.ID);
                    }
                }

                // Iterate over each SolutionXML element in the document.
                foreach (SolutionXML solutionXml in diagram.SolutionXMLs)
                {
                    // Retrieve the raw XML string stored in the SolutionXML element.
                    string xmlContent = solutionXml.XmlValue;

                    // Skip if the XML is null or empty.
                    if (string.IsNullOrWhiteSpace(xmlContent))
                        continue;

                    // Parse the XML content.
                    XDocument doc;
                    try
                    {
                        doc = XDocument.Parse(xmlContent);
                    }
                    catch (Exception ex)
                    {
                        Console.Error.WriteLine($"Failed to parse SolutionXML '{solutionXml.Name}': {ex.Message}");
                        continue;
                    }

                    // Collect elements that reference non‑existent shape IDs.
                    List<XElement> elementsToRemove = new List<XElement>();
                    foreach (XElement element in doc.Descendants())
                    {
                        XAttribute attr = element.Attribute("ShapeID") ?? element.Attribute("ShapeId");
                        if (attr != null && long.TryParse(attr.Value, out long shapeId))
                        {
                            if (!existingShapeIds.Contains(shapeId))
                            {
                                elementsToRemove.Add(element);
                            }
                        }
                    }

                    // Remove the orphaned elements from the XML tree.
                    foreach (XElement orphan in elementsToRemove)
                    {
                        orphan.Remove();
                    }

                    // Update the SolutionXML with the cleaned XML.
                    solutionXml.XmlValue = doc.ToString();
                }

                // Save the cleaned diagram.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}