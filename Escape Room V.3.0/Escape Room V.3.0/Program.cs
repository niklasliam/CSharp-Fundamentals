using System.Text;

namespace The_Escaperoom_V._3._0
{
    internal class Program
    {
        #region Variables
        static bool isRunning = true;

        static bool hasKey = false;

        static bool playerMoved = false;

        static int wallX;
        static int wallY;
        static char[,] room;

        static int playerX;
        static int playerY;

        static int moveX;
        static int moveY;

        static int keyX;
        static int keyY;

        static int doorX;
        static int doorY;

        static int enemyX;
        static int enemyY;

        static int enemyMoveX;
        static int enemyMoveY;

        static int enemyLastMoveX;
        static int enemyLastMoveY;

        static int secondEnemyX;
        static int secondEnemyY;
        static int secondEnemyMoveX;
        static int secondEnemyMoveY;

        static int secondEnemyLastMoveX;
        static int secondEnemyLastMoveY;

        static Random rand = new Random();

        static int wins = 0;
        static int loss = 0;

        static int easterEgg = 0;
        static bool devilFound = false;
        static bool weedFound = false;
        static bool censorFound = false;
        static bool errorFound = false;
        static bool meaningOfLifeFound = false;
        static bool eliteFound = false;

        static bool victoryLoss = false;
        static bool lossVictory = false;
        #endregion

