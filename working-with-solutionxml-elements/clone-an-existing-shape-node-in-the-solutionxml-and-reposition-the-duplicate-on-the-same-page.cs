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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Ensure the diagram has at least one page
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }

            // Work with the first page
            Page page = diagram.Pages[0];

            // Find the first shape on the page to clone
            Shape originalShape = null;
            foreach (Shape s in page.Shapes)
            {
                originalShape = s;
                break;
            }

            if (originalShape == null)
            {
                Console.Error.WriteLine("No shapes found on the first page to clone.");
                return;
            }

            // Clone the shape by adding a new shape with the same master
            string masterName = originalShape.Master.Name;
            double originalPinX = originalShape.XForm.PinX.Value;
            double originalPinY = originalShape.XForm.PinY.Value;

            // Offset the cloned shape position (e.g., 1 inch to the right)
            double offsetX = 1.0;
            long newShapeId = page.AddShape(originalPinX + offsetX, originalPinY, masterName);
            Shape clonedShape = page.Shapes.GetShape(newShapeId);

            // Copy text content from the original shape to the cloned shape
            clonedShape.Text.Value.Clear();
            foreach (FormatTxt txt in originalShape.Text.Value)
            {
                // Directly add the existing text objects (they are reference types)
                clonedShape.Text.Value.Add(txt);
            }

            // Optionally copy other visual properties (fill, line) if needed
            clonedShape.Fill.FillForegnd.Value = originalShape.Fill.FillForegnd.Value;
            clonedShape.Line.LineColor.Value = originalShape.Line.LineColor.Value;

            // Duplicate the first SolutionXML element
            if (diagram.SolutionXMLs.Count > 0)
            {
                var sourceXml = diagram.SolutionXMLs[0];
                SolutionXML duplicatedXml = new SolutionXML();
                duplicatedXml.Name = sourceXml.Name + "_Copy";
                duplicatedXml.XmlValue = sourceXml.XmlValue;
                diagram.SolutionXMLs.Add(duplicatedXml);
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
            Console.WriteLine("Shape cloned and repositioned successfully.");
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}