using System;
using BackspaceClient.Game.Online.API;
using BackspaceClient.Game.Online.API.Response;
using BackspaceClient.Game.Utils;
using osu.Framework.Allocation;
using osu.Framework.Bindables;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Shapes;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Input.Events;
using osu.Framework.Logging;
using osuTK;
using osuTK.Input;

namespace BackspaceClient.Game.Graphics.UserInterface.Containers;

public partial class UserProfileOverlay : OverlayContainer
{
    private static readonly Colour4 dim_background_colour = Colour4.FromHex("#09090B").Opacity(0.78f);
    private static readonly Colour4 module_bg_colour = Colour4.FromHex("#121215").Opacity(0.96f);
    private static readonly Colour4 surface_bg_colour = Colour4.FromHex("#09090B");

    private static readonly Colour4 border_colour = Colour4.FromHex("#27272A");
    private static readonly Colour4 divider_colour = Colour4.FromHex("#27272A");

    private static readonly Colour4 primary_text_colour = Colour4.FromHex("#F4F4F5");
    private static readonly Colour4 secondary_text_colour = Colour4.FromHex("#A1A1AA");
    private static readonly Colour4 muted_text_colour = Colour4.FromHex("#71717A");
    private static readonly Colour4 section_label_colour = Colour4.FromHex("#A1A1AA");

    private static readonly Colour4 status_online_colour = Colour4.FromHex("#22C55E");
    private static readonly Colour4 status_idle_colour = Colour4.FromHex("#F59E0B");
    private static readonly Colour4 status_dnd_colour = Colour4.FromHex("#EF4444");

    private const float left_column_width = 204f;
    private const float avatar_size = 176f;
    private const float module_gap = 12f;
    private const float row_height = 20f;
    private const float status_dot_size = 7f;

    private WindowContainer windowContainer;

    private Bindable<User> bindableUser { get; } = new();
    private Bindable<string> avatarUrl { get; } = new();
    private Bindable<string> avatarColor { get; } = new("sky");
    private BindableAvatar avatar;

    private readonly Action<SpriteText> defaultSpriteTextParams;

    private readonly SpriteText usernameText;
    private readonly SpriteText statusText;
    private readonly SpriteText displayNameText;
    private readonly SpriteText idText;
    private readonly SpriteText bioText;
    private readonly TextWithCustomTooltip createdAtText;
    private readonly SpriteText homeInstanceText;

    private Container statusDot;

    [Resolved(canBeNull: true)]
    private InstanceObserver instanceObserver { get; set; }

    public UserProfileOverlay(Action<SpriteText> defaultSpriteTextParams = default)
    {
        this.defaultSpriteTextParams = defaultSpriteTextParams;
        RelativeSizeAxes = Axes.Both;

        usernameText = createConfiguredSpriteText<SpriteText>(18, "Bold", primary_text_colour);
        statusText = createConfiguredSpriteText<SpriteText>(11, "Bold", muted_text_colour);
        displayNameText = createConfiguredSpriteText<SpriteText>(13, null, primary_text_colour);
        idText = createConfiguredSpriteText<SpriteText>(13, null, primary_text_colour);
        bioText = createConfiguredSpriteText<SpriteText>(13, null, secondary_text_colour);
        createdAtText = createConfiguredSpriteText<TextWithCustomTooltip>(13, null, primary_text_colour);
        createdAtText.TooltipString = "ISO 8601";
        homeInstanceText = createConfiguredSpriteText<SpriteText>(13, null, primary_text_colour);
    }

    private T createConfiguredSpriteText<T>(float size, string weight, Colour4 colour) where T: SpriteText, new()
    {
        var text = new T();
        defaultSpriteTextParams?.Invoke(text);

        text.Font = text.Font.With(
            family: string.IsNullOrEmpty(text.Font.Family) ? BackspaceFonts.Inter : text.Font.Family,
            size: size,
            weight: weight ?? text.Font.Weight);
        text.Colour = colour;

        return text;
    }

