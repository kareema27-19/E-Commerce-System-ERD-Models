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
        [MaxLength(50)]
        public string productName { get; set; }// system generated

        [MaxLength(1000)]
        public  string description { get; set; }// system generated

        [Required]
        [Range(0,99999)]
        public decimal price { get; set; }// system generated

        [Required]
        public int stockQuatity { get; set; }// system generated

        [MaxLength(300)]
        public string imagUrl { get; set; }// system generated

        [ForeignKey("category")]
        public int categoryId { get; set; }//copied

        [Required]
        public DateTime createdAt { get; set; }// system generated

        public bool isAvailable { get; set; }// defualt value


    }
}
