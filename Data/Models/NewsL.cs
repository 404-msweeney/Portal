using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BW_Web_Portal.Data.Models
{
    public class NewsL
    {
        public int NewsID { get; set; }
        public int NSID { get; set; }
        public string NewsSubject { get; set; }
        public string? NewsBody { get; set; }
        public string NewsStatus { get; set; }
        public DateTime NewsCreation {  get; set; }
        public string? NewsURL { get; set; }
        public bool NewsPreview { get; set; }
    }
}
