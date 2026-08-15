using Merkadin.Interfaces;

namespace Merkadin.Models.Options;

public class RegisterProductsOption() : IMenuOption
{
    public string Title => "Cadastrar novo produto";

    public Task ExecuteAsync()
    {
        throw new NotImplementedException();
    }
}