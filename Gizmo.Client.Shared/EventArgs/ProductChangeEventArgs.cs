namespace Gizmo.Client;

/// <summary>
/// Server data change args.
/// </summary>
public sealed class ProductChangeEventArgs : ModificationEventArgs
{
    public ProductChangeEventArgs(int entityId, ModificationType modificationType) : base(entityId, modificationType)
    {
    }
}
