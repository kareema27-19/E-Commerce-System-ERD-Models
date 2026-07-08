using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_System_ERD___Models.Models
{
    public class Order
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int OrderId { get; set; }

        [Required]
        [ForeignKey("User")]
        public int UserId { get; set; } // copied
        public virtual User user { get; set; }

        [Required]
        public DateTime orderDate { get; set; } // system generated

        [Required]
        [Range(0, double.MaxValue)]
        [Column(TypeName = "decimal(10,2)")]
        public decimal totalAmount { get; set; } // calculated

        [Required]
        [MaxLength(30)]
        public string Status { get; set; } = "Pending";// defualt value

        [Required]
        [MaxLength(300)]
        public string ShippingAddress { get; set; } // user input

        [Required]
        [MaxLength(50)]
        public string PaymentMethod { get; set; } // from list

        // Relationship -  one Order has many OrderItems (bridge table)

        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
