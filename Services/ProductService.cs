using ProductManagementAPI.DTOs.Common;
using ProductManagementAPI.DTOs.Product;
using ProductManagementAPI.Interfaces;
using ProductManagementAPI.Models;
using ProductManagementAPI.Repositories.Interfaces;

namespace ProductManagementAPI.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IFileService _fileService;
        private readonly IPdfService _pdfService;

        public ProductService(
            IProductRepository productRepository,
            IFileService fileService,
            IPdfService pdfService)
        {
            _productRepository = productRepository;
            _fileService = fileService;
            _pdfService = pdfService;
        }

        public async Task<ResponseDto> AddProductAsync(ProductDto dto, int sellerId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(dto.ProductName))
                {
                    return new ResponseDto
                    {
                        Success = false,
                        Message = "Product Name is required."
                    };
                }

                if (string.IsNullOrWhiteSpace(dto.ProductDescription))
                {
                    return new ResponseDto
                    {
                        Success = false,
                        Message = "Product Description is required."
                    };
                }

                if (dto.Brands == null || !dto.Brands.Any())
                {
                    return new ResponseDto
                    {
                        Success = false,
                        Message = "Please add at least one Brand."
                    };
                }

                var product = new Product
                {
                    SellerId = sellerId,
                    ProductName = dto.ProductName,
                    ProductDescription = dto.ProductDescription,
                    CreatedDate = DateTime.UtcNow
                };

                await _productRepository.AddProductAsync(product);
                await _productRepository.SaveChangesAsync();

                List<Brand> brands = new();

                foreach (var item in dto.Brands)
                {
                    if (item.Image == null)
                    {
                        return new ResponseDto
                        {
                            Success = false,
                            Message = $"Image is required for Brand : {item.BrandName}"
                        };
                    }

                    string imagePath = await _fileService.UploadImageAsync(item.Image);

                    brands.Add(new Brand
                    {
                        ProductId = product.Id,
                        BrandName = item.BrandName,
                        Detail = item.Detail,
                        Price = item.Price,
                        Image = imagePath
                    });
                }

                await _productRepository.AddBrandsAsync(brands);
                await _productRepository.SaveChangesAsync();

                return new ResponseDto
                {
                    Success = true,
                    Message = "Product Added Successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<ResponseDto> GetProductsAsync(
            int sellerId,
            int pageNumber,
            int pageSize)
        {
            try
            {
                if (pageNumber <= 0)
                    pageNumber = 1;

                if (pageSize <= 0)
                    pageSize = 10;

                var products = await _productRepository.GetProductsBySellerAsync(
                    sellerId,
                    pageNumber,
                    pageSize);

                var totalRecords = await _productRepository.GetProductCountAsync(sellerId);

                if (!products.Any())
                {
                    return new ResponseDto
                    {
                        Success = false,
                        Message = "No products found."
                    };
                }

                var productList = products.Select(product => new
                {
                    ProductId = product.Id,
                    ProductName = product.ProductName,
                    ProductDescription = product.ProductDescription,
                    CreatedDate = product.CreatedDate,
                    TotalBrands = product.Brands.Count,
                    TotalPrice = product.Brands.Sum(x => x.Price),

                    Brands = product.Brands.Select(brand => new
                    {
                        BrandId = brand.Id,
                        BrandName = brand.BrandName,
                        Detail = brand.Detail,
                        Price = brand.Price,
                        Image = brand.Image
                    }),

                    PdfUrl = $"/api/product/pdf/{product.Id}"
                });

                return new ResponseDto
                {
                    Success = true,
                    Message = "Products fetched successfully.",
                    Data = new
                    {
                        PageNumber = pageNumber,
                        PageSize = pageSize,
                        TotalRecords = totalRecords,
                        TotalPages = (int)Math.Ceiling(totalRecords / (double)pageSize),
                        Products = productList
                    }
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<byte[]> GenerateProductPdfAsync(
            int productId,
            int sellerId)
        {
            var product = await _productRepository.GetProductByIdAsync(productId);

            if (product == null)
                throw new Exception("Product not found.");

            if (product.SellerId != sellerId)
                throw new UnauthorizedAccessException("You are not authorized.");

            return _pdfService.GenerateProductPdf(product);
        }

        public async Task<ResponseDto> DeleteProductAsync(
            int productId,
            int sellerId)
        {
            try
            {
                var product = await _productRepository.GetProductByIdAsync(productId);

                if (product == null)
                {
                    return new ResponseDto
                    {
                        Success = false,
                        Message = "Product not found."
                    };
                }

                if (product.SellerId != sellerId)
                {
                    return new ResponseDto
                    {
                        Success = false,
                        Message = "You are not authorized to delete this product."
                    };
                }

                await _productRepository.DeleteProductAsync(product);
                await _productRepository.SaveChangesAsync();

                return new ResponseDto
                {
                    Success = true,
                    Message = "Product deleted successfully."
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }
    }
}