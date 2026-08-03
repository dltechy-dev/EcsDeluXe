using EcsDeluXe.Events;
using EcsDeluXe.Scenes;
using EcsDeluXe.Utilities;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace EcsDeluXe;

public abstract class EcsGame : Game
{
    private enum SceneActionType
    {
        Load,
        Move,
        Unload,
    }

    private readonly struct SceneData(string name, EcsScene scene, bool isPersistent)
    {
        public readonly string Name = name;
        public readonly EcsScene Scene = scene;
        public readonly bool IsPersistent = isPersistent;
    }

    private readonly struct DeferredSceneActionEntry(string sceneName, string beforeSceneName, SceneData? sceneData, SceneActionType sceneActionType)
    {
        public readonly string SceneName = sceneName;
        public readonly string BeforeSceneName = beforeSceneName;
        public readonly SceneData? SceneData = sceneData;
        public readonly SceneActionType SceneActionType = sceneActionType;
    }

    protected GraphicsDeviceManager _graphics;
    protected SpriteBatch _spriteBatch;

    public int SceneCount => _scenes.Count;

    private Dictionary<string, int> _sceneIndices;
    private List<SceneData> _scenes;

    private List<DeferredSceneActionEntry> _deferredSceneActions;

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
        EcsScene.Initialize(this);

        _sceneIndices = [];
        _scenes = [];

        _deferredSceneActions = [];

        Init();

