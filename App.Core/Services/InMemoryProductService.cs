using App.Core.Contracts;
using App.Core.Models;
using App.Core.Utilities;
using System;
using System.Collections.Generic;
using System.Text;


namespace App.Core.Services
{
    public class InMemoryProductService : IProductService   
    {
        private List<Product> products;

        public InMemoryProductService() {
        
            products = new List<Product>();
            GenerateFakeProducts();
        
        
        }

        public Product Add(Product product)
        {
            if (product != null)
            {
                product.Id = GenerateId();
                products.Add(product);
            }

            return product;
        }

        public bool Update(Product product)
        {
            if (product != null)
            {
                Product? existing = products.Find(p => p.Id == product.Id);
                if (existing == null) return false;

                existing.Name = product.Name;
                existing.Category = product.Category;
                existing.Price = product.Price;
                existing.Status = product.Status;
                existing.Stock = product.Stock;

                return true;
            }

            return false;
        }

        //public bool Delete(string id)
        //{ 
        //     Product prodTobeDeleted = GetById(id);
        //    products.Remove(prodTobeDeleted);
        //    return true;
        //}

        public bool Delete(string id)
        {
            Product prodToBeDeleted = GetById(id);

            if (prodToBeDeleted != null)
            {
                products.Remove(prodToBeDeleted);
                return true;
            }

            return false;  // Product not found
        }
        public Product GetById(string id)
        {
            Product? prod = products.Find(p => p.Id == id);
            return prod;
        }

        public List<Product> GetAll()
            {
            return products.OrderBy(p => p.Name).ToList();
        }

        public List<Product> Search(string text, ProductCategoryEnum? category, ProductStatusEnum? status)
        {
            List<Product> _filtered = products.ToList();
            
           _filtered = _filtered.Where(products => products.Name.Contains(text)).ToList();

            if(category is not null)
            {
                _filtered = _filtered.Where(p => p.Category == category).ToList();

            }

            if (status is not null)
            {
                _filtered = _filtered.Where(p => p.Status == status).ToList();

            }
            return _filtered;
        }
           
        

        public void GenerateFakeProducts()
        {
            products.Clear();
            products.Add(new Product
            {
                Id = GenerateId(),
                Name = "Laptop",
                Category = ProductCategoryEnum.Electronics,
                Price = 150000.00m,
                Stock = 10,
                Status = ProductStatusEnum.Active
            });
            products.Add(new Product
            {
                Id = GenerateId(),
                Name = "Jacket",
                Category = ProductCategoryEnum.Clothing,
                Price = 4500.00m,
                Stock = 10,
                Status = ProductStatusEnum.Active
            });
        }

        private string GenerateId()
        {
            // e.g., P-1A2B3C
            return "P-" + Guid.NewGuid().ToString("N").Substring(0, 6);
        }
    }

}
