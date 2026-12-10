using BackspaceClient.Game.Utils;
using Markdig.Syntax;
using osu.Framework.Allocation;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers.Markdown;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Logging;

namespace BackspaceClient.Game.Graphics.UserInterface.Containers;

public partial class BackspaceMarkdownContainer : MarkdownContainer
{
    public FontUsage Font = new(family: BackspaceFonts.Inter);

    public override SpriteText CreateSpriteText() => new() { Font = Font };

    protected override NotImplementedMarkdown CreateNotImplemented(IMarkdownObject markdownObject)
    {
        Logger.Log($"Not implemented markdown object: {markdownObject}");
        return new BackspaceNotImplementedMarkdown(markdownObject, Text);
    }

    /// <summary>
    /// Visualises a message that displays when a <see cref="IMarkdownObject"/> doesn't have a visual implementation.
    /// </summary>
    private partial class BackspaceNotImplementedMarkdown : NotImplementedMarkdown, IMarkdownTextComponent
    {
        private string text;

        public BackspaceNotImplementedMarkdown(IMarkdownObject markdownObject, string text) : base(markdownObject)
        {
            this.text = text;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            InternalChild = CreateSpriteText().With(s => { s.Text = text; s.Colour = Colour4.White; });
        }
    }

}