        private const string Devil = "                            ,-.\r\n       _,---.__          /'|\\          __,---,___\r\n    ,-'    \\    -.____,-'  |  `-.____,-'    //    `-.\r\n  ,'        |           ~'\\     /~           |        .\r\n /      ___//              `. ,'          ,  , \\___      \\\r\n|    ,-'   `-.__   _         |        ,    __,-'   `-.    |\r\n|   /          /\\_  `   .    |    ,      _/\\          \\   |\r\n\\  |           \\ \\-.__ \\   |   / __,-'/ /           |  /\r\n \\  \\           | ._   `\\\\  |  //'   _,' |           /  /\r\n  `-.\\         /'  _ `---'' , . `---' _  \\         /,-'\r\n     `       /     \\    ,='/ \\=.    /     \\       ''\r\n             |__   /|\\_,--.,-.--,--._/|\\   __|\r\n             /  `./  \\\\\\ |  |  | /,//' \\,'  \\\r\neViL        /   /     ||--+--|--+-/-|     \\   \\\r\n           |   |     /'\\_\\\\ | ///`\\     |   |\r\n            \\   \\, \\     `~'     / ./   /\r\n             `-.,-'   `-.__,-'   `-.,-'";
        private const string FoundEvil = "You found the evil easter egg!";
        private const string High = "                     .                          \r\n                     M                          \r\n                    dM                          \r\n                    MMr                         \r\n                   4MMML                  .     \r\n                   MMMMM.                xf     \r\n   .              \"MMMMM               .MM-     \r\n    Mh..          +MMMMMM            .MMMM      \r\n    .MMM.         .MMMMML.          MMMMMh      \r\n     )MMMh.        MMMMMM         MMMMMMM       \r\n      3MMMMx.     'MMMMMMf      xnMMMMMM\"       \r\n      'MMMMM      MMMMMM.     nMMMMMMP\"        \r\n        *MMMMMx    \"MMMMM\\    .MMMMMMM=         \r\n         *MMMMMh   \"MMMMM\"   JMMMMMMP           \r\n           MMMMMM   3MMMM.  dMMMMMM            .\r\n            MMMMMM  \"MMMM  .MMMMM(        .nnMP\"\r\n=..          *MMMMx  MMM\"  dMMMM\"    .nnMMMMM  \r\n  \"MMn...     'MMMMr 'MM   MMM\"   .nMMMMMMM*\"   \r\n   \"4MMMMnn..   MMM  MM  MMP\"  .dMMMMMMM\"\"     \r\n     ^MMMMMMMMx.  *ML \"M .M  .MMMMMM*\"        \r\n        *PMMMMMMhn. *x > M  .MMMM\"\"           \r\n           \"\"MMMMhx/.h/ .=\"                  \r\n                    .3P\"%....                   \r\n                  nP\"     \"*MMnx       DaFreakyG";
        private const string FoundHigh = "You found the high easter egg!";
        private const string Lewd = "⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣀⠤⠴⠒⠒⠒⠒⠒⠦⠤⣄⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣤⠚⠉⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠉⠙⠲⣄⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⡔⡿⠋⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠙⢦⡀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⣿⠟⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠱⣄⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣰⣷⠇⠀⠀⠀⠀⠀⠀⣀⠀⠀⠀⠀⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣌⢆⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢠⢯⡃⠀⠀⡄⠀⠀⡄⠀⡇⠀⡄⠀⢸⠇⡀⠀⠀⡆⠀⠀⠀⠀⠀⠀⠀⢸⣾⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢠⡟⣼⠁⠀⡼⠁⠸⠘⢠⣸⡁⠰⢡⣧⣿⠁⡇⠀⠀⡇⠀⠀⢠⡀⠀⠀⠀⢸⡿⡇⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢸⢇⣿⢀⠀⣷⠀⡇⠀⣼⣿⠀⠀⣼⣿⣹⣦⣷⡀⠀⡇⠀⠀⢸⡇⠀⠀⠀⢸⡇⡇⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢸⣼⡇⢼⢸⣿⢸⠃⢀⣯⣿⣀⣴⣿⠏⢸⣷⣿⡀⠀⠀⠀⢀⡾⣿⡙⣦⠀⢸⢣⠇⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⣏⡀⢺⣾⣿⢸⢻⣿⡿⢿⣿⣿⡿⠿⢿⣿⣿⣿⣷⣶⣶⣾⣷⣿⣷⣿⣾⣿⣾⣶⠄⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⡇⠿⣿⣿⢺⣿⣿⡇⢰⣿⣿⡇⠀⣤⣼⣿⡄⢸⠇⢸⡇⢸⣿⡇⢠⣌⠉⣿⣿⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢻⠣⠈⣿⣿⣸⣿⣿⠅⢸⣿⣿⡇⠀⣉⣿⣿⡇⠈⢀⠈⠀⣸⣿⡇⢸⡏⠀⣿⣿⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢘⡇⢤⣿⣿⣿⣿⣿⣀⠈⢹⣿⡇⠀⠛⣿⣿⣧⠀⣸⠀⢠⣿⣿⠃⠸⠇⢀⣿⣿⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣼⡇⢸⣿⣿⣿⡿⠿⠿⢿⠿⠿⠿⠿⠿⠿⠿⠿⣿⣿⣷⣾⣿⣿⣷⣶⣶⣾⣿⣿⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢠⣿⠇⣾⣿⣿⣿⣿⡀⠀⢸⡖⠀⠀⠀⠀⠀⠀⠀⠀⠖⠀⢀⡤⢠⡿⢠⣾⠀⠀⠁⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⡴⠞⠛⠛⠛⠻⢿⣿⣿⣷⠀⠀⣇⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⣤⣿⠃⢸⠇⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⠟⠀⠀⠀⠀⠀⠀⠀⠻⣿⣿⣇⠀⢹⡶⣄⡀⠀⠰⠾⠃⢀⣤⣾⣿⣿⡏⠀⣾⠤⠤⢤⣀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⢠⠇⠀⠀⣄⣀⠀⠀⠀⢀⠀⠈⢿⣿⡄⢸⣧⠈⠻⠳⢦⣴⣾⣿⣿⠿⠛⣻⡇⢰⠇⠀⠀⠀⠈⡆⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⣾⠀⠀⠀⠈⠉⠀⠀⠀⢸⡆⠀⠈⣿⣿⠈⡟⣷⣶⡀⣾⣁⠀⠀⢀⣼⢃⣿⢠⡿⠀⠀⠀⠀⠀⢸⡄\r\n⠀⠀⠀⠀⠀⠀⠀⠀⣯⠀⠀⠀⠀⠀⠀⠀⠀⢸⣧⠀⠀⢹⣿⣧⣿⢬⣻⣿⡟⠷⣤⣴⠟⠁⢸⣿⣿⠇⣴⡆⠀⠀⠀⢸⡇\r\n⠀⠀⠀⠀⠀⠀⠀⠀⣿⠀⠀⠀⠀⠀⠀⠀⠀⠘⣿⡆⠀⠀⣿⣿⣿⠀⠉⠛⠦⠀⠟⠁⠀⠀⢸⣿⣿⢸⣿⠃⠀⠀⠀⢸⠃\r\n⠀⠀⠀⠀⠀⠀⢀⡾⢻⠀⠀⠀⠀⠀⠀⠀⠀⠐⣿⣷⣴⠄⢸⣏⣿⡄⠀⠀⠀⠀⠀⡄⠀⠀⢸⠉⣿⢸⣿⠀⠀⠀⠀⣾⠀\r\n⠀⠀⠀⠀⠀⢠⣟⣇⣿⡀⠀⠀⠀⠀⠀⠀⠀⠀⣿⡟⠀⠀⢸⣿⣿⡇⠀⠀⠀⠀⠀⣧⠀⠀⢸⣤⣯⠀⠙⢦⡀⠀⠀⡏⠀\r\n⠀⠀⠀⠀⣠⣿⡟⣸⣿⡇⠀⠀⠀⠀⠀⠀⠀⢸⣿⡇⠀⠀⢸⣿⣿⠇⠀⠀⠀⠑⠀⠈⢧⡀⠘⣿⣿⡀⠀⠀⣙⢦⠀⡇⠀\r\n⠀⠀⠀⢠⠿⡟⢠⣿⣿⣧⠀⠀⠀⠀⠀⠀⠀⢰⣿⣿⠀⠀⣾⣿⣿⠀⠀⠀⠀⠀⠀⠀⠀⠳⡀⠸⣿⡇⠀⠀⠀⠀⠹⡇⠀\r\n⠀⠀⢀⡟⠈⠁⣿⣿⣿⣿⡆⠀⠀⠀⠀⠀⠀⢈⣿⣿⠀⢜⣿⣿⠏⠀⠀⠀⠀⠀⠀⠀⠀⠀⢳⡀⢹⡇⠀⠀⠀⠀⠀⣳⡀\r\n⠀⠀⣾⣇⠀⣼⣿⣿⣿⣿⣧⠀⠀⠀⠀⠀⠀⢸⣿⣿⠐⠛⠛⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢸⣧⡚⠁⠀⠀⠀⠀⠀⣹⡇\r\n";
        private const string FoundLewd = "You found the lewd easter egg!";
        private const string Error = "            ,----------------,               ,---------,\r\n        ,-----------------------,          ,\"        ,\"|\r\n      ,\"                      ,\"|        ,\"        ,\"  |\r\n     +-----------------------+  |      ,\"        ,\"    |\r\n     |  .-----------------.  |  |     +---------+      |\r\n     |  |                 |  |  |     | -==----'|      |\r\n     |  |      404        |  |  |     |         |      |\r\n     |  |     ERROR!      |  |  |/----|---=    |      |\r\n     |  |                 |  |  |   ,/|==== ooo |      ;\r\n     |  |                 |  |  |  // |(((( [33]|    ,\"\r\n     |  `-----------------'  |,\" .;'| |((((     |  ,\"\r\n     +-----------------------+  ;;  | |         |,\"     -Kevin Lam-\r\n        /_)______________(_/  //'   | +---------+\r\n   ___________________________/___  `,\r\n  /  oooooooooooooooo  .o.  oooo /,   \\,\"-----------\r\n / ==ooooooooooooooo==.o.  ooo= //   ,\\--{)B     ,\"\r\n/==============_oooooo=/'   /_____,\"\r\n`-----------------------------'";
        private const string FoundError = "You found the error easter egg!";
        private const string Mof = "⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⣀⣀⣀⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⣀⣤⡴⠶⠞⠛⠛⠉⠉⠉⠉⠉⠉⠛⠛⠶⢦⣄⡀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⣠⣤⣶⣾⠿⠛⠉⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⠀⠀⠀⠈⠛⢦⡀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⣤⠶⢛⣩⠶⠛⠉⠀⠀⠀⣀⣤⡴⠶⠚⠛⠛⠛⠉⠛⠛⠛⢶⡟⠉⢻⡄⠀⠀⠀⠈⢻⡄\r\n⠀⠀⠀⠀⠀⠀⠀⣠⡴⠟⢉⣠⠶⠋⠁⠀⠀⣠⡴⠞⠋⠉⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠘⠷⡤⠾⣇⠀⠀⠀⠀⠀⣿\r\n⠀⠀⠀⠀⣠⡴⠛⠁⣀⡴⠛⠁⠀⢀⣠⠶⠛⠁⠀⠀⠀⣀⣠⡤⠶⠒⠛⠛⠛⠛⠛⠶⣤⡀⠀⠀⠀⢹⡆⠀⠀⠀⠀⢸\r\n⠀⢀⣴⠟⠁⠀⣠⡾⠋⠀⠀⢀⡴⠛⠁⠀⢰⠞⠳⡶⠛⠉⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⣷⠀⠀⠀⢈⡇⠀⠀⠀⠀⣾\r\n⢴⠟⠁⠀⢀⡼⠋⠀⠀⢀⡴⠋⠀⠀⠀⣠⡾⠷⠶⠇⢀⣠⣤⠶⠖⠲⢶⣄⠀⠀⠀⠀⠀⡿⠀⠀⠀⢸⡇⠀⠀⠀⢰⡏\r\n⠀⠀⠀⣰⠟⠀⠀⠀⣴⠏⠀⠀⠀⣠⠞⠉⠀⠀⣠⡶⠋⠁⠀⠀⠀⠀⢀⡿⠀⠀⠀⠀⣼⠃⠀⠀⢀⡟⠂⠀⠀⢠⡟⠀\r\n⠀⢀⣼⠋⠀⠀⢀⡾⠁⠀⠀⢠⡞⠁⠀⠀⢠⡾⠁⠀⠀⠀⠀⣀⣀⣠⡾⠁⠀⠀⣠⡾⠁⠀⠀⢠⡞⠁⠀⠀⣰⠟⠀⠀\r\n⠀⣾⠃⠀⢠⡟⠛⣷⠂⠀⢠⡟⠀⠀⠀⠀⢾⡀⠀⠀⠀⠀⣸⣏⣹⡏⠀⠀⣠⡾⠋⠀⠀⢀⣴⠏⠀⠀⢀⡼⠋⠀⠀⠀\r\n⣸⠇⠀⠀⠈⢻⡶⠛⠀⠀⣿⠀⠀⠀⠀⠀⠈⠛⠲⠖⠚⠋⠉⠉⠉⣀⣤⠞⠋⠀⠀⢀⣴⠟⠁⠀⠀⣰⠟⠁⠀⣴⠆⠀\r\n⣿⠀⠀⠀⠀⢸⡇⠀⠀⠀⢻⣆⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⣤⠶⠛⠉⣀⣀⡀⣀⡴⠟⠁⠀⢀⣤⠞⠁⢀⣴⠟⠁⠀⠀\r\n⣿⠀⠀⠀⠀⠘⣧⠀⠀⠀⠀⠙⠳⠶⠤⣤⠤⠶⠶⠚⠋⠉⠀⠀⠀⡟⠉⠈⢻⡏⠀⠀⣀⡴⠛⠁⣠⡶⠋⠁⠀⠀⠀⠀\r\n⢻⡀⠀⠀⠀⠀⠘⢷⣄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣀⣤⠶⠻⢦⣤⠟⣀⣤⠞⢋⣠⡴⠛⠁⠀⠀⠀⠀⠀⠀⠀\r\n⠈⢿⣄⠀⠀⠀⠀⠀⠈⠛⠳⠶⠤⠤⠤⠤⠤⠴⠶⠒⠛⠉⠁⠀⠀⢀⣠⡴⣞⣋⣤⠶⠋⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠙⢷⡶⠛⠳⣦⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣀⣤⣴⣾⠿⠿⠛⠋⠁⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠘⣧⡀⣀⣿⠦⣤⣤⣤⣤⣤⣤⠤⠶⠶⠞⠛⠋⠉⠉⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠈⠉⠉⠀";
        private const string FoundMof = "You found the meaning of life easter egg!";
        private const string Elite = "⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣀⡠⢤⡀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⡴⠟⠃⠀⠀⠙⣄⠀⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⠋⠀⠀⠀⠀⠀⠀⠘⣆⠀⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢠⠾⢛⠒⠀⠀⠀⠀⠀⠀⠀⢸⡆⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣿⣶⣄⡈⠓⢄⠠⡀⠀⠀⠀⣄⣷⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢀⣿⣷⠀⠈⠱⡄⠑⣌⠆⠀⠀⡜⢻⠀⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢸⣿⡿⠳⡆⠐⢿⣆⠈⢿⠀⠀⡇⠘⡆⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢿⣿⣷⡇⠀⠀⠈⢆⠈⠆⢸⠀⠀⢣⠀⠀⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠘⣿⣿⣿⣧⠀⠀⠈⢂⠀⡇⠀⠀⢨⠓⣄⠀⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣸⣿⣿⣿⣦⣤⠖⡏⡸⠀⣀⡴⠋⠀⠈⠢⡀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢠⣾⠁⣹⣿⣿⣿⣷⣾⠽⠖⠊⢹⣀⠄⠀⠀⠀⠈⢣⡀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⡟⣇⣰⢫⢻⢉⠉⠀⣿⡆⠀⠀⡸⡏⠀⠀⠀⠀⠀⠀⢇\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢨⡇⡇⠈⢸⢸⢸⠀⠀⡇⡇⠀⠀⠁⠻⡄⡠⠂⠀⠀⠀⠘\r\n⢤⣄⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⢠⠛⠓⡇⠀⠸⡆⢸⠀⢠⣿⠀⠀⠀⠀⣰⣿⣵⡆⠀⠀⠀⠀\r\n⠈⢻⣷⣦⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⡿⣦⣀⡇⠀⢧⡇⠀⠀⢺⡟⠀⠀⠀⢰⠉⣰⠟⠊⣠⠂⠀⡸\r\n⠀⠀⢻⣿⣿⣷⣦⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⢧⡙⠺⠿⡇⠀⠘⠇⠀⠀⢸⣧⠀⠀⢠⠃⣾⣌⠉⠩⠭⠍⣉⡇\r\n⠀⠀⠀⠻⣿⣿⣿⣿⣿⣦⣀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⣠⣞⣋⠀⠈⠀⡳⣧⠀⠀⠀⠀⠀⢸⡏⠀⠀⡞⢰⠉⠉⠉⠉⠉⠓⢻⠃\r\n⠀⠀⠀⠀⠹⣿⣿⣿⣿⣿⣿⣷⡄⠀⠀⢀⣀⠠⠤⣤⣤⠤⠞⠓⢠⠈⡆⠀⢣⣸⣾⠆⠀⠀⠀⠀⠀⢀⣀⡼⠁⡿⠈⣉⣉⣒⡒⠢⡼⠀\r\n⠀⠀⠀⠀⠀⠘⣿⣿⣿⣿⣿⣿⣿⣎⣽⣶⣤⡶⢋⣤⠃⣠⡦⢀⡼⢦⣾⡤⠚⣟⣁⣀⣀⣀⣀⠀⣀⣈⣀⣠⣾⣅⠀⠑⠂⠤⠌⣩⡇⠀\r\n⠀⠀⠀⠀⠀⠀⠘⢿⣿⣿⣿⣿⣿⣿⣿⣿⣿⡁⣺⢁⣞⣉⡴⠟⡀⠀⠀⠀⠁⠸⡅⠀⠈⢷⠈⠏⠙⠀⢹⡛⠀⢉⠀⠀⠀⣀⣀⣼⡇⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠈⠻⣿⣿⣿⣿⣿⣿⣿⣿⣽⣿⡟⢡⠖⣡⡴⠂⣀⣀⣀⣰⣁⣀⣀⣸⠀⠀⠀⠀⠈⠁⠀⠀⠈⠀⣠⠜⠋⣠⠁⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠙⢿⣿⣿⣿⡟⢿⣿⣿⣷⡟⢋⣥⣖⣉⠀⠈⢁⡀⠤⠚⠿⣷⡦⢀⣠⣀⠢⣄⣀⡠⠔⠋⠁⠀⣼⠃⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠻⣿⣿⡄⠈⠻⣿⣿⢿⣛⣩⠤⠒⠉⠁⠀⠀⠀⠀⠀⠉⠒⢤⡀⠉⠁⠀⠀⠀⠀⠀⢀⡿⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠙⢿⣤⣤⠴⠟⠋⠉⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠑⠤⠀⠀⠀⠀⠀⢩⠇⠀⠀⠀\r\n⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠈⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀⠀";
        private const string FoundElite = "You found The elite easter egg!";
        private const string PleaseAdjustRoom = "Please adjust the room to your liking now, if at any point of this step you want to return to the main menu, enter 0.";
        private const string HowWide = "How wide should the escape room be? Please enter a number from 15 to 30 for height.";
        private const string Zero = "0";
        private const string SixHundredSixtySix = "666";
        private const string FourhundredTwenty = "420";
        private const string SixtyNine = "69";
        private const string WrongInputWide = "Wrong Input, please use a number from 15 to 30!";
        private const string HowTall = "How tall should the escape room be? Please enter a number from 5 to 20.";
        private const string FourHundredFour = "404";
        private const string FourtyTwo = "42";
        private const string ThousandThreehundredThirtySeven = "1337";
        private const string WrongInputTall = "Wrong Input, please use a number from 5 to 20!";
        private const char Wall = '█';
        private const char Empty = ' ';
        private const string Player = "Player: ";
        private const string TheCrewmate = "ඞ";
        private const string Crtls = "Ctrls: WASD/arrow keys";
        private const string Key = "Key: ";
        private const string TheKey = "ꔍ";
        private const string DoorUnlocked = "Door(unlocked): ";
        private const string TheDoor = "░";
        private const string DoorLocked = "Door(locked): ";
        private const string Enemy = "Enemy: ";
        private const string TheEnemy = "⚉";
        private const string SecondEnemy = "Second Enemy: ⛯";
        private const string PressEsc = "Press 'Esc' if you want to return to the main menu.";
        private const string Credits = "CREDITS: ";
        private const string ToExitGame = "To exit the game press the 'Esc' key.";
        private const char KeySymbol = 'ꔍ';
        private const char CrewmateSymbol = 'ඞ';
        private const char EnemyOneSymbol = '⚉';
        private const char EnemyTwoSymbol = '⛯';
        private const char Door = '░';
        private const string Victory = "\r\n\r\n __  ______  __  __  _      _______  ____\r\n \\ \\/ / __ \\/ / / / | | /| / /  _/ |/ / /\r\n  \\  / /_/ / /_/ /  | |/ |/ // //    /_/ \r\n  /_/\\____/\\____/   |__/|__/___/_/|_(_)  \r\n                                         \r\n\r\n";
        private const string ReturnMainMenu = "Please press a key to return to the main menu";
        private const string LossScreen = "\r\n\r\n  _____                 ____               __\r\n / ___/__ ___ _  ___   / __ \\_  _____ ____/ /\r\n/ (_ / _ `/  ' \\/ -_) / /_/ / |/ / -_) __/_/ \r\n\\___/\\_,_/_/_/_/\\__/  \\____/|___/\\__/_/ (_)  \r\n                                             \r\n\r\n";
        private const string GameInstructions = "Game Instructions:";
        private const string Goal = "Your goal is to escape the room.";
        private const string ToDoThat = "To do that, control the crewmate ඞ using the arrow keys, collect the key ꔍ, and exit through the door ░.";
        private const string ThoughAvoid = "Avoid bumping into walls ▌ and, more importantly, stay away from the roaming enemy ⚉.";
        private const string WalkingIntoEnemy = "If you walk into an enemy directly or move onto the same space as it, you will immediately lose!";
        private const string DecideHowBig = "Before starting, you can decide how big the escape room will be. A larger room will activate an additional enemy ⛯.";
        private const string IfHeight = "If the room's height is greater than 14 and the width is greater than 17, the second enemy will spawn.";
        private const string ThisEnemy = "This enemy moves 2 spaces for every turn you take, so be careful!";
        private const string ForBestExperience = "For the best experience, use fullscreen mode (F11) and adjust your screen by holding CTRL/STRG and scrolling with the mouse wheel.";
        private const string PleaseNote = "Please note: This is the only time you should use the mouse during the game!";
        private const string PressKey = "Press any key to return to the main menu.";
        private const string TryToFind = "Try to find all six Easter eggs! Each one can be discovered through the room adjustment menu.";
        private const string ToFind = "To find them, think outside the box and enter the secret numbers when adjusting the room size.";
        private const string EveryEasterEgg = "Every Easter egg you find increases the counter, try to reach 6!";
        private const string TheThreeEasterEgg = "The three Easter eggs hidden in the width adjustment:";
        private const string TheEvil = "1. The evil easter egg";
        private const string TheHigh = "2. The high easter egg";
        private const string TheLewd = "3. The lewd easter egg";
        private const string TheOtherTree = "The 3 easter eggs that can be found through the height adjustment:";
        private const string TheError = "4. The error easter egg";
        private const string TheElite = "5. The elite easter egg";
        private const string TheMof = "6. The meaning of life easter egg";
        private const string TheLore = "The Lore:";
        private const string DistantGalaxy = "In a distant galaxy, there was once a fearless and brave crewmate who had been left behind by his comrades.";
        private const string HeFound = "He found himself in a dire situation—trapped in a locked room with nothing but a mysterious key.";
        private const string JustWhen = "Just when he thought he could easily escape by using the key to unlock the door, he saw something approaching in the distance...";
        private const string NowHeWas = "Now he could see it clearly—a large, floating head creeping closer. 'This is the end,' the crewmate thought.";
        private const string Surrender = "But surrender was not an option. Even though he had no one left to rely on, he steadied himself and locked eyes with the creature.";
        private const string Attitude = "With that attitude, he was determined to escape the room!";
        private const string EvenThough = "Though initially terrified and with little time to plan, our brave crewmate remained calm.";
        private const string HeSaw = "He watched as that evil face came closer and closer, convinced he wouldn't be able to outrun it.";
        private const string SoHeDid = "So he acted on instinct—he let the creature approach and, at the last possible moment, dodged out of its way.";
        private const string ItWas = "It was a close call, a risky move, but he pulled it off. Immediately afterward, he sprinted toward the key.";
        private const string BeforeTheCrewmate = "Before the crewmate could give the floating head another chance to close in, he grabbed the key and ran for the locked door.";
        private const string HeFelt = "He felt it closing in on him again, but it was too late—the door was already unlocked, and he was stepping outside.";
        private const string WhileFleeing = "While fleeing the room, countless thoughts raced through his mind. Where was he? Where were his crewmates? Why had they left him behind?";
        private const string NoClue = "He had no clue how he ended up in that room in the first place, but one thing became clear—this was only the beginning of his story.";
        private const string TheEnd = "THE END";
        private const string IfYouSee = "If you're seeing this, you either wanted to know what the bad ending of our crewmate's story is, or you've simply played long enough to die a couple of times.";
        private const string EitherWay = "Either way, here we are. In a distant and hopeless parallel universe, the crewmate’s story might have gone something like this:";
        private const string TheBrave = "The brave crewmate did his best to remain calm in this stressful situation. He saw the floating, face-shaped creature and then glanced over at the key.";
        private const string HisChance = "He saw his chance—he just needed to make a run for it, dodge the head, grab the key, and he would surely make it to the door.";
        private const string TheRun = "The race for the key began. He was fast, almost able to grab it, but he didn’t expect the creature to move that quickly. They were now face to face.";
        private const string NoMatter = "But no matter how much he struggled to resist and defend himself, it was over. That awful creature had gotten the better of him.";
        private const string TurningDark = "Everything was turning dark fast, and breathing became difficult for the crewmate. There was no way to escape or survive now...";
        private const string Fortunately = "But fortunately, this is not the fate of our specific crewmate, who successfully escaped the room.";
        private const string SecretEnd = "THE SECRET END!";
        private const string ButWhat = "But what was that? The crewmate didn't just surrender to the evil creature. Even though it seemed impossible, he regained his strength.";
        private const string CaughtOffGuard = "Caught off guard by the crewmate's final struggle, the floating head lost control of him, and he managed to break free.";
        private const string HeStarted = "He started sprinting towards the key, followed once again by the creature, but this time it was different.";
        private const string Successfully = "He successfully evaded it, grabbed the key, and managed to reach the door just in time.";
        private const string HeLearned = "He learned from his mistake, and this time, he finally escaped the room and the horrendous creature. It was finally over.";
        private const string TheFate = "(The crewmate's fate can be revealed by playing a little...)";
        private const string AsciiArt = "ASCII Art Designs:";
        private const string _Evil = "- eViL";
        private const string _DaFreakyG = "- DaFreakyG";
        private const string _Kevin = "- Kevin Lam";
        private const string Developer = "Developer:";
        private const string Niklas = "- Niklas Liam Mosbach";
        private const string TheEscapeRoom = "\r\n\r\n                      ________         ____                          ___                \r\n                     /_  __/ /  ___   / __/__ _______ ____  ___ ____/ _ \\___  ___  __ _ \r\n                      / / / _ \\/ -_) / _/(_-</ __/ _ `/ _ \\/ -_)___/ , _/ _ \\/ _ \\/  ' \\\r\n                     /_/ /_//_/\\__/ /___/___/\\__/\\_,_/ .__/\\__/   /_/|_|\\___/\\___/_/_/_/\r\n                                                    /_/                                 \r\n\r\n";
        private const string TheS = "                                Press the 'S' key, to start the game";
        private const string TheI = "                                Press the 'I' key, for game instructions";
        private const string TheL = "                                Press the 'L' key to view the lore";
        private const string TheE = "                                Press the 'E' key, to view easter eggs";
        private const string TheC = "                                Press the 'C' key, to view the credits";
        private const string Escape = "                                Press the 'Esc' key, to exit the game";
        private const string Invaild = "Invalid Input, please use the 'S', 'I' or the 'Esc' key to navigate the menu";


