using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Gum.Forms.Controls;
using Gum.GueDeriving;
using MonoGameLibrary;
using MonoGameLibrary.Scenes;
using Gum.DataTypes.Variables;
using Gum.DataTypes;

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

    private SoundEffect _uiSoundEffect;
    private Panel _titleScreenButtonPanel;

    private Panel _optionsPanel;
    private Button _optionsButton;
    private Button _optionsBackButton;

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

        // Initialize offset of bg pattern at zero.
        _backgroundOffset = Vector2.Zero;

        // Set bg pattern destination rectangle to fill entire screen
        _backgroundDestination = Core.GraphicsDevice.PresentationParameters.Bounds;

        InitializeUI();
    }


    public override void LoadContent()
    {
        // Load the font for standard text.
        _font = Core.Content.Load<SpriteFont>("fonts/04B_30");

        // Load the font for title text
        _font5x = Core.Content.Load<SpriteFont>("fonts/04B_30_5x");

        // Load bg pattern texture.
        _backgroundPattern = Content.Load<Texture2D>("images/background-pattern");

        // Load UI sfx
        _uiSoundEffect = Core.Content.Load<SoundEffect>("audio/ui");
    }


    public override void Update(GameTime gameTime)
    {
        // Update the offsets for bg pattern wrapping so it scrolls down and right.
        float offset = _scrollSpeed * (float)gameTime.ElapsedGameTime.TotalSeconds;
        _backgroundOffset.X -= offset;
        _backgroundOffset.Y -= offset;

        // Ensure that offset don't go beyond texture bounds so it's seamless
        _backgroundOffset.X %= _backgroundPattern.Width;
        _backgroundOffset.Y %= _backgroundPattern.Height;

        Gum.GumService.Default.Update(gameTime);
    }


    public override void Draw(GameTime gamTime)
    {
        Core.GraphicsDevice.Clear(new Color(32, 40, 78, 255));

        if (_titleScreenButtonPanel.IsVisible)
        {
            // Begin sprite batch to prepare for rendering
            Core.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);

            // Color to use for drop shadow text
            Color dropShadowColor = Color.Black * 0.5f;

            // Draw Dungeon text offset from orginal position as dropshadow
            Core.SpriteBatch.DrawString(_font5x, DUNGEON_TEXT, _dungeonTextPos + new Vector2(10, 10), dropShadowColor, 0.0f, _dungeonTextOrigin, 1.0f, SpriteEffects.None, 1.0f);

            // Draw Dungeon text on top of dropshadow
            Core.SpriteBatch.DrawString(_font5x, DUNGEON_TEXT, _dungeonTextPos, Color.White, 0.0f, _dungeonTextOrigin, 1.0f, SpriteEffects.None, 1.0f);

            // Draw Slime text offset from original position as dropshadow
            Core.SpriteBatch.DrawString(_font5x, SLIME_TEXT, _slimeTextPos + new Vector2(10, 10), dropShadowColor, 0.0f, _slimeTextOrigin, 1.0f, SpriteEffects.None, 1.0f);

            // Draw Slime text on top of dropshadow
            Core.SpriteBatch.DrawString(_font5x, SLIME_TEXT, _slimeTextPos, Color.White, 0.0f, _slimeTextOrigin, 1.0f, SpriteEffects.None, 1.0f);

            // Always end sprite batch when finished
            Core.SpriteBatch.End();
        }

        Gum.GumService.Default.Draw();
    }

    private void CreateTitlePanel()
    {
        // Create container to hold all buttons
        _titleScreenButtonPanel = new Panel();
        _titleScreenButtonPanel.Dock(Gum.Wireframe.Dock.Fill);
        _titleScreenButtonPanel.AddToRoot();

        var startButton = new Button();
        startButton.Anchor(Gum.Wireframe.Anchor.BottomLeft);
        startButton.X = 50;
        startButton.Y = -12;
        startButton.Width = 70;
        startButton.Text = "Start";
        startButton.Click += HandleStartClicked;
        _titleScreenButtonPanel.AddChild(startButton);

        _optionsButton = new Button();
        _optionsButton.Anchor(Gum.Wireframe.Anchor.BottomRight);
        _optionsButton.X = -50;
        _optionsButton.Y = -12;
        _optionsButton.Width = 70;
        _optionsButton.Text = "Options";
        _optionsButton.Click += HandleOptionsClicked;
        _titleScreenButtonPanel.AddChild(_optionsButton);

        startButton.IsFocused = true;
    }

    private void HandleStartClicked(object sender, EventArgs e)
    {
        // On UI interaction, play sound effect
        Core.Audio.PlaySoundEffect(_uiSoundEffect);

        // Change to game scene to start game
        Core.ChangeScene(new GameScene());
    }

    private void HandleOptionsClicked(object sender, EventArgs s)
    {
        // On UI Interaction, play sound effect
        Core.Audio.PlaySoundEffect(_uiSoundEffect);

        // Set title panel to be invisible
        _titleScreenButtonPanel.IsVisible = false;

        // Set options panel to be visible
        _optionsPanel.IsVisible = true;

        // Give back button on options panel focus
        _optionsBackButton.IsFocused = true;
    }

    private void CreateOptionsPanel()
    {
        _optionsPanel = new Panel();
        _optionsPanel.Dock(Gum.Wireframe.Dock.Fill);
        _optionsPanel.IsVisible = false;
        _optionsPanel.AddToRoot();

        var optionsText = new Gum.GueDeriving.TextRuntime();
        optionsText.X = 10;
        optionsText.Y = 10;
        optionsText.Text = "OPTIONS";
        _optionsPanel.AddChild(optionsText);

        var musicLabel = new Label();
        musicLabel.Text = "Music";
        musicLabel.X = 35;
        musicLabel.Y = 35;
        _optionsPanel.AddChild(musicLabel);

        var musicSlider = new Slider();
        musicSlider.Anchor(Gum.Wireframe.Anchor.Top);
        musicSlider.Y = 30f;
        musicSlider.Minimum = 0;
        musicSlider.Maximum = 1;
        musicSlider.Value = Core.Audio.SongVolume;
        musicSlider.SmallChange = 0.1;
        musicSlider.LargeChange = 0.2;
        musicSlider.ValueChanged += HandleMusicSliderValueChanged;
        musicSlider.ValueChangeCompleted += HandleMusicSliderValueChangeCompleted;
        _optionsPanel.AddChild(musicSlider);

        var sfxLabel = new Label();
        sfxLabel.Text = "SFX";
        sfxLabel.X = 20;
        sfxLabel.Y = 80;
        _optionsPanel.AddChild(sfxLabel);

        var sfxSlider = new Slider();
        sfxSlider.Anchor(Gum.Wireframe.Anchor.Top);
        sfxSlider.Y = 93;
        sfxSlider.Minimum = 0;
        sfxSlider.Maximum = 1;
        sfxSlider.Value = Core.Audio.SoundEffectVolume;
        sfxSlider.SmallChange = 0.1;
        sfxSlider.LargeChange = 0.2;
        sfxSlider.ValueChanged += HandleSfxSliderChanged;
        sfxSlider.ValueChangeCompleted += HandleSfxSliderChangeCompleted;
        _optionsPanel.AddChild(sfxSlider);

        _optionsBackButton = new Button();
        _optionsBackButton.Text = "BACK";
        _optionsBackButton.Anchor(Gum.Wireframe.Anchor.BottomRight);
        _optionsBackButton.X = -28f;
        _optionsBackButton.Y = -10f;
        _optionsBackButton.Click += HandleOptionsButtonBack;
        _optionsPanel.AddChild(_optionsBackButton);
    }

    private void HandleSfxSliderChanged(object sender, EventArgs args)
    {
        // Don't want to play sfx everytime slider is moved. Do that when Change is completed

        // Get reference to send as a Slider
        var slider = (Slider)sender;

        // Set global sfx volume to value of slider.
        Core.Audio.SoundEffectVolume = (float)slider.Value;
    }

    private void HandleSfxSliderChangeCompleted(object sender, EventArgs e)
    {
        // Now we play sfx to check volume
        Core.Audio.PlaySoundEffect(_uiSoundEffect);
    }

    private void HandleMusicSliderValueChanged(object sender, EventArgs args)
    {
        // Get reference to sender as slider
        var slider = (Slider)sender;

        // Set global song volume to value of slider.
        Core.Audio.SongVolume = (float)slider.Value;
    }

    private void HandleMusicSliderValueChangeCompleted(object sender, EventArgs args)
    {
        Core.Audio.PlaySoundEffect(_uiSoundEffect);
    }

    private void HandleOptionsButtonBack(object sender, EventArgs e)
    {
        // Play Ui sound effect
        Core.Audio.PlaySoundEffect(_uiSoundEffect);

        // Set title panel as visible
        _titleScreenButtonPanel.IsVisible = true;

        // set options panel as invisible
        _optionsPanel.IsVisible = false;

        // Make options button focused since we are coming from there
        _optionsButton.IsFocused = true;
    }

    private void InitializeUI()
    {
        // Clear out any previous UI in case we came from different screen
        Gum.GumService.Default.Root.Children.Clear();

        CreateTitlePanel();
        CreateOptionsPanel();
    }
}