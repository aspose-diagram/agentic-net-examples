using System;
using System.IO;
using System.Xml;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";

        // Output folder for HTML pages and sitemap
        string outputFolder = "output";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Ensure output folder exists
        Directory.CreateDirectory(outputFolder);

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                int pageCount = diagram.Pages.Count;

                // Export each page as a separate HTML file
                for (int i = 0; i < pageCount; i++)
                {
                    // Configure HTML save options for a single page
                    HTMLSaveOptions htmlOptions = new HTMLSaveOptions();
                    htmlOptions.PageIndex = i;
                    htmlOptions.PageCount = 1;
                    htmlOptions.SaveToolBar = false;   // toolbar not needed
                    htmlOptions.SaveTitle = true;      // include page title
                    htmlOptions.SaveAsSingleFile = false; // separate files per page

                    // Build output HTML file path
                    string htmlFileName = $"page_{i + 1}.html";
                    string htmlPath = Path.Combine(outputFolder, htmlFileName);

                    // Save the current page as HTML
                    diagram.Save(htmlPath, htmlOptions);
                }

                // After HTML export, generate sitemap.xml
                string sitemapPath = Path.Combine(outputFolder, "sitemap.xml");
                using (XmlWriter writer = XmlWriter.Create(sitemapPath, new XmlWriterSettings { Indent = true }))
                {
                    writer.WriteStartDocument();
                    writer.WriteStartElement("urlset", "http://www.sitemaps.org/schemas/sitemap/0.9");

                    // Add a <url> entry for each generated HTML page
                    for (int i = 0; i < pageCount; i++)
                    {
                        string htmlFileName = $"page_{i + 1}.html";
                        writer.WriteStartElement("url");
                        writer.WriteElementString("loc", htmlFileName);
                        writer.WriteEndElement(); // </url>
                    }

                    writer.WriteEndElement(); // </urlset>
                    writer.WriteEndDocument();
                }
            }
        }
        catch (Exception ex)
        {
            // Write any errors to the error console
            Console.Error.WriteLine($"Error: {ex.Message}");
        }
    }
}