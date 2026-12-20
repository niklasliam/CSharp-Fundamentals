using System.Text;

namespace Monster_Fight_Simulator
{
    internal class Program
    {
        #region Variables
        private static float HP = 0;
        private static float AP = 0;
        private static float DP = 0;
        private static float S = 0;

        //Goblin death counter
        private static int gd;
        //Orc death counter
        private static int od;
        //Vampire death counter
        private static int v; 
        private static int graveyardCounter;

        private static MonsterBase monster1 = null;
        private static MonsterBase monster2 = null;

        private static MonsterBase attacker = null;
        private static MonsterBase defender = null;

        private static string inputFirstMonster;
        private static string inputSecondMonster;
        private static int choiceFirstMonster;
        private static int choiceSecondMonster;

        private static int round;
        private static int roundCounter;

        private static ConsoleKeyInfo keyInfo2;
        private static ConsoleKeyInfo keyInfo;
        private static ConsoleKeyInfo keyInfo3;

        private static bool isRunning = true;
        static bool checking = true;

        #endregion

        #region Constants
        private const string ChooseFirst = "Choose the first Monster: ";
        private const string ReturnToMainMenu = "(Enter 9 to return to the main menu)";
        private const string FirstGoblin = "1: Goblin";
        private const string SecondVampire = "2: Vampire";
        private const string ThirdOrc = "3: Orc";
        private const string ChooseSecond = "Choose the second Monster: ";
        private const string InvalidEnter = "Invalid input. Please enter a valid number.";
        private const string SelectStatsFirst = "Please select the stats for the first monster: (Use values from 1 - 1000)";
        private const string StatNameHP = "HP";
        private const string StatNameAP = "AP";
        private const string StatNameDP = "DP";
        private const string StatNameS = "Speed";
        private const string SelectStatsSecond = "Please select the stats for the second monster: (Use values from 1 - 1000)";
        private const string TheGoblin = "Goblin";
        private const string TheVampire = "Vampire";
        private const string TheOrc = "Orc";
        private const string MonstersOfSameRace = "Monsters of the same race won't fight against each other. Please choose a different race.";
        private const string InvalidTry = "Invalid input. Please try again.";
        private const string GoblinArt = "⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⣶⣿⣿⣶⣄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⣾⣿⣿⣿⣿⣿⣿⣷⣄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⢀⡼⣿⣿⣿⣿⣿⣿⣿⣿⣿⣿⢧⡀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠢⣤⣀⡀⠀⠀⠀⢿⣧⣄⡉⠻⢿⣿⣿⡿⠟⢉⣠⣼⡿⠀⠀⠀⠀⣀⣤⠔⠀\r\n⠀⠀⠈⢻⣿⣶⠀⣷⠀⠉⠛⠿⠶⡴⢿⡿⢦⠶⠿⠛⠉⠀⣾⠀⣶⣿⡟⠁⠀⠀\r\n⠀⠀⠀⠀⠻⣿⡆⠘⡇⠘⠷⠠⠦⠀⣾⣷⠀⠴⠄⠾⠃⢸⠃⢰⣿⠟⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠋⢠⣾⣥⣴⣶⣶⣆⠘⣿⣿⠃⣰⣶⣶⣦⣬⣷⡄⠙⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⢋⠛⠻⠿⣿⠟⢹⣆⠸⠇⣰⡏⠻⣿⠿⠟⠛⡙⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠈⢧⡀⠠⠄⠀⠈⠛⠀⠀⠛⠁⠀⠠⠄⢀⡼⠁⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠈⢻⣦⡀⠃⠀⣿⡆⢰⣿⠀⠘⢀⣴⡟⠁⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠹⣿⣦⡀⠘⠇⠸⠃⢀⣴⣿⠏⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠘⢿⣿⣷⣄⣠⣾⣿⡿⠃⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠙⠻⣿⣿⠟⠋⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀";
        private const string VampireArt = "              __.......__\r\n            .-:::::::::::::-.\r\n          .:::''':::::::''':::.\r\n        .:::'     `:::'     `:::. \r\n   .'\\  ::'   ^^^  `:'  ^^^   '::  /`.\r\n  :   \\ ::   _.__       __._   :: /   ;\r\n :     \\`: .' ___\\     /___ `. :'/     ; \r\n:       /\\   (_|_)\\   /(_|_)   /\\       ;\r\n:      / .\\   __.' ) ( `.__   /. \\      ;\r\n:      \\ (        {   }        ) /      ; \r\n :      `-(     .  ^\"^  .     )-'      ;\r\n  `.       \\  .'<`-._.-'>'.  /       .'\r\n    `.      \\    \\;`.';/    /      .'\r\n jgs  `._    `-._       _.-'    _.'\r\n       .'`-.__ .'`-._.-'`. __.-'`.\r\n     .'       `.         .'       `.\r\n   .'           `-.   .-'           `.";
        private const string OrcArt = "⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢠⣿⣿⡄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⣤⣶⣧⣄⣉⣉⣠⣼⣶⣤⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⢰⣿⣿⣿⣿⡿⣿⣿⣿⣿⢿⣿⣿⣿⣿⡆⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⣼⣤⣤⣈⠙⠳⢄⣉⣋⡡⠞⠋⣁⣤⣤⣧⠀⠀⠀⠀⠀⠀⠀\r\n⠀⢲⣶⣤⣄⡀⢀⣿⣄⠙⠿⣿⣦⣤⡿⢿⣤⣴⣿⠿⠋⣠⣿⠀⢀⣠⣤⣶⡖⠀\r\n⠀⠀⠙⣿⠛⠇⢸⣿⣿⡟⠀⡄⢉⠉⢀⡀⠉⡉⢠⠀⢻⣿⣿⡇⠸⠛⣿⠋⠀⠀\r\n⠀⠀⠀⠘⣷⠀⢸⡏⠻⣿⣤⣤⠂⣠⣿⣿⣄⠑⣤⣤⣿⠟⢹⡇⠀⣾⠃⠀⠀⠀\r\n⠀⠀⠀⠀⠘⠀⢸⣿⡀⢀⠙⠻⢦⣌⣉⣉⣡⡴⠟⠋⡀⢀⣿⡇⠀⠃⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⢸⣿⣧⠈⠛⠂⠀⠉⠛⠛⠉⠀⠐⠛⠁⣼⣿⡇⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠸⣏⠀⣤⡶⠖⠛⠋⠉⠉⠙⠛⠲⢶⣤⠀⣹⠇⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⢹⣿⣶⣿⣿⣿⣿⣿⣿⣶⣿⡏⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠉⠉⠉⠛⠛⠛⠛⠉⠉⠉⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀";
        private const string PressKey = "Press any key to return to main menu...";
        private const string Headline = "                __  ___              __            _____      __   __    _____            __     __          \r\n               /  |/  /__  ___  ___ / /____ ____  / __(_)__ _/ /  / /_  / __(_)_ _  __ __/ /__ _/ /____  ____\r\n              / /|_/ / _ \\/ _ \\(_-</ __/ -_) __/ / _// / _ `/ _ \\/ __/ _\\ \\/ /  ' \\/ // / / _ `/ __/ _ \\/ __/\r\n             /_/  /_/\\___/_//_/___/\\__/\\__/_/   /_/ /_/\\_, /_//_/\\__/ /___/_/_/_/_/\\_,_/_/\\_,_/\\__/\\___/_/   \r\n                                                      /___/                                                  \r\n\r\n";
        private const string FightingMonsters = "                                               \r\n                               ///~`     |\\\\_                      =\\\\\\\\         . .\r\n                              ,  |='  ,))\\_| ~-_                    _)  \\      _/_/|\r\n                             / ,' ,;((((((    ~ \\                  `~~~\\-~-_ /~ (_/\\\r\n                           /' -~/~)))))))'\\_   _/'                      \\_  /'  D   |\r\n                         (       (((((( ~-/ ~-/                          ~-;  /    \\--_\r\n                          ~~--|   ))''    ')  `                            `~~\\_    \\   )\r\n                               :        (_  ~\\           ,                    /~~-     ./\r\n                                \\        \\_   )--__  /(_/)                   |    )    )|\r\n                                |_     \\__/~-__    ~~   ,'      /,_;,   __--(   _/      |\r\n                               /' ~~~----|     ~~~~~~~~'        \\-  ((~~    __-~        |\r\n                               (      _-~~-\\                      ``~~ ~~~~~~   \\_      /\r\n                                                                                             \r\n";
        private const string PressS = "                                         Press the 'S' key, to start the game";
        private const string PressI = "                                        Press 'I' to view the instruction scroll";
        private const string PressG = "                                        Press the 'G' key, to visit the graveyard";
        private const string PressC = "                                         Press the 'C' key, to view the credits";
        private const string PressEsc = "                                         Press the 'Esc' key, to exit the game";
        private const string Credits = "CREDITS:";
        private const string Designs = "ASCII Art Designs: ";
        private const string Tua = "- Tua Xiong";
        private const string Mfj = "- mfj";
        private const string Jgs = "- jgs";
        private const string Developer = "Developer:";
        private const string Niklas = "- Niklas Liam Mosbach";
        private const string InvalidUse = "Invalid Input, please use the 'S','I','G','C' or the 'Esc' key to navigate the menu";
        private const string PressAnyFiveRounds = "\nPress any key to continue to the next 5 rounds... (ESC = Return to Main Menu)";
        private const string PressAny = "(Press any key to return to main menu)";
        private const string ScrollAsciiArt = ".-.---------------------------------.-.\r\n((o))                                   )\r\n \\U/_______          _____         ____/\r\n   |           INSTRUCTIONS           |\r\n   |                                  |\r\n   |1. To start a fight, first select |\r\n   |   two different monsters and     |\r\n   |   assign them stats of your      |\r\n   |   choice (1-1000). Monsters of   |\r\n   |   the same race cannot fight     |\r\n   |   each other!                    |\r\n   |                                  |\r\n   |   HP = Health Points             |\r\n   |   AP = Attack Points             |\r\n   |   DP = Defense Points            |\r\n   |   S  = Speed                     |\r\n   |                                  |\r\n   |2. Once initialized, the monsters |\r\n   |   will battle using the stats    |\r\n   |   you assigned. The faster       |\r\n   |   monster attacks first.         |                             \r\n   |   Battles occur in rounds. You’ll|\r\n   |   see 5 rounds at a time and can |\r\n   |   press a key to view the next 5.|\r\n   |   The fight ends when one        |\r\n   |   monster is defeated or if you  |\r\n   |   quit the fight.                |\r\n   |                                  |\r\n   |3. After the battle, a specific   |\r\n   |   death message will appear,     |\r\n   |   depending on the outcome.      |\r\n   |                                  |\r\n   |4. Don’t forget to visit the      |\r\n   |   graveyard to pay respects to   |\r\n   |   fallen monsters!               |\r\n   |                                  |\r\n   |      LET THE BATTLES BEGIN!      |\r\n___|____    _______    __  ____    ___|KCK\r\n/A\\                                      \\\r\n((o))                                    )\r\n '-'------------------------------------'\r\n";
        private const string ScrollUp = "(To view the whole scroll, in all of it's glory, scroll up!)";
        #endregion

