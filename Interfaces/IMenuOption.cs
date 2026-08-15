namespace Merkadin.Interfaces;

public interface IMenuOption{
    string Title { get; }
    Task ExecuteAsync(); 
}