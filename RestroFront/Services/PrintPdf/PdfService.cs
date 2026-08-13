using DinkToPdf;
using DinkToPdf.Contracts;

namespace RestroFront.Helpers
{
    public interface IPdfService
    {
        byte[] ConvertHtmlToPdf(string html, string title = "Report");
    }

    public class PdfService : IPdfService
    {
        private readonly IConverter _converter;

        public PdfService(IConverter converter)
        {
            _converter = converter;
        }

        public byte[] ConvertHtmlToPdf(string html, string title = "Report")
        {
            var doc = new HtmlToPdfDocument()
            {
                GlobalSettings = {
                    ColorMode = ColorMode.Color,
                    Orientation = Orientation.Portrait,
                    PaperSize = PaperKind.A4,
                    Margins = new MarginSettings { Top = 10, Bottom = 10, Left = 10, Right = 10 },
                    DocumentTitle = title
                },
                Objects = {
                    new ObjectSettings {
                        PagesCount = true,
                        HtmlContent = html,
                        WebSettings = { DefaultEncoding = "utf-8", LoadImages = true },
                        // Adds a simple page footer with page numbers - purely optional
                        FooterSettings = { FontSize = 8, Right = "Page [page] of [toPage]", Line = true, Spacing = 2.5 }
                    }
                }
            };

            return _converter.Convert(doc);
        }
    }
}