        #region Monster Text

        /// <summary>
        /// Will print the text that asks the user,
        /// what monster they want to choose for their
        /// first monster.
        /// </summary>
        static void PrintFirstMonsterText()
        {
            Console.Clear();
            Console.WriteLine(ReturnToMainMenu);
            Console.WriteLine(ChooseFirst);
            Console.WriteLine();
            Console.WriteLine(FirstGoblin);
            Console.WriteLine(SecondVampire);
            Console.WriteLine(ThirdOrc);
        }

        /// <summary>
        /// Will print the text that asks the user,
        /// what monster they want to choose for their
        /// second monster.
        /// </summary>
        static void PrintSecondMonsterText()
        {
            Console.Clear();
            Console.WriteLine(ReturnToMainMenu);
            Console.WriteLine(ChooseSecond);
            Console.WriteLine(FirstGoblin);
            Console.WriteLine(SecondVampire);
            Console.WriteLine(ThirdOrc);
        }
        #endregion

        #region Monster Initialisation

        /// <summary>
        /// Will validate the user input, when the user enteres a float,
        /// that is 1 - 1000 the value will be returned and given to the specific
        /// stat of the monster that was chosen.
        /// I came up with this method, with the help of "Perplexity AI"! https://www.perplexity.ai/hub/getting-started
        /// </summary>
        /// <param name="statName">Will show the specific name of current stat, when configuring stats.</param>
        /// <returns>Will return a value, though only if it is valid.</returns>
        static float ValidateUserInput(string statName)
        {
            float input;
            while (true)
            {
                //Will print the current stat name
                Console.Write($"{statName}: ");
                //Will check if the user input is a valid float (only numbers from 1 - 1000 are valid Inputs).
                //If it is, it will return the value, if not it will Print the error message and 
                //ask the user to enter a valid input
                if (float.TryParse(Console.ReadLine(), out input) 
                    && input >= 1 && input <= 1000) 
                {
                    //When executed will return value,
                    //end the loop and the method for current stat
                    return input;
                }
                //Will be printed when user input is invalid
                Console.WriteLine(InvalidEnter);
                Console.WriteLine();
            }
        }

