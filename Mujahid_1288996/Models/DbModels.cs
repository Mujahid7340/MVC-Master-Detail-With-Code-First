using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Mujahid_1288996.Models
{
    public enum Size { S =38, M, L, XL, XXL}
    public class PanjabiModel
    {
        public int PanjabiModelId { get; set; }
        [Required, StringLength(50), Display(Name = "Model Name")]
        public string ModelName { get; set; }
        //nev
        public virtual ICollection<Panjabi> Panjabi { get; set; } = new List<Panjabi>();
    }
    public class Brand
    {
        public int BrandId { get; set; }
        [Required, StringLength(50), Display(Name = "Brand Name")]
        public string BrandName { get; set; }
        public virtual ICollection<Panjabi> Panjabi { get; set; } = new List<Panjabi>();
    }
    public class Panjabi
    {
        public int PanjabiId { get; set; }
        [Required, StringLength(50)]
        public string Name { get; set; }
        [Required, Column(TypeName = "date"), Display(Name = "Manufacture Date"), DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime ManufactureDate { get; set; }
        public bool InStock { get; set; }
        public string Picture { get; set; }
        //fk
        [ForeignKey("PanjabiModel")]
        public int PanjabiModelId { get; set; }
        [ForeignKey("Brand")]
        public int BrandId { get; set; }
        //nev
        public virtual PanjabiModel PanjabiModel { get; set; }
        public virtual Brand Brand { get; set; }
        public virtual ICollection<Stock> Stocks { get; set; } = new List<Stock>();
    }
    public class Stock
    {
        public int StockId { get; set; }
        public Size Size { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        [Required, ForeignKey("Panjabi")]
        public int PanjabiId { get; set; }
        public virtual Panjabi Panjabi { get; set; }
    }
   
}