using ProductManagmentWithDto.Model;

namespace ProductManagmentWithDto.Service.IService
{
    //What is interface
    // in interface we give the declare the method
    // we can't implement the method





    // what is abstraction
    // we can achieve abstraction with the help of interface
    // means here we hiding the implementation and showing only the functionationly or method and we can pass
    // the parameter that we use



    /// <summary>
    /// how we can achieve dependency  with the implement the help of interface
    /// </summary>



    public interface IProductService
    {
        IEnumerable<Product> GetAll();

        
        Product GetById(int id);

        void Add(Product product);
        void Update(Product product);
        void Delete(int id);

    //    Product GetById();


    }
}

//Open closed principle in solid principle
