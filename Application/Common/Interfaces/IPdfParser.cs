namespace Application.Common.Interfaces;

public interface IPdfParser
{
    Task<string> ExtractTextAsync(Stream pdfStream);
}