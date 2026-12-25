using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BackspaceClient.Game.Extensions;
using BackspaceClient.Game.Input.Bindings;
using BackspaceClient.Game.Online.API;
using BackspaceClient.Game.Online.API.Request;
using BackspaceClient.Game.Online.API.Response;
using Newtonsoft.Json;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Rendering;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.UserInterface;
using osu.Framework.Input.Bindings;
using osu.Framework.Input.Events;
using osu.Framework.Logging;
using osu.Framework.Testing;
using osuTK;

namespace BackspaceClient.Game.Graphics.UserInterface.Containers;

public partial class ChatContainer : OverlayContainer, IKeyBindingHandler<GlobalActions>
{
    private static readonly Colour4 surface_chat = Colour4.FromHex("#09090B");
    private static readonly Colour4 input_divider_colour = Colour4.FromHex("#18181B");

    private readonly Dictionary<string, MessageView> messagesById = new();

    private bool scrollToEndPending = false;

    public Bindable<User> ChatPartner { get; } = new();

    public string DmChannelId
    {
        get => dmChannelId.Value;
        set => dmChannelId.Value = value;
    }

    private Bindable<string> dmChannelId { get; } = new();

    public APIProvider Provider;

    public readonly InstanceObserver InstanceObserver;

    private Box backgroundBox;

    private BackspaceClientTextBox messageTextBox;
    private BasicButton fileSelectorButton;

    private ReplyMessageContainer replyMessageContainer;
    private ChatHeaderBarOverlay barOverlay;
    private ChatScrollContainer scrollContainer;
    private FillFlowContainer messagesFlow, userMessageAttachments;
    private Container textBoxContainer;

    [Resolved]
    private IRenderer renderer { get; set; }

    [Resolved(canBeNull: true)]
    private UserProfileOverlay userProfileOverlay { get; set; }

    protected override bool BlockPositionalInput => false;

    public ChatContainer(InstanceObserver observer)
    {
        RelativeSizeAxes = Axes.Both;
        InstanceObserver = observer;
    }

    [BackgroundDependencyLoader]
    private void load()
    {
        InternalChildren =
        [
            backgroundBox = new Box
            {
                RelativeSizeAxes = Axes.Both,
                Colour = surface_chat,
            },
            new GridContainer
            {
                RelativeSizeAxes = Axes.Both,
                RowDimensions =
                [
                    new Dimension(GridSizeMode.Distributed),
                    new Dimension(GridSizeMode.AutoSize)
                ],
                Content = new[]
                {
                    new Drawable[]
                    {

                        scrollContainer = new ChatScrollContainer
                        {
                            RelativeSizeAxes = Axes.Both,
                            ScrollbarOverlapsContent = false,
                            Padding = new MarginPadding { Horizontal = 24 },
                            Child = messagesFlow = new FillFlowContainer
                            {
                                RelativeSizeAxes = Axes.X,
                                //Width = .8f,
                                AutoSizeAxes = Axes.Y,
                                Direction = FillDirection.Vertical,
                                Padding = new MarginPadding { Vertical = 20 },
                                Spacing = new Vector2(0, 10),
                            },
                        }
                    },
                    [
                        textBoxContainer = new Container
                        {
                            RelativeSizeAxes = Axes.X,
                            AutoSizeAxes = Axes.Y,
                            AutoSizeDuration = 120f,
                            AutoSizeEasing = Easing.OutQuad,
                            Padding = new MarginPadding { Horizontal = 20, Bottom = 20, Top = 5 },
                            Alpha = 0f,
                            Children =
                            [
                                new FillFlowContainer
                                {
                                    AutoSizeAxes = Axes.Y,
                                    RelativeSizeAxes = Axes.X,
                                    Direction = FillDirection.Vertical,
                                    Children =
                                    [
                                        replyMessageContainer = new(),
                                        userMessageAttachments = new FillFlowContainer
                                        {
                                            AutoSizeAxes = Axes.Y,
                                            RelativeSizeAxes = Axes.X,
                                            Direction = FillDirection.Full,
                                            Margin = new() { Bottom = 10, Top = 5 }
                                        },
                                        messageTextBox = new BackspaceClientTextBox
                                        {
                                            RelativeSizeAxes = Axes.X,
                                            Height = 44,
                                            PlaceholderText = "Write a message...(Press 'T' to enter)",
                                            ReleaseFocusOnCommit = false,
                                            FontSize = 32
                                        },
                                    ]
                                }
                            ]
                        }
                    ]
                }
            },
            barOverlay = new(InstanceObserver?.Current.Value),
        ];

        replyMessageContainer.Hide();
        userMessageAttachments.Hide();

        dmChannelId.BindValueChanged(v =>
        {
            textBoxContainer.FadeTo(v.NewValue != null ? 1f : 0f, 200, Easing.OutQuint);
        }, true);

        messageTextBox.OnPasteImage += (in image) =>
        {
            var attachment = new AttachmentPreviewCard(image)
            {
                Margin = new(5)
            };

            attachment.OnRemove += () => attachment.RemoveAndDisposeImmediately();

            userMessageAttachments.Add(attachment);
            userMessageAttachments.Show();
        };

        messageTextBox.OnCommit += (textBox, newValue) =>
        {
            Task.Run(() =>
            {
                lock (InstanceObserver)
                {
                    var request = new SendMessageReqeust(DmChannelId)
                    {
                        Content = textBox.Current.Value,
                        ReplyToId = replyMessageContainer.HasReply ? replyMessageContainer.MessageId : null,
                    };

                    var channelAck = new { type = "channel_ack", channelId = DmChannelId, messageId = messagesById.Last().Key };

                    request.AttachApi(Provider);

                    InstanceObserver.PerformAPIRequest(request);
                    InstanceObserver.WebSocketClient.SendAsync(JsonConvert.SerializeObject(channelAck)).ConfigureAwait(false);

                    Schedule(() =>
                    {
                        textBox.Current.Value = "";
                        replyMessageContainer.ClearReply();
                    });
                }
            });
        };
    }

