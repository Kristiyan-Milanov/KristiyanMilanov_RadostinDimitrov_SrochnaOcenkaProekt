using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamesDbApp.Data.Models
{
    public class Genre
    {
        [Key]
        public int GenreId { get; set; }

        [Required]
        [StringLength(30)]
        public string GenreName { get; set; }

        [Required]
        [StringLength(200)]
        public string Description { get; set; }

        [Required]
        [StringLength(20)]
        public string OriginCountry { get; set; }

        [Required]
        public int YearCreated { get; set; }

        [Required]
        [StringLength(50)]
        public string PopularPlatform { get; set; }

    }
}
