using AutoMapper;
using ConfigarutionPorject.DAL.EFCORE;
using ConfigarutionPorject.DAL.Repositories.Abstract;
using ConfigarutionPorject.Entities;
using ConfigarutionPorject.Entities.DTOs.CagtegoryDtos;
using ConfigarutionPorject.Entities.DTOs.ProductDtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;

namespace ConfigarutionPorject.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IProductRepository _productRepository;
        IMapper _mapper;
        public ProductsController(IMapper mapper, IProductRepository productRepository)
        {
          
            _mapper = mapper;
            _productRepository = productRepository;
        }

    
        [HttpGet]

        public async Task<ActionResult<GetProductDto>> GetProduct(int page,int size)
        {
            var products = await _productRepository.GetAllPaginatedAsync(page,size,null,"Products");
            
            var mappedProducts = _mapper.Map<List<GetProductDto>>(products);
            return Ok(mappedProducts);
        }

        [HttpPost]

        public async Task<IActionResult> CreateProduct(CreateProductDto dto)
        {
            var product = _mapper.Map<Product>(dto);
          await _productRepository.AddProductAsync(product);
         await    _productRepository.SaveChangesAsync();
            return NoContent();
        }


        [HttpPut]

        public async Task<IActionResult> UpdateProduct(Guid id, UpdateProductDto dto)
        {
            var product = await _productRepository.Get(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            _mapper.Map(dto, product);
          await   _productRepository.SaveChangesAsync();
            return NoContent();
        }


        [HttpDelete]

        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            var product = await _productRepository.Get(a=>a.Id==id);

            if (product == null)
            {
                return NotFound();
            }
            _productRepository.DeleteProduct(product.Id);
          await   _productRepository.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet]

        public async Task<ActionResult<GetProductDto>> GetProductById(Guid id)
        {
            var product = await _productRepository.Get(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }

            var productDto = _mapper.Map<GetProductDto>(product);
            return Ok(productDto);
        }

    }
}