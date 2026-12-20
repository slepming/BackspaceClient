using System.Threading.Tasks;
using BackspaceClient.Game.Graphics.UserInterface.Containers;
using BackspaceClient.Game.Online.API.Response;
using BackspaceClient.Game.Tests.Visual.Templates;
using NUnit.Framework;
using osu.Framework.Graphics;

namespace BackspaceClient.Game.Tests.Visual.UserInterface;

public partial class ChatContainerTestScene : BackspaceClientTestScene
{
    private ChatContainer chat;

    private string templateMessageId;

    [SetUp]
    public void Setup()
    {
        Schedule(() =>
        {
            Clear();
            templateMessageId = DataGenerator.RandomString(15);
            Add(chat = new(null)
            {
                RelativeSizeAxes = Axes.Both,
                DmChannelId = "osu best game in the all world",
            });

            chat.ChatPartner.Value = DataGenerator.CreateUser();
            chat.ToggleVisibility();
        });
    }

    [Test]
    public void ChatManipulations()
    {
        AddRepeatStep("Add message", () => chat.AddOrUpdateMessage(DataGenerator.CreateMessage(large: false)), 5);

        AddStep("Add markdown message", () =>
        {
            var mes = DataGenerator.CreateMessage();
            mes.Content = "# Hello\n ## Привет \n Why i'm freak: \n - Cuz I Have github account\n - I haven't work";
            chat.AddOrUpdateMessage(mes);
        });

        AddStep("Chat initialised scrolling", () =>
        {
            Task.Run(() =>
                {
                    for (int i = 0; i < 300; ++i)
                    {
                        Schedule(() => chat.AddOrUpdateMessage(DataGenerator.CreateMessage(large: false), true));
                    }
                }
            );
        });

        AddWaitStep("Waiting", 5);

        AddRepeatStep("Bottom near scrolling", () => chat.AddOrUpdateMessage(DataGenerator.CreateMessage()), 10);
    }

    [Test]
    public void EditMessages()
    {
        AddRepeatStep("Change/add template message", () =>
        {
            var templateMessage = DataGenerator.CreateMessage(true);
            templateMessage.Id = templateMessageId;
            chat.AddOrUpdateMessage(templateMessage);
        }, 5);
    }

    [Test]
    public void Consecutive()
    {
        AddRepeatStep("Add Consecutive Message", () => chat.AddOrUpdateMessage(messageWithSameUserId()), 3);

        AddRepeatStep("Add message", () =>
        {
            chat.AddOrUpdateMessage(DataGenerator.CreateMessage());
        }, 2);
        AddRepeatStep("Add Consecutive Message", () => chat.AddOrUpdateMessage(messageWithSameUserId()), 3);
    }

    [Test]
    public void DeleteMessage()
    {
        AddStep("Add message", () =>
        {
            var templateMessage = messageWithSameUserId();
            templateMessage.Id = templateMessageId;
            chat.AddOrUpdateMessage(templateMessage);
        });
        AddStep("Add consecutive message", () => chat.AddOrUpdateMessage(messageWithSameUserId()));
        AddStep("Delete message", () =>
        {
            chat.RemoveMessage(templateMessageId);
        });
        AddStep("Add message", () =>
        {
            var templateMessage = DataGenerator.CreateMessage(true);
            templateMessageId = DataGenerator.RandomString(15);
            templateMessage.Id = templateMessageId;
            chat.AddOrUpdateMessage(templateMessage);
        });
        AddStep("Silent delete message", () =>
        {
            chat.RemoveMessage(templateMessageId, true);
        });
    }

    [Test]
    public void ReplyMessage()
    {
        AddStep("Add message", () =>
        {
            var templateMessage = DataGenerator.CreateMessage();
            templateMessage.Id = templateMessageId;
            chat.AddOrUpdateMessage(templateMessage);
        });

        AddStep("Reply message", () =>
        {
            var templateMessage = DataGenerator.CreateMessage();
            templateMessage.ReplyToId = templateMessageId;
            chat.AddOrUpdateMessage(templateMessage);
        });
    }

    private DmChatMessageResponse messageWithSameUserId()
    {
        var templateMessage = DataGenerator.CreateMessage();
        templateMessage.User.Id = templateMessageId;

        templateMessage.Content = DataGenerator.RandomString(10);
        return templateMessage;
    }
}
