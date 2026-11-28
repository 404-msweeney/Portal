using Microsoft.AspNetCore.Components.Forms;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Azure.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Graph;
using BW_Web_Portal.Data.Models;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.Identity.Web;
using Microsoft.Identity.Web.UI;

namespace BW_Web_Portal.Data.AccessService
{

    public interface IMailService
    {
        Task SendEmailAsync(List<string> TJobTitles, List<string> TLocations, List<IBrowserFile>? mailFiles, string Subject, string HTMLBody, List<string> BCCList);
        
    }

    public class MailService : IMailService
    {
        
        private readonly IConfiguration _config;
        
        

        public MailService(IConfiguration configuration)
        {
            //_mailConfig = mailConfig;
            _config = configuration;
        }

        public async Task SendEmailAsync(List<string> TJobTitles, List<string> TLocations, List<IBrowserFile>? mailFiles, string Subject, string HTMLBody, List<string> BCCList)
        {
            var CcRec = new List<Recipient>();
            CcRec.Add(new Recipient
            {
                EmailAddress = new EmailAddress
                {
                    Address = "sweemic@bwdsb.on.ca"
                }
            });
            var BccRec = new List<Recipient>();
            MessageAttachmentsCollectionPage mailAttach = new MessageAttachmentsCollectionPage();
            //List<string> BCCList = new List<string>();

            //BCCList = await getGraphGroups(TLocations, TJobTitles);
            //BCCList = await getEmailList(TLocations, TJobTitles);
            string emailsTest = " MailsTo: ";

            foreach (string mail in BCCList)
            {
                emailsTest += mail;

                BccRec.Add(new Recipient
                {
                    EmailAddress = new EmailAddress
                    {
                        Address = mail
                    }
                });
            }

            foreach (var f in mailFiles)
            {
                MemoryStream ms = new MemoryStream();
                await f.OpenReadStream(80000000).CopyToAsync(ms);
                var binA = ms.ToArray();
                string fName = f.Name;
                string fType = f.ContentType;
                long fSize = f.Size;

                mailAttach.Add(new FileAttachment
                {
                    ODataType = "#microsoft.graph.fileAttachment",
                    ContentBytes = binA,
                    ContentType = fType,
                    ContentId = fName+fSize,
                    Name = fName
                });
            }

            // DEV EXPERIENCE: Loading the secrets from the secrets.json file. 
            // To run this project, ensure you have this file. Please see the reference blog post for instructions: https://zimmergren.net/sending-e-mails-using-microsoft-graph-using-dotnet
            /*var config = new ConfigurationBuilder()
                 .SetBasePath(AppDomain.CurrentDomain.BaseDirectory)
                 .AddUserSecrets<Program>()
                 .Build();*/

            //
            // NUGET: Azure.Identity
            //

            // Define your credentials based on the created app and user details.
            // Specify the options. In most cases we're running the Azure Public Cloud.
            var credentials = new ClientSecretCredential(
                _config["AzureAD:TenantId"],
                _config["AzureAD:ClientId"],
                _config["AzureAD:ClientSecret"],
                new TokenCredentialOptions { AuthorityHost = AzureAuthorityHosts.AzurePublicCloud });

            // 
            // NUGET: Microsoft.Graph
            //

            // Define our new Microsoft Graph client.
            // Use the credentials we specified above.
            GraphServiceClient GSC = new GraphServiceClient(credentials);

            // Define something for the message. 
            // I'm getting the HTML e-mail template and replacing a few entries, for demonstration purposes. 
            // Real-world implementations of this would use a more robust templating experience, with more options.

            var subject = Subject;
            var body = "<div>" + HTMLBody.Replace("\r\n", "<br />").Replace("\n", "<br />") + "</div>";
            User myMail = await GSC.Users[_config["GraphMail:UserObjectId"]].Request().GetAsync();

            // Define a simple e-mail message.
            var message = new Message
            {
                Subject = subject,
                Body = new ItemBody
                {
                    ContentType = BodyType.Html,
                    Content = body
                },
                From = new Recipient { EmailAddress = new EmailAddress { Address = myMail.Mail } }
                ,
                BccRecipients = BccRec,
                Attachments = mailAttach
            };

            // Send mail as the given user. 
            try
            {
                GSC
                .Users[_config["GraphMail:UserObjectId"]]
                .SendMail(message, true)
                .Request()
                .PostAsync().Wait();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }
            
        }
    }
}
