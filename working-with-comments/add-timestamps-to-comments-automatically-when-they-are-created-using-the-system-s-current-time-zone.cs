using System;
using System.IO;
using Aspose.Diagram;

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
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Get the first page (index 0)
            if (diagram.Pages.Count == 0)
            {
                Console.Error.WriteLine("The diagram contains no pages.");
                return;
            }
            Page page = diagram.Pages[0];

            // Define comment location (example coordinates)
            double commentX = 1.0;
            double commentY = 1.0;

            // Base comment text
            string baseComment = "New comment";

            // Append current timestamp using the system's local time zone
            string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            string fullComment = $"{baseComment} - {timestamp}";

            // Add the timestamped comment to the page
            page.AddComment(commentX, commentY, fullComment);

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}