        /// <summary>
        /// The InitializeStatsFirstMonster method will ask the user for input,
        /// that will be used to determine the stats, 
        /// using the ValidateUserInput method from before.
        /// </summary>
        static void InitializeStatsFirstMonster()
        {
            Console.WriteLine(SelectStatsFirst);
            Console.WriteLine();
            HP = ValidateUserInput(StatNameHP);
            AP = ValidateUserInput(StatNameAP);
            DP = ValidateUserInput(StatNameDP);
            S = ValidateUserInput(StatNameS);
        }

        /// <summary>
        /// The InitializeStatsSecondMonster method acts
        /// just like the first one.
        /// </summary>
        static void InitializeStatsSecondMonster()
        {
            Console.WriteLine(SelectStatsSecond);
            Console.WriteLine();
            HP = ValidateUserInput(StatNameHP);
            AP = ValidateUserInput(StatNameAP);
            DP = ValidateUserInput(StatNameDP);
            S = ValidateUserInput(StatNameS);
        }

        /// <summary>
        /// The ChoseFirstMonster method will use the methods from before,
        /// to print the informations for the user and finally create
        /// the specific monster with the stats that the user determined.
        /// </summary>
        static void ChooseFirstMonster()
        {
            //Will print the information for the user
            PrintFirstMonsterText();

            //The user will be asked to enter a valid string
            inputFirstMonster = Console.ReadLine();

            //To verify the string so it can be used as an int in the switch case
            if (int.TryParse(inputFirstMonster, out choiceFirstMonster))
            {
                Console.Clear();

                //Selecting the fitting case based on user input
                switch (choiceFirstMonster)
                {
                    case 1:
                        InitializeStatsFirstMonster();
                        monster1 = new Goblin(TheGoblin, HP, AP, DP, S);
                        break;

                    case 2:
                        InitializeStatsFirstMonster();
                        monster1 = new Vampire(TheVampire, HP, AP, DP, S);
                        break;

                    case 3:
                        InitializeStatsFirstMonster();
                        monster1 = new Orc(TheOrc, HP, AP, DP, S);
                        break;

                    //So user can return to main menu
                    case 9:
                        Console.Clear();
                        StartProgram();
                        break;

                    //When user enters an Invalid int,
                    //the process will repeat
                    default:
                        Console.Clear();
                        Console.WriteLine(InvalidTry);
                        Console.ReadKey();
                        Console.Clear();
                        ChooseFirstMonster();
                        break;
                }
            }
            //When user enters an invalid
            //string, the process will repeat
            else
            {
                Console.Clear();
                Console.WriteLine(InvalidTry);
                Console.ReadKey();
                Console.Clear();
                ChooseFirstMonster();
            }
        }

