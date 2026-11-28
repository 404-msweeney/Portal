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
    public class JobTitleModel
    {
        public int JTID { get; set; }
        public int DepID { get; set; }
        public string JTName { get; set; }
        public int Active { get; set; }
        public string EmpGroup { get; set; }
        public string UGroup { get; set; }
        public string HGroup { get; set; }
        public int SysApp { get; set; }
        public int OtherApp { get; set; }
        public int SGID { get; set; }
    }
}
