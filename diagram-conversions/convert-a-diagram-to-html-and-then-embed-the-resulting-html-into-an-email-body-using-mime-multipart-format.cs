using System;
using System.IO;
using System.Text;
using System.Net.Mail;
using Aspose.Diagram;
using Aspose.Diagram.Saving;

class Program
{
    static void Main(string[] args)
    {
        // Input Visio diagram path
        string inputPath = "input.vsdx";
        // Output HTML file path
        string outputHtmlPath = "output.html";
        // Output email file path (EML)
        string outputEmailPath = "email.eml";

        // Verify input file exists
        if (!File.Exists(inputPath))
        {
            Console.Error.WriteLine($"Input file does not exist: {inputPath}");
            return;
        }

        // Convert Visio diagram to HTML
        try
        {
            using (Diagram diagram = new Diagram(inputPath))
            {
                // Save the whole diagram as HTML
                diagram.Save(outputHtmlPath, SaveFileFormat.Html);
            }
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error during diagram to HTML conversion: {ex.Message}");
            return;
        }

        // Read the generated HTML content
        string htmlBody;
        try
        {
            htmlBody = File.ReadAllText(outputHtmlPath);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error reading HTML file: {ex.Message}");
            return;
        }

        // Build a simple MIME multipart email with HTML body
        try
        {
            string boundary = "----=_Part_" + Guid.NewGuid().ToString("N");
            StringBuilder emailBuilder = new StringBuilder();

            // Email headers
            emailBuilder.AppendLine("From: sender@example.com");
            emailBuilder.AppendLine("To: recipient@example.com");
            emailBuilder.AppendLine("Subject: Visio Diagram as HTML");
            emailBuilder.AppendLine("MIME-Version: 1.0");
            emailBuilder.AppendLine($"Content-Type: multipart/alternative; boundary=\"{boundary}\"");
            emailBuilder.AppendLine();

            // Plain text alternative (optional)
            emailBuilder.AppendLine($"--{boundary}");
            emailBuilder.AppendLine("Content-Type: text/plain; charset=\"utf-8\"");
            emailBuilder.AppendLine("Content-Transfer-Encoding: 7bit");
            emailBuilder.AppendLine();
            emailBuilder.AppendLine("Please view this email in an HTML-capable client.");
            emailBuilder.AppendLine();

            // HTML part
            emailBuilder.AppendLine($"--{boundary}");
            emailBuilder.AppendLine("Content-Type: text/html; charset=\"utf-8\"");
            emailBuilder.AppendLine("Content-Transfer-Encoding: 7bit");
            emailBuilder.AppendLine();
            emailBuilder.AppendLine(htmlBody);
            emailBuilder.AppendLine();

            // End boundary
            emailBuilder.AppendLine($"--{boundary}--");
            emailBuilder.AppendLine();

            // Write the MIME message to a file
            File.WriteAllText(outputEmailPath, emailBuilder.ToString(), Encoding.UTF8);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"Error creating MIME email: {ex.Message}");
            return;
        }

        Console.WriteLine("Conversion and email creation completed successfully.");
    }
}