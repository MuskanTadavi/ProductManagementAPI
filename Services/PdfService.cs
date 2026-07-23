
using PdfSharp.Drawing;
using PdfSharp.Pdf;
using ProductManagementAPI.Interfaces;
using ProductManagementAPI.Models;

namespace ProductManagementAPI.Services
{
    public class PdfService : IPdfService
    {
        public byte[] GenerateProductPdf(Product product)
        {
            using var stream = new MemoryStream();

            PdfDocument document = new PdfDocument();

            PdfPage page = document.AddPage();

            XGraphics graphics = XGraphics.FromPdfPage(page);

            XFont titleFont = new XFont("Verdana", 18, XFontStyleEx.Bold);

            XFont headingFont = new XFont("Verdana", 13, XFontStyleEx.Bold);

            XFont normalFont = new XFont("Verdana", 11, XFontStyleEx.Regular);

            int y = 40;

            graphics.DrawString(
                "Product Details",
                titleFont,
                XBrushes.Black,
                new XPoint(40, y));

            y += 40;

            graphics.DrawString(
                $"Product Name : {product.ProductName}",
                normalFont,
                XBrushes.Black,
                new XPoint(40, y));

            y += 25;

            graphics.DrawString(
                $"Description : {product.ProductDescription}",
                normalFont,
                XBrushes.Black,
                new XPoint(40, y));

            y += 40;

            decimal totalPrice = 0;

            foreach (var brand in product.Brands)
            {
                graphics.DrawString(
                    $"Brand : {brand.BrandName}",
                    normalFont,
                    XBrushes.Black,
                    new XPoint(40, y));

                y += 20;

                graphics.DrawString(
                    $"Detail : {brand.Detail}",
                    normalFont,
                    XBrushes.Black,
                    new XPoint(40, y));

                y += 20;

                graphics.DrawString(
                    $"Price : ₹ {brand.Price}",
                    normalFont,
                    XBrushes.Black,
                    new XPoint(40, y));

                y += 25;

                // Draw Image
                try
                {
                    string imagePath = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        brand.Image.TrimStart('/'));

                    if (File.Exists(imagePath))
                    {
                        XImage image = XImage.FromFile(imagePath);

                        graphics.DrawImage(
                            image,
                            50,
                            y,
                            100,
                            80);

                        y += 90;
                    }
                }
                catch
                {
                    // Ignore image loading errors
                }

                totalPrice += brand.Price;

                y += 15;
            }

            graphics.DrawString(
                $"Total Price : ₹ {totalPrice}",
                titleFont,
                XBrushes.DarkBlue,
                new XPoint(40, y));

            document.Save(stream);

            return stream.ToArray();
        }
    }
}