        /// <summary>
        /// Acts almost like the first Choosing method, but with the additional job,
        /// to deny the attempt of creating the same monster again, to make them fight each other.
        /// </summary>
        static void ChooseSecondMonster()
        {
            //Is responsible for the while-loop
            bool notSameRace;
            do
            {
                notSameRace = true;

                //Will print the information for the user
                PrintSecondMonsterText();

                //The user will be asked to enter a valid string
                inputSecondMonster = Console.ReadLine();
                Console.Clear();

                //Will compare the strings and tell
                //the user to take a different second monster
                //if the they are equal
                if (inputFirstMonster == inputSecondMonster)
                {
                    Console.WriteLine(MonstersOfSameRace);
                    notSameRace = false;
                    Console.ReadKey();
                }
                //Loops until monsters are different
            } while (!notSameRace);

            //To verify the string so it can be used as an int in the switch case
            if (int.TryParse(inputSecondMonster, out choiceSecondMonster))
            {
                Console.Clear();

                //Selecting the fitting case based on user input
                switch (choiceSecondMonster)
                {
                    case 1:
                        InitializeStatsSecondMonster();
                        monster2 = new Goblin(TheGoblin, HP, AP, DP, S);
                        break;

                    case 2:
                        InitializeStatsSecondMonster();
                        monster2 = new Vampire(TheVampire, HP, AP, DP, S);
                        break;

                    case 3:
                        InitializeStatsSecondMonster();
                        monster2 = new Orc(TheOrc, HP, AP, DP, S);
                        break;

                    //So user can return to main menu
                    case 9:
                        Console.Clear();
                        StartProgram();
                        break;

                    //When user enters an Invalid int,
                    //the process will repeat
                    default:
                        Console.Clear();
                        Console.WriteLine(InvalidTry);
                        Console.ReadKey();
                        Console.Clear();
                        ChooseSecondMonster();
                        break;
                }
            }
            //When user enters an invalid
            //string, the process will repeat
            else
            {
                Console.Clear();
                Console.WriteLine(InvalidTry);
                Console.ReadKey();
                Console.Clear();
                ChooseSecondMonster();
            }
        }

