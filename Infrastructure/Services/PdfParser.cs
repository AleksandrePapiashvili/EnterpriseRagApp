using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Application.Common.Interfaces;
using UglyToad.PdfPig;

namespace Infrastructure.Services;

public class PdfParser : IPdfParser
{
    public Task<string> ExtractTextAsync(Stream pdfStream)
    {
        try
        {
            var textBuilder = new StringBuilder();

            using (var document = PdfDocument.Open(pdfStream))
            {
                foreach (var page in document.GetPages())
                {
                    var pageText = page.Text;
                    if (!string.IsNullOrWhiteSpace(pageText))
                    {
                        textBuilder.AppendLine(pageText);
                    }
                }
            }

            return Task.FromResult(textBuilder.ToString());
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to parse PDF document.", ex);
        }
    }
}