using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data;
using System.Text;

namespace SampleCrud
{
    public class Products
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(300)]
        public string Name { get; set; }
        //[Column("Price")]
        public decimal Price { get; set; }
        //[Column("Stock")]
        public int Stock { get; set; } 
    }

    public class ProdWrapper
    {
       public IEnumerable<Products> Data { get; set; } = new List<Products>();
    }
}
