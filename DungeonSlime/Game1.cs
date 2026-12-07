using DungeonSlime.Scenes;
using Microsoft.Xna.Framework.Media;
using MonoGameLibrary;
using Gum.Forms;
using Gum.Forms.Controls;

namespace DungeonSlime;

public class Game1 : Core
{
    // The background theme song
    private Song _themeSong;

    public Game1() : base("Dungeon Slime", 1280, 720, false)
    {

    }

    protected override void Initialize()
    {
        base.Initialize();

        // Start playing background music.
        Audio.PlaySong(_themeSong);

        // Initialize Gum UI service
        InitializeGum();

        // Start gmae with the title scene.
        ChangeScene(new TitleScene());
    }


    protected override void LoadContent()
    {
        _themeSong = Content.Load<Song>("audio/theme");
    }

    private void InitializeGum()
    {
        // Init Gum services. Second param specfies version of default visuals to use. V3 is latest
        Gum.GumService.Default.Initialize(this, DefaultVisualsVersion.V3);

        // Tell Gum service which content manager to use. We will tell it to use the global content manager from our Core.
        Gum.GumService.Default.ContentLoader.XnaContentManager = Core.Content;

        // Register keyboard input for UI control.
        FrameworkElement.KeyboardsForUiControl.Add(Gum.GumService.Default.Keyboard);

        // Register gamepad input for UI control.
        FrameworkElement.GamePadsForUiControl.AddRange(Gum.GumService.Default.Gamepads);

        // Customize tab reverse UI navigation to also trigger when Up arrow pushed
        FrameworkElement.TabReverseKeyCombos.Add(
            new KeyCombo() { PushedKey = Gum.Forms.Input.Keys.Up });

        // Customize tab reverse UI navigation to also trigger when Down arrow pushed
        FrameworkElement.TabKeyCombos.Add(
            new KeyCombo() { PushedKey = Gum.Forms.Input.Keys.Down });

        // Assets created for UI were done so at 1/4th size to key texture atlas small.
        // We will set default canvas size to 1/4th of size of game's resolution
        // then tell Gum to zoom in by by of 4.
        Gum.GumService.Default.CanvasWidth = GraphicsDevice.PresentationParameters.BackBufferWidth / 4.0f;
        Gum.GumService.Default.CanvasHeight = GraphicsDevice.PresentationParameters.BackBufferHeight / 4.0f;
        Gum.GumService.Default.Renderer.Camera.Zoom = 4.0f;
    }
}