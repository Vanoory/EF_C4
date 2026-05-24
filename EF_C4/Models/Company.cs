using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EF_C4.Models
{
    public class Company
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        public ICollection<Employee>? Employees { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {Name}";
        }
    }
}
