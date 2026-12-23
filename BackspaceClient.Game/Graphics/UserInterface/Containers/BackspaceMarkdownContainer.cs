using BackspaceClient.Game.Utils;
using Markdig.Syntax;
using osu.Framework.Allocation;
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
    private partial class BackspaceNotImplementedMarkdown : NotImplementedMarkdown
    {
        private string text;

        [Resolved]
        private IMarkdownTextComponent parentTextComponent { get; set; } = null;

        public BackspaceNotImplementedMarkdown(IMarkdownObject markdownObject, string text) : base(markdownObject)
        {
            this.text = text;
        }

        protected override void LoadComplete()
        {
            InternalChild = CreateSpriteText();
        }

        public new SpriteText CreateSpriteText()
        {
            var spriteText = parentTextComponent.CreateSpriteText();
            spriteText.Text = text;
            return spriteText;
        }
    }
}
