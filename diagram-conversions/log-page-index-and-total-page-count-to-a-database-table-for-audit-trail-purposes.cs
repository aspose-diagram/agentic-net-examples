using System;
using System.IO;
using System.Data;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input and output file paths
        string inputPath = "input.vsdx";
        string outputPath = "output.pdf";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Prepare an in‑memory table to simulate audit logging
        DataTable auditTable = new DataTable("PageAudit");
        auditTable.Columns.Add("PageIndex", typeof(int));
        auditTable.Columns.Add("TotalPages", typeof(int));
        auditTable.Columns.Add("LoggedAt", typeof(DateTime));

        try
        {
            // Load the Visio diagram
            Diagram diagram = new Diagram(inputPath);

            // Configure PDF save options with a custom page‑saving callback
            PdfSaveOptions pdfOptions = new PdfSaveOptions();
            pdfOptions.PageSavingCallback = new AuditLogCallback(auditTable);

            // Save the diagram as PDF (the callback will be invoked for each page)
            diagram.Save(outputPath, pdfOptions);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error processing diagram: {ex.Message}");
            return;
        }

        // Output the audit log to the console
        Console.WriteLine("Audit Log:");
        foreach (DataRow row in auditTable.Rows)
        {
            Console.WriteLine($"Page {row["PageIndex"]} of {row["TotalPages"]} logged at {row["LoggedAt"]}");
        }
    }
}

// Custom callback that logs page index and total page count to the provided DataTable
class AuditLogCallback : IPageSavingCallback
{
    private readonly DataTable _logTable;

    public AuditLogCallback(DataTable logTable)
    {
        _logTable = logTable;
    }

    // Called before a page starts saving
    public void PageStartSaving(PageStartSavingArgs args)
    {
        DataRow newRow = _logTable.NewRow();
        newRow["PageIndex"] = args.PageIndex;
        newRow["TotalPages"] = args.PageCount;
        newRow["LoggedAt"] = DateTime.Now;
        _logTable.Rows.Add(newRow);
    }

    // Called after a page has finished saving
    public void PageEndSaving(PageEndSavingArgs args)
    {
        // No additional actions needed after page save
    }
}