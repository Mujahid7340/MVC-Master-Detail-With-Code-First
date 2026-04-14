using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace Mujahid_1288996.Models.ViewModel
{
    public class PanjabiInputModel
    {
        public int PanjabiId { get; set; }
        [Required, StringLength(50)]
        public string Name { get; set; }
        [Required, Column(TypeName = "date"), Display(Name = "Manufacture Date"), DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime ManufactureDate { get; set; }
        public bool InStock { get; set; }
        public HttpPostedFileBase Picture { get; set; }
        //fk
        [ForeignKey("PanjabiModel")]
        public int PanjabiModelId { get; set; }
        [ForeignKey("Brand")]
        public int BrandId { get; set; }

        public List<Stock> Stocks { get; set; } = new List<Stock>();
    }
}