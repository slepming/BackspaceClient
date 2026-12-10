using BackspaceClient.Game.Online.API.Response;
using BackspaceClient.Game.Utils;
using JetBrains.Annotations;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Events;
using osuTK;

namespace BackspaceClient.Game.Graphics.UserInterface.Containers;

public partial class ReplyMessageContainer : Container
{
    private static readonly Colour4 container_bg_colour = Colour4.FromHex("#121215").Opacity(0.95f);
    private static readonly Colour4 container_border_colour = Colour4.FromHex("#27272A");

    private static readonly Colour4 default_accent_colour = Colour4.FromHex("#A1A1AA");
    private static readonly Colour4 prefix_text_colour = Colour4.FromHex("#71717A");
    private static readonly Colour4 author_text_colour = Colour4.FromHex("#F4F4F5");
    private static readonly Colour4 preview_text_colour = Colour4.FromHex("#F1F1FF");

    private static readonly Colour4 close_hover_bg_colour = Colour4.FromHex("#EF4444").Opacity(0.18f);
    private static readonly Colour4 close_icon_colour = Colour4.FromHex("#A1A1AA");
    private static readonly Colour4 close_icon_hover_colour = Colour4.FromHex("#F87171");

    private const float container_height = 40f;
    private const float corner_radius = 8f;

    private Container cardBody;
    private Box backgroundBox;
    private Box accentBar;
    private SpriteText authorText;
    private TextFlowContainer previewText;

    [CanBeNull] public string MessageId { get; private set; }
    [CanBeNull] public string MessageContent { get; private set; }

    [CanBeNull] public User User { get; private set; }

    public bool HasReply => MessageId != null;

    public ReplyMessageContainer()
    {
        RelativeSizeAxes = Axes.X;
        AutoSizeAxes = Axes.Y;
        AutoSizeDuration = 180f;
        AutoSizeEasing = Easing.OutQuint;
        Alpha = 0f;
    }

    [BackgroundDependencyLoader]
    private void load()
    {
        InternalChild = cardBody = new Container
        {
            RelativeSizeAxes = Axes.X,
            Height = container_height,
            Margin = new MarginPadding { Bottom = 6 },
            Masking = true,
            CornerRadius = corner_radius,
            BorderThickness = 1f,
            BorderColour = container_border_colour,
            Children =
            [
                backgroundBox = new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = container_bg_colour,
                },
                accentBar = new Box
                {
                    Anchor = Anchor.CentreLeft,
                    Origin = Anchor.CentreLeft,
                    RelativeSizeAxes = Axes.Y,
                    Width = 3f,
                    Colour = default_accent_colour,
                },
                new FillFlowContainer
                {
                    Anchor = Anchor.CentreLeft,
                    Origin = Anchor.CentreLeft,
                    RelativeSizeAxes = Axes.X,
                    Masking = true,
                    AutoSizeAxes = Axes.Y,
                    Direction = FillDirection.Horizontal,
                    Padding = new MarginPadding { Left = 12, Right = 38 },
                    Spacing = new Vector2(6, 0),
                    Children =
                    [
                        new SpriteText
                        {
                            Anchor = Anchor.CentreLeft,
                            Origin = Anchor.CentreLeft,
                            Text = "Replying to",
                            Font = new FontUsage(family: BackspaceFonts.Inter, size: 12),
                            Colour = prefix_text_colour,
                        },
                        authorText = new SpriteText
                        {
                            Anchor = Anchor.CentreLeft,
                            Origin = Anchor.CentreLeft,
                            Font = new FontUsage(family: BackspaceFonts.Inter, size: 12, weight: "Bold"),
                            Colour = author_text_colour,
                            Truncate = true,
                        },
                        previewText = new TextFlowContainer(f => {
                                f.Font.With(family: BackspaceFonts.Inter, size: 12);
                                f.Truncate = true;
                                f.MaxWidth = 100;
                        })
                        {
                            RelativeSizeAxes = Axes.X,
                            AutoSizeAxes = Axes.Y,
                            Colour = preview_text_colour,
                        },
                    ]
                },
                new CancelReplyButton
                {
                    Anchor = Anchor.CentreRight,
                    Origin = Anchor.CentreRight,
                    Margin = new MarginPadding { Right = 8 },
                    Action = ClearReply,
                }
            ]
        };
    }

    public void SetReplyTarget(User user, string content, string messageId, Colour4? accentColour = null)
    {
        User = user;
        MessageContent = content;
        MessageId = messageId;

        var colour = accentColour ?? default_accent_colour;

        authorText.Text = User.Username ?? string.Empty;
        authorText.FadeColour(colour, 140, Easing.OutQuint);
        accentBar.FadeColour(colour, 140, Easing.OutQuint);
        backgroundBox.FadeColour(colour.Opacity(0.08f), 160, Easing.OutQuint);

        previewText.Text = MessageContent ?? string.Empty;

        this.FadeIn(180, Easing.OutQuint);
        cardBody.MoveToY(0f, 180, Easing.OutQuint);
    }

    public void ClearReply()
    {
        if (string.IsNullOrEmpty(MessageId)) return;

        this.FadeOut(140, Easing.InQuint);
        cardBody.MoveToY(6f, 140, Easing.InQuint);

        MessageId = null;
    }

    private partial class CancelReplyButton : ClickableContainer
    {
        private readonly Box hoverBox;
        private readonly SpriteIcon icon;

        public CancelReplyButton()
        {
            Size = new Vector2(22f);
            Masking = true;
            CornerRadius = 5f;

            Children =
            [
                hoverBox = new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = close_hover_bg_colour,
                    Alpha = 0f,
                },
                icon = new SpriteIcon
                {
                    Anchor = Anchor.Centre,
                    Origin = Anchor.Centre,
                    Icon = FontAwesome.Solid.Times,
                    Size = new Vector2(10f),
                    Colour = close_icon_colour,
                }
            ];
        }

        protected override bool OnHover(HoverEvent e)
        {
            hoverBox.FadeIn(120, Easing.OutQuint);
            icon.FadeColour(close_icon_hover_colour, 120, Easing.OutQuint);
            return base.OnHover(e);
        }

        protected override void OnHoverLost(HoverLostEvent e)
        {
            hoverBox.FadeOut(150, Easing.OutQuint);
            icon.FadeColour(close_icon_colour, 150, Easing.OutQuint);
            base.OnHoverLost(e);
        }
    }
}
