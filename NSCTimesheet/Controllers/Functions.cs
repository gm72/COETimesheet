using Microsoft.AspNet.SignalR;
using NSCToday.Hubs;
using NSCToday.Models;
using System;
using System.DirectoryServices;
using System.Text.RegularExpressions;
using System.Web;

namespace NSCTimesheet.App_Start
{
    public class Functions
    {
        private ApplicationDbContext db = new ApplicationDbContext();

        private static readonly Regex STRIP_HTML_REGEX = new Regex("<[^>]*>", RegexOptions.Compiled);

        public static string StripHTML(string HTML)
        {
            try
            {
                if (string.IsNullOrEmpty(HTML))
                    return string.Empty;

                HTML = STRIP_HTML_REGEX.Replace(HTML, string.Empty);
                HTML = HTML.Replace("&nbsp;", " ");
                return HTML.Replace("&#160;", string.Empty);
            }
            catch { throw; }
        }

        public static string StripTagsRegex(string source)
        {
            return Regex.Replace(source, "<.*?>", string.Empty);
        }

        public static string StripTagsCharArray(string source)
        {
            char[] array = new char[source.Length];
            int arrayIndex = 0;
            bool inside = false;

            for (int i = 0; i < source.Length; i++)
            {
                char let = source[i];
                if (let == '<')
                {
                    inside = true;
                    continue;
                }
                if (let == '>')
                {
                    inside = false;
                    continue;
                }
                if (!inside)
                {
                    array[arrayIndex] = let;
                    arrayIndex++;
                }
            }
            return new string(array, 0, arrayIndex);
        }

        public static string[] ADInfo(string id)
        {
            SearchResultCollection results = null;

            string vGroup = string.Empty;
            string vFirstName = string.Empty;
            string vLastName = string.Empty;
            string vEmail = string.Empty;
            string vDepartment = string.Empty;
            string vTelephone = string.Empty;
            string vFullName = string.Empty;
            string vHireDate = string.Empty;

            try
            {
                string path = "LDAP://ad-00.nsc.local:389/DC=NSC,DC=Local";
                DirectoryEntry entry = new DirectoryEntry(path);

                DirectorySearcher mySearcher = new DirectorySearcher(entry);

                mySearcher.Filter = "(&(anr=" + id + ")(objectClass=user))";

                results = mySearcher.FindAll();

                foreach (SearchResult searchResult in results)
                {
                    foreach (string propertyKey in
                        searchResult.Properties.PropertyNames)
                    {
                        ResultPropertyValueCollection valueCollection =
                            searchResult.Properties[propertyKey];

                        foreach (Object propertyValue in valueCollection)
                        {
                            switch (propertyKey)
                            {
                                case "description":
                                    vGroup = propertyValue.ToString();
                                    break;

                                case "givenname":
                                    vFirstName = propertyValue.ToString();
                                    break;

                                case "sn":
                                    vLastName = propertyValue.ToString();
                                    break;

                                case "mail":
                                    vEmail = propertyValue.ToString();
                                    break;

                                case "department":
                                    vDepartment = propertyValue.ToString();
                                    break;

                                case "telephonenumber":
                                    vTelephone = propertyValue.ToString();
                                    break;

                                case "name":
                                    vFullName = propertyValue.ToString();
                                    break;

                                case "hireDate":
                                    vHireDate = propertyValue.ToString();
                                    break;
                            }
                        }
                    }
                }
            }
            finally
            {
                if (null != results)
                {
                    results.Dispose();
                    results = null;
                }
            }

            return new string[8] { vGroup, vFirstName, vLastName, vEmail, vDepartment, vTelephone, vFullName, vHireDate };
        }

        public interface IUserIdProvider
        {
            string GetUserId(IRequest request);
        }

        public static void SendProgress(string progressMessage, int progressCount, int totalItems)
        {
            //IN ORDER TO INVOKE SIGNALR FUNCTIONALITY DIRECTLY FROM SERVER SIDE WE MUST USE THIS
            var hubContext = GlobalHost.ConnectionManager.GetHubContext<ProgressHub>();

            //CALCULATING PERCENTAGE BASED ON THE PARAMETERS SENT
            var percentage = (progressCount * 100) / totalItems;

            var username = HttpContext.Current.User.Identity.Name;
            //PUSHING DATA TO ALL CLIENTS
            //hubContext.Clients.All.AddProgress(progressMessage, percentage + "%");
            hubContext.Clients.User(username).AddProgress(progressMessage, percentage + "%");
        }

        //public static void SendProgress(string progressMessage, int progressCount, int totalItems, string connectionId)
        //{
        //    //IN ORDER TO INVOKE SIGNALR FUNCTIONALITY DIRECTLY FROM SERVER SIDE WE MUST USE THIS
        //    var hubContext = GlobalHost.ConnectionManager.GetHubContext<ProgressHub>();

        //    //CALCULATING PERCENTAGE BASED ON THE PARAMETERS SENT
        //    var percentage = (progressCount * 100) / totalItems;

        //    //PUSHING DATA TO ALL CLIENTS
        //    hubContext.Clients.All.AddProgress(progressMessage, percentage + "%");
        //}
    }
}