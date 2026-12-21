using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class CustomPageNamingCallback : IPageSavingCallback
{
    private readonly Diagram _diagram;

    public CustomPageNamingCallback(Diagram diagram)
    {
        _diagram = diagram;
    }

    // Called before a page starts saving.
    public void PageStartSaving(PageStartSavingArgs args)
    {
        try
        {
            // Retrieve the page by index and assign a custom name.
            Page page = _diagram.Pages[args.PageIndex];
            page.Name = $"CustomPage_{args.PageIndex + 1}";
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error in PageStartSaving: {ex.Message}");
        }
    }

    // Called after a page has been saved.
    public void PageEndSaving(PageEndSavingArgs args)
    {
        // No additional actions needed after saving each page.
    }
}

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file.
        string inputPath = "input.vsdx";
        // Output PDF file.
        string outputPath = "output.pdf";

        // Verify that the input file exists.
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the diagram inside a using block.
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Create PDF save options and assign the custom page naming callback.
                PdfSaveOptions pdfOptions = new PdfSaveOptions();
                pdfOptions.PageSavingCallback = new CustomPageNamingCallback(diagram);

                // Save the diagram to PDF with the custom page naming applied.
                diagram.Save(outputPath, pdfOptions);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"An error occurred: {ex.Message}");
        }
    }
}