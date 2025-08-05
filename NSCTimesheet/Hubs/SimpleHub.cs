using Microsoft.AspNet.SignalR;

namespace NSCToday.Views.Home
{
    public class SimpleHub : Hub
    {
        public void Hello()
        {
            Clients.All.introduce("Welcome to the Announcement Digest!");
        }
    }
}