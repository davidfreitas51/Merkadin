using Merkadin.Interfaces;

namespace Merkadin.Models.Options;

public class CreateShoppingListOption() : IMenuOption
{
    public string Title => "Criar lista de compras";

    public Task ExecuteAsync()
    {
        throw new NotImplementedException();
    }
}