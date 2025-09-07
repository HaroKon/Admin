using Microsoft.AspNetCore.SignalR;

namespace Admin.Hubs
{
    public class CallingHub : Hub
    {
        public async Task SendVote(int candidateId)
        {
            await Clients.All.SendAsync("ReceiveVoteUpdate", candidateId);
        }

        public async Task SendGenericUpdate(string message)
        {
            await Clients.All.SendAsync("ReceiveVoteUpdate", message);
        }
    }
}
