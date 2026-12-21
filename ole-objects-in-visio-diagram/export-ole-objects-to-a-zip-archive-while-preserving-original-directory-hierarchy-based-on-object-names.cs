using System;
using System.IO;
using System.IO.Compression;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file containing OLE objects
        string inputPath = "input.vsdx";
        // Output ZIP archive that will contain exported OLE files
        string outputPath = "output.zip";

        // Verify that the input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Create a temporary folder to store extracted OLE files before zipping
        string tempFolder = Path.Combine(Path.GetTempPath(), "OleExport_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through all pages and shapes to find OLE (foreign) objects
            foreach (Page page in diagram.Pages)
            {
                foreach (Shape shape in page.Shapes)
                {
                    // Check if the shape contains foreign (OLE) data
                    if (shape.ForeignData != null &&
                        shape.ForeignData.ObjectData != null &&
                        shape.ForeignData.ObjectData.Length > 0)
                    {
                        // Determine a name for the OLE object; use NameU if available, otherwise fallback to Name
                        string objectName = !string.IsNullOrEmpty(shape.NameU) ? shape.NameU : shape.Name;

                        // Split the name by path separators to preserve hierarchy
                        string[] parts = objectName.Split(new[] { '/', '\\' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length == 0)
                        {
                            // If the name is empty, generate a unique file name
                            parts = new[] { "UnnamedObject_" + Guid.NewGuid().ToString("N") };
                        }

                        // Determine file extension from the source full name if possible
                        string extension = ".bin";
                        if (!string.IsNullOrEmpty(shape.ForeignData.ObjectSourceFullName))
                        {
                            string extFromSource = Path.GetExtension(shape.ForeignData.ObjectSourceFullName);
                            if (!string.IsNullOrEmpty(extFromSource))
                            {
                                extension = extFromSource;
                            }
                        }

                        // Build the full path for the extracted file
                        string relativePath = Path.Combine(parts);
                        string filePath = Path.Combine(tempFolder, relativePath + extension);

                        // Ensure the target directory exists
                        string directory = Path.GetDirectoryName(filePath);
                        if (!Directory.Exists(directory))
                        {
                            Directory.CreateDirectory(directory);
                        }

                        // Write the OLE binary data to the file
                        File.WriteAllBytes(filePath, shape.ForeignData.ObjectData);
                    }
                }
            }

            // Create a ZIP archive from the temporary folder
            if (File.Exists(outputPath))
            {
                // Overwrite existing ZIP if present
                File.Delete(outputPath);
            }
            ZipFile.CreateFromDirectory(tempFolder, outputPath);
        }
        catch (Exception ex)
        {
            // Log any errors that occur during processing
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
        finally
        {
            // Clean up the temporary folder
            try
            {
                if (Directory.Exists(tempFolder))
                {
                    Directory.Delete(tempFolder, true);
                }
            }
            catch
            {
                // Suppress any cleanup errors
            }
        }
    }
}