        #region Console Ouput
        static void Print(string msg) 
        {
            Console.WriteLine(msg);
        }

        static void PrintConsoleWrite(string singel) 
        {
            Console.Write(singel);
        }

        static void PrintConsoleWriteLine() 
        {
            Console.WriteLine();
        }

        static void PrintTwoConsoleWriteLines() 
        {
            Console.WriteLine();
            Console.WriteLine();
        }

        static void TintRed() 
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }
        #endregion


        #region Easter Egg Setup
        /// <summary>
        /// Each Easter-Egg is initiated in this section and can due to the 
        /// "Easter-Egg"Found == false, only be tracked once.
        /// Meaning, that the Easter-Egg counter will only add +1 for each new easter egg
        /// and not for already found ones.
        /// </summary>
        static void EvilEasterEgg()
        {
            Console.Clear();
            Print(Devil);
            PrintConsoleWriteLine();
            Print(FoundEvil);
            Console.ReadKey();
            //Checking if Easter-Egg has already been found
            if (devilFound == false) 
            {
                easterEgg = easterEgg + 1;
                devilFound = true;
                StartProgram();
            }
            else
            {
                StartProgram();
            }

        }
        static void HighEasterEgg()
        {
            Console.Clear();
            Print(High);
            PrintConsoleWriteLine();
            Print(FoundHigh);
            Console.ReadKey();
            if (weedFound == false)
            {
                easterEgg = easterEgg + 1;
                weedFound = true;
                StartProgram();
            }
            else
            {
                StartProgram();
            }
        }
        static void LewdEasterEgg()
        {
            Console.Clear();
            Print(Lewd);
            Print(FoundLewd);
            Console.ReadKey();
            if (censorFound == false)
            {
                easterEgg = easterEgg + 1;
                censorFound = true;
                StartProgram();
            }
            else
            {
                StartProgram();
            }
        }
        static void ErrorEasterEgg()
        {
            Console.Clear();
            Print(Error);
            PrintConsoleWriteLine();
            Print(FoundError);
            Console.ReadKey();
            if (errorFound == false)
            {
                easterEgg = easterEgg + 1;
                errorFound = true;
                StartProgram();
            }
            else
            {
                StartProgram();
            }
        }
        static void MOFEasterEgg()
        {
            Console.Clear();
            Print(Mof);
            PrintConsoleWriteLine();
            Print(FoundMof);
            Console.ReadKey();
            if (meaningOfLifeFound == false)
            {
                easterEgg = easterEgg + 1;
                meaningOfLifeFound = true;
                StartProgram();
            }
            else
            {
                StartProgram();
            }
        }
        static void EliteEasterEgg()
        {
            Console.Clear();
            Print(Elite);
            PrintConsoleWriteLine();
            Print(FoundElite);
            Console.ReadKey();
            if (eliteFound == false)
            {
                easterEgg = easterEgg + 1;
                eliteFound = true;
                StartProgram();
            }
            else
            {
                StartProgram();
            }
        }
        #endregion

