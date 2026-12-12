using BackspaceClient.Game.Online.API.Response;

namespace BackspaceClient.Game.Models;

public class DmPeer
{
    public User User { get; set; }
    public string DmChannelId { get; set; }
}
