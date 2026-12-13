using System.Collections.Generic;
using BackspaceClient.Game.Online.API.Response;
using JetBrains.Annotations;
using osu.Framework.IO.Network;

namespace BackspaceClient.Game.Online.API.Request;

public class GetMessagesRequest(string dm_channel_id, int limit = 50) : InstanceAPIRequest<List<DmChatMessageResponse>>
{
    protected override string Target => $"dm/{dm_channel_id}/messages";

    /// <summary>
    /// DM message ID
    /// </summary>
    [CanBeNull] public string Before;
    /// <summary>
    /// DM message ID
    /// </summary>
    [CanBeNull] public string After;

    protected override WebRequest CreateWebRequest()
    {
        var req = base.CreateWebRequest();

        req.AddParameter("limit", limit.ToString());

        if (!string.IsNullOrEmpty(Before))
            req.AddParameter("before", Before);
        if (!string.IsNullOrEmpty(After))
            req.AddParameter("before", After);

        return req;
    }
}
