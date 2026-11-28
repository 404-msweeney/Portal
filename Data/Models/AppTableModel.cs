using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BW_Web_Portal.Data.Models
{
    public class AppTableModel
    {
        public int ATID { get; set; }
        public string DName { get; set; }
        public string UserType { get; set; }
        public string UserRole { get; set; }
        public string UserLocation { get; set; }
        public string UserOwner { get; set; }

    }
}
