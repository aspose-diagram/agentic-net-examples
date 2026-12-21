using System;
using System.IO;
using System.Data;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file path
        string inputPath = "input.vsdx";
        // Output Visio file path
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Simulate reading theme preferences from a database.
        // In a real scenario you would use ADO.NET with a proper provider, e.g.:
        // using (var connection = new SqlConnection(connectionString))
        // {
        //     var command = new SqlCommand("SELECT PageName, Theme FROM ThemePreferences", connection);
        //     var adapter = new SqlDataAdapter(command);
        //     var dataTable = new DataTable();
        //     adapter.Fill(dataTable);
        // }
        DataTable themePreferences = new DataTable();
        themePreferences.Columns.Add("PageName", typeof(string));
        themePreferences.Columns.Add("Theme", typeof(string));

        // Sample data rows (PageName must match a page name in the diagram)
        themePreferences.Rows.Add("Page-1", "Bubble");
        themePreferences.Rows.Add("Page-2", "Bubble"); // Adjust theme names as needed

        try
        {
            // Load the diagram inside a using block as required
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Iterate over each preference row and apply the theme to the matching page
                foreach (DataRow row in themePreferences.Rows)
                {
                    string pageName = row["PageName"] as string;
                    string themeName = row["Theme"] as string;

                    if (string.IsNullOrEmpty(pageName) || string.IsNullOrEmpty(themeName))
                    {
                        Console.Error.WriteLine("Invalid data row: missing PageName or Theme.");
                        continue;
                    }

                    // Retrieve the page by name
                    Page page = diagram.Pages.GetPage(pageName);
                    if (page == null)
                    {
                        Console.Error.WriteLine($"Page not found: {pageName}");
                        continue;
                    }

                    // Parse the theme enum value
                    if (Enum.TryParse<PresetThemeValue>(themeName, out var presetTheme))
                    {
                        // Apply the preset theme to the page
                        page.PresetTheme = presetTheme;
                    }
                    else
                    {
                        Console.Error.WriteLine($"Invalid theme value '{themeName}' for page '{pageName}'.");
                    }
                }

                // Save the modified diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}