    [BackgroundDependencyLoader]
    private void load()
    {

        avatar = new BindableAvatar(avatarUrl, avatarColor, instanceObserver?.Current.Value)
        {
            RelativeSizeAxes = Axes.Both,
        };

        InternalChildren =
        [
            new Box
            {
                RelativeSizeAxes = Axes.Both,
                Colour = dim_background_colour,
            },
            windowContainer = new WindowContainer
            {
                OnClose = Hide,
                Title = "Profile",
                Icon = FontAwesome.Solid.User,
            }
        ];

        windowContainer.AddRange(
        [
            new Container
            {
                RelativeSizeAxes = Axes.Both,
                Padding = new MarginPadding(16),
                Children =
                [
                    createLeftColumn(),
                    createRightColumn(),
                ]
            }
        ]);

        bindableUser.BindValueChanged(e =>
        {
            var user = e.NewValue;
            user ??= e.OldValue;

            windowContainer.Title = $"{user.Username}'s profile";

            usernameText.Text = user.Username ?? string.Empty;
            displayNameText.Text = string.IsNullOrWhiteSpace(user.DisplayName)
                ? user.Username ?? string.Empty
                : user.DisplayName;

            idText.Text = user.Id ?? string.Empty;
            bioText.Text = string.IsNullOrWhiteSpace(user.Bio)
                ? "No biography provided."
                : user.Bio;

            string statusKey = (user.Status ?? string.Empty).ToLowerInvariant();
            Colour4 statusColour = statusKey switch
            {
                "online" => status_online_colour,
                "idle" => status_idle_colour,
                "dnd" => status_dnd_colour,
                _ => muted_text_colour,
            };

            statusText.Text = string.IsNullOrWhiteSpace(user.Status)
                ? "OFFLINE"
                : user.Status.ToUpperInvariant();
            statusText.FadeColour(statusColour, 160, Easing.OutQuint);
            statusDot.FadeColour(statusColour, 160, Easing.OutQuint);

            createdAtText.Text = DateTimeOffset.FromUnixTimeMilliseconds(user.CreatedAt).UtcDateTime.ToString("yyyy-MM-ddTHH:mm:ssZ");
            homeInstanceText.Text = string.IsNullOrWhiteSpace(user.HomeInstance)
                ? "Native account"
                : user.HomeInstance;

            avatarColor.Value = string.IsNullOrWhiteSpace(user.AvatarColor) ? "sky" : user.AvatarColor;
            avatarUrl.Value = user.Avatar;

            windowContainer.Position = Vector2.Zero;
            Show();

            Logger.Log($"User {user}");
        });
    }

    private Container createLeftColumn()
    {
        return new Container
        {
            Anchor = Anchor.TopLeft,
            Origin = Anchor.TopLeft,
            Width = left_column_width,
            RelativeSizeAxes = Axes.Y,
            Children =
            [
                new Container
                {
                    RelativeSizeAxes = Axes.X,
                    AutoSizeAxes = Axes.Y,
                    Masking = true,
                    CornerRadius = 12f,
                    BorderThickness = 1.2f,
                    BorderColour = border_colour,
                    Padding = new MarginPadding(14),
                    Children =
                    [
                        new Box
                        {
                            RelativeSizeAxes = Axes.Both,
                            Colour = module_bg_colour,
                        },
                        new CircularContainer
                        {
                            Anchor = Anchor.TopCentre,
                            Origin = Anchor.TopCentre,
                            Size = new Vector2(avatar_size),
                            Masking = true,
                            BorderColour = border_colour,
                            Children =
                            [
                                avatar,
                            ]
                        },
                        usernameText.With(t =>
                        {
                            t.Anchor = Anchor.TopCentre;
                            t.Origin = Anchor.TopCentre;
                            t.Position = new Vector2(0, avatar_size + 14f);
                            t.Truncate = true;
                        }),
                        new Container
                        {
                            Anchor = Anchor.TopCentre,
                            Origin = Anchor.TopCentre,
                            Position = new Vector2(0, avatar_size + 42f),
                            AutoSizeAxes = Axes.Both,
                            Masking = true,
                            CornerRadius = 6f,
                            BorderThickness = 1f,
                            BorderColour = border_colour,
                            Padding = new MarginPadding { Horizontal = 10, Vertical = 5 },
                            Children =
                            [
                                new Box
                                {
                                    RelativeSizeAxes = Axes.Both,
                                    Colour = surface_bg_colour,
                                },
                                statusDot = new Container
                                {
                                    Anchor = Anchor.CentreLeft,
                                    Origin = Anchor.CentreLeft,
                                    Size = new Vector2(status_dot_size),
                                    Masking = true,
                                    CornerRadius = status_dot_size / 2f,
                                    Colour = muted_text_colour,
                                    Child = new Box
                                    {
                                        RelativeSizeAxes = Axes.Both,
                                        Colour = Colour4.White,
                                    }
                                },
                                statusText.With(t =>
                                {
                                    t.Anchor = Anchor.CentreLeft;
                                    t.Origin = Anchor.CentreLeft;
                                    t.Position = new Vector2(status_dot_size + 6f, 0f);
                                })
                            ]
                        }
                    ]
                }
            ]
        };
    }

