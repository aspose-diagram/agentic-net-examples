using System;
using System.IO;
using Aspose.Diagram;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.vsdx";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Iterate through each page in the diagram
            foreach (Page page in diagram.Pages)
            {
                // Locate the 'Draft' and 'Review' layers on the current page
                Layer draftLayer = null;
                Layer reviewLayer = null;

                foreach (Layer layer in page.PageSheet.Layers)
                {
                    string layerName = layer.Name?.Value ?? string.Empty;
                    if (layerName.Equals("Draft", StringComparison.OrdinalIgnoreCase))
                        draftLayer = layer;
                    else if (layerName.Equals("Review", StringComparison.OrdinalIgnoreCase))
                        reviewLayer = layer;
                }

                // If neither layer exists, continue to next page
                if (draftLayer == null && reviewLayer == null)
                    continue;

                // Ensure a target layer exists (use existing Draft layer or create a new one)
                Layer targetLayer = draftLayer;
                if (targetLayer == null)
                {
                    targetLayer = new Layer();
                    targetLayer.Name.Value = "Draft";
                    targetLayer.Visible.Value = BOOL.True;
                    page.PageSheet.Layers.Add(targetLayer);
                }

                int targetIx = targetLayer.IX;

                // If Review layer exists, merge its shapes into the target layer
                if (reviewLayer != null)
                {
                    int reviewIx = reviewLayer.IX;

                    // Process shapes in order to preserve shape order
                    foreach (Shape shape in page.Shapes)
                    {
                        // Get current layer membership string
                        string membership = shape.LayerMem?.LayerMember?.Value ?? string.Empty;
                        string[] parts = membership.Split(new[] { ';' }, StringSplitOptions.RemoveEmptyEntries);

                        bool belongsToReview = false;
                        bool belongsToDraft = false;
                        var newMembers = new System.Collections.Generic.List<string>();

                        foreach (string part in parts)
                        {
                            if (int.TryParse(part.Trim(), out int ix))
                            {
                                if (ix == reviewIx)
                                    belongsToReview = true;
                                else if (ix == targetIx)
                                    belongsToDraft = true;
                                else
                                    newMembers.Add(ix.ToString());
                            }
                        }

                        // If shape is on Review layer, add it to target layer
                        if (belongsToReview)
                        {
                            if (!belongsToDraft && !newMembers.Contains(targetIx.ToString()))
                                newMembers.Add(targetIx.ToString());
                        }

                        // Preserve existing Draft membership if already present
                        if (belongsToDraft && !newMembers.Contains(targetIx.ToString()))
                            newMembers.Add(targetIx.ToString());

                        // Update the shape's layer membership
                        shape.LayerMem.LayerMember.Value = string.Join(";", newMembers);
                    }

                    // Optionally remove the Review layer after merging
                    // Note: Removing a layer may affect indices; here we simply hide it
                    reviewLayer.Visible.Value = BOOL.False;
                }
            }

            // Save the modified diagram
            diagram.Save(outputPath, SaveFileFormat.Vsdx);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
        }
    }
}