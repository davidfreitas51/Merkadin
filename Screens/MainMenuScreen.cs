using Merkadin.Interfaces;
using Merkadin.Models.Options;
using Spectre.Console;

namespace Merkadin.Screens;

public class MainMenu()
{
    public async Task ExecuteAsync()
    {
        var options = new List<IMenuOption>{
            new CreateShoppingListOption(),
            new RegisterProductsOption(),
            new RegisterMarketsOption(),
        };

        while (true)
        {
            PrintLogo();

            var option = AnsiConsole.Prompt(
                new SelectionPrompt<IMenuOption>()
                    .Title("O que deseja fazer?")
                    .AddChoices(options)
                    .UseConverter(x => x.Title));

            await option.ExecuteAsync();
        }
    }

    private void PrintLogo()
    {

        var banner = """
     /$$      /$$                     /$$                       /$$ /$$
    | $$$    /$$$                    | $$                      | $$|__/
    | $$$$  /$$$$  /$$$$$$   /$$$$$$ | $$   /$$  /$$$$$$   /$$$$$$$ /$$ /$$$$$$$
    | $$ $$/$$ $$ /$$__  $$ /$$__  $$| $$  /$$/ |____  $$ /$$__  $$| $$| $$__  $$
    | $$  $$$| $$| $$$$$$$$| $$  \__/| $$$$$$/   /$$$$$$$| $$  | $$| $$| $$  \ $$
    | $$\  $ | $$| $$_____/| $$      | $$_  $$  /$$__  $$| $$  | $$| $$| $$  | $$
    | $$ \/  | $$|  $$$$$$$| $$      | $$ \  $$|  $$$$$$$|  $$$$$$$| $$| $$  | $$
    |__/     |__/ \_______/|__/      |__/  \__/ \_______/ \_______/|__/|__/  |__/
    """;


        var panel = new Panel(
            new Markup($"[green]{Markup.Escape(banner)}[/]")
        )
        {
            Border = BoxBorder.Rounded,
            BorderStyle = new Style(Color.Red),
            Padding = new Padding(2, 1),
            Expand = false,
        };

        panel.BorderColor(Color.Red);

        AnsiConsole.Write(
            Align.Center(panel)
        );
    }
}
