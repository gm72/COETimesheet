using Microsoft.AspNet.SignalR;
using System;

namespace NSCToday.Hubs
{
    public class LiveHelpHub : Hub
    {
        public void SendMessage(string username, string message)
        {
            Clients.All.showMessage(username, message);
            //Groups.Add(Context.ConnectionId, "Staff");
            //Clients.Group("Staff").showMessage(username, "This is a message for the Staff Group");
            Clients.Caller.showMessage("Announcement Digest System", "You message was sent at " + DateTime.Now.ToString("h:mm tt"));
            //Clients.Others.showMessage("Other Users", "Test");
        }
    }
}