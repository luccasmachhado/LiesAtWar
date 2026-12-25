namespace LiesAtWar.Models.States.HierarchyNodes;

// Árvore genérica: serve para State, Unit, Industry, Policy, Navy, AirForce...
public abstract class HierarchyNode<T> where T : HierarchyNode<T>
{
    private readonly List<T> _children = new();

    public Guid Id { get; } = Guid.NewGuid();
    public T? Parent { get; private set; }
    public IReadOnlyList<T> Children => _children;

    public void Attach(T child)
    {
        ArgumentNullException.ThrowIfNull(child);
        if (child.Parent == this) return;

        for (T? node = (T)this; node is not null; node = node.Parent)
            if (node == child)
                throw new InvalidOperationException("A hierarquia não pode ter ciclos.");

        if (!CanAttach(child))
            throw new InvalidOperationException($"{GetType().Name} não aceita {child.GetType().Name}.");

        if (child.Parent is not null && !child.Parent.Detach(child))
            throw new InvalidOperationException("Não é possível remover do pai atual.");

        _children.Add(child);
        HierarchyNode<T> added = child;
        added.Parent = (T)this;
    }

    public bool Detach(T child)
    {
        if (!_children.Contains(child) || !CanDetach(child)) return false;

        _children.Remove(child);
        HierarchyNode<T> removed = child;
        removed.Parent = null;
        return true;
    }

    protected virtual bool CanAttach(T child) => true;
    protected virtual bool CanDetach(T child) => true;
}