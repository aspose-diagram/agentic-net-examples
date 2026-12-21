using System;
using System.IO;
using System.Net.Http;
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

        // Load the diagram inside a try/catch to handle loading errors.
        Diagram diagram;
        try
        {
            diagram = new Diagram(inputPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to load diagram: {ex.Message}");
            return;
        }

        // Define the hyperlink address to add.
        string hyperlinkAddress = "https://www.example.com";

        // Validate the hyperlink format.
        if (!Uri.IsWellFormedUriString(hyperlinkAddress, UriKind.Absolute))
        {
            Console.Error.WriteLine($"Malformed hyperlink address: {hyperlinkAddress}");
            return;
        }

        // Check if the hyperlink address is reachable.
        bool reachable = false;
        try
        {
            using (HttpClient client = new HttpClient())
            {
                // Send a HEAD request; fallback to GET if HEAD is not supported.
                HttpResponseMessage response = client.SendAsync(new HttpRequestMessage(HttpMethod.Head, hyperlinkAddress)).Result;
                reachable = response.IsSuccessStatusCode;
                if (!reachable && response.StatusCode == System.Net.HttpStatusCode.MethodNotAllowed)
                {
                    // Retry with GET if HEAD is not allowed.
                    response = client.GetAsync(hyperlinkAddress).Result;
                    reachable = response.IsSuccessStatusCode;
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error checking hyperlink reachability: {ex.Message}");
        }

        if (!reachable)
        {
            Console.Error.WriteLine($"Unreachable hyperlink address: {hyperlinkAddress}");
            return;
        }

        // Find the first non-deleted shape on the first page.
        Aspose.Diagram.Shape targetShape = null;
        try
        {
            if (diagram.Pages.Count > 0)
            {
                var page = diagram.Pages[0];
                foreach (Aspose.Diagram.Shape shape in page.Shapes)
                {
                    if (shape.Del == BOOL.False)
                    {
                        targetShape = shape;
                        break;
                    }
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error locating target shape: {ex.Message}");
            return;
        }

        if (targetShape == null)
        {
            Console.Error.WriteLine("No suitable shape found to add a hyperlink.");
            return;
        }

        // Add the hyperlink to the shape.
        try
        {
            Hyperlink link = new Hyperlink();
            link.Name = "WebLink";
            link.Address.Value = hyperlinkAddress;
            // Open in a new window.
            link.NewWindow.Value = BOOL.True;
            targetShape.Hyperlinks.Add(link);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to add hyperlink: {ex.Message}");
            return;
        }

        // Save the modified diagram.
        try
        {
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Failed to save diagram: {ex.Message}");
        }
    }
}