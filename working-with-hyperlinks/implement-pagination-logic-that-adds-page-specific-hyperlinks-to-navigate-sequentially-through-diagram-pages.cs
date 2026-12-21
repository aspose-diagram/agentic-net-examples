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

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                int pageCount = diagram.Pages.Count;

                // Iterate through each page to add navigation hyperlinks
                for (int i = 0; i < pageCount; i++)
                {
                    // Retrieve the current page
                    Page page = diagram.Pages[i];

                    // Add "Previous" hyperlink if not the first page
                    if (i > 0)
                    {
                        // Create a text shape for the "Previous" button
                        Shape prevShape = page.AddText(1, 1, 2, 0.5, "Previous"); // corrected: AddText returns Shape

                        // Create hyperlink pointing to the previous page
                        Hyperlink prevLink = new Hyperlink();
                        prevLink.SubAddress.Value = diagram.Pages[i - 1].Name; // target page name
                        prevLink.NewWindow.Value = BOOL.False; // open in same window
                        prevLink.Description.Value = "Go to previous page";

                        // Add the hyperlink to the shape
                        prevShape.Hyperlinks.Add(prevLink);
                    }

                    // Add "Next" hyperlink if not the last page
                    if (i < pageCount - 1)
                    {
                        // Create a text shape for the "Next" button
                        Shape nextShape = page.AddText(4, 1, 2, 0.5, "Next"); // corrected: AddText returns Shape

                        // Create hyperlink pointing to the next page
                        Hyperlink nextLink = new Hyperlink();
                        nextLink.SubAddress.Value = diagram.Pages[i + 1].Name; // target page name
                        nextLink.NewWindow.Value = BOOL.False; // open in same window
                        nextLink.Description.Value = "Go to next page";

                        // Add the hyperlink to the shape
                        nextShape.Hyperlinks.Add(nextLink);
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}