    protected override void LoadComplete()
    {
        // After start we change focus to the text box.
        // Each user starts the chat and immediately starts typing
        GetContainingFocusManager().ChangeFocus(messageTextBox);

        ChatPartner.BindValueChanged(v => updateBarInfo(v.NewValue), true);

        barOverlay.OnOpenUserProfile += () =>
        {
            userProfileOverlay?.ShowProfile(ChatPartner.Value);
        };

        base.LoadComplete();
    }

    protected override void UpdateAfterChildren()
    {
        base.UpdateAfterChildren();

        // If I will use scrollBottom from Schedule it will not scroll to end
        // Or when is near bottom then Schedule will be executed before scroll container will be updated
        if (scrollToEndPending)
        {
            scrollToEndPending = false;
            scrollToBottom();
        }
    }

    private void updateBarInfo(User u)
    {
        if (u == null) return;
        barOverlay.Username.Value = u.Username;
        barOverlay.AvatarColor.Value = u.AvatarColor;
        barOverlay.AvatarUrl.Value = u.Avatar;
        barOverlay.DisplayName.Value = u.DisplayName;
    }

    /// <summary>
    /// Adds message. If chat contains message then message will be edit
    /// </summary>
    public void AddOrUpdateMessage(DmChatMessageResponse data, bool slideToEnd = false)
    {
        if (messagesById.TryGetValue(data.Id, out var existing))
        {
            existing.Model.UpdateFromResponse(data);
            return;
        }

        var messageView = new MessageView(data, InstanceObserver?.Current.Value, InstanceObserver)
        {
            BelongsOwner = !ChatPartner.Value.Username.Equals(data.User.Username)
        };

        messageView.OnReply += (user, content, mId) =>
        {
            replyMessageContainer.SetReplyTarget(user, content, mId);
        };

        if (messagesFlow.Count > 0)
        {
            var message = messagesFlow.ChildrenOfType<MessageContentContainer>().Last();

            // true if the canonical key of the user in the last message view in the container equals the canincal key of current message's user
            var canonicalKeysEquals = string.Equals(data.User.CanonicalKey(), message.WhoseMessage?.CanonicalKey());
            // true if message doesn't have attachments or a reply
            var canBeConsecutive = message.IsCanBeConsecutive;

            if (message != null
                && canonicalKeysEquals
                && canBeConsecutive)
            {
                message.Add(messageView);
                goto scroll;
            }
        }

        var container = new MessageContentContainer(messageView);
        messagesById[data.Id] = messageView;
        messagesFlow.Add(container);

    scroll:
        if (isNearBottom())
            scrollToEndPending = true;
        else if (slideToEnd)
            scrollToEndPending = true;
    }

    /// <summary>
    /// Delete the message and mark a message as deleted or silent delete a message without mark.
    /// </summary>
    public void RemoveMessage(string messageId, bool silent = false)
    {
        if (!silent)
        {
            if (messagesById.TryGetValue(messageId, out var markMessage))
                markMessage.Model.MarkDeleted();
            return;
        }

        if (!messagesById.Remove(messageId, out var deletedMessage))
            return;

        if (deletedMessage.Parent is FillFlowContainer parentContainer)
            if (parentContainer.Parent is Container messageContainer)
                messageContainer.Remove(parentContainer, false);
    }

    public void ClearMessages()
    {
        messagesFlow.Clear();
        messagesById.Clear();
    }

    public bool Contains(string messageId) => messagesById.ContainsKey(messageId);

    public bool GetMessage(string messageId, out MessageView message) => messagesById.TryGetValue(messageId, out message);

    private bool isNearBottom()
    {
        var distance = scrollContainer.ScrollableExtent - scrollContainer.Current;
        return distance < 100;
    }

    private void scrollToBottom()
    {
        scrollContainer.ScrollToEnd(animated: false);
    }

    protected override void PopIn()
    {
        this.FadeIn(250, Easing.OutQuint).MoveToX(0, 300, Easing.OutQuint);
        barOverlay.Show();
    }

    protected override void PopOut()
    {
        this.FadeOut(200, Easing.InQuint).MoveToX(30, 250, Easing.InQuint);
        barOverlay.Hide();
    }

    public bool OnPressed(KeyBindingPressEvent<GlobalActions> e)
    {
        if (e.Repeat)
            return false;

        switch (e.Action)
        {
            case GlobalActions.ClearAttachments:
                userMessageAttachments.Clear();
                break;
            case GlobalActions.EnterChat:
                GetContainingFocusManager().ChangeFocus(messageTextBox);
                break;
        }

        return false;
    }

    public void OnReleased(KeyBindingReleaseEvent<GlobalActions> e)
    {
    }
}
