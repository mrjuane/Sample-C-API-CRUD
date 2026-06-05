using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Text;
using System.Text.Json;

namespace SampleCrud
{
    public class ProductRepo
    {
        private readonly string _dbName;

        private List<Products> _products = new List<Products>();

        public ProductRepo(string dbName)
        {
            _dbName = dbName;
            loadProducts();
        }

        //load all products from the db file and save it to the _products list
        private void loadProducts()
        {
            if (!File.Exists(_dbName))
            {
                throw new FileNotFoundException("the DB file not exists");
            }
            var entityProps = new JsonSerializerOptions {
                PropertyNameCaseInsensitive = true
            };
        
            var dataFromFile = File.ReadAllText(_dbName);

            var doc = JsonDocument.Parse(dataFromFile);

            var root = doc.RootElement;

            var data = root.GetProperty("products").GetRawText();

            this._products = JsonSerializer.Deserialize<List<Products>>(data, entityProps) ?? new List<Products>();
          
        }

        //get all products from the db file and return as list of products
        public List<Products> GetProducts()
        {
            return this._products;
        }

        //save allproducts to the db file and return true if success or false if failed
        private bool saveProducts()
        {
            try
            {

                if (!File.Exists(_dbName))
                {
                    File.Create(_dbName).Close();
                }
                var root = new { products = this._products.ToArray() };
                File.WriteAllText(_dbName, JsonSerializer.Serialize(root));

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        //save new product to the BD file and return the new product ID if success or -1 if failed
        public int addProduct(Products entity)
        {
            var newId = this._products.MaxBy(i => i.Id)?.Id + 1 ?? 1;
            entity.Id = newId;

            this._products.Add(entity);

            if (saveProducts())
            {
                return entity.Id;
            }
            else
            {
                return -1;
            }
        }
        //update product in the BD file and return the updated product ID if success or -1 if failed
        public int updateProduct(Products entity)
        {
            try
            {

                var prod = this._products.FirstOrDefault(i => i.Id == entity.Id);
                if (prod is null)
                {
                    throw new Exception("product not found");
                }

                prod.Name = entity.Name;
                prod.Stock = entity.Stock;
                prod.Price = entity.Price;

                if (saveProducts())
                {
                    return prod.Id;
                }
                else
                {
                    return -1;

                }

            }
            catch (Exception ex)
            {
                return -1;
            }
        }
        //delete product from the BD file and return true if success or false if failed
        public bool deleteProduct(int entityId)
        {
            try
            {

                var prod = this._products.FirstOrDefault(i=>i.Id == entityId);
                if(prod is null)
                {
                    throw new Exception("product not found");
                }
                
                this._products.Remove(prod);
                if (saveProducts())
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }
        //get product by id from the BD file and return the product if found or new product if not found
        public Products getProductById(int entityId)
        => this._products.FirstOrDefault(i => i.Id == entityId) ?? new Products();

    }
}
