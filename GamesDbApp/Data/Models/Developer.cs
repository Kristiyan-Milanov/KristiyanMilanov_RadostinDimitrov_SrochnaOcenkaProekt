using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesDbApp.Data.Models
{
    public class Developer
    {
        [Key]
        public int DeveloperId { get; set; }

        [Required]
        [StringLength(100)]
        public string CompanyName { get; set; }

        [Required]
        [StringLength(50)]
        public string Country { get; set; }

        [Required]
        public int YearFounded { get; set; }

        [Required]
        [StringLength(100)]
        public string Website { get; set; }

        [Required]
        [StringLength(50)]
        public string CEO { get; set; }

    }
}
