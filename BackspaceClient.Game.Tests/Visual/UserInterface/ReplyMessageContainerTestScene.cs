using System;
using BackspaceClient.Game.Graphics.UserInterface.Containers;
using BackspaceClient.Game.Online.API.Response;
using BackspaceClient.Game.Tests.Visual.Templates;
using NUnit.Framework;

namespace BackspaceClient.Game.Tests.Visual.UserInterface;

public partial class ReplyMessageContainerTestScene : BackspaceClientTestScene
{
    private ReplyMessageContainer replyMessageContainer;
    private Random random = new();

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
                replyMessageContainer.SetReplyTarget(new User { Username = DataGenerator.RandomString(10) }, DataGenerator.RandomString((int)random.NextInt64(1, 300)), "abcdefg"));
    }
}

