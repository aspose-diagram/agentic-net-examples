using System;
using System.IO;
using System.Threading;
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

        const int maxRetries = 5;
        const int delayMs = 500;
        bool loaded = false;

        // Retry loading the diagram in case the file is locked
        for (int attempt = 1; attempt <= maxRetries; attempt++)
        {
            try
            {
                using (FileStream fs = new FileStream(inputPath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    using (Diagram diagram = new Diagram(fs))
                    {
                        // Ensure the diagram has at least one page
                        if (diagram.Pages.Count == 0)
                        {
                            Console.Error.WriteLine("Diagram contains no pages.");
                            return;
                        }

                        // Access the first page
                        Page page = diagram.Pages[0];

                        // Ensure the page has at least one shape
                        if (page.Shapes.Count == 0)
                        {
                            Console.Error.WriteLine("First page contains no shapes.");
                            return;
                        }

                        // Access the first shape on the page
                        Shape shape = page.Shapes[0];

                        // Clear existing text and set new paragraph text
                        shape.Text.Value.Clear();
                        shape.Text.Value.Add(new Txt("New paragraph text"));

                        // Save the modified diagram
                        try
                        {
                            diagram.Save(outputPath, SaveFileFormat.Vsdx);
                        }
                        catch (Exception saveEx)
                        {
                            Console.Error.WriteLine($"Error saving diagram: {saveEx.Message}");
                            return;
                        }

                        loaded = true;
                    }
                }

                // Exit the retry loop after successful processing
                break;
            }
            catch (IOException ioEx)
            {
                Console.Error.WriteLine($"Attempt {attempt} failed to load diagram (IO exception): {ioEx.Message}");
                if (attempt == maxRetries)
                {
                    Console.Error.WriteLine("Maximum retry attempts reached. Exiting.");
                    return;
                }
                Thread.Sleep(delayMs);
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Unexpected error loading diagram: {ex.Message}");
                return;
            }
        }

        if (!loaded)
        {
            Console.Error.WriteLine("Failed to load the diagram after retries.");
        }
    }
}