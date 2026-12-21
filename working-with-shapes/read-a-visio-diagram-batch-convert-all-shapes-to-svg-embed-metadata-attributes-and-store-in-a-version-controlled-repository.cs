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
        // Output folder for SVG files
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        // Load diagram inside a using block
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate through all pages
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page
                    foreach (Shape shape in page.Shapes)
                    {
                        try
                        {
                            // Build a safe file name for the shape SVG
                            string safeName = shape.NameU?.Replace(" ", "_") ?? "shape";
                            string svgFileName = $"shape_{shape.ID}_{safeName}.svg";
                            string svgPath = Path.Combine(outputFolder, svgFileName);

                            // Export the shape to SVG using SVGSaveOptions
                            SVGSaveOptions svgOptions = new SVGSaveOptions();
                            shape.ToSvg(svgPath, svgOptions);

                            // Prepare metadata comment (shape ID, name, custom properties)
                            string metadata = $"ShapeID={shape.ID};Name={shape.NameU}";
                            if (shape.Props != null && shape.Props.Count > 0)
                            {
                                foreach (Prop prop in shape.Props)
                                {
                                    string propName = prop.Name ?? "UnnamedProp";
                                    string propValue = prop.Value?.Val ?? "";
                                    metadata += $";{propName}={propValue}";
                                }
                            }

                            // Read the generated SVG, prepend metadata as an XML comment, and write back
                            string svgContent = File.ReadAllText(svgPath);
                            string comment = $"<!-- {metadata} -->{Environment.NewLine}";
                            File.WriteAllText(svgPath, comment + svgContent);
                        }
                        catch (Exception exShape)
                        {
                            Console.Error.WriteLine($"Error processing shape ID {shape.ID}: {exShape.Message}");
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load or process diagram: {ex.Message}");
        }
    }
}