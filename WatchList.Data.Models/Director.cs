using System.ComponentModel.DataAnnotations;
using static WatchList.Common.EntityValidationConstants.Director;

namespace WatchList.Data.Models
{
    public class Director
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(NameMaxLength)]
        public string Name { get; set; } = null!;

        public ICollection<Movie> Movies { get; set; }
            = new List<Movie>();
    }
}