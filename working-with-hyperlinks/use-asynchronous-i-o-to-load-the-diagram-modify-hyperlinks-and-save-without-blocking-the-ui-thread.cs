using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define input and output file paths.
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Load the diagram asynchronously using a memory stream.
        byte[] fileBytes = null;
        try
        {
            // Asynchronously read all bytes from the input file.
            Task<byte[]> readTask = File.ReadAllBytesAsync(inputPath);
            fileBytes = readTask.GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading input file: {ex.Message}");
            return;
        }

        // Process the diagram (modify hyperlinks) on a background thread to avoid blocking.
        Diagram diagram = null;
        try
        {
            // Load diagram from memory stream inside a using block.
            using (MemoryStream ms = new MemoryStream(fileBytes))
            {
                diagram = new Diagram(ms);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error loading diagram: {ex.Message}");
            return;
        }

        // Modify hyperlinks in a separate task.
        try
        {
            Task modifyTask = Task.Run(() =>
            {
                // Iterate through all pages.
                foreach (Page page in diagram.Pages)
                {
                    // Iterate through all shapes on the page.
                    foreach (Shape shape in page.Shapes)
                    {
                        // Iterate through each hyperlink of the shape.
                        for (int i = 0; i < shape.Hyperlinks.Count; i++)
                        {
                            var link = shape.Hyperlinks[i];
                            // Ensure the address cell exists.
                            if (link.Address != null && link.Address.Value != null)
                            {
                                string current = link.Address.Value.ToString();
                                // Example modification: prepend a base URL if not already present.
                                if (!current.StartsWith("https://example.com/", StringComparison.OrdinalIgnoreCase))
                                {
                                    link.Address.Value = $"https://example.com/{current}";
                                }
                            }

                            // Example: set the hyperlink to open in the same window.
                            link.NewWindow.Value = BOOL.False;
                        }
                    }
                }
            });
            modifyTask.GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error modifying hyperlinks: {ex.Message}");
            return;
        }

        // Save the modified diagram asynchronously (wrapped in Task.Run).
        try
        {
            Task saveTask = Task.Run(() =>
            {
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            });
            saveTask.GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error saving diagram: {ex.Message}");
            return;
        }

        Console.WriteLine("Diagram processing completed successfully.");
    }
}