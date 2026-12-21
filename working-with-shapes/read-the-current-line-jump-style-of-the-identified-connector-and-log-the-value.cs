using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Path to the input Visio file
        string inputPath = "input.vsdx";

        // Identifier of the connector whose line jump style we want to read
        long connectorId = 1;

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block (Diagram implements IDisposable)
            using (Diagram diagram = new Diagram(inputPath))
            {
                bool found = false;

                // Iterate through all pages and shapes to locate the connector by its ID
                foreach (Page page in diagram.Pages)
                {
                    foreach (Shape shape in page.Shapes)
                    {
                        if (shape.ID == connectorId)
                        {
                            // The shape was found; verify it is a 1‑D connector
                            if (shape.OneD)
                            {
                                // Retrieve the current line jump style from the layout sub‑object
                                var jumpStyle = shape.Layout.ConLineJumpStyle.Value;

                                // Log the jump style value
                                Console.WriteLine($"Connector (ID {connectorId}) line jump style: {jumpStyle}");
                            }
                            else
                            {
                                Console.WriteLine($"Shape with ID {connectorId} is not a connector (1‑D shape).");
                            }

                            found = true;
                            break;
                        }
                    }

                    if (found)
                        break;
                }

                if (!found)
                {
                    Console.WriteLine($"Connector with ID {connectorId} not found in the diagram.");
                }
            }
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}