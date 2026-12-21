using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing the master shape.
        string inputPath = "input.vsdx";
        // Output Visio file with the added hyperlink.
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram from the input file.
            Diagram diagram = new Diagram(inputPath);

            // Name of the master to which the hyperlink will be added.
            string targetMasterName = "Rectangle";

            // Locate the master by name.
            Master targetMaster = null;
            foreach (Master master in diagram.Masters)
            {
                if (master.Name == targetMasterName)
                {
                    targetMaster = master;
                    break;
                }
            }

            if (targetMaster == null)
            {
                Console.Error.WriteLine($"Master not found: {targetMasterName}");
                return;
            }

            // Ensure the master contains at least one shape.
            if (targetMaster.Shapes == null || targetMaster.Shapes.Count == 0)
            {
                Console.Error.WriteLine($"Master '{targetMasterName}' does not contain any shapes.");
                return;
            }

            // Get the first shape of the master (the visual representation of the master).
            Shape masterShape = targetMaster.Shapes[0];

            // Create a new hyperlink that points to the help document.
            Hyperlink link = new Hyperlink();
            link.Name = "HelpLink";
            link.Address.Value = "help.pdf"; // Relative or absolute path to the help document.
            link.NewWindow.Value = BOOL.False; // Open in the same window.

            // Add the hyperlink to the master shape.
            if (masterShape.Hyperlinks != null)
            {
                masterShape.Hyperlinks.Add(link);
            }
            else
            {
                Console.Error.WriteLine("Hyperlinks collection is null on the target shape.");
                return;
            }

            // Save the modified diagram to the output file.
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            // Write any errors that occur during processing.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}