using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebApplication3.Models
{
    [Table("student")]
    public class Student
    {
        [Key]
        [Column("student_id")]
        public int StudentId { get; set; }

        [Required]
        [Column("name")]
        public string StudentName { get; set; }

        [Column("age")]
        public int Age { get; set; }

        // keep your existing property name (Branch) but map it to the DB column "city"
        [Column("city")]
        public string Branch { get; set; }
    }
}