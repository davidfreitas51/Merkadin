using Merkadin.Interfaces;

namespace Merkadin.Models.Options;

public class RegisterMarketsOption() : IMenuOption
{
    public string Title => "Cadastrar novo mercado";

    public Task ExecuteAsync()
    {
        throw new NotImplementedException();
    }
}