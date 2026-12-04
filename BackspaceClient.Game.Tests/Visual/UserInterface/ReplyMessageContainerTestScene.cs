using BackspaceClient.Game.Graphics.UserInterface.Containers;
using BackspaceClient.Game.Online.API.Response;
using BackspaceClient.Game.Tests.Visual.Templates;
using NUnit.Framework;

namespace BackspaceClient.Game.Tests.Visual.UserInterface;

public partial class ReplyMessageContainerTestScene : DataTestScene
{
    private ReplyMessageContainer replyMessageContainer;

    [SetUp]
    public void Setup()
    {
        Schedule(() =>
        {
            Clear();
            replyMessageContainer = new();
            Add(replyMessageContainer);
        });
    }

    [Test]
    public void ReplyManaging()
    {
        AddStep("Set reply", () =>
                replyMessageContainer.SetReplyTarget(new User { Username = RandomString(10) }, RandomString((int)Random.NextInt64(1, 300)), "abcdefg"));
    }
}

