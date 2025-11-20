using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.DAL.Models.Document
{
    public class DocumnetModel
    {
        public int DocumnetModelId { get; set; }
        public string DocumnetModelName { get;
            set; }
        public string DocumentUrl { get; set; }

        public string Remark { get; set; }

        public int UpdlodedBy {  get; set; }
        public DateTime UpdloadeddAt { get; set; }

        public int CompanyId { get; set; }


    }
}
