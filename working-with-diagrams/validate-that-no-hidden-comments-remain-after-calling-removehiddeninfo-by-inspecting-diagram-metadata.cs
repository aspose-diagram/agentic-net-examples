using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio file
        string inputPath = "input.vsdx";
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Output Visio file after hidden info removal
        string outputPath = "output.vsdx";

        try
        {
            // Load the diagram inside a using block
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Check if the diagram contains hidden information before removal
                bool hasHiddenInfo = diagram.HasHiddenInfo();
                Console.WriteLine($"Has hidden info before removal: {hasHiddenInfo}");

                // Remove hidden information (personal info, shapes, masters, styles, data record sets)
                int flags = (int)(RemoveHiddenInfoItem.PersonalInfo |
                                   RemoveHiddenInfoItem.Shapes |
                                   RemoveHiddenInfoItem.Masters |
                                   RemoveHiddenInfoItem.Styles |
                                   RemoveHiddenInfoItem.DataRecordSets);
                diagram.RemoveHiddenInformation(flags);

                // Save the cleaned diagram
                diagram.Save(outputPath, SaveFileFormat.Vsdx);

                // Verify that no page-level comments (annotations) remain
                bool hasComments = false;
                foreach (Page page in diagram.Pages)
                {
                    // Ensure the page sheet and its annotations collection are available
                    if (page.PageSheet != null && page.PageSheet.Annotations != null && page.PageSheet.Annotations.Count > 0)
                    {
                        hasComments = true;
                        break;
                    }
                }

                // Output validation result
                if (hasComments)
                {
                    Console.WriteLine("Hidden comments still present after removal.");
                }
                else
                {
                    Console.WriteLine("No hidden comments found after removal.");
                }
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}