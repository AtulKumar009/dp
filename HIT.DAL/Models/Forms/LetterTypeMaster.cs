using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Forms
{
    public class LetterTypeMaster
    {
        [Key]
        public int LetterTypeId { get; set; }

        [Required]
        [MaxLength(100)]
        public string LetterType { get; set; }

        public string? Description { get; set; }
        public int CompanyId { get; set; }
    }
}
