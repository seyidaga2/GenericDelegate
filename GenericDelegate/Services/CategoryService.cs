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
    internal class CategoryService : IBaseService<Category>
    {
        public List<Category> Categories = new();

        public void Delete(int id)
        {
            Predicate<Category> predicate = x => x.Id == id;

            var item = Categories.Find(predicate);
            if (item == null) 
            {
                throw new NotFoundException("Item not found");
            }

            Categories.Remove(item);
        }

        public List<Category> GetAll()
        {
            foreach (var category in Categories)
            {
                Console.WriteLine(category);
            }

            return Categories;
        }

        public Category GetById(int id)
        {
            Predicate<Category> predicate = x => x.Id == id;
            var item = Categories.Find(predicate);

            if (item == null)
                throw new NotFoundException("Category not found");

            return item;
        }

        public List<Category> Search(Predicate<Category> predicate)
        {
            return Categories.FindAll(predicate);   
        }


        

    }
}
