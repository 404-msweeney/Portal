using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace BW_Web_Portal.Data.Models
{
    public class BAttachment
    {
        public int FileID { get; set; }
        public int BullID { get; set; }
        public string FileName { get; set; }
        public byte[] FileContent { get; set; }
        public string FileType { get; set; }
        public long FileSize { get; set; }

        /* Created when a user uploads a file */
        public BAttachment(int id, string name, string contentType, long size, byte[] content)
        {
            BullID = id;
            FileName = CleanInput(name);
            FileType = contentType;
            FileSize = size;
            FileContent = content;
        }

        /* Created when file is loaded from DB when file link is clicked */
        public BAttachment() { }

        public BAttachment(DataRow row)
        {
            BullID = Convert.ToInt32(row["BAT_BUL_ID"]);
            FileID = Convert.ToInt32(row["BAT_ID"]);
            FileName = row["BAT_Filename"].ToString();
            FileSize = Convert.ToInt64(row["BAT_Size"]);
            FileType = row["BAT_Type"].ToString();
            FileContent = (byte[])(row["BAT_FileBinary"]);
        }

        static string CleanInput(string strIn)
        {
            // Replace invalid characters with empty strings.
            try
            {
                return Regex.Replace(strIn, @"[^\w\.@-]", "",
                                     RegexOptions.None, TimeSpan.FromSeconds(1.5));
            }
            // If we timeout when replacing invalid characters,
            // we should return Empty.
            catch (RegexMatchTimeoutException)
            {
                return String.Empty;
            }
        }
    }
}
