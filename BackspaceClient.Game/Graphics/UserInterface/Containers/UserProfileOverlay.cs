using System;
using BackspaceClient.Game.Online.API.Response;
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
    private static readonly Colour4 dim_background_colour = Colour4.Black.Opacity(0.75f);

    private static readonly Colour4 dim_module_background_colour = Colour4.FromHex("#101018");
    private static readonly Colour4 border_module_colour = Colour4.FromHex("#27272A");

    private WindowContainer windowContainer;

    private Bindable<User> bindableUser { get; } = new();

    private Bindable<string> avatarUrl { get; } = new();
    private Bindable<string> avatarColor { get; } = new();

    private SpriteText usernameText, displayNameText, idText, bioText;
    private BindableAvatar avatar;

    public UserProfileOverlay(string instanceUrl, Action<SpriteText> defaultSpriteTextParams = default)
    {
        RelativeSizeAxes = Axes.Both;

        usernameText = new();
        displayNameText = new();
        idText = new();
        bioText = new();

        defaultSpriteTextParams?.Invoke(usernameText);
        defaultSpriteTextParams?.Invoke(displayNameText);
        defaultSpriteTextParams?.Invoke(idText);
        defaultSpriteTextParams?.Invoke(bioText);


        avatar = new(avatarUrl, avatarColor, instanceUrl) { RelativeSizeAxes = Axes.Both, };
    }

    [BackgroundDependencyLoader]
    private void load()
    {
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
                Icon = FontAwesome.Solid.Image,
            }
        ];

        windowContainer.AddRange(
                [
                    new FillFlowContainer
                    {
                        RelativeSizeAxes = RelativeSizeAxes = Axes.Both,
                        Direction = FillDirection.Horizontal,
                        Spacing = new(20),
                        Children =
                        [
                            new FillFlowContainer
                            {
                                AutoSizeAxes = Axes.Both,
                                Direction = FillDirection.Vertical,
                                Spacing = new(20),
                                Children =
                                [
                                    new Container
                                    {
                                        Size = new(200),
                                        Children =
                                        [
                                            avatar,
                                        ]
                                    },
                                    usernameText.With(t => {
                                        t.Anchor = Anchor.TopCentre;
                                        t.Origin = Anchor.TopCentre;
                                    })
                                ]
                            },
                            new Container // Module  with username, display user name and etc
                            {
                                RelativeSizeAxes = Axes.Both,
                                Size = new(.9f, .3f),
                                Masking = true,
                                CornerRadius = 5f,
                                BorderColour = border_module_colour,
                                BorderThickness = 2f,
                                Children =
                                [
                                    new Box
                                    {
                                        RelativeSizeAxes = Axes.Both,
                                        Colour = dim_module_background_colour
                                    },
                                    new FillFlowContainer
                                    {
                                        Direction = FillDirection.Vertical,
                                        RelativeSizeAxes = Axes.Both,
                                        Padding = new(15),
                                        Spacing = new(15),
                                        Children =
                                        [
                                            idText,
                                            displayNameText,
                                            bioText
                                        ]
                                    }
                                ]
                            }
                        ]
                    }
                ]
        );

        bindableUser.BindValueChanged(u =>
            {
                var user = u.NewValue;

                windowContainer.Title = $"{user.Username} profile";

                usernameText.Text = user.Username;
                displayNameText.Text = user.DisplayName;
                idText.Text = user.Id;
                bioText.Text = user.Bio;

                avatarColor.Value = user.AvatarColor;
                avatarUrl.Value = user.Avatar;

                windowContainer.Position = Vector2.Zero;
                Show();

                Logger.Log($"User {user}");
            }
        );
    }


    public void ShowProfile(User u)
    {
        if (u == null) return;

        bindableUser.Value = u;
    }

    protected override void PopIn()
    {
        this.FadeIn(220, Easing.OutQuint);
        windowContainer.ScaleTo(1f, 280, Easing.OutBack);
    }

    protected override void PopOut()
    {
        this.FadeOut(180, Easing.InQuint);
        windowContainer.ScaleTo(0.95f, 200, Easing.InQuint);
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

