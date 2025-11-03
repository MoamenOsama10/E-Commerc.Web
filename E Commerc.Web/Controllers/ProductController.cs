using E_Commerc.Web.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;

namespace E_Commerc.Web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        // Get:BaseUrl/Api/Product
        [HttpGet("{id}")]
       public ActionResult<Product> Get(int id)
       {
            return new Product() { id = id, Name = "Test" };
       }
        [HttpGet]
        public ActionResult<IEnumerable<Product>> GetAll(string Name)
        {
            return new List<Product>();
        }
        [HttpPost]
        public ActionResult<Product> AddProduct(Product product) { return product; }
        [HttpPut]
        public ActionResult<Product> UpdateProduct(Product product) { return product; }
        [HttpDelete]
        public ActionResult<Product> DeleteProduct(Product product) { return product; }

    }
}
