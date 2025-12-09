// Jacqueline Warner-Smith
// A00333799

// TEXT WRAPPING IS HIGHLY RECOMMENDED FOR VIEWING THIS CODE PROPERLY.
// Go to your IDE's settings and enable word wrap for optimal experience.

// Hello! This game was originally going to be very lore-heavy and have a vibe similar to Dragon Quest and a more PG-rated Baldur's Gate III, but it ended up being so ambitious that I actually gave myself writer's block. I essentially nuked the whole project and rebuilt it on the night before it was due, simply because I was so overwhelmed by my grand plans. Terrible decision, by the way, but I AM way more satisfied with this than I was with the mess I made with my original idea. My brain was seriously on fire, trying to finish it and have the story make sense. I DO want to complete my original idea, of course, but it will need a lot more time and more experience than I currently have. As such, I deeply apologize that this code is likely not as polished as it could be. I'm going to continue working on it for the showcase on December 4th. I hope you still enjoy this, though!

using System.Text;
using System.Xml.Linq;

namespace TheLostTreasure
{
    class TextAdventure
    {
        // *%* GLOBAL VARIABLES *%*
        static class Player
        {
            public static string playerName { get; set; } // "get; set;" creates a hidden field for this variable, allowing it to be accessed and modified within other methods. It's essentially a read-write feature for a variable.
            public static int playerHealth { get; set; } = 100;
            public static bool hasKey { get; set; } = false;
            public static bool hasTorch { get; set; } = false;
            public static bool visitedJungle { get; set; } = false;
            public static bool foundCave { get; set; } = false;
            public static bool damageInCave { get; set; } = false;
            public static bool foundVillage { get; set; } = false;
            public static bool hasAmulet { get; set; } = false;
            public static bool heardOfElder { get; set; } = false;
            public static bool treasureFound { get; set; } = false;
            public static string[] playerInventory { get; set; } = new string[3];
            public static int itemCount { get; set; } = 0;
        }

        // *%* CONSOLE COLOURS *%*
        static readonly ConsoleColor DefaultColour = Console.ForegroundColor; // This stores the default console colour so it can be reverted back to it after changing colours. "readonly" means this variable cannot be modified after being initialized.
        static readonly ConsoleColor CharacterColour = ConsoleColor.Green;
        static readonly ConsoleColor NpcColour = ConsoleColor.Cyan;
        static readonly ConsoleColor ItemColour = ConsoleColor.Red;
        static readonly ConsoleColor LocationColour = ConsoleColor.Yellow;
        static readonly ConsoleColor InputColour = ConsoleColor.Magenta;

        // *%* METHOD TO SIMPLIFY COLOURING TEXT *%*
        static void WriteColoured(string text, ConsoleColor color) // This will write text in a specified colour, then revert back to the default console colour.
        {
            Console.ForegroundColor = color;
            Console.Write(text);
            Console.ForegroundColor = DefaultColour;
        }

        // *%* COLOUR REFERENCE *%*
        static void OGCol() // This and the one below are here because I had trouble figuring out how to make NameChara() work for player inputs.
        {
            Console.ForegroundColor = DefaultColour;
        }
        static void CharaCol()
        {
            Console.ForegroundColor = CharacterColour;
        }
        static void NameChara() => WriteColoured(Player.playerName, CharacterColour); // This uses an expression-bodied member (=>) to simplify the method into a single line. This makes it so that I don't have to write WriteColoured(...) every time I want to write something in a specific colour. Instead, I can just use this new method I've created, which is much clearer and more succinct.
        static void NameElder() => WriteColoured("Village Elder", NpcColour);
        static void ItemKey() => WriteColoured("Key", ItemColour);
        static void ItemTorch() => WriteColoured("Torch", ItemColour);
        static void ItemTorches() => WriteColoured("Torches", ItemColour);
        static void ItemAmulet() => WriteColoured("Amulet", ItemColour);
        static void ItemLostTreasure() => WriteColoured("Lost Treasure", ItemColour);
        static void LocIsland() => WriteColoured("Island", LocationColour);
        static void LocBeach() => WriteColoured("Beach", LocationColour);
        static void LocJungle() => WriteColoured("Jungle", LocationColour);
        static void LocCave() => WriteColoured("Cave", LocationColour);
        static void LocVillage() => WriteColoured("Village", LocationColour);
        static void LocTemple() => WriteColoured("Temple", LocationColour);
        static void InputAny() => WriteColoured("any key", InputColour);
        static void InputEnter() => WriteColoured("Enter", InputColour);
        static void InputQ() => WriteColoured("Q", InputColour);
        static void Input1() => WriteColoured("1", InputColour);
        static void Input2() => WriteColoured("2", InputColour);
        static void Input3() => WriteColoured("3", InputColour);
        static void Input4() => WriteColoured("4", InputColour);
        static void Input5() => WriteColoured("5", InputColour);

