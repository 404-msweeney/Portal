using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BW_Web_Portal.Data.Models
{
    public class BCreatorModel
    {
        public int BCID { get; set; }
        public string EID { get; set; }
        public string EName { get; set; }
        public string TargetJ { get; set; }
        public string TargetL { get; set; }
    }
}
