using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                bool controlFound = false;

                // Iterate through all pages and shapes
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Check if the shape contains an ActiveX control
                        if (shape.ActiveXControl != null)
                        {
                            controlFound = true;

                            // The ActiveXControl property is read‑only; removal is not directly supported.
                            // TODO: Implement removal of the ActiveX control if a suitable API becomes available.
                        }
                    }
                }

                // Save the (potentially modified) diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);

                // Inform the user about the operation result
                Console.WriteLine(controlFound
                    ? "ActiveX control(s) detected (removal not implemented) and diagram saved."
                    : "No ActiveX control found. Diagram saved unchanged.");
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error stream
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}