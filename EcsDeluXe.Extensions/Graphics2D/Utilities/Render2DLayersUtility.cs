using EcsDeluXe.Entities;
using EcsDeluXe.Extensions.Graphics2D.Components;
using EcsDeluXe.Extensions.Graphics2D.EventHandlers;
using EcsDeluXe.Scenes;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace EcsDeluXe.Extensions.Graphics2D.Utilities;

public static class Render2DLayersUtility
{
    public static void Initialize(EcsScene scene)
    {
        scene.EntityManager.AddComponentsImmediate(scene.EntityManager.RootEntity, typeof(Render2DLayersComponent));

        Render2DLayersEventHandler.Initialize(scene);
    }

    public static void SetLayer(EcsScene scene, Entity entity, int layerId)
    {
        ref var render2DLayers = ref scene.EntityManager.GetComponent<Render2DLayersComponent>(scene.EntityManager.RootEntity);

        SetLayer(entity, ref render2DLayers, layerId);
    }

    public static void SetLayer(Entity entity, ref Render2DLayersComponent render2DLayers, int layerId)
    {
        Dictionary<Entity, (int, int)> entityLayerMap = render2DLayers.EntityLayerMap;
        if (entityLayerMap.ContainsKey(entity))
        {
            RemoveFromLayer(entity, ref render2DLayers);
        }

        SortedList<int, List<Entity>> entityLayers = render2DLayers.EntityLayers;
        if (!entityLayers.TryGetValue(layerId, out List<Entity> entities))
        {
            entities = [];
            entityLayers.Add(layerId, entities);
        }

        entityLayerMap.Add(entity, (layerId, entities.Count));
        entities.Add(entity);
    }

    public static int? GetLayerId(EcsScene scene, Entity entity)
    {
        ref var render2DLayers = ref scene.EntityManager.GetComponent<Render2DLayersComponent>(scene.EntityManager.RootEntity);

        return GetLayerId(entity, ref render2DLayers);
    }

    public static int? GetLayerId(Entity entity, ref Render2DLayersComponent render2DLayers)
    {
        ref (int LayerId, int) layerMap = ref CollectionsMarshal.GetValueRefOrNullRef(render2DLayers.EntityLayerMap, entity);
        if (Unsafe.IsNullRef(ref layerMap))
        {
            return null;
        }

        return layerMap.LayerId;
    }

    public static void RemoveFromLayer(EcsScene scene, Entity entity)
    {
        ref var render2DLayers = ref scene.EntityManager.GetComponent<Render2DLayersComponent>(scene.EntityManager.RootEntity);

        RemoveFromLayer(entity, ref render2DLayers);
    }

    public static void RemoveFromLayer(Entity entity, ref Render2DLayersComponent render2DLayers)
    {
        Dictionary<Entity, (int, int)> entityLayerMap = render2DLayers.EntityLayerMap;

        ref (int LayerId, int EntityIndex) layerMap = ref CollectionsMarshal.GetValueRefOrNullRef(entityLayerMap, entity);
        if (Unsafe.IsNullRef(ref layerMap))
        {
            return;
        }

        SortedList<int, List<Entity>> entityLayers = render2DLayers.EntityLayers;
        List<Entity> entities = entityLayers[layerMap.LayerId];

        Entity lastEntity = entities[^1];

        entities[layerMap.EntityIndex] = lastEntity;
        entities.RemoveAt(entities.Count - 1);

        entityLayerMap[lastEntity] = (layerMap.LayerId, layerMap.EntityIndex);
        entityLayerMap.Remove(entity);

        if (entities.Count == 0)
        {
            entityLayers.Remove(layerMap.LayerId);
        }
    }
}
