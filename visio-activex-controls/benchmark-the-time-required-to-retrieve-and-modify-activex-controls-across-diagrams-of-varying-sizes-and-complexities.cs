using System;
using System.IO;
using System.Diagnostics;
using Aspose.Diagram;
using Aspose.Diagram.ActiveXControls;

class Program
{
    static void Main(string[] args)
    {
        // Input folder containing diagrams to benchmark
        string inputFolder = "input";
        // Image file used for ImageActiveXControl updates
        string imagePath = "image.png";

        // Verify input folder exists
        if (!Directory.Exists(inputFolder))
        {
            Console.Error.WriteLine($"Input folder does not exist: {inputFolder}");
            return;
        }

        // Verify image file exists (used only if ImageActiveXControl is present)
        if (!File.Exists(imagePath))
        {
            Console.Error.WriteLine($"Image file does not exist: {imagePath}");
            return;
        }

        // Get all Visio files in the input folder
        string[] diagramFiles = Directory.GetFiles(inputFolder, "*.vsdx");

        // Iterate over each diagram file
        foreach (string diagramPath in diagramFiles)
        {
            // Measure the time for retrieving and modifying ActiveX controls
            Stopwatch stopwatch = Stopwatch.StartNew();

            try
            {
                // Load diagram inside a using block as required
                using (Diagram diagram = new Diagram(diagramPath))
                {
                    // Iterate through all pages
                    foreach (Page page in diagram.Pages)
                    {
                        // Iterate through all shapes on the page
                        foreach (Shape shape in page.Shapes)
                        {
                            // Skip deleted shapes
                            if (shape.Del == BOOL.True)
                                continue;

                            // Check if the shape contains an ActiveX control
                            if (shape.ActiveXControl != null)
                            {
                                // Retrieve the control
                                var activeX = shape.ActiveXControl;

                                // Modify properties based on control type
                                switch (activeX.Type)
                                {
                                    case ControlType.CommandButton:
                                        var cmdBtn = (CommandButtonActiveXControl)activeX;
                                        cmdBtn.Caption = "Updated Caption";
                                        // IsEnabled is a native bool, use true/false
                                        cmdBtn.IsEnabled = true;
                                        break;

                                    case ControlType.TextBox:
                                        var txtBox = (TextBoxActiveXControl)activeX;
                                        txtBox.Text = "Updated Text";
                                        txtBox.IsEnabled = true;
                                        break;

                                    case ControlType.Image:
                                        var imgCtrl = (ImageActiveXControl)activeX;
                                        // Assign image bytes to the Picture property
                                        imgCtrl.Picture = File.ReadAllBytes(imagePath);
                                        imgCtrl.IsEnabled = true;
                                        break;

                                    // Handle other control types generically
                                    default:
                                        // Enable the control if the property exists
                                        activeX.IsEnabled = true;
                                        break;
                                }
                            }
                        }
                    }

                    // No need to save the diagram for benchmarking purposes
                }
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"Error processing file {diagramPath}: {ex.Message}");
                continue;
            }

            stopwatch.Stop();

            // Output benchmark result for the current file
            Console.WriteLine($"File: {Path.GetFileName(diagramPath)} - Retrieval & Modification Time: {stopwatch.ElapsedMilliseconds} ms");
        }
    }
}