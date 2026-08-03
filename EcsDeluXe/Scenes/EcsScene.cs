using EcsDeluXe.Entities;
using EcsDeluXe.Events;
using EcsDeluXe.Systems;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;

namespace EcsDeluXe.Scenes;

public abstract class EcsScene
{
    private sealed class GlobalScene : EcsScene
    {
    }

    public static EcsScene Global { get; }

    public EcsGame Game { get; private set; }

    public TimeSpan TotalGameTime { get; internal set; }

    public EntityManager EntityManager { get; private set; }
    public SystemManager SystemManager { get; private set; }
    public EventManager EventManager { get; private set; }

    static EcsScene()
    {
        GlobalScene scene = new()
        {
            TotalGameTime = TimeSpan.Zero,
        };

        Global = scene;
        Global.EntityManager = new(scene);
        Global.SystemManager = new(scene);
        Global.EventManager = new(scene);
    }

    internal static void Initialize(EcsGame game)
    {
        Global.Game = game;
    }

    internal void LoadScene(TimeSpan totalGameTime)
    {
        Game = Global.Game;

        TotalGameTime = totalGameTime;

        EntityManager = new(this);
        SystemManager = new(this);
        EventManager = new(this);

        Load();
    }

    protected virtual void Load()
    {
    }

    internal void UnloadScene()
    {
        Unload();

        EntityManager.UnloadAll();
        SystemManager.Unload();
        EventManager.Unload();
    }

    protected virtual void Unload()
    {
    }

    internal void ProcessDeferred()
    {
        EntityManager.ProcessDeferredEntityActions();
        SystemManager.ProcessDeferredSystemActions();
    }

    internal void Update(GameTime gameTime)
    {
        TotalGameTime = gameTime.TotalGameTime;

        SystemManager.Update(this, gameTime);

        EntityManager.MonitorEmptyArchetypes();
    }

    internal void Draw(SpriteBatch spriteBatch, GameTime gameTime)
    {
        TotalGameTime = gameTime.TotalGameTime;

        SystemManager.Draw(this, spriteBatch, gameTime);
    }
}
