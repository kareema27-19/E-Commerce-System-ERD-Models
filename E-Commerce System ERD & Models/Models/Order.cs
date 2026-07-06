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
        public int orderId { get; set; }// copied

        [ForeignKey("user")]
        public int userId { get; set ; }// copied

        [Required]
        public DateTime orderDate { get; set;}// system generated

        [Required]
        [Range(0,99999)]
        public decimal totalAmount { get; set;}// calculated

        [Required]
        [MaxLength(30)]
        public bool status { get; set; }// defualt value

        [Required]
        [MaxLength(300)]
        public string shippingAddress { get; set; }// user input

        [Required]
        [MaxLength(50)]
        public string paymentMethod { get; set; }// from list






    }
}