        /// <summary>
        /// This code section's purpose, is to build the escape room, according to the user input
        /// and setting it up properly.        
        /// </summary>
        #region Room Setup

        ///<summary>
        /// RoomDetails method, will ask the user for the desired escape room size 
        /// and simultaneously manage the activation for the Easter-Eggs.
        ///</summary>
        static void SetRoomDetails()
        {
            TintRed();
            Print(PleaseAdjustRoom);
            PrintConsoleWriteLine();
            Print(HowWide);
            string userInputX = Console.ReadLine();
            
            //Leaves user the option to return to main menu if he pleases
            if (userInputX.Equals(Zero)) 
            {
                StartProgram();
            }
            else if (userInputX.Equals(SixHundredSixtySix))
            {
                EvilEasterEgg();
            }
            else if (userInputX.Equals(FourhundredTwenty))
            {
                HighEasterEgg();
            }
            else if (userInputX.Equals(SixtyNine))
            {
                LewdEasterEgg();
            }

            Int32.TryParse(userInputX, out wallX);
            //User can define the room size to this extend
            while (wallX < 15 || wallX > 30) 
            {
                Print(WrongInputWide);
                string userInputXTwo = Console.ReadLine();

                if (userInputXTwo.Equals(Zero))
                {
                    StartProgram();
                }
                else if (userInputXTwo.Equals(SixHundredSixtySix))
                {
                    EvilEasterEgg();
                }

                else if (userInputXTwo.Equals(FourhundredTwenty))
                {
                    HighEasterEgg();
                }
                else if (userInputXTwo.Equals(SixtyNine))
                {
                    LewdEasterEgg();
                }
                //Gives user the oppertunity to correct Input, if incorrect
                Int32.TryParse(userInputXTwo, out wallX); 
            }
            Print(HowTall);

            string userInputY = Console.ReadLine();

            if (userInputY.Equals(Zero))
            {
                StartProgram();
            }
            else if (userInputY.Equals(FourHundredFour))
            {
                ErrorEasterEgg();
            }
            else if (userInputY.Equals(FourtyTwo))
            {
                MOFEasterEgg();
            }
            else if (userInputY.Equals(ThousandThreehundredThirtySeven))
            {
                EliteEasterEgg();
            }
            Int32.TryParse(userInputY, out wallY);

            while (wallY < 5 || wallY > 20)
            {
                Print(WrongInputTall);
                string userInputYTwo = Console.ReadLine();

                if (userInputYTwo.Equals(Zero))
                {
                    StartProgram();
                }
                else if (userInputYTwo.Equals(FourHundredFour))
                {
                    ErrorEasterEgg();
                }
                else if (userInputYTwo.Equals(FourtyTwo))
                {
                    MOFEasterEgg();
                }
                else if (userInputYTwo.Equals(ThousandThreehundredThirtySeven))
                {
                    EliteEasterEgg();
                }
                Int32.TryParse(userInputYTwo, out wallY);
            }
        }

