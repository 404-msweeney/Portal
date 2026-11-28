using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace BW_Web_Portal.Data.Models
{
    public class AppLinkModel
    {
        public int ALID { get; set; }
        public int TableID { get; set; }
        [Required]
        [MaxLength(40)]
        public string DName { get; set; }
        [Required]
        public string Url { get; set; }
        public byte[] img { get; set; }
        public int ListI { get; set; }
        public string Pinned { get; set; }
        public string sTime { get; set; }
        public string eTime { get; set; }

    }
}
