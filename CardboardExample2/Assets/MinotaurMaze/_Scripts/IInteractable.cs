namespace Ftn.MinotaurMaze
{
    public interface IInteractable
    {
        bool Available { get; }
        void Interact();
    }
}
