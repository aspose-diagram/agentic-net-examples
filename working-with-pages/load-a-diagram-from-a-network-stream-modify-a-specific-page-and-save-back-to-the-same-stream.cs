using System;
using System.IO;
using System.Net.Http;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input URL of the Visio diagram (network source)
        string url = "http://example.com/input.vsdx";
        if (!System.IO.File.Exists(url))
        {
            Console.Error.WriteLine($"File not found: {url}");
            return;
        }

        // Output file path to store the modified diagram
        string outputPath = "output.vsdx";

        // Download the diagram into a memory stream
        MemoryStream memoryStream = new MemoryStream();
        try
        {
            using (HttpClient client = new HttpClient())
            using (Stream networkStream = client.GetStreamAsync(url).Result)
            {
                networkStream.CopyTo(memoryStream);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to download diagram: {ex.Message}");
            return;
        }

        // Reset stream position for reading
        memoryStream.Position = 0;

        // Load, modify, and save the diagram using Aspose.Diagram
        try
        {
            using (Diagram diagram = new Diagram(memoryStream))
            {
                // Modify the first page (index 0)
                if (diagram.Pages.Count > 0)
                {
                    Page page = diagram.Pages[0];
                    // Change page name
                    page.NameU = "ModifiedPage";
                    page.Name = "ModifiedPage";
                }

                // Prepare the same memory stream for saving
                memoryStream.SetLength(0);
                memoryStream.Position = 0;

                // Save the modified diagram back to the memory stream in VSDX format
                diagram.Save(memoryStream, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Aspose.Diagram operation failed: {ex.Message}");
            return;
        }

        // Write the updated diagram from the memory stream to the output file
        try
        {
            memoryStream.Position = 0;
            using (FileStream fileStream = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                memoryStream.CopyTo(fileStream);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to write output file: {ex.Message}");
            return;
        }

        Console.WriteLine("Diagram successfully modified and saved.");
    }
}