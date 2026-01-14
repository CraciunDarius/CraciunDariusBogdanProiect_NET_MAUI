using SQLite;
using SQLiteNetExtensions.Attributes;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;


namespace CraciunDariusBogdanProiect2.Models
{
    public class Restaurant
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Address { get; set; }

        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<MenuItem> MenuItems { get; set; } = new List<MenuItem>();

        [OneToMany(CascadeOperations = CascadeOperation.All)]
        public List<Order> Orders { get; set; } = new List<Order>();
    }
}
