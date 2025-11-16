using GenericDelegate.Exceptions;
using GenericDelegate.Models;
using GenericDelegate.Services;

namespace GenericDelegate;

internal class Program
{
    static void Main()
    {
        ProductService productService = new ProductService();
        CategoryService categoryService = new CategoryService();


        productService.Products.Add(new Product
        {
            Id = 1,
            Name = "Phone",
            Color = "Black",
            Price = 1200,
            Weight = 0.3f,
            Description = "Smartphone",
            CreatedAt = DateTime.Now
        });

        productService.Products.Add(new Product
        {
            Id = 2,
            Name = "Laptop",
            Color = "Silver",
            Price = 2500,
            Weight = 2.1f,
            Description = "Gaming Laptop",
            CreatedAt = DateTime.Now
        });


        productService.GetAll();  
        Console.WriteLine();


        Console.WriteLine(productService.GetById(2));
        Console.WriteLine();


        productService.Search(p => p.Color == "Black");
        Console.WriteLine();


        productService.Delete(1);


        productService.GetAll();


      
        categoryService.Categories.Add(new Category
        {
            Id = 1,
            Name = "Electronics",
            CreatedDate = DateTime.Now
        });




        categoryService.GetAll();
        Console.WriteLine();


        Console.WriteLine(categoryService.GetById(2));
        Console.WriteLine();


        categoryService.Search(c => c.Name.Contains("Elect"));
        Console.WriteLine();


        categoryService.Delete(1);


        categoryService.GetAll();
        Console.WriteLine();


        try
        {
            productService.GetById(999);
        }
        catch (NotFoundException ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }

    }
}
