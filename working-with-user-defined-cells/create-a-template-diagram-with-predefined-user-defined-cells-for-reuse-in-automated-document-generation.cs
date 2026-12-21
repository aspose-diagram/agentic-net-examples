using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Output template file path.
        string outputPath = "template.vstx";

        try
        {
            // Create a new empty diagram inside a using block.
            using (Diagram diagram = new Diagram())
            {
                // Ensure the diagram has at least one window; otherwise it cannot be saved.
                if (diagram.Windows.Count == 0)
                {
                    Window window = new Window();
                    window.WindowState = WindowStateValue.Maximized;
                    window.WindowWidth = 1100;
                    window.WindowHeight = 700;
                    window.WindowType = WindowTypeValue.Drawing;
                    diagram.Windows.Add(window);
                }

                // Create a new page for the template.
                Page page = new Page();
                page.Name = "TemplatePage";
                // Assign a unique ID to the page.
                page.ID = diagram.Pages.Count > 0 ? diagram.Pages[diagram.Pages.Count - 1].ID + 1 : 1;
                diagram.Pages.Add(page);

                // Draw a simple rectangle shape on the page.
                double left = 1.0;
                double bottom = 1.0;
                double right = 5.0;
                double top = 3.0;
                // DrawRectangle returns a shape ID (long). Retrieve the Shape object.
                long shapeId = page.DrawRectangle(left, bottom, right, top);
                Shape shape = page.Shapes.GetShape(shapeId);

                // Create a user-defined cell and add it to the shape.
                User userCell1 = new User();
                userCell1.Name = "User.Cell1";
                userCell1.Value.Val = "DefaultValue1";
                userCell1.Prompt.Value = "Enter value for Cell1";
                shape.Users.Add(userCell1);

                // Create a second user-defined cell.
                User userCell2 = new User();
                userCell2.Name = "User.Cell2";
                userCell2.Value.Val = "100";
                userCell2.Prompt.Value = "Enter numeric value for Cell2";
                shape.Users.Add(userCell2);

                // Save the diagram as a Visio template.
                diagram.Save(outputPath, SaveFileFormat.Vstx);
            }

            Console.WriteLine($"Template diagram created successfully at: {outputPath}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during diagram creation or saving.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}