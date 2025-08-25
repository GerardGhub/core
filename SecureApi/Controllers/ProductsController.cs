using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SecureApi.Data;
using SecureApi.Models;

namespace SecureApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : Controller
    {
        private readonly ILogger<ProductsController> _logger;
     private readonly DataContext _context;
        public ProductsController(ILogger<ProductsController> logger, DataContext context)
        {
            _logger = logger;
         _context = context;
        }

         [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            return await _context.Products.ToListAsync();
        }
        
       [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<ActionResult<Product>> PostProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetProduct", new { id = product.Id }, product);
        }

    // A simple example of parallel processing
        [Authorize(Roles = "Admin")]
        [HttpPost("process")]
        public async Task<IActionResult> ProcessProducts()
        {
            var products = await _context.Products.ToListAsync();

            // Process products in parallel
            Parallel.ForEach(products, product =>
            {
                // Simulate some processing
                product.Price *= 1.1m;
            });

            await _context.SaveChangesAsync();
            return Ok("Products processed");
        }


    }
}