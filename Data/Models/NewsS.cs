using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BW_Web_Portal.Data.Models
{
    public class NewsS
    {
        public int SectionID { get; set; }
        public string SectionName { get; set; }
        public string SectionRoles { get; set; }
        public string SectionStatus { get; set; }
        public byte[] SectionImg { get; set; }
    }
}
