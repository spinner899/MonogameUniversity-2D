using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Scenes;

namespace DungeonSlime.Scenes;

public class TitleScene : Scene
{
    private const string DUNGEON_TEXT = "Dungeon";
    private const string SLIME_TEXT = "Slime";
    private const string PRESS_ENTER_TEXT = "Press Enter to Start";

    // The font to use to render normal text.
    private SpriteFont _font;

    // The font to use to render title text.
    private SpriteFont _font5x;

    // The position to draw the dungeon text at.
    private Vector2 _dungeonTextPos;

    // The origin to set for the dungeon text.
    private Vector2 _dungeonTextOrigin;

    // The position to draw the slime text at.
    private Vector2 _slimeTextPos;

    // The origin to set for the slime text.
    private Vector2 _slimeTextOrigin;

    // The position to draw the press enter text at.
    private Vector2 _pressEnterPos;

    // The origin to set for the press enter text.
    private Vector2 _pressEnterOrigin;

    // Texture used for background pattern
    private Texture2D _backgroundPattern;

    // Destination Rectangle for background pattern to fill.
    private Rectangle _backgroundDestination;

    // Offset to apply when drawing background pattern so it scrolls
    private Vector2 _backgroundOffset;

    // Speed of background pattern scrolling.
    private float _scrollSpeed = 50.0f;


    public override void Initialize()
    {
        // LoadContent is called during base.Initialize().
        base.Initialize();

        // While on title screen, we can enable exit on escape so player can close game with esc key.
        Core.ExitOnEscape = true;

        // Set position and origin for Dungeon Text
        Vector2 size = _font5x.MeasureString(DUNGEON_TEXT);
        _dungeonTextPos = new Vector2(640, 100);
        _dungeonTextOrigin = size * 0.5f;

        // Set position and origin for Slime text.
        size = _font5x.MeasureString(SLIME_TEXT);
        _slimeTextPos = new Vector2(757, 207);
        _slimeTextOrigin = size * 0.5f;

        // Set position and origin for Press Enter text.
        size = _font.MeasureString(PRESS_ENTER_TEXT);
        _pressEnterPos = new Vector2(640, 620);
        _pressEnterOrigin = size * 0.5f;

        // Initialize offset of bg pattern at zero.
        _backgroundOffset = Vector2.Zero;

        // Set bg pattern destination rectangle to fill entire screen
        _backgroundDestination = Core.GraphicsDevice.PresentationParameters.Bounds;
    }


    public override void LoadContent()
    {
        // Load the font for standard text.
        _font = Core.Content.Load<SpriteFont>("fonts/04B_30");

        // Load the font for title text
        _font5x = Core.Content.Load<SpriteFont>("fonts/04B_30_5x");

        // Load bg pattern texture.
        _backgroundPattern = Content.Load<Texture2D>("images/background-pattern");
    }


    public override void Update(GameTime gameTime)
    {
        // If the user presses enter, switch to game scnene.
        if (Core.Input.Keyboard.WasKeyJustPressed(Keys.Enter))
        {
            Core.ChangeScene(new GameScene());
        }

        // Update the offsets for bg pattern wrapping so it scrolls down and right.
        float offset = _scrollSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
        _backgroundOffset.X -= offset;
        _backgroundOffset.Y -= offset;

        // Ensure that offset don't go beyond texture bounds so it's seamless
        _backgroundOffset.X %= _backgroundPattern.Width;
        _backgroundOffset.Y %= _backgroundPattern.Height;
    }


    public override void Draw(GameTime gamTime)
    {
        Core.GraphicsDevice.Clear(new Color(32, 40, 78, 255));

        // Draw bg pattern first using PointWrap sampler state.
        Core.SpriteBatch.Begin(samplerState: SamplerState.PointWrap);
        Core.SpriteBatch.Draw(_backgroundPattern, _backgroundDestination, new Rectangle(_backgroundOffset.ToPoint(), _backgroundDestination.Size), Color.White * 0.5f);
        Core.SpriteBatch.End();

        // Begin the sprite batch to prepare for rendering
        Core.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);

        // The color to use for drop shadow text.
        Color dropShadowColor = Color.Black * 0.5f;

        // Draw Dungeon text slightly offset from its original position and with transparent color to give it a drop shadow.
        Core.SpriteBatch.DrawString(_font5x, DUNGEON_TEXT, _dungeonTextPos + new Vector2(10, 10), dropShadowColor, 0.0f, _dungeonTextOrigin, 1.0f, SpriteEffects.None, 1.0f);

        // Draw Dungeon text on top of drop shadow at original position.
        Core.SpriteBatch.DrawString(_font5x, DUNGEON_TEXT, _dungeonTextPos, Color.White, 0.0f, _dungeonTextOrigin, 1.0f, SpriteEffects.None, 1.0f);

        // Draw Slime text slightly offset from its original position and with transparent color to give it a drop shadow.
        Core.SpriteBatch.DrawString(_font5x, SLIME_TEXT, _slimeTextPos + new Vector2(10, 10), dropShadowColor, 0.0f, _slimeTextOrigin, 1.0f, SpriteEffects.None, 1.0f);

        // Draw Slime text on top of drop shadow at original position.
        Core.SpriteBatch.DrawString(_font5x, SLIME_TEXT, _slimeTextPos, Color.White, 0.0f, _slimeTextOrigin, 1.0f, SpriteEffects.None, 1.0f);

        // Draw Press Enter text.
        Core.SpriteBatch.DrawString(_font, PRESS_ENTER_TEXT, _pressEnterPos, Color.White, 0.0f, _pressEnterOrigin, 1.0f, SpriteEffects.None, 1.0f);

        // Always end the sprite batch when finished.
        Core.SpriteBatch.End();
    }
}