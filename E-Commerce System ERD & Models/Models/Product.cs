using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_System_ERD___Models.Models
{
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int productId { get; set; }// system generated

        [Required]
        [MaxLength(150)]
        public string productName { get; set; }// system generated

        [MaxLength(1000)]
        public  string description { get; set; }// system generated

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        [Range(0.01, double.MaxValue)]
        public double price { get; set; }// system generated

        [Required]
        [Range(0, int.MaxValue)]
        public int stockQuatity { get; set; }// system generated

        [MaxLength(300)]
        public string imagUrl { get; set; }// system generated

        [ForeignKey("category")]
        [Required]
        public int categoryId { get; set; }//copied
        public Category category { get; set; }


        [Required]
        public DateTime createdAt { get; set; }// system generated

        public bool isAvailable { get; set; } = true;// defualt value

        // Relationship — one Product has many Reviews

        public List<Review> Reviews { get; set; } = new List<Review>();

        // Relationship — one Product appears in many OrderItems (bridge table)

        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
