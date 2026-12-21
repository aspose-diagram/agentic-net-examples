using System;
using System.IO;
using System.Collections.Generic;
using System.Xml;
using System.Linq;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        // Output SVG file
        string outputPath = "output.svg";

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
                // Prepare SVG save options
                SVGSaveOptions svgOptions = new SVGSaveOptions();
                // Export hidden pages is not required; set to false explicitly
                svgOptions.ExportHiddenPage = false;
                // Do not export guide shapes
                svgOptions.ExportGuideShapes = false;
                // Fit SVG to viewport
                svgOptions.SVGFitToViewPort = true;

                // Save the diagram as SVG
                diagram.Save(outputPath, svgOptions);

                // Build a map of shape IDs to their user-defined cells
                Dictionary<long, List<User>> shapeUserMap = new Dictionary<long, List<User>>();
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        if (shape.Users != null && shape.Users.Count > 0)
                        {
                            // Store a copy of the user collection for later processing
                            shapeUserMap[shape.ID] = shape.Users.Cast<User>().ToList();
                        }
                    }
                }

                // Load the generated SVG for post‑processing
                XmlDocument svgDoc = new XmlDocument();
                svgDoc.Load(outputPath);

                // Namespace manager to handle default SVG namespace if present
                XmlNamespaceManager nsmgr = new XmlNamespaceManager(svgDoc.NameTable);
                nsmgr.AddNamespace("svg", "http://www.w3.org/2000/svg");

                // Select all elements that have an 'id' attribute (could be in any namespace)
                XmlNodeList nodesWithId = svgDoc.SelectNodes("//*[@id]");
                foreach (XmlElement element in nodesWithId)
                {
                    string idValue = element.GetAttribute("id");
                    if (long.TryParse(idValue, out long shapeId) && shapeUserMap.ContainsKey(shapeId))
                    {
                        // Append each user‑defined cell as a custom data attribute
                        foreach (User userField in shapeUserMap[shapeId])
                        {
                            // Use the universal name (NameU) for the attribute key
                            string attributeName = "data-" + userField.NameU;
                            // Store the cell value
                            element.SetAttribute(attributeName, userField.Value.Val);
                        }
                    }
                }

                // Save the modified SVG back to the same file
                svgDoc.Save(outputPath);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}