        base.Initialize();
    }

    protected virtual void Init()
    {
    }

    protected sealed override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        EcsScene.Global.TotalGameTime = TimeSpan.Zero;

        Load();

        LoadInitialScenes();
        ProcessDeferredSceneActions();
    }

    protected virtual void Load()
    {
    }

    protected abstract void LoadInitialScenes();

    public void LoadScene<T>(bool isAdditive = false, bool isPersistent = false, string insertBeforeSceneName = null)
        where T : EcsScene, new()
    {
        LoadScene(new T(), isAdditive, isPersistent, insertBeforeSceneName);
    }

    public void LoadScene<T>(T newScene, bool isAdditive = false, bool isPersistent = false, string insertBeforeSceneName = null)
        where T : EcsScene, new()
    {
        LoadScene(typeof(T).Name, newScene, isAdditive, isPersistent, insertBeforeSceneName);
    }

    public void LoadScene<T>(string sceneName, bool isAdditive = false, bool isPersistent = false, string insertBeforeSceneName = null)
        where T : EcsScene, new()
    {
        LoadScene(sceneName, new T(), isAdditive, isPersistent, insertBeforeSceneName);
    }

    public void LoadScene<T>(string sceneName, T newScene, bool isAdditive = false, bool isPersistent = false, string insertBeforeSceneName = null)
        where T : EcsScene, new()
    {
        if (!isAdditive)
        {
            Span<SceneData> scenes = CollectionsMarshal.AsSpan(_scenes);
            foreach ((string removeSceneName, int removeSceneIndex) in _sceneIndices)
            {
                if (!scenes[removeSceneIndex].IsPersistent)
                {
                    UnloadScene(removeSceneName);
                }
            }
        }

        _deferredSceneActions.Add(new(
            sceneName,
            insertBeforeSceneName,
            new(sceneName, newScene, isPersistent),
            SceneActionType.Load));
    }

    private void LoadScene(in DeferredSceneActionEntry deferredSceneAction)
    {
        ref int sceneIndex = ref CollectionsMarshal.GetValueRefOrNullRef(_sceneIndices, deferredSceneAction.SceneName);
        if (!Unsafe.IsNullRef(ref sceneIndex))
        {
            throw new ArgumentException($"Scene \"{deferredSceneAction.SceneName}\" already exists.");
        }

        SceneData sceneData = deferredSceneAction.SceneData.Value;

        sceneData.Scene.LoadScene(EcsScene.Global.TotalGameTime);

        _sceneIndices.Add(sceneData.Name, _scenes.Count);
        _scenes.Add(sceneData);

        MoveScene(in deferredSceneAction);

        EcsScene.Global.EventManager.TriggerEvent(null, new SceneLoadEvent(sceneData.Scene));
    }

    public void MoveSceneToEnd<T>()
        where T : EcsScene
    {
        MoveScene(typeof(T).Name, null);
    }

    public void MoveScene<T, TBefore>()
        where T : EcsScene
        where TBefore : EcsScene
    {
        MoveScene(typeof(T).Name, typeof(TBefore).Name);
    }

    public void MoveScene(string sceneName, string beforeSceneName)
    {
        _deferredSceneActions.Add(new(
            sceneName,
            beforeSceneName,
            null,
            SceneActionType.Move));
    }

    private void MoveScene(in DeferredSceneActionEntry deferredSceneAction)
    {
        string sceneName = deferredSceneAction.SceneName;
        string beforeSceneName = deferredSceneAction.BeforeSceneName;

        if (sceneName == beforeSceneName)
        {
            return;
        }

        ref int sceneIndex = ref CollectionsMarshal.GetValueRefOrNullRef(_sceneIndices, sceneName);
        if (Unsafe.IsNullRef(ref sceneIndex))
        {
            return;
        }

        if (beforeSceneName == null || !_sceneIndices.TryGetValue(beforeSceneName, out int targetSceneIndex))
        {
            targetSceneIndex = _scenes.Count - 1;
        }
        else if (targetSceneIndex > sceneIndex)
        {
            targetSceneIndex--;
        }

        Span<SceneData> scenes = CollectionsMarshal.AsSpan(_scenes);

        if (targetSceneIndex < sceneIndex)
        {
            for (int neighborSceneIndex = sceneIndex - 1; neighborSceneIndex >= targetSceneIndex; neighborSceneIndex--, sceneIndex--)
            {
                ref SceneData neighborScene = ref scenes[neighborSceneIndex];

                _sceneIndices[neighborScene.Name] = sceneIndex;
                (scenes[sceneIndex], scenes[neighborSceneIndex]) = (scenes[neighborSceneIndex], scenes[sceneIndex]);
            }
        }
        else
        {
            for (int neighborSceneIndex = sceneIndex + 1; neighborSceneIndex <= targetSceneIndex; neighborSceneIndex++, sceneIndex++)
            {
                ref SceneData neighborScene = ref scenes[neighborSceneIndex];

                _sceneIndices[neighborScene.Name] = sceneIndex;
                (scenes[sceneIndex], scenes[neighborSceneIndex]) = (scenes[neighborSceneIndex], scenes[sceneIndex]);
            }
        }

        _sceneIndices[sceneName] = targetSceneIndex;
    }

    public bool HasScene<T>()
        where T : EcsScene
    {
        return HasScene(typeof(T).Name);
    }

    public bool HasScene(string sceneName)
    {
        return _sceneIndices.ContainsKey(sceneName);
    }

    public T GetScene<T>()
        where T : EcsScene
    {
        return (T)GetScene(typeof(T).Name);
    }

    public EcsScene GetScene(string sceneName)
    {
        ref int sceneIndex = ref CollectionsMarshal.GetValueRefOrNullRef(_sceneIndices, sceneName);
        if (Unsafe.IsNullRef(ref sceneIndex))
        {
            return null;
        }

        return _scenes[sceneIndex].Scene;
    }

    public void UnloadScene<T>()
        where T : EcsScene
    {
        UnloadScene(typeof(T).Name);
    }

    public void UnloadScene(string sceneName)
    {
        _deferredSceneActions.Add(new(
            sceneName,
            null,
            null,
            SceneActionType.Unload));
    }

    private void UnloadScene(in DeferredSceneActionEntry deferredSceneAction)
    {
        string sceneName = deferredSceneAction.SceneName;

        ref int sceneIndex = ref CollectionsMarshal.GetValueRefOrNullRef(_sceneIndices, sceneName);
        if (Unsafe.IsNullRef(ref sceneIndex))
        {
            return;
        }

        EcsScene.Global.EventManager.TriggerEvent(null, new SceneUnloadEvent(_scenes[sceneIndex].Scene));

        _sceneIndices[_scenes[^1].Name] = sceneIndex;

        _scenes[sceneIndex].Scene.UnloadScene();

        _scenes[sceneIndex] = _scenes[^1];
        _scenes.RemoveAt(_scenes.Count - 1);

        _sceneIndices.Remove(sceneName);
    }

    protected sealed override void UnloadContent()
    {
        Unload();

        Span<SceneData> scenes = CollectionsMarshal.AsSpan(_scenes);

        for (int sceneIndex = 0; sceneIndex < scenes.Length; sceneIndex++)
        {
            EcsScene.Global.EventManager.TriggerEvent(null, new SceneUnloadEvent(scenes[sceneIndex].Scene));

            scenes[sceneIndex].Scene.UnloadScene();
        }

        _scenes.Clear();
        _sceneIndices.Clear();

        EcsScene.Global.UnloadScene();
    }

    protected virtual void Unload()
    {
    }

    private void ProcessDeferredSceneActions()
    {
        Span<DeferredSceneActionEntry> deferredSceneActions = CollectionsMarshal.AsSpan(_deferredSceneActions);

        for (int deferredActionIndex = 0; deferredActionIndex < deferredSceneActions.Length; deferredActionIndex++)
        {
            ref DeferredSceneActionEntry deferredSceneAction = ref deferredSceneActions[deferredActionIndex];

            switch (deferredSceneAction.SceneActionType)
            {
                case SceneActionType.Load:
                    LoadScene(in deferredSceneAction);
                    break;
                case SceneActionType.Move:
                    MoveScene(in deferredSceneAction);
                    break;
                case SceneActionType.Unload:
                    UnloadScene(in deferredSceneAction);
                    break;
            }
        }

        _deferredSceneActions.Clear();
    }

    protected sealed override void Update(GameTime gameTime)
    {
        EcsScene.Global.TotalGameTime = gameTime.TotalGameTime;

        EntityListPool.MonitorPoolLifecycle(gameTime.TotalGameTime);

        ProcessDeferredSceneActions();

        Span<SceneData> scenes = CollectionsMarshal.AsSpan(_scenes);

        EcsScene.Global.ProcessDeferred();
        for (int sceneIndex = 0; sceneIndex < scenes.Length; sceneIndex++)
        {
            scenes[sceneIndex].Scene.ProcessDeferred();
        }

        EcsScene.Global.Update(gameTime);
        for (int sceneIndex = 0; sceneIndex < scenes.Length; sceneIndex++)
        {
            scenes[sceneIndex].Scene.Update(gameTime);
        }

        base.Update(gameTime);
    }

    protected sealed override void Draw(GameTime gameTime)
    {
        EcsScene.Global.TotalGameTime = gameTime.TotalGameTime;

        Span<SceneData> scenes = CollectionsMarshal.AsSpan(_scenes);

        EcsScene.Global.Draw(_spriteBatch, gameTime);
        for (int sceneIndex = 0; sceneIndex < scenes.Length; sceneIndex++)
        {
            scenes[sceneIndex].Scene.Draw(_spriteBatch, gameTime);
        }

        base.Draw(gameTime);
    }
}