    private Container createRightColumn()
    {
        Container identityModule = createSectionCard("IDENTITY", 0f,
            createFieldRow("DISPLAY NAME", displayNameText, 0f),
            createFieldRow("ID", idText, row_height + 8f));

        Container aboutModule = createSectionCard("ABOUT", 162f,
            bioText.With(t =>
            {
                t.Anchor = Anchor.TopLeft;
                t.Origin = Anchor.TopLeft;
                t.RelativeSizeAxes = Axes.X;
            }));

        Container accountModule = createSectionCard("ACCOUNT", 296f,
            createFieldRow("CREATED", createdAtText, 0f),
            createFieldRow("HOME INSTANCE", homeInstanceText, row_height + 8f));

        return new Container
        {
            RelativeSizeAxes = Axes.Both,
            Padding = new MarginPadding { Left = left_column_width + module_gap },
            Children =
            [
                identityModule,
                aboutModule,
                accountModule,
            ]
        };
    }

    private Container createSectionCard(string title, float topOffset, params Drawable[] rows)
    {
        var body = new Container
        {
            RelativeSizeAxes = Axes.X,
            AutoSizeAxes = Axes.Y,
            Padding = new MarginPadding { Left = 14, Right = 14, Top = 36, Bottom = 14 },
            Children = rows,
        };

        SpriteText sectionTitle = createConfiguredSpriteText<SpriteText>(11, "Bold", section_label_colour);
        sectionTitle.Anchor = Anchor.CentreLeft;
        sectionTitle.Origin = Anchor.CentreLeft;
        sectionTitle.Position = new Vector2(14, 0);
        sectionTitle.Text = title;

        return new Container
        {
            Anchor = Anchor.TopLeft,
            Origin = Anchor.TopLeft,
            Position = new Vector2(0, topOffset),
            RelativeSizeAxes = Axes.X,
            AutoSizeAxes = Axes.Y,
            Masking = true,
            CornerRadius = 10f,
            BorderThickness = 2f,
            BorderColour = border_colour,
            Children =
            [
                new Box
                {
                    RelativeSizeAxes = Axes.Both,
                    Colour = module_bg_colour,
                },
                new Container
                {
                    RelativeSizeAxes = Axes.X,
                    Height = 28f,
                    Children =
                    [
                        sectionTitle,
                        new Box
                        {
                            Anchor = Anchor.BottomLeft,
                            Origin = Anchor.BottomLeft,
                            RelativeSizeAxes = Axes.X,
                            Height = 1f,
                            Colour = divider_colour,
                        }
                    ]
                },
                body,
            ]
        };
    }

    private Container createFieldRow(string label, SpriteText valueText, float topOffset)
    {
        SpriteText labelText = createConfiguredSpriteText<SpriteText>(11, "Bold", muted_text_colour);
        labelText.Anchor = Anchor.CentreLeft;
        labelText.Origin = Anchor.CentreLeft;
        labelText.Text = label;

        return new Container
        {
            Anchor = Anchor.TopLeft,
            Origin = Anchor.TopLeft,
            Position = new Vector2(0, topOffset),
            RelativeSizeAxes = Axes.X,
            Height = row_height,
            Children =
            [
                labelText,
                valueText.With(t =>
                {
                    t.Anchor = Anchor.CentreRight;
                    t.Origin = Anchor.CentreRight;
                    t.Truncate = true;
                })
            ]
        };
    }

    public void ShowProfile(User u)
    {
        bindableUser.Value = u;
    }

    protected override void PopIn()
    {
        this.FadeIn(200, Easing.OutQuint);
        windowContainer.ScaleTo(1f, 260, Easing.OutQuint);
    }

    protected override void PopOut()
    {
        this.FadeOut(160, Easing.InQuint);
        windowContainer.ScaleTo(0.96f, 180, Easing.InQuint);
    }

    protected override bool OnClick(ClickEvent e)
    {
        if (!windowContainer.ReceivePositionalInputAt(e.ScreenSpaceMousePosition))
            Hide();

        return true;
    }

    protected override bool OnKeyDown(KeyDownEvent e)
    {
        if (e.Key == Key.Escape)
        {
            Hide();
            return true;
        }

        return base.OnKeyDown(e);
    }
}
