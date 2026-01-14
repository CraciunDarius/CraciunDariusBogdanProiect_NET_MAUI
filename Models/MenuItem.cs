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
    public class MenuItem
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Range(0.01, double.MaxValue, ErrorMessage = "Pretul trebuie sa fie mai mare de 0")]
        public double Price { get; set; }

        [SQLiteNetExtensions.Attributes.ForeignKey(typeof(Restaurant))]
        public int RestaurantId { get; set; }

        [ManyToOne]
        public Restaurant Restaurant { get; set; }

        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
