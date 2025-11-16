using GenericDelegate.Exceptions;
using GenericDelegate.Models;
using GenericDelegate.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericDelegate.Services
{
    internal class ProductService : IBaseService<Product>
    {
        public List<Product> Products = new();

        public void Delete(int id)
        {
            Predicate<Product> predicate = x => x.Id == id;

            var item = Products.Find(predicate);

            if (item == null) {
                throw new NotFoundException("Item not found");
            }

            Products.Remove(item);

        }

        public List<Product> GetAll()
        {
            foreach (var product in Products)
            {
                Console.WriteLine(product);
            }

            return Products;
        }

        public Product GetById(int id)
        {
            Predicate<Product> predicate = x => x.Id == id;

            var item = Products.Find(predicate);

            if (item == null)
            {
                throw new NotFoundException("Item not found");
            }

            return item;
        }

        public List<Product> Search(Predicate<Product> predicate)
        {
            return Products.FindAll(predicate);
        }


        

    }
}