        /// <summary>
        /// Will output the finished specific monster, that the user just created.
        /// The specefic monster will be drawn using Ascii-Art and the previous
        /// entered stats of the user will be portrayed.
        /// </summary>
        static void OutputFirstMonsterStats()
        {
            Console.Clear();
            Console.WriteLine($"A fearless warrior the {monster1.Race} has appeared");
            if (monster1.Race == TheGoblin)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(GoblinArt);
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
            else if (monster1.Race == TheVampire)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine(VampireArt);
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
            else if (monster1.Race == TheOrc)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine(OrcArt);
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
            Console.WriteLine($"The {monster1.Race} has {monster1.HP} HP, " +
            $"{monster1.AP} AP, {monster1.DP} DP, and {monster1.S} Speed");
            Console.ReadKey();
        }

        /// <summary>
        /// Will output the finished specific second monster, that the user just created.
        /// The specefic monster will be drawn using Ascii-Art and the previous
        /// entered stats of the user will be portrayed.
        /// </summary>
        static void OutputSecondMonsterStats()
        {
            Console.Clear();
            Console.WriteLine($"The {monster1.Race} found his foe, he will be challaged by the {monster2.Race}");
            if (monster2.Race == TheGoblin)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(GoblinArt);
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
            else if (monster2.Race == TheVampire)
            {
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Console.WriteLine(VampireArt);
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
            else if (monster2.Race == TheOrc)
            {
                Console.WriteLine();
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.WriteLine(OrcArt);
                Console.ResetColor();
                Console.ForegroundColor = ConsoleColor.Cyan;
            }
            Console.WriteLine($"The {monster2.Race} has {monster2.HP} HP, " +
            $"{monster2.AP} AP, {monster2.DP} DP, and {monster2.S} Speed");
            Console.ReadKey();
            Console.Clear();
        }

        /// <summary>
        /// The method will compare the speed stats, that the user
        /// determined for his two monsters, the faster one
        /// will be called attacker the slower one defender for now.
        /// </summary>
        static void IdentifyFasterMonster()
        {
            //Will check who has the higher speed
            if (monster1.S > monster2.S)
            {
                attacker = monster1;
                defender = monster2;
            }
            else
            {
                attacker = monster2;
                defender = monster1;
            }
        }
        #endregion

        #region Fight Mechanic

        /// <summary>
        /// Will manage the turn based combat and will print the rounds,
        /// the roles of attacker and defender will swap after each round,
        /// so they will take turns attacking each other.
        /// </summary>
        static void ManageFightingSystem()
        {
            Console.Clear();
            //Number of Rounds that will be printed per "screen" 
            round = 1;
            //Responsible for how many rounds are printed at once
            roundCounter = 0;

            //Will only loop if both monsters are currently alive
            while (monster1.HP > 0 && monster2.HP > 0)
            {
                Console.WriteLine();
                Console.WriteLine($"Round {round}: {attacker.Race} attacks {defender.Race}!");
                //The attacker will attack the defender
                attacker.Attack(defender);

                //Checking if current defender is still alive
                if (defender.HP > 0)
                {
                    //Swap Roles, so monsters will swap,
                    //who attacks and defends after each round
                    MonsterBase swap = attacker;
                    attacker = defender;
                    defender = swap;
                }
                //If a monster dies the loop and fight both end
                else
                {
                    Console.WriteLine();
                    Console.WriteLine();
                    Fatality();
                    CountDeath();
                    Console.WriteLine();
                    break; 
                }

                //Needs to add rounds until it "collected" 5
                roundCounter++;
                //Will print 5 rounds, then wait for user input
                if (roundCounter == 5)
                {
                    Console.WriteLine(PressAnyFiveRounds);
                    ConsoleKeyInfo keyInfo3 = Console.ReadKey(true);

                    switch (keyInfo3.Key)
                    {
                        //User has option to return to main menu
                        case ConsoleKey.Escape:
                            ResetStats();
                            StartProgram();
                            break;

                        //Any other key will continue the fight
                        default:
                            Console.Clear();
                            break;
                    }
                    //Resets the counter so it can start again
                    roundCounter = 0;
                }
                //Adds rounds
                round++; 
            }
            //End of fight initiated 
            Console.WriteLine();
            Console.WriteLine(PressKey);
            Console.ReadKey();
            ResetStats();
            StartProgram();
        }

        /// <summary>
        /// Depending on the course of the fight in the end, 
        /// a spefic killing message will appear.
        /// </summary>
        static void Fatality()
        {
            if (defender.HP <= 0 && defender.HP > -10 && round >= 4)
            {
                Console.WriteLine($"It wasn't as easy as expected, but the " +
                    $"{attacker.Race} managed to kill the {defender.Race}.");
            }
            else if (defender.HP <= -10 && defender.HP > -50 && round >= 4)
            {
                Console.WriteLine($"The {attacker.Race} broke every single bone of the " +
                    $"{defender.Race}, before finally crushing their skull!");
            }
            else if (defender.HP <= -50 && defender.HP > -500 && round >= 4)
            {
                Console.WriteLine($"The {defender.Race} was brutally mutilated by the " +
                    $"{attacker.Race}. Every single piece of flesh and bone that remained " +
                    $"of the {defender.Race} is now worn by the {attacker.Race} as decoration!");
            }
            else if (defender.HP <= -500)
            {
                Console.WriteLine($"The {attacker.Race} ripped the {defender.Race} to pieces." +
                    $" Eyes were torn from their sockets and smashed, " +
                    $"every piece of flesh was shredded and covered in blood. " +
                    $"Not even the mother of the {defender.Race} would recognize her child " +
                    $"in the remains of blood, skin, and fluids left on the ground. **FATALITY!**");
            }
            else if (round < 4) //A fast kill earns a unique message
            {
                Console.WriteLine($"The {attacker.Race} swiftly eliminated the " +
                $"{defender.Race} before they could react. A quick, but deadly battle!");
            }
        }

        /// <summary>
        /// Tracks the death of the individual monster races and monsters
        /// in general, to put and update them in a graveyard Ascii-Art.
        /// Is initiated right after a monster dies to track.
        /// </summary>
        static void CountDeath()
        {
            //Tracks deaths in general
            graveyardCounter++;

            //Tracks goblin deaths
            if (defender.Race == TheGoblin)
            {
                gd++;
            }

            //Tracks vampire deaths
            else if (defender.Race == TheVampire)
            {
                v++;
            }

            //Tracks orc deaths
            else if (defender.Race == TheOrc)
            {
                od++;
            }
        }

        /// <summary>
        /// Will reset all created stats and monsters and
        /// user Input, to make sure that errors are being avoided.
        /// </summary>
        static void ResetStats()
        {
            monster1 = null;
            monster2 = null;
            round = 0;
            roundCounter = 0;
            attacker = null;
            defender = null;

            HP = 0;
            AP = 0;
            DP = 0;
            S = 0;

            keyInfo = new ConsoleKeyInfo();
            keyInfo2 = new ConsoleKeyInfo();
            keyInfo3 = new ConsoleKeyInfo();
        }

        /// <summary>
        /// Manages the whole program and keeps it in order.
        /// </summary>
        static void ManageProgram()
        {
            while (isRunning)
            {
                ResetStats();

                ChooseFirstMonster();
                OutputFirstMonsterStats();

                ChooseSecondMonster();
                OutputSecondMonsterStats();

                IdentifyFasterMonster();

                ManageFightingSystem();

            }
        }
        #endregion

        #region Main Menu
        /// <summary>
        /// The main menu where the user can choose what to do.
        /// </summary>
        static void StartProgram()
        {
            Console.Clear(); 
            Console.Write(Headline);
            Console.WriteLine(FightingMonsters);
            Console.WriteLine(PressS);
            Console.WriteLine();
            Console.WriteLine(PressI);
            Console.WriteLine();
            Console.WriteLine(PressG);
            Console.WriteLine();
            Console.WriteLine(PressC);
            Console.WriteLine();
            Console.WriteLine(PressEsc);
            ConsoleKeyInfo keyInfo = Console.ReadKey();

            switch (keyInfo.Key)
            {
                //Starts the fight process from beginning
                case ConsoleKey.S: 
                    ManageProgram();
                    ResetStats();
                    StartProgram();
                    break;

                //Leads to instructions
                case ConsoleKey.I: 
                    Console.Clear();
                    Console.WriteLine(PressAny);
                    Console.WriteLine();
                    Console.WriteLine();
                    Console.WriteLine(ScrollAsciiArt);
                    Console.WriteLine();
                    Console.WriteLine(ScrollUp);
                    Console.ReadKey();
                    StartProgram();
                    break;

                //Leads to the graveyard
                case ConsoleKey.G: 
                    Console.Clear();
                    Console.WriteLine(PressAny);
                    Console.WriteLine();
                    Console.WriteLine();
                    Console.WriteLine($"                                 _____  _____\r\n                                <     `/     |\r\n                                 >          (\r\n                                |   _     _  |\r\n                                |  |_) | |_) |\r\n                                |  | \\ | |   |\r\n                                |            |\r\n                 ______.______%_|            |__________  _____\r\n               _/                                       \\|     |\r\n              |              DEAD MONSTERS: {graveyardCounter}                  <\r\n              |_____.-._________              ____/|___________|\r\n                                |Goblins:{gd}   |\r\n                                |            |\r\n                                |Vampires:{v}  |\r\n                                |            |\r\n                                |Orcs: {od}    _<\r\n                                |__/         |\r\n                                 / `--.      |\r\n                               %|            |%\r\n                           |/.%%|          -< @%%%\r\n                           `\\%`@|     v      |@@%@%%         \r\n                         .%%%@@@|%    |    % @@@%%@%%%%\r\n                    _.%%%%%%@@@@@@%%_/%\\_%@@%%@@@@@@@%%%%%%");
                    Console.ReadKey();
                    StartProgram();
                    break;

                //Leads to the credits
                case ConsoleKey.C: 
                    Console.Clear();
                    Console.WriteLine(Credits);
                    Console.WriteLine();
                    Console.WriteLine();
                    Console.WriteLine(Designs);
                    Console.WriteLine();
                    Console.WriteLine(Tua);
                    Console.WriteLine(Mfj);
                    Console.WriteLine(Jgs);
                    Console.WriteLine();
                    Console.WriteLine(Developer);
                    Console.WriteLine(Niklas);
                    Console.WriteLine();
                    Console.WriteLine();
                    Console.WriteLine(PressAny);
                    Console.ReadKey();
                    StartProgram();
                    break;

                //Closes the program
                case ConsoleKey.Escape: 
                    Console.Clear();
                    Environment.Exit(0);
                    break;

                //Will inform the user that invalid input
                //has been entered
                default: 
                    Console.Clear();
                    Console.WriteLine(InvalidUse);
                    Console.ReadKey();
                    StartProgram();
                    break;
            }
        } 
        #endregion 

        static void Main(string[] args)
        {
            while (isRunning)
            {
                Console.OutputEncoding = Encoding.Unicode;
                Console.ForegroundColor = ConsoleColor.Cyan;
                StartProgram();
            }
        }
    }
}