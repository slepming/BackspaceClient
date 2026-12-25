using BackspaceClient.Game.Graphics.UserInterface.Containers;
using osu.Framework.Graphics.Cursor;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;

namespace BackspaceClient.Game.Graphics.UserInterface;

public partial class TextWithTooltip : SpriteText, IHasCustomTooltip
{
    public object TooltipContent => Text;

    public ITooltip GetCustomTooltip() => new AnimatedTooltip();
}

public partial class TextWithCustomTooltip : SpriteText, IHasCustomTooltip
{
    public LocalisableString TooltipString;

    public object TooltipContent => TooltipString;

    public ITooltip GetCustomTooltip() => new AnimatedTooltip();
}
