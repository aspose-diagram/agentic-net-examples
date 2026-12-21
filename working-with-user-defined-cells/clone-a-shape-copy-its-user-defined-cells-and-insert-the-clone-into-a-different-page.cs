using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing the source shape and pages
        string inputPath = "input.vsdx";
        // Output Visio file after cloning the shape
        string outputPath = "output.vsdx";

        // Guard against missing input file
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the source diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Define source and target page names
                string sourcePageName = "Page-1";
                string targetPageName = "Page-2";

                // Retrieve the source page
                Page sourcePage = diagram.Pages.GetPage(sourcePageName);
                if (sourcePage == null)
                {
                    Console.Error.WriteLine($"Source page not found: {sourcePageName}");
                    return;
                }

                // Retrieve the target page; if it does not exist, create a new one
                Page targetPage = diagram.Pages.GetPage(targetPageName);
                if (targetPage == null)
                {
                    // Create a new page with a unique integer ID
                    Page newPage = new Page();
                    newPage.Name = targetPageName;

                    int maxId = 0;
                    foreach (Page p in diagram.Pages)
                    {
                        if (p.ID > maxId) maxId = p.ID;
                    }
                    newPage.ID = maxId + 1;

                    diagram.Pages.Add(newPage);
                    targetPage = newPage;
                }

                // Find a shape to clone on the source page (first shape found)
                Shape sourceShape = null;
                foreach (Shape shp in sourcePage.Shapes)
                {
                    sourceShape = shp;
                    break;
                }

                if (sourceShape == null)
                {
                    Console.Error.WriteLine("No shape found on the source page to clone.");
                    return;
                }

                // Ensure the shape has an associated master (required for AddShape)
                if (sourceShape.Master == null)
                {
                    Console.Error.WriteLine("The source shape does not have a master; cannot clone.");
                    return;
                }

                // Add a new shape on the target page using the same master
                double pinX = sourceShape.XForm.PinX.Value;
                double pinY = sourceShape.XForm.PinY.Value;
                string masterName = sourceShape.Master.Name;

                // The fourth parameter (isCalculate) must be a bool
                long clonedShapeId = targetPage.AddShape(pinX, pinY, masterName, false);
                Shape clonedShape = targetPage.Shapes.GetShape(clonedShapeId);

                // Copy user-defined cells from the source shape to the cloned shape
                foreach (User userCell in sourceShape.Users)
                {
                    User newUser = new User();
                    newUser.Name = userCell.Name;
                    newUser.NameU = userCell.NameU;
                    newUser.Prompt.Value = userCell.Prompt.Value;
                    newUser.Value.Val = userCell.Value.Val;
                    clonedShape.Users.Add(newUser);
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