        /// <summary>
        /// The BuildRoom method creates a room using a 2D array and 
        /// based on the input provided by the user through the RoomDetails method.
        /// </summary>
        static void BuildRoom()
        {
            //Creates the 2D array, char by char
            room = new char[wallY, wallX];
            for (int y = 0; y < wallY; y++)
            {
                for (int x = 0; x < wallX; x++)
                {
                    //Defines conditions for room size
                    if (y == 0 || y == wallY - 1 || x == 0 || x == wallX - 1) 
                    {
                        room[y, x] = Wall; //Defines the walls 
                    }
                    else
                    {
                        room[y, x] = Empty; //Leaves the inner room empty
                    }
                }
            }
        }
        static void PrintRoomInstructions()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            PrintConsoleWriteLine();
            PrintConsoleWrite(Player);
            Console.ForegroundColor = ConsoleColor.Cyan;
            Print(TheCrewmate);
            Console.ResetColor();
            TintRed();
            Print(Crtls);
            PrintConsoleWrite(Key);
            Console.ForegroundColor = ConsoleColor.DarkYellow;
            Print(TheKey);
            TintRed();
            if (hasKey == true)
            {
                PrintConsoleWrite(DoorUnlocked);
                Console.ForegroundColor = ConsoleColor.Green;
                Print(TheDoor);
                TintRed();
            }
            else if (hasKey == false)
            {
                PrintConsoleWrite(DoorLocked);
                Console.ForegroundColor = ConsoleColor.DarkRed;
                Print(TheDoor);
                TintRed();
            }
            PrintConsoleWrite(Enemy);
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Print(TheEnemy);
            TintRed();

