using System;
using UnityEngine;

/// <summary>
/// Base class used for any identifiable entity that exists within the game. An identifiable entity is one who has an int Id property.
/// Handles binding, storing and wrapping the data model, as well as registering and unregistering entity references in the registry.
/// Provides an OnBind virtual function that can be overriden for custom cases where logic has to happen relating to the entity immediately after it has been bound, such as spawning particles, a light source, etc...
/// </summary>
/// <typeparam name="TModel">The class that contains the data required to reconstruct this entity instance.</typeparam>

public abstract class EntityBehaviour<TModel> : MonoBehaviour, IEntity<TModel>, IFindable
    where TModel : EntityData
{
    protected TModel Model { get; private set; }
    protected EntityRegistry Registry { get; private set; }
    public int Id => Model.Id;

    public void Bind(TModel model, WorldContext context)
    {
        if (Model != null) throw new InvalidOperationException($"{name} is already bound to entity Id {Id}!");
        
        Model = model;
        Registry = context.Registry;

        if (Registry == null)
        {
            Debug.LogError($"{name}: entity tried to bind but no registry object exists! Check the WorldContext object.");
            return;
        }
        
        Registry.Register(this);
        OnBind(context);
    }
    
    /// <summary>
    /// Code to run immediately after the binding of the data model for this Entity instance to the instance itself.
    /// </summary>
    /// <param name="context">Data about the save.</param>
    protected virtual void OnBind(WorldContext context) {}

    protected void OnDestroy()
    {
        Registry?.Unregister(this);
        AfterDestroyed();
    }
    
    /// <summary>
    /// Code to run immediately after Unity calls OnDestroy and unregisters this entity.
    /// </summary>
    protected virtual void AfterDestroyed() {}
}
