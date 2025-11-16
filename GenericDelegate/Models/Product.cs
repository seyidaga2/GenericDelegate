using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GenericDelegate.Models
{
    internal class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public float Weight { get; set; }
        public DateTime CreatedAt { get; set; }
        public float Price { get; set; }
        public string Description { get; set; }
        public string Color { get; set; }


        public override string ToString()
        {
            return $"Id: {Id}, Name: {Name}, Color: {Color}, Weight: {Weight}, Price: {Price}, Description: {Description}, Created At: {CreatedAt}";
        }
    }
}
