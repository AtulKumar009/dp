using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HIT.Common.DTOs.Document
{
    public class DocumentRequest
    {
       
        public string DocumnetModelName
        {
            get;
            set;
        }
      

        public string Remark { get; set; }
        public IFormFile File { get; set; }



    }
}
