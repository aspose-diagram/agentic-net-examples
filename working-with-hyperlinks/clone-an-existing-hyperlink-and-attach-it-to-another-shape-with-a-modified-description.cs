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

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Variables to hold the source shape (with a hyperlink) and the target shape
                Shape sourceShape = null;
                Shape targetShape = null;

                // Locate a shape that has at least one hyperlink and a different shape to attach the clone to
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        // Skip deleted shapes
                        if (shape.Del == BOOL.True)
                            continue;

                        // Identify the first shape that contains a hyperlink
                        if (sourceShape == null && shape.Hyperlinks != null && shape.Hyperlinks.Count > 0)
                        {
                            sourceShape = shape;
                            continue; // continue searching for a different shape to use as target
                        }

                        // Choose the first different shape as the target
                        if (sourceShape != null && targetShape == null && shape.ID != sourceShape.ID)
                        {
                            targetShape = shape;
                        }

                        // Break early if both shapes are found
                        if (sourceShape != null && targetShape != null)
                            break;
                    }

                    if (sourceShape != null && targetShape != null)
                        break;
                }

                // Ensure both shapes were found
                if (sourceShape == null)
                {
                    Console.Error.WriteLine("No shape with a hyperlink was found in the diagram.");
                    return;
                }

                if (targetShape == null)
                {
                    Console.Error.WriteLine("No suitable target shape was found to attach the cloned hyperlink.");
                    return;
                }

                // Retrieve the first hyperlink from the source shape
                Hyperlink originalLink = sourceShape.Hyperlinks[0];

                // Create a new hyperlink instance and copy properties from the original
                Hyperlink clonedLink = new Hyperlink();

                // Name is a plain string property
                clonedLink.Name = originalLink.Name;

                // Address, SubAddress, Description, and NewWindow are cell-based and require .Value
                clonedLink.Address.Value = originalLink.Address.Value;
                clonedLink.SubAddress.Value = originalLink.SubAddress.Value;

                // Modify the description as required
                clonedLink.Description.Value = "Cloned hyperlink - modified description";

                // Preserve the original NewWindow setting using BOOL enum
                clonedLink.NewWindow.Value = originalLink.NewWindow.Value;

                // Attach the cloned hyperlink to the target shape
                // The Hyperlinks collection is read‑only, but we can add to it directly
                targetShape.Hyperlinks.Add(clonedLink);

                // Save the modified diagram to the output file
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