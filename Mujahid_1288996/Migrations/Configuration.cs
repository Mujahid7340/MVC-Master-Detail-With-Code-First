namespace Mujahid_1288996.Migrations
{
    using Mujahid_1288996.Models;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<Mujahid_1288996.Models.ApplicationDbContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(Mujahid_1288996.Models.ApplicationDbContext db)
        {
            db.Brands.AddRange(new Brand[]
             {
                new Brand{BrandName="Illiyeen"},
                new Brand{BrandName="Dorji Bari"}
             });
            db.PanjabiModels.AddRange(new PanjabiModel[]
            {
                new PanjabiModel{ModelName="Straight Cut Panjabi"},
                new PanjabiModel{ModelName="Slim Fit Panjabi"}
            });
            db.SaveChanges();
            Panjabi s = new Panjabi
            {
                Name = "Illiyeen",
                PanjabiModelId = 1,
                BrandId = 1,
                ManufactureDate = new DateTime(2024, 1, 1),
                InStock = true,
                Picture = "1.jpg"
            };
            s.Stocks.Add(new Stock { Size = Size.S, Quantity = 10, Price = 2000 });
            s.Stocks.Add(new Stock { Size = Size.M, Quantity = 10, Price = 1950 });
            db.Panjabis.Add(s);
            db.SaveChanges();
        }
    }
}
