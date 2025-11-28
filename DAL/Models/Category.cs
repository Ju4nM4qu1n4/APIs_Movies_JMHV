using System.ComponentModel.DataAnnotations;

namespace APIs_Movies_JMHV.DAL.Models
{
    public class Category : AuditBase
    {
        [Required] // este decorator indica que el campo es obligatorio (no acepta nulls)
        public string Name { get; set; }
    }
}
