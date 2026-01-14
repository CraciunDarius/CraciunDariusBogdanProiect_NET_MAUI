using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SQLite;
using SQLiteNetExtensions.Attributes;


namespace CraciunDariusBogdanProiect2.Models
{
    public class OrderItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [SQLiteNetExtensions.Attributes.ForeignKey(typeof(Order))]
        public int OrderId { get; set; }

        [ManyToOne]
        public Order Order { get; set; }

        [SQLiteNetExtensions.Attributes.ForeignKey(typeof(MenuItem))]
        public int MenuItemId { get; set; }

        [ManyToOne]
        public MenuItem MenuItem { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Cantitate cel putin 1")]
        public int Quantity { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Pret mai mare de 0")]
        public double Price { get; set; }


        [NotMapped]
        public double TotalPrice => Price * Quantity;
    }
}
