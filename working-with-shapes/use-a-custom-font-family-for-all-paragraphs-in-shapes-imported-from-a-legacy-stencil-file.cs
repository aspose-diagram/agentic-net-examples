using System;
using System.IO;
using Aspose.Diagram;
using Aspose.Drawing.Text;

class Program
{
    static void Main(string[] args)
    {
        // Input stencil file (legacy Visio stencil)
        string stencilPath = "legacy.vssx";

        // Output diagram file
        string outputPath = "output.vsdx";

        // Custom font name to apply
        string customFontName = "MyCustomFont";

        // Optional folder containing the custom font files
        string fontFolder = "fonts";

        // Verify that the stencil file exists
        if (!File.Exists(stencilPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {stencilPath}");
            return;
        }

        // Verify that the font folder exists (if it is used)
        if (!Directory.Exists(fontFolder))
        {
            Console.Error.WriteLine($"Font folder does not exist: {fontFolder}");
            return;
        }

        try
        {
            // Configure Aspose.Diagram to use the custom font folder
            // The second parameter indicates recursive search
            FontConfigs.SetFontFolder(fontFolder, true);

            // Set the default fallback font name
            FontConfigs.DefaultFontName = customFontName;

            // Optional: verify that the custom font is installed on the system
            InstalledFontCollection sysFonts = new InstalledFontCollection();
            bool fontFound = false;
            foreach (var family in sysFonts.Families)
            {
                if (string.Equals(family.Name, customFontName, StringComparison.OrdinalIgnoreCase))
                {
                    fontFound = true;
                    break;
                }
            }
            if (!fontFound)
            {
                Console.Error.WriteLine($"Warning: Custom font \"{customFontName}\" was not found in installed system fonts.");
            }

            // Create a new empty diagram
            Diagram diagram = new Diagram();

            // Load the legacy stencil into a memory stream
            using (FileStream stencilStream = new FileStream(stencilPath, FileMode.Open, FileAccess.Read))
            {
                // Add the master (stencil) to the diagram
                // The master name can be any identifier; we use the file name without extension
                string masterName = Path.GetFileNameWithoutExtension(stencilPath);
                diagram.AddMaster(stencilStream, masterName);
            }

            // Add a page to host shapes
            Page page = new Page();
            diagram.Pages.Add(page);

            // Example: create a shape from the imported master
            // Position and size are arbitrary
            double x = 1.0, y = 1.0, width = 2.0, height = 1.0;
            page.AddShape(x, y, width, height, Path.GetFileNameWithoutExtension(stencilPath));

            // Iterate over all pages and shapes to apply the custom font to every character run
            foreach (Page pg in diagram.Pages)
            {
                foreach (Shape shape in pg.Shapes)
                {
                    // Skip deleted shapes
                    if (shape.Del == BOOL.True)
                        continue;

                    // Apply custom font to each character in the shape
                    for (int i = 0; i < shape.Chars.Count; i++)
                    {
                        // Set the FontName cell value to the custom font
                        shape.Chars[i].FontName.Value = customFontName;
                    }

                    // Optionally, ensure paragraph line spacing is default (example)
                    for (int p = 0; p < shape.Paras.Count; p++)
                    {
                        // No specific paragraph font property; this block is kept for future paragraph settings
                        // Example: shape.Paras[p].SpLine.Value = 1.0; // single line spacing
                    }
                }
            }

            // Save the resulting diagram with the applied custom font
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}