            //Second enemy will only be printed with specific room size
            if (wallX >= 18 && wallY >= 15) 
            {
                Print(SecondEnemy);
            }
            PrintConsoleWriteLine();
            Print(PressEsc);
            Console.ResetColor();
        }

        /// <summary>
        ///  DrawRoom method, will print the user defiened room.
        ///  It will start by iterating each line of the room array,
        ///  then set the color. Won't stop until whole room is printed.
        /// </summary>
        static void PrintRoom()
        {
            Console.Clear();

            //Is responsible for room height (y)
            for (int y = 0; y < wallY; y++)
            {
                //Is responsible for room wideness (x)
                for (int x = 0; x < wallX; x++)
                {
                    if (room[y, x] == KeySymbol)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                    }
                    else if (room[y, x] == CrewmateSymbol)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                    }
                    else if (room[y, x] == EnemyOneSymbol)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                    }
                    else if (room[y, x] == EnemyTwoSymbol)
                    {
                        TintRed();
                    }
                    else if (room[y, x] == Wall)
                    {
                        Console.ForegroundColor = ConsoleColor.Gray;
                    }
                    else if (room[y, x] == Door && hasKey == false)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkRed;
                    }
                    else if (room[y, x] == Door && hasKey == true)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                    }
                    //Will print whole room
                    Console.Write(room[y, x]); 
                    Console.ResetColor();
                }
                //Will begin a new line, after each drawn room line
                PrintConsoleWriteLine(); 
            }
            //Will display the instructions underneath the game
            PrintRoomInstructions(); 
        }
        #endregion

        #region Enemy Initiation
        /// <summary>
        /// In these steps, the two enemys of the game and wich spaces they can spawn in / access is defiened.
        /// The second enemy will only spawn in big rooms, not in small ones.
        /// </summary>
        
        static void InitializeEnemy()
        {
            //Ensures that enemy doesn't spawn out of bounds
            do
            {
                enemyY = rand.Next(1, wallY - 1);
                enemyX = rand.Next(1, wallX - 1);
            }
            //Enemy can only spawn on an empty space
            while ((enemyX == playerX && enemyY == playerY) || (enemyX == keyX && enemyY == keyY)); 
            room[enemyY, enemyX] = EnemyOneSymbol;
            Console.Write(room[enemyY, enemyX]);
        }

        static void InitializeSecondEnemy()
        {
            //With a certain room size, the second enemy will spawn
            if (wallX >= 18 && wallY >= 15) 
            {
                //Ensures that enemy doesn't spawn out of bounds
                do
                {
                    secondEnemyY = rand.Next(1, wallY - 1);
                    secondEnemyX = rand.Next(1, wallX - 1);
                }
                //Also the second enemy can only spawn on an empty space
                while ((secondEnemyX == playerX && secondEnemyY == playerY) || 
                        (secondEnemyX == keyX && secondEnemyY == keyY) || 
                        (secondEnemyX == enemyX && secondEnemyY == enemyY)); 
                room[secondEnemyY, secondEnemyX] = EnemyTwoSymbol;
                Console.Write(room[secondEnemyY, secondEnemyX]);
            }
        }
        #endregion

        #region Basic Game Principle

        /// <summary>
        /// Is responsible, for randomly spawning the player, aswell as the key.
        /// Also ensures, that player and key won't spwan on each other.
        /// </summary>
        static void PlayerAndKey()
        {
            //Random spawn location player
            playerY = rand.Next(1, wallY - 1);
            playerX = rand.Next(1, wallX - 1);
            room[playerY, playerX] = CrewmateSymbol;
            Console.Write(room[playerY, playerX]);

            //Random spawn location key
            keyY = rand.Next(1, wallY - 1);
            keyX = rand.Next(1, wallX - 1);
            room[keyY, keyX] = KeySymbol;
            Console.Write(room[keyY, keyX]);
            //Player and key won't spawn on the same space
            if (keyX == playerX && keyY == playerY) 
            {
                PlayerAndKey();
            }
        }

        /// <summary>
        /// The SetDoor method will randomly pick a side to spwan the door on.
        /// But it will also check and make sure, the door won't spawn in the corners
        /// of the room, that the player can't access.
        /// </summary>
        static void SetDoor()
        {
            //Random door spawn place
            int randomDoorLocation = new Random().Next(1, 5); 
            switch (randomDoorLocation)
            {
                //Door spawns top row
                case 1: 
                    doorY = (0);
                    //So that door won't spawn in the corner
                    doorX = rand.Next(1, wallX - 1); 
                    room[doorY, doorX] = Door;
                    Console.Write(room[doorY, doorX]);
                    break;

                //Door spawns bottom row
                case 2: 
                    doorY = (wallY - 1);
                    //So that door won't spawn in the corner
                    doorX = rand.Next(1, wallX - 1); 
                    room[doorY, doorX] = Door;
                    Console.Write(room[doorY, doorX]);
                    break;

                //Door spawns left row
                case 3:
                    //So that door won't spawn in the corner
                    doorY = rand.Next(1, wallY - 1); 
                    doorX = (0);
                    room[doorY, doorX] = Door;
                    Console.Write(room[doorY, doorX]);
                    break;

                //Door spawns right row
                case 4: 
                    //So that door won't spawn in the corner
                    doorY = rand.Next(1, wallY - 1); 
                    doorX = (wallX - 1);
                    room[doorY, doorX] = Door;
                    Console.Write(room[doorY, doorX]);
                    break;
            }
        }

        /// <summary>
        /// The PlayerConditions method will take care of player movement
        /// and will make sure that the player can pick up the key.
        /// It also takes care of the player not being able to go through
        /// the door without key and the player not being able to walk
        /// through walls.
        /// </summary>
        static void PlayerConditions()
        {
            playerMoved = true;

            //Player won't be able to use door without the key
            if (room[moveY, moveX] == room[doorY, doorX] && !hasKey) 
            {
                //Cancels the movement
                return; 
            }

            //So that player can't walk through walls
            if (room[moveY, moveX] != Wall) 
            {
                room[playerY, playerX] = Empty; //Leaves unused space in the escape room empty
                playerX = moveX; //The player will appear on the x-axis position, where he's being moved to
                playerY = moveY; //The player will appear on the y-axis position, where he's being moved to
                room[playerY, playerX] = CrewmateSymbol;
            }

            //Player can pick up the key if they share a space
            if (playerX == keyX && playerY == keyY) 
            {
                //When the player enters the key space the key will despawn and will be replaced with the player symbol
                room[keyY, keyX] = CrewmateSymbol; 
                hasKey = true;
            }
        }

        /// <summary>
        /// Will initiate the victory screen when player has the key 
        /// and enters the door space.
        /// Also prints the victory screen and tracks the players victorys.
        /// </summary>
        static void VictoryScreen()
        {
            //Checks if the player trys to enter the door space
            if (room[playerY, playerX] == room[doorY, doorX]) 
            {
                //Checks if player picked up the key and is allowed to enter the door
                if (hasKey == true) 
                {
                    Console.Clear();

                    //Tracks the wins of the user
                    wins = wins + 1; 
                    TintRed();
                    Print(Victory);
                    PrintConsoleWriteLine();
                    Print($"Your wins: {wins}");
                    PrintTwoConsoleWriteLines();
                    Print(ReturnMainMenu);
                    PrintConsoleWriteLine();
                    Print(ToExitGame);
                    Console.ResetColor();
                    ConsoleKeyInfo keyVictoryMenu = Console.ReadKey();

                    switch (keyVictoryMenu.Key)
                    {
                        //Returns user to main menu
                        default: 
                            StartProgram();
                            break;

                        //Exits the program
                        case ConsoleKey.Escape: 
                            Console.Clear();
                            Environment.Exit(0);
                            break;
                    }
                }
            }
        }

        /// <summary>
        /// Will initiate the game over screen and also prints 
        /// the game over screen and tracks the players losses.
        /// </summary>
        static void GameOverScreen()
        {
            Console.Clear();
            //Tracks the losses of the user
            loss = loss + 1; 
            TintRed();
            Print(LossScreen);
            PrintConsoleWriteLine();
            Print($"Your losses: {loss}");
            PrintTwoConsoleWriteLines();
            Print(ReturnMainMenu);
            PrintConsoleWriteLine();
            Print(ToExitGame);
            Console.ResetColor();
            ConsoleKeyInfo keyLossMenu = Console.ReadKey();

            switch (keyLossMenu.Key)
            {
                //Returns user to main menu
                default: 
                    StartProgram();
                    break;

                //Exits program
                case ConsoleKey.Escape: 
                    Console.Clear();
                    Environment.Exit(0);
                    break;
            }
        }

        /// <summary>
        /// Sets the rules for the player movement that will be used.
        /// The player can either use the wasd or arrow controlls.
        /// Using the controlls will make the player move +/- on the x/y axis.
        /// </summary>
        static void MovePlayer()
        {
            ConsoleKeyInfo keyInfo = Console.ReadKey(true);
            //moveX adjusts player position on x-axis
            moveX = playerX;
            //moveY adjusts player position on y-axis
            moveY = playerY; 

            switch (keyInfo.Key)
            {
                //Moves player up (- Y-Achse)
                case ConsoleKey.UpArrow:
                case ConsoleKey.W: 
                    moveY--;
                    break;

                //Moves player down (+ y-axis)
                case ConsoleKey.DownArrow:
                case ConsoleKey.S: 
                    moveY++;
                    break;

                //Moves player to the left (- x-axis)
                case ConsoleKey.LeftArrow:
                case ConsoleKey.A: 
                    moveX--;
                    break;

                //Moves player to the right (+ x-axis)
                case ConsoleKey.RightArrow:
                case ConsoleKey.D: 
                    moveX++;
                    break;

                //User has option to escape to the main menu during the game
                case ConsoleKey.Escape: 
                    StartProgram();
                    break;

                //Userinput will only be executed if, it's used as anticipated 
                default: 
                    MovePlayer();
                    break;
            }
            PlayerConditions();
            VictoryScreen();
        }
        #endregion

        #region Enemy Movement
        /// <summary>
        /// Will set the rules for both enemy movement behaviours 
        /// </summary>

        /// <summary>
        /// The enemy has a random chance to move up, down, right and left.
        /// The first enemy can move just 1 space per turn.
        /// The enemy can not walk through walls, or share spaces with 
        /// the key and door.
        /// </summary>
        static void EnemyMove()
        {
            //Last enemy x-axis position
            enemyLastMoveX = enemyX;
            //Last enemy y-axis position
            enemyLastMoveY = enemyY;
            //new enemy x-axis position
            enemyMoveX = enemyX;
            //new enemy y-axis position
            enemyMoveY = enemyY;

            //Enemy has one turn, after every player turn
            if (playerMoved == true) 
            {
                //The enemy can move +1 random space per move
                int randomEnemyPos = rand.Next(1, 5); 
                switch (randomEnemyPos)
                {
                    case 1:
                        enemyMoveY--;
                        break;
                    case 2:
                        enemyMoveY++;
                        break;
                    case 3:
                        enemyMoveX--;
                        break;
                    case 4:
                        enemyMoveX++;
                        break;

                }
                //To allow the enemy, to only move after the player used his own move
                playerMoved = false; 

                //The enemy can't share a space with the key/door/second enemy
                if (room[enemyMoveY, enemyMoveX] != Wall &&
                    !(enemyMoveY == doorY && enemyMoveX == doorX) &&
                    !(enemyMoveY == keyY && enemyMoveX == keyX) &&
                    !(enemyMoveY == secondEnemyY && enemyMoveX == secondEnemyX)) 
                {
                    //Prior enemy space is cleared
                    room[enemyY, enemyX] = Empty;
                    enemyX = enemyMoveX;
                    enemyY = enemyMoveY;
                    room[enemyY, enemyX] = EnemyOneSymbol;
                }

                //When player moves to field where opponent was last seen, or player and opponent
                //enter same field in same turn, the player goes Game Over
                if ((enemyX == playerX && enemyY == playerY) || 
                    (enemyLastMoveX == playerX && enemyLastMoveY == playerY)) 
                {
                    GameOverScreen();
                }
            }
        }

        static void SecondEnemyMove()
        {
            //The second enemy only acitvates with a certain room size
            if (wallX >= 18 && wallY >= 15) 
            {
                playerMoved = true;
                //Last enemy x-axis position
                secondEnemyLastMoveX = secondEnemyX;
                //Last enemy y-axis position
                secondEnemyLastMoveY = secondEnemyY;
                //New enemy x-axis position
                secondEnemyMoveX = secondEnemyX;
                //New enemy y-axis position
                secondEnemyMoveY = secondEnemyY;

                //Enemy has one turn, after every player turn
                if (playerMoved == true) 
                {
                    //The second enemy type, can move +2 random spaces per move, instead of just one
                    int randomSecondEnemy = rand.Next(1, 5); 
                    switch (randomSecondEnemy)
                    {
                        case 1:
                            secondEnemyMoveY = secondEnemyMoveY - 2;
                            break;
                        case 2:
                            secondEnemyMoveY = secondEnemyMoveY + 2;
                            break;
                        case 3:
                            secondEnemyMoveX = secondEnemyMoveX - 2;
                            break;
                        case 4:
                            secondEnemyMoveX = secondEnemyMoveX + 2;
                            break;

                    }
                    //To allow the enemy, to only move after the player used his move turn 
                    playerMoved = false; 

                    //This hinders second enemy to jump over the set escape room bounds,
                    //because he could otherwise jump over walls through his +2 spaces per move
                    if (secondEnemyMoveY < 1)
                    {
                        secondEnemyMoveY = 1;
                    }

                    if (secondEnemyMoveY > wallY - 2)
                    {
                        secondEnemyMoveY = wallY - 2;
                    }

                    if (secondEnemyMoveX < 1)
                    {
                        secondEnemyMoveX = 1;
                    }

                    if (secondEnemyMoveX > wallX - 2)
                    {
                        secondEnemyMoveX = wallX - 2;
                    }

                    //The second enemy can not share a space with the door/key/other enemy
                    if (room[secondEnemyMoveY, secondEnemyMoveX] != Wall && 
                      !(secondEnemyMoveY == doorY && secondEnemyMoveX == doorX) && 
                      !(secondEnemyMoveY == keyY && secondEnemyMoveX == keyX) && 
                      !(secondEnemyMoveY == enemyY && secondEnemyX == enemyX)) 
                    {
                        room[secondEnemyY, secondEnemyX] = Empty;
                        secondEnemyX = secondEnemyMoveX;
                        secondEnemyY = secondEnemyMoveY;
                        room[secondEnemyY, secondEnemyX] = EnemyTwoSymbol;
                    }

                    //The player loses when he enters the space where the enemy was just standing,
                    //or if the player and enemy chose the same space for their next position
                    if ((secondEnemyX == playerX && secondEnemyY == playerY) ||
                        (secondEnemyLastMoveX == playerX && secondEnemyLastMoveY == playerY)) 
                    {
                        GameOverScreen();
                    }
                }
            }
        }
        #endregion

        #region Main Menu
        static void Instructions()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Print(GameInstructions);
            PrintConsoleWriteLine();
            Print(Goal);
            Print(ToDoThat);
            Print(ThoughAvoid);
            Print(WalkingIntoEnemy);
            Print(DecideHowBig);
            Print(IfHeight);
            Print(ThisEnemy);
            PrintConsoleWriteLine();
            Print(ForBestExperience);
            Print(PleaseNote);
            PrintTwoConsoleWriteLines();
            Print(PressKey);
            Console.ResetColor();
            Console.ReadKey();
        }
        static void EasterEggs()
        {
            Console.Clear();
            TintRed();
            Print(TryToFind);
            Print(ToFind);
            Print(EveryEasterEgg);
            PrintConsoleWriteLine();
            Print(TheThreeEasterEgg);
            PrintConsoleWriteLine();
            Print(TheEvil);
            Print(TheHigh);
            Print(TheLewd);
            PrintConsoleWriteLine();
            Print(TheOtherTree);
            PrintConsoleWriteLine();
            Print(TheError);
            Print(TheElite);
            Print(TheMof);
            PrintConsoleWriteLine();
            PrintConsoleWriteLine();
            Print($"You found {easterEgg}/6 easter eggs!");
            Console.ResetColor();
            Console.ReadKey();
        }

        /// <summary>
        /// Depending on the victory and loss counts stats, the Lore method, 
        /// will print different endings.
        /// </summary>
        static void Lore()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Red;
            Print(TheLore);
            PrintTwoConsoleWriteLines();
            Print(DistantGalaxy);
            Print(HeFound);
            Print(JustWhen);
            Print(NowHeWas);
            Print(Surrender);
            Print(Attitude);
            PrintTwoConsoleWriteLines();

            //Good ending unlocks, by having 10 wins first
            if (wins >= 10) 
            {
                Print(EvenThough);
                Print(HeSaw);
                Print(SoHeDid);
                Print(ItWas);
                Print(BeforeTheCrewmate);
                Print(HeFelt);
                Print(WhileFleeing);
                Print(NoClue);
                PrintConsoleWriteLine();
                Print(TheEnd);

                //Bonus ending after collecting 10 losses afterwards  
                if (loss >= 10) 
                {
                    Console.Clear();
                    Print(IfYouSee);
                    Print(EitherWay);
                    PrintConsoleWriteLine();
                    Print(TheBrave);
                    Print(HisChance);
                    Print(TheRun);
                    Print(NoMatter);
                    Print(TurningDark);
                    PrintConsoleWriteLine();
                    Print(Fortunately);
                    Print(SecretEnd);
                }
            }

            //Bad ending unlocks, by having 10 losses first
            else if (loss >= 10) 
            {
                Print(TheBrave);
                Print(HisChance);
                Print(TheRun);
                Print(NoMatter);
                Print(TurningDark);

                //Bonus ending after collecting 10 wins afterwards
                if (wins >= 10)
                {
                    Console.Clear();
                    Print(ButWhat);
                    Print(CaughtOffGuard);
                    Print(HeStarted);
                    Print(Successfully);
                    Print(HeLearned);
                    Print(WhileFleeing);
                    Print(NoClue);
                    PrintConsoleWriteLine();
                    Print(SecretEnd);
                }
            }

            //Will be printed if no ending has been unlocked yet
            else
            {
                Print(TheFate);
            }
            Console.ResetColor();
            Console.ReadKey();
        }

        static void RollCredits()
        {
            Console.Clear();
            TintRed();
            Print(Credits);
            PrintTwoConsoleWriteLines();
            Print(AsciiArt);
            PrintConsoleWriteLine();
            Print(_Evil);
            Print(_DaFreakyG);
            Print(_Kevin);
            PrintConsoleWriteLine();
            Print(Developer);
            Print(Niklas);
            Console.ResetColor();
            Console.ReadKey();
        }
        #endregion

        #region Start And Reset Game
        static void StartProgram()
        {
            //Loops the whole program
            while (isRunning) 
            {
                ResetGame();
                Console.Clear();
                TintRed();
                PrintConsoleWrite(TheEscapeRoom);
                PrintConsoleWriteLine();
                Print(TheS);
                PrintConsoleWriteLine();
                Print(TheI);
                PrintConsoleWriteLine();
                Print(TheL);
                PrintConsoleWriteLine();
                Print(TheE);
                PrintConsoleWriteLine();
                Print(TheC);
                PrintConsoleWriteLine();
                Print(Escape);
                Console.ResetColor();
                ConsoleKeyInfo keyInfo = Console.ReadKey();


                switch (keyInfo.Key)
                {
                    //Starts the game
                    case ConsoleKey.S: 
                        Console.Clear();
                        SetRoomDetails();
                        BuildRoom();
                        PlayerAndKey();
                        InitializeEnemy();
                        InitializeSecondEnemy();
                        SetDoor();
                        //With each step the player takes, the whole room
                        //will be reprinted with the changes
                        while (isRunning) 
                        {
                            PrintRoom();
                            MovePlayer();
                            EnemyMove();
                            SecondEnemyMove();
                        }
                        break;

                    //Leads to instructions
                    case ConsoleKey.I: 
                        Instructions();
                        break;

                    //Leads to eastereggs
                    case ConsoleKey.E: 
                        EasterEggs();
                        break;

                    //Leads to lore
                    case ConsoleKey.L: 
                        Lore();
                        break;

                    //Leads to credits
                    case ConsoleKey.C: 
                        RollCredits();
                        break;

                    //To exit program
                    case ConsoleKey.Escape: 
                        Console.Clear();
                        Environment.Exit(0);
                        break;

                    //Default message, if user enters wrong input
                    default: 
                        Console.Clear();
                        TintRed();
                        Print(Invaild);
                        Console.ResetColor();
                        Console.ReadKey(true);
                        break;

                }
            }
        }

        /// <summary>
        /// Will reset the game contents that vary to 0, to make sure,
        /// that there won't be an error
        /// </summary>
        static void ResetGame()
        {
            playerX = 0;
            playerY = 0;
            keyX = 0;
            keyY = 0;
            //needs to be turned off, so that player doesn't instantly have the key on his second run
            hasKey = false; 
            doorX = 0;
            doorY = 0;
            //For reseting the whole room
            room = null; 

        }
        #endregion
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.Unicode;
            StartProgram();

        }
    }
}