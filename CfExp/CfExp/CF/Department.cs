using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CfExp.CF
{
    [Table("Department")]
    public class Department
    {
        [Key, DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required, StringLength(250)]
        public string Title { get; set; }
        public int CourseCount { get; set; }

        public virtual ICollection<Student> Students { get; set; }
    }
}
