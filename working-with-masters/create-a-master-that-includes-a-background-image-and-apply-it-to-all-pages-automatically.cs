using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file and background image file paths
        string inputPath = "input.vsdx";
        string imagePath = "background.png";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify input files exist
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file does not exist: {imagePath}");
            return;
        }

        try
        {
            // Load the source diagram
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Read image bytes
                byte[] imageBytes = File.ReadAllBytes(imagePath);

                // Create a new master to hold the background image
                Master bgMaster = new Master();
                bgMaster.ID = diagram.Masters.Count + 1;
                bgMaster.Name = "BackgroundMaster";
                bgMaster.UniqueID = Guid.NewGuid();
                bgMaster.BaseID = Guid.NewGuid();
                bgMaster.Hidden = BOOL.False;
                bgMaster.MatchByName = BOOL.True;
                bgMaster.IconUpdate = BOOL.True;

                // Create a shape inside the master that contains the image
                Shape masterShape = new Shape();
                masterShape.Type = TypeValue.Foreign;
                masterShape.ForeignData.ForeignType = ForeignType.Bitmap;
                masterShape.ForeignData.CompressionType = CompressionType.PNG;
                masterShape.ForeignData.Value = imageBytes;

                // The shape size will be set later per page, but assign a default size
                masterShape.XForm.Width.Value = 1.0;
                masterShape.XForm.Height.Value = 1.0;
                masterShape.XForm.PinX.Value = 0.5;
                masterShape.XForm.PinY.Value = 0.5;

                // Add the shape to the master
                bgMaster.Shapes.Add(masterShape);

                // Add the master to the diagram
                diagram.Masters.Add(bgMaster);

                // Iterate through all pages and place the background master shape
                for (int i = 0; i < diagram.Pages.Count; i++)
                {
                    Page page = diagram.Pages[i];

                    // Retrieve page dimensions (in inches)
                    double pageWidth = page.PageSheet.PageProps.PageWidth.Value;
                    double pageHeight = page.PageSheet.PageProps.PageHeight.Value;

                    // Center position for the shape
                    double pinX = pageWidth / 2.0;
                    double pinY = pageHeight / 2.0;

                    // Add the background shape using the master
                    long shapeId = diagram.AddShape(pinX, pinY, bgMaster.Name, i);

                    // Retrieve the shape instance to adjust its size and ordering
                    Shape bgShape = page.Shapes.GetShape(shapeId);
                    bgShape.XForm.Width.Value = pageWidth;
                    bgShape.XForm.Height.Value = pageHeight;
                    bgShape.XForm.PinX.Value = pinX;
                    bgShape.XForm.PinY.Value = pinY;

                    // Send the shape to back so it appears as a page background
                    bgShape.SendToBack();

                    // Lock the shape to prevent selection
                    bgShape.Protection.LockSelect.Value = BOOL.True;
                }

                // Save the modified diagram with the background applied to all pages
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}