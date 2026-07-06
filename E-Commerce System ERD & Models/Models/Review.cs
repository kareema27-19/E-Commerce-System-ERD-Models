using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce_System_ERD___Models.Models
{
    public class Review
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int reviewId { get; set; }// system generated

        [ForeignKey("user")]
        public int userId { get; set; }// copied

        [ForeignKey("product")]
        public int productId { get; set; }// copied

        [Required]
        [Range(1,5)]
        public string rating { get; set; }// from list

        [Required]
        public DateTime reviewDate { get; set; }// user input









    }
}
