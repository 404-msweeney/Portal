using System.Data;
using System.Text.RegularExpressions;

namespace BW_Web_Portal.Data.Models
{
    public class JobModel
    {
        private string _JobFName;


        public int JobID { get; set; }
        public int JobRefNum { get; set; }
        public string JobClass { get; set; }
        public string JobTitle { get; set; }
        public string JobLocation { get; set; }
        public string JobType { get; set; }
        public string JobClosingDate { get; set; }
        public string JobFName 
        {
            get { return _JobFName; }
            set { _JobFName = CleanInput(value); }        
        }
        public byte[] JobFileContent { get; set; }
        public string FileType { get; set; }
        public int FileSize { get; set; }

        /*public JobModel(int jobID, string jobClass, string jobTitle, string jobLocation, string jobType, string jobClosingDate, string jobFName, byte[] jobFileContent, string fileType, int fileSize)
        {
            JobID = jobID;
            JobClass = jobClass;
            JobTitle = jobTitle;
            JobLocation = jobLocation;
            JobType = jobType;
            JobClosingDate = jobClosingDate;
            JobFName = CleanInput(jobFName);
            JobFileContent = jobFileContent;
            FileType = fileType;
            FileSize = fileSize;
        }*/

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
