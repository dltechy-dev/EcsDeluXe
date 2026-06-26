using EcsDeluXe.Entities;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace EcsDeluXe;

public abstract class EcsGame : Game
{
    protected GraphicsDeviceManager _graphics;
    protected SpriteBatch _spriteBatch;

    protected EntityManager _entityManager;

    protected SystemManager _systemManager;

    public EcsGame()
    {
        RegisterComponents();

        _graphics = new GraphicsDeviceManager(this);
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
    }

    protected abstract void RegisterComponents();

    protected sealed override void Initialize()
    {
        _entityManager = new();

        _systemManager = new();

        Init();

        base.Initialize();
    }

    protected virtual void Init()
    {
    }

    protected sealed override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        Load();
    }

    protected virtual void Load()
    {
    }

    protected sealed override void UnloadContent()
    {
        Unload();

        _entityManager.UnloadAll();
        _systemManager.Unload();
    }

    protected virtual void Unload()
    {
    }

    protected sealed override void Update(GameTime gameTime)
    {
        _entityManager.ProcessDeferredEntityActions();
        _systemManager.ProcessDeferredSystemActions();

        _systemManager.Update(this, _entityManager, _systemManager, gameTime);

        base.Update(gameTime);
    }

    protected sealed override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.CornflowerBlue);

        _systemManager.Draw(this, _entityManager, _systemManager, _spriteBatch, gameTime);

        base.Draw(gameTime);
    }
}
