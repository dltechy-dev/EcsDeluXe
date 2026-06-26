using EcsDeluXe.Entities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace EcsDeluXe;

public abstract class EcsGame : Game
{
    protected GraphicsDeviceManager _graphics;
    protected SpriteBatch _spriteBatch;

    protected EntityManager _entityManager;

    public EcsGame()
    {
        RegisterComponents();

        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected abstract void RegisterComponents();

    protected override void Initialize()
    {
        _entityManager = new();

        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        // TODO: use this.Content to load your game content here
    }

    protected override void UnloadContent()
    {
        _entityManager.UnloadAll();
    }

    protected override void Update(GameTime gameTime)
    {
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
            Exit();

        _entityManager.ProcessDeferredEntityActions();

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        // TODO: Add your drawing code here

        base.Draw(gameTime);
    }
}
