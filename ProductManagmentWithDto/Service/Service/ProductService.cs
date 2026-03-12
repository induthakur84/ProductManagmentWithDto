using Microsoft.EntityFrameworkCore;
using ProductManagmentWithDto.Model;
using ProductManagmentWithDto.Service.IService;

namespace ProductManagmentWithDto.Service.Service
{
    // what are four pillar of opps
    //inheritance
    //abstraction
    //polymorphism



    //Encapsulation

    //here we can write business
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;
        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public void Add(Product product)
        {
           _context.Products.Add(product);
           _context.SaveChanges();
        }

        public void Delete(int id)
        {
           var product= _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
            }
        }

        public IEnumerable<Product> GetAll()
        {
           return _context.Products.ToList();
        }

        public Product GetById(int id)
        {
          var product= _context.Products.Find(id);
            return product;
        }

        public void Update(Product product)
        {
           var exitingProduct= _context.Products.Find(product.Id);
            if (exitingProduct != null)
            {
                exitingProduct.Name = product.Name;
                exitingProduct.Description = product.Description;
                _context.SaveChanges();
            }
        }

    }
}
