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
        Console.WriteLine(@"          ____");
        Console.WriteLine(@"        ,'  , `.                        ,-.");
        Console.WriteLine(@"      ,-+-,.' _ |                    ,--/ /|                 ,---,  ,--,");
        Console.WriteLine(@"   ,-+-. ;   , ||           __  ,-.,--. :/ |               ,---.'|,--.'|         ,---,");
        Console.WriteLine(@" ,--.'|'   |  ;|         ,' ,'/ /|:  : ' /                |   | :|  |,      ,-+-. /  |");
        Console.WriteLine(@"|   |  ,', |  ':  ,---.  '  | |' ||  '  /    ,--.--.      |   | |`--'_     ,--.'|'   |");
        Console.WriteLine(@"|   | /  | |  || /     \ |  |   ,''  |  :   /       \   ,--.__| |,' ,'|   |   |  ,""' |");
        Console.WriteLine(@"'   | :  | :  |,/    /  |'  :  /  |  |   \ .--.  .-. | /   ,'   |'  | |   |   | /  | |");
        Console.WriteLine(@";   . |  ; |--'.    ' / ||  | '   '  : |. \ \__\/: . ..   '  /  ||  | :   |   | |  | |");
        Console.WriteLine(@"|   : |  | ,   '   ;   /|;  : |   |  | ' \ \,"".--.; |'   ; |:  |'  : |__ |   | |  |/");
        Console.WriteLine(@"|   : '  |/    '   |  / ||  , ;   '  : |--'/  /  ,.  ||   | '/  '|  | '.'||   | |--'");
        Console.WriteLine(@";   | |`-'     |   :    | ---'    ;  |,'  ;  :   .'   \   :    :|;  :    ;|   |/");
        Console.WriteLine(@"|   ;/          \   \  /          '--'    |  ,     .-./\   \  /  |  ,   / '---'");
        Console.WriteLine(@"'---'            `----'                    `--`---'     `----'    ---`-'");
    }
}