        // *%* GAME ESSENTIALS *%*
        static void TitleScreen()
        {
            // The is the title screen of the game. Credit goes to patorjk.com for the ASCII art generator.
            Console.Clear();
            Console.WriteLine("ooooooooooooo oooo                       ooooo                               .     ");
            Console.WriteLine("8'   888   `8 `888                       `888'                             .o8     ");
            Console.WriteLine("     888       888 .oo.    .ooooo.        888          .ooooo.   .oooo.o .o888oo   ");
            Console.WriteLine("     888       888P\"Y88b  d88' `88b       888         d88' `88b d88(\"8   888       ");
            Console.WriteLine("     888       888   888  888ooo888       888         888   888 `\"Y88b.    888     ");
            Console.WriteLine("     888       888   888  888    .o       888       o 888   888 o.  )88b   888 .   ");
            Console.WriteLine("    o888o     o888o o888o `Y8bod8P'      o888ooooood8 `Y8bod8P' 8\"\"888P'   \"888\"   ");
            Console.WriteLine("                                                                                   ");
            Console.WriteLine("                                                                                   ");
            Console.WriteLine("                                                                                   ");
            Console.WriteLine("ooooooooooooo                                                                      ");
            Console.WriteLine("8'   888   `8                                                                      ");
            Console.WriteLine("     888      oooo d8b  .ooooo.   .oooo.    .oooo.o oooo  oooo  oooo d8b  .ooooo.  ");
            Console.WriteLine("     888      `888\"\"8P d88' `88b `P  )88b  d88(  \"8 `888  `888  `888\"\"8P d88' `88b ");
            Console.WriteLine("     888       888     888ooo888  .oP\"888  `\"Y88b.   888   888   888     888ooo888 ");
            Console.WriteLine("     888       888     888    .o d8(  888  o.  )88b  888   888   888     888    .o ");
            Console.WriteLine("    o888o     d888b    `Y8bod8P' `Y888\"\"8o 8\"\"888P'  `V88V\"V8P' d888b    `Y8bod8P' ");
            Console.WriteLine("                                                                                   ");
            Console.WriteLine("                                                                                   ");
            Console.WriteLine("                                                                                   ");
            Console.WriteLine();
            Console.Write("Press "); InputAny(); Console.Write(" to start your adventure, or press "); InputQ(); Console.Write(" to end the game.");
            KeyOrQuit();
        }
        static void KeyOrQuit() // This is to allow the player to quit the game at any time (unless the player has been prompted to input a choice.)
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            if (keyInfo.Key == ConsoleKey.Q)
            {
                Console.Clear();
                Console.WriteLine("You have chosen to end your adventure. Farewell, brave soul!");
                Environment.Exit(0);
            }
        }
        static void LogStatus()
        {
            if (string.IsNullOrWhiteSpace(Player.playerName))
            {
                throw new ArgumentException("Player.playerName cannot be null or empty.");
            }

            // File name based on playerName
            string fileName = $"{Player.playerName}.csv";

            // Escape CSV fields if necessary (commas, quotes, newlines)
            string EscapeCsv(string s)
            {
                if (string.IsNullOrEmpty(s))
                    return "";

                if (s.Contains(",") || s.Contains("\"") || s.Contains("\n"))
                {
                    return $"\"{s.Replace("\"", "\"\"")}\"";
                }
                return s;
            }

            // Prepare inventory items (up to 3)
            string[] inventory = Player.playerInventory ?? new string[3];
            // Ensure length is exactly 3
            string[] inventoryPadded = new string[3];
            for (int i = 0; i < 3; i++)
            {
                inventoryPadded[i] = i < inventory.Length ? inventory[i] ?? "" : "";
            }

            // Build CSV line with all player data
            var csvFields = new string[]
            {
            EscapeCsv(Player.playerName),
            Player.playerHealth.ToString(),
            Player.hasKey.ToString(),
            Player.hasTorch.ToString(),
            Player.visitedJungle.ToString(),
            Player.foundCave.ToString(),
            Player.damageInCave.ToString(),
            Player.foundVillage.ToString(),
            Player.hasAmulet.ToString(),
            Player.heardOfElder.ToString(),
            Player.treasureFound.ToString(),
            EscapeCsv(inventoryPadded[0]),
            EscapeCsv(inventoryPadded[1]),
            EscapeCsv(inventoryPadded[2]),
            Player.itemCount.ToString()
            };

            string csvLine = string.Join(",", csvFields);

            // Append the CSV line to the file (creates file if it doesn't exist)
            File.AppendAllText(fileName, csvLine + Environment.NewLine, Encoding.UTF8);
        }
        static void ChooseName() // This will allow the player to enter their name.
        {
            while (true)
            {
                CharaCol(); string input = Console.ReadLine()?.Trim(); OGCol();

                if (string.IsNullOrEmpty(input))
                {
                    Console.Write("There is no need to be nervous, child. Please, tell me your name. ");
                    continue;
                }
                Player.playerName = input;
                NameChara();
                Console.Write("... It is a perfect name for one so heroic and determined.");
                KeyOrQuit();
                break;
            }
        }
        static void AddItem(string itemName) // This will add items to the player's inventory and increment the itemCount to prevent the array from breaking the game.
        {
            if (Player.itemCount >= Player.playerInventory.Length)
            {
                Console.Write("Your inventory is full. You cannot carry more items.");
                return;
            }

            Player.playerInventory[Player.itemCount++] = itemName;

            switch (itemName)
            {
                case "Key":
                    Player.hasKey = true;
                    Console.Write("\nYou have acquired a "); WriteColoured(itemName, ItemColour); Console.Write(".");
                    KeyOrQuit();
                    break;
                case "Torch":
                    Player.hasTorch = true;
                    Console.Write("\nYou decide to take one.");
                    KeyOrQuit();
                    Console.Write("\nYou have acquired a "); WriteColoured(itemName, ItemColour); Console.Write(".");
                    KeyOrQuit();
                    break;
                case "Amulet":
                    Player.hasAmulet = true;
                    Console.Write("\nYou have acquired an "); WriteColoured(itemName, ItemColour); Console.Write(".");
                    KeyOrQuit();
                    break;
            }
        }
        static void DisplayStatus() // This will display the player's stats at the end of the game.
        {
            Console.Write("Player: "); NameChara();
            Console.WriteLine($"\nHealth: {Player.playerHealth}");
            Console.WriteLine("Inventory:");
            for (int i = 0; i < Player.itemCount; i++)
            {
                WriteColoured($"- {Player.playerInventory[i]}\n", ItemColour);
            }
        }
        static void TakeDamage() // This will alert the player that they've taken damage.
        {
            Player.playerHealth -= 20;
            Console.Write($"\nYou took 20 damage! Current health: {Player.playerHealth}");
            KeyOrQuit();

            if (Player.playerHealth <= 0)
            {
                GameOver();
            }
        }
        static void GameOver() // This will alert the player that they've died.
        {
            Console.Clear();
            Console.Write("You have perished on your quest...");
            EndGame(false);
        }
        static void ResetGame() // This will reset all of the stats in the game so the player can have a fresh start.
        {
            Player.playerHealth = 100;
            Player.hasKey = false;
            Player.hasTorch = false;
            Player.visitedJungle = false;
            Player.foundCave = false;
            Player.damageInCave = false;
            Player.foundVillage = false;
            Player.hasAmulet = false;
            Player.heardOfElder = false;
            Player.treasureFound = false;
            Player.itemCount = 0;
            Player.playerInventory = new string[3];
        }

        // *%* SCENES *%*
        static void StartGame()
        {
            Console.Clear();
            Console.Write("Before we begin your journey, allow me to inform you that you may progress through text by pressing "); InputAny(); Console.Write(" except "); InputQ(); Console.Write("."); // Yes, this way of writing code is insanely messy. I wish I could have concatenated the coloured words instead, but I couldn't get it to work. :(
            KeyOrQuit();
            Console.Write("\nExcellent work, dear child. If you ever want to immediately end your quest, you may press "); InputQ(); Console.Write(".");
            KeyOrQuit();
            Console.Write("\nNow, let us begin..."); // I decided to use "Console.Write()" and "\n" instead of "Console.WriteLine()" for a couple of reasons: the first reason is the all of the coloured words, and the second reason is that I didn't like how it looked when the | for the player input looked unless it was at the end of the written line. I don't know how well I'm explaining this.
            KeyOrQuit();
            Console.Write("\n\nBrave adventurer... What is your name? ");
            ChooseName();
            Console.Write("\nWelcome to your adventure, "); NameChara(); Console.Write(". Your task is thus: find the "); ItemLostTreasure(); Console.Write(", hidden somewhere on this "); LocIsland(); Console.Write(".");
            KeyOrQuit();
            Console.Write("\nAt certain intervals, you will be prompted to choose which action you would like to take.");
            KeyOrQuit();
            Console.Write("\nTo make these choices, simply type the number of the choice you wish to make and press "); InputEnter(); Console.Write(".");
            KeyOrQuit();
            Console.Write("\nBe wary, however... You may make the wrong choice, and you could get hurt. Sustain enough damage, and you will perish.");
            KeyOrQuit();
            Console.Write("\nGood luck, "); NameChara(); Console.Write(". May fortune smile upon you.");
            KeyOrQuit();
            Scene1_Beach();
            return; // This will exit the current scene after the transition, so it doesn't get caught in a loop.
        }
        static void Scene1_Beach()
        {
            Console.Clear();

            if (!Player.visitedJungle) // This will check if the player has visited the Jungle. Otherwise, the player will wake up on the beach.
            {
                Console.Write("You wake up on a mysterious "); LocBeach(); Console.Write(", the waves gently lapping at your feet.");
            }
            else
            {
                Console.Write("You've returned to the "); LocBeach(); Console.Write(". The waves continue to gently lap at the shore.");
            }
            KeyOrQuit();

            while (true)
            {
                Console.WriteLine("\n\nWhat would you like to do?");
                Input1(); Console.Write(". Save your game"); Console.WriteLine();
                Input2(); Console.Write(". Explore the "); LocJungle(); Console.WriteLine();
                Input3(); Console.Write(". Search the "); LocBeach(); Console.WriteLine();

                Console.Write("Enter your choice: ");
                CharaCol(); string choice = Console.ReadLine().Trim(); OGCol();

                switch (choice)
                {
                    case "1":
                        LogStatus();
                        Console.Write("\nYour game has been saved.");
                        KeyOrQuit();
                        break;
                    case "2":
                        Scene2_Jungle();
                        return;
                    case "3":
                        Scene2_BeachSearch();
                        return;
                    default:
                        Console.Write("Invalid input!");
                        break;
                }
            }
        }
        static void Scene2_Jungle()
        {
            Console.Clear();
            Console.Write("You venture into the dense "); LocJungle(); Console.Write(". The canopy blocks most of the sunlight.");
            Player.visitedJungle = true;
            KeyOrQuit();
            Console.Write("\nYou see a faint glow deeper in the trees...");
            KeyOrQuit();

            while (true)
            {
                Console.WriteLine("\n\nWhat do you do?");
                Input1(); Console.Write(". Save your game"); Console.WriteLine();
                Input2(); Console.Write(". Investigate the glow"); Console.WriteLine();
                Input3(); Console.Write(". Explore the "); LocJungle(); Console.WriteLine();
                Input4(); Console.Write(". Turn back to the "); LocBeach();
                if (Player.foundCave)
                {
                    Console.WriteLine(); Input5(); Console.Write(". Explore the "); LocCave();
                }

                Console.Write("\nEnter your choice: ");
                CharaCol(); string choice = Console.ReadLine().Trim(); OGCol();

                switch (choice)
                {
                    case "1":
                        LogStatus();
                        Console.Write("\nYour game has been saved.");
                        KeyOrQuit();
                        break;
                    case "2":
                        Console.Write("\nAs you approach the glow, you find several "); ItemTorches(); Console.Write(" set in sconces hanging from the trees.");
                        KeyOrQuit();

                        if (Player.hasTorch)
                        {
                            Console.Write("\nYou already have a "); ItemTorch(); Console.Write(".");
                            KeyOrQuit();
                            break;
                        }
                        else
                        {
                            AddItem("Torch");
                            Console.Write("\nThe light from the "); ItemTorch(); Console.Write(" is warm and comforting.");
                            KeyOrQuit();

                            Console.Write("\nSo much so that it draws you in...");
                            KeyOrQuit();

                            while (true)
                            {
                                Console.WriteLine("\n\nWhat do you do?");
                                Input1(); Console.WriteLine(". Touch the flame");
                                Input2(); Console.WriteLine(". Resist the allure");

                                Console.Write("Enter your choice: ");
                                CharaCol(); string torchChoice = Console.ReadLine().Trim(); OGCol();

                                if (torchChoice == "1")
                                {
                                    Console.Write("\nYou touch the beautiful flame... and immediately drop the torch, startled by the heat.");
                                    KeyOrQuit();
                                    Console.Write("\nThe flame of the torch lands against your leg! It burns you!");
                                    KeyOrQuit();
                                    TakeDamage();
                                    Console.Write("\nYou pick your torch back up and decide to press onward...");
                                    KeyOrQuit();
                                    break;
                                }
                                else if (torchChoice == "2")
                                {
                                    Console.Write("\nYou manage to regain your focus. Time to press onward...");
                                    KeyOrQuit();
                                    break;
                                }
                                else
                                {
                                    Console.Write("Invalid input!");
                                    continue;
                                }
                            }
                        }
                        break;
                    case "3":
                        if (Player.foundCave)
                        {
                            Console.Write("\nYou explore the "); LocJungle(); Console.Write(" thoroughly, but there's nothing else of note in the area.");
                            KeyOrQuit();
                            break;
                        }
                        else
                        {
                            Console.Write("\nYou explore the "); LocJungle(); Console.Write(", getting bitten by bugs along the way.");
                            KeyOrQuit();
                            Console.Write("\nEventually, you come across a dark, menacing "); LocCave(); Console.Write(", the inky blackness inviting you to explore...");
                            KeyOrQuit();
                            if (Player.hasTorch)
                            {
                                Console.Write("\nIt's a good thing you have a "); ItemTorch(); Console.Write(" to help light your way.");
                            }
                            else
                                Console.Write("\nYou'll probably have a hard time finding your way around without a light.");
                            KeyOrQuit();
                            Console.Write("\nYou can now go to the Cave!");
                            KeyOrQuit();
                            Player.foundCave = true;
                            break;
                        }

                    case "4":
                        Console.Write("\nYou decide to go back to the ");
                        LocBeach();
                        Console.WriteLine(".");
                        Scene1_Beach();
                        return;
                    case "5":
                        if (!Player.foundCave)
                        {
                            Console.Write("Invalid input!");
                            KeyOrQuit();
                        }
                        else
                        {
                            Console.Write("\nYou decide to explore the "); LocCave(); Console.Write(".");
                            KeyOrQuit();
                            Scene3_Cave();
                            return;
                        }
                        break;
                    default:
                        Console.Write("Invalid input!");
                        break;
                }
            }
        }
        static void Scene3_Cave()
        {
            Console.Clear();
            if (!Player.hasTorch)
            {
                Console.Write("You decide to explore the dark "); LocCave(); Console.Write(", but soon find yourself lost and disoriented.");
                KeyOrQuit();
                TakeDamage();
                Console.Write("\nWithout a light source, you stumble in the darkness and decide to retreat.");
                KeyOrQuit();
                Scene2_Jungle();
                return;
            }
            Console.Write("With your "); ItemTorch(); Console.Write(" lighting the way, you carefully enter the "); LocCave(); Console.Write(".");
            KeyOrQuit();
            Console.Write("\nThe walls glisten with moisture, and you hear the distant drip of water echoing through the cavern.");
            KeyOrQuit();

            while (true)
            {
                Console.WriteLine("\n\nWhat would you like to do?");
                Input1(); Console.Write(". Save your game"); Console.WriteLine();
                Input2(); Console.Write(". Explore deeper into the "); LocCave(); Console.WriteLine();
                Input3(); Console.Write(". Search for hidden passages"); Console.WriteLine();
                Input4(); Console.Write(". Return to the "); LocJungle(); Console.WriteLine();

                Console.Write("Enter your choice: ");
                CharaCol(); string choice = Console.ReadLine().Trim(); OGCol();

                // All the cool kids are putting if/else statements inside their switch cases, didn't you know that??? (this is a joke, i have no idea what the cool kids are doing)
                switch (choice)
                {
                    case "1":
                        LogStatus();
                        Console.Write("\nYour game has been saved.");
                        KeyOrQuit();
                        break;
                    case "2":
                        Console.Write("\nYou venture deeper and find ancient markings on the walls.");
                        KeyOrQuit();

                        if (!Player.damageInCave)
                        {
                            Console.Write("\nSuddenly, the ground beneath you shifts!");
                            KeyOrQuit();
                            TakeDamage();
                            Console.Write("\nYou manage to steady yourself... That was frightening.");
                            KeyOrQuit();
                            Player.damageInCave = true; // This is to prevent the scene from happening again.
                        }

                        Console.Write("\nThere's a circular groove in the wall...");
                        KeyOrQuit();

                        if (Player.hasAmulet)
                        {
                            Console.Write("\nYou realize that the groove is the same shape and size as the "); ItemAmulet(); Console.Write(" that you got in the "); LocVillage(); Console.Write("!");
                            KeyOrQuit();
                            Console.Write("\nYou insert the "); ItemAmulet(); Console.Write(" into the groove...");
                            KeyOrQuit();
                            Console.Write("\nWith a click, the wall shifts back and reveals a secret chamber!");
                            KeyOrQuit();
                            Scene4_TreasureRoom();
                            return;
                        }
                        else
                        {
                            Console.Write("\nWhat could this be for...?");
                            KeyOrQuit();
                        }
                        break;

                    case "3":
                        Console.Write("\nYou search carefully and discover a mysterious door embedded in the wall.");
                        KeyOrQuit();

                        if (Player.hasKey)
                        {
                            Console.Write("\nYou have the "); ItemKey(); Console.Write(" to open the door.");
                            KeyOrQuit();
                            Console.WriteLine("\n\nWhat do you want to do?");
                            Input1(); Console.WriteLine(". Open the door");
                            Input2(); Console.WriteLine(". Leave the door and explore elsewhere");

                            while (true)
                            {
                                Console.Write("Enter your choice: ");
                                CharaCol(); string doorChoice = Console.ReadLine().Trim(); OGCol();

                                if (doorChoice == "1")
                                {
                                    Console.Write("\nYou use the "); ItemKey(); Console.Write(" to unlock the door. It creaks open, revealing a hidden chamber.");
                                    KeyOrQuit();
                                    Scene4_TreasureRoom();
                                    return;
                                }
                                else if (doorChoice == "2")
                                {
                                    Console.WriteLine("\nYou decide not to open the door and continue exploring the "); LocCave(); Console.Write(".");
                                    KeyOrQuit();
                                    break;
                                }
                                else
                                {
                                    Console.Write("Invalid input!");
                                }
                            }
                        }
                        else
                        {
                            Console.Write("\nThe door is locked tight. You need a "); ItemKey(); Console.Write(" to open it.");
                            KeyOrQuit();
                        }
                        break;

                    case "4":
                        Console.Write("\nYou decide to return to the "); LocJungle(); Console.Write(".");
                        KeyOrQuit();
                        Scene2_Jungle();
                        return;

                    default:
                        Console.Write("Invalid input!");
                        break;
                }
            }
        }
        static void Scene2_BeachSearch()
        {
            Console.Clear();
            Console.Write("As you walk along the shore, you hear seagulls calling and see them circling the water.");
            KeyOrQuit();

            if (!Player.hasKey)
            {
                Console.Write("\nYou notice something shiny half-buried in the sand.");
                KeyOrQuit();
            }

            while (true)
            {
                Console.WriteLine("\n\nWhat would you like to do?");
                Input1(); Console.Write(". Save your game"); Console.WriteLine();
                Input2(); Console.Write(". Return to the "); LocBeach(); Console.WriteLine();
                if (!Player.foundVillage)
                {
                    Input3(); Console.WriteLine(". Explore further along the shore");
                }
                else
                {
                    Input3(); Console.Write(". Go to the "); LocVillage(); Console.WriteLine();
                }
                if (!Player.hasKey)
                {
                    Input4(); Console.WriteLine(". Dig in the sand.");
                }
                Console.Write("Enter your choice: "); CharaCol(); string choice = Console.ReadLine().Trim(); OGCol();

                switch (choice)
                {
                    case "1":
                        LogStatus();
                        Console.Write("\nYour game has been saved.");
                        KeyOrQuit();
                        break;
                    case "2":
                        Console.Write("\nYou return to the center of the "); LocBeach(); Console.Write(".");
                        KeyOrQuit();
                        Scene1_Beach();
                        return;
                    case "3":
                        if (!Player.foundVillage)
                        {
                            Console.Write("\nYou explore further along the shore and discover a small "); LocVillage(); Console.Write(" nestled between the "); LocBeach(); Console.Write(" and the "); LocJungle(); Console.Write(".");
                            Player.foundVillage = true;
                            KeyOrQuit();
                            continue;
                        }
                        else
                        {
                            Console.Write("\nYou decide to visit the "); LocVillage(); Console.Write(".");
                            Scene3_Village();
                            return;
                        }
                    case "4":
                        if (!Player.hasKey)
                        {
                            Console.Write("\nYou dig carefully and uncover an old "); ItemKey(); Console.Write(".");
                            KeyOrQuit();
                            AddItem("Key");
                            continue;
                        }
                        else
                        {
                            Console.Write("Invalid input!");
                            continue;
                        }
                    default:
                        Console.Write("Invalid input!");
                        continue;
                }
            }
        }
        static void Scene3_Village()
        {
            Console.Clear();
            Console.Write("You arrive at a small "); LocVillage(); Console.Write(" nestled between the "); LocJungle(); Console.Write(" and the "); LocBeach(); Console.Write(".");
            KeyOrQuit();

            if (!Player.heardOfElder)
            {
                Console.Write("\nWhen you ask the villagers whether they know someone who would know stories of the "); ItemLostTreasure(); Console.Write(", they point you towards the "); NameElder(); Console.Write(".");
                KeyOrQuit();
                Player.heardOfElder = true;
            }

            while (true)
            {
                Console.WriteLine("\n\nWhat would you like to do?");
                Input1(); Console.Write(". Save your game"); Console.WriteLine();
                Input2(); Console.Write(". Speak with the "); NameElder(); Console.WriteLine();
                Input3(); Console.WriteLine(". Explore the marketplace");
                Input4(); Console.Write(". Leave the "); LocVillage(); Console.WriteLine();

                Console.Write("Enter your choice: ");
                CharaCol(); string choice = Console.ReadLine().Trim(); OGCol();

                switch (choice)
                {
                    case "1":
                        LogStatus();
                        Console.Write("\nYour game has been saved.");
                        KeyOrQuit();
                        break;
                    case "2":
                        Console.Write("\nThe "); NameElder(); Console.Write(" tells you about a hidden "); LocTemple(); Console.Write(" at the end of a "); LocCave(); Console.Write(" where the "); ItemLostTreasure(); Console.Write(" might be kept.");
                        KeyOrQuit();
                        Console.Write("\nHe warns that only those with the "); ItemKey(); Console.Write(" can enter.");
                        KeyOrQuit();

                        if (!Player.hasKey)
                        {
                            Console.Write("\nYou realize you need to find the "); ItemKey(); Console.Write(" before you can find the "); ItemLostTreasure(); Console.Write(".");
                            KeyOrQuit();
                        }
                        break;
                    case "3":
                        if (Player.hasAmulet)
                        {
                            Console.Write("\nYou've already acquired the "); ItemAmulet(); Console.Write(". Nothing else catches your interest.");
                            KeyOrQuit();
                            break;
                        }
                        else
                        {
                            Console.Write("\nAt the marketplace, you find a vendor selling a strange amulet.");
                            KeyOrQuit();
                            Console.Write("\nYou decide to take it with you.");
                            KeyOrQuit();
                            AddItem("Amulet");
                            break;
                        }
                    case "4":
                        Console.Write("\nYou leave the "); LocVillage(); Console.Write(" and decide to head into the "); LocJungle(); Console.Write(".");
                        KeyOrQuit();
                        Scene2_Jungle();
                        return;
                    default:
                        Console.Write("Invalid input!");
                        break;
                }
            }
        }
        static void Scene4_TreasureRoom()
        {
            Console.Clear();
            Console.Write("Inside, the "); ItemLostTreasure(); Console.Write(" gleams in the moonlight."); // haha funny little reference to how this was going to be the Lost Treasure of the Moon Goddess Selene before I nuked everything..........
            KeyOrQuit();
            Console.Write("\nThe "); ItemLostTreasure(); Console.Write(" is more magnificent than you ever imagined, adorned with jewels and ancient engravings.");
            KeyOrQuit();
            Console.Write("\nYou have completed your quest!");
            Player.treasureFound = true;
            KeyOrQuit();
            EndGame(true);
        }
        static void EndGame(bool won)
        {
            Console.Clear();

            if (won)
            {
                Console.Write("Congratulations! You have found the "); ItemLostTreasure(); Console.Write(" and completed your quest!"); // aaaaaa I need to make this more satisfying but my brain is liquid right now.
            }
            else
            {
                Console.Write("Game Over. Better luck next time!");
            }

            Console.WriteLine();
            DisplayStatus();

            Console.Write("Would you like to play again? (Y/N) ");

            while (true)
            {
                CharaCol(); var input = Console.ReadLine().Trim().ToUpper(); OGCol();

                if (input == "Y")
                {
                    ResetGame();
                    StartGame();
                    Scene1_Beach();
                    return;
                }
                else if (input == "N")
                {
                    Console.WriteLine("\nThank you for playing. Farewell!");
                    Environment.Exit(0);
                }
                else
                {
                    Console.WriteLine("Please enter Y or N.");
                }
            }
        }

        // *%* ACTUAL GAME *%*
        static void Main(string[] args)
        {
            TitleScreen();
            StartGame();
        }
    }
}