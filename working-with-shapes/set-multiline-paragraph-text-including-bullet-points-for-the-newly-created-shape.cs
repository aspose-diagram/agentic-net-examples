using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Define the output file path.
        string outputPath = "output.vsdx";

        try
        {
            // Create a new empty diagram.
            using (Diagram diagram = new Diagram())
            {
                // Ensure there is at least one page.
                if (diagram.Pages.Count == 0)
                {
                    diagram.Pages.Add(new Page());
                }

                // Reference the first page.
                Page page = diagram.Pages[0];

                // Draw a rectangle shape on the page (coordinates in inches).
                // Parameters: pinX, pinY, width, height.
                long shapeId = page.DrawRectangle(2, 2, 4, 2);

                // Retrieve the newly created shape.
                Shape shape = page.Shapes.GetShape(shapeId);

                // Clear any existing text.
                shape.Text.Value.Clear();

                // Add bullet point texts with paragraph breaks.
                shape.Text.Value.Add(new Txt("First bullet point"));
                shape.Text.Value.Add(new Txt("\r")); // Paragraph break
                shape.Text.Value.Add(new Txt("Second bullet point"));
                shape.Text.Value.Add(new Txt("\r")); // Paragraph break
                shape.Text.Value.Add(new Txt("Third bullet point"));

                // Ensure the shape has enough paragraphs for the text (3 paragraphs).
                while (shape.Paras.Count < 3)
                {
                    shape.Paras.Add(new Para());
                }

                // Configure bullet formatting for each paragraph.
                for (int i = 0; i < 3; i++)
                {
                    // Use a standard bullet style.
                    shape.Paras[i].Bullet.Value = BulletValue.Style1;
                    // Empty bullet string uses the default bullet character.
                    shape.Paras[i].BulletStr.Value = "";
                    // Align left for readability.
                    shape.Paras[i].HorzAlign.Value = HorzAlignValue.LeftAlign;
                }

                // Save the diagram to the specified VSDX file.
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console.
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}