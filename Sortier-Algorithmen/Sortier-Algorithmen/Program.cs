using System.Xml;
namespace Sortier_Algorithmen
{
    internal class Program
    {
        #region Variables
        private static int[] numbers;
        private static ConsoleKeyInfo keyInfo;
        private static int sizeValue;
        #endregion

        #region Constants
        private const string InvalidInput = "Invalid input. Please enter a valid number.";
        private const string Welcome = "Welcome to the Sorting-Algortihm!";
        private const string SelectOne = "If you want to sort your own numbers, please select 1";
        private const string SelectTwo = "If you want to sort random generated numbers, please select 2";
        private const string PressEsc = "Press ESC to exit the program";
        private const string HowMany = "How many numbers do you wish to sort? Please enter a number from 4 to 20!";
        private const string Size = "Size";
        private const string YourNumbers = "Your numbers are: ";
        private const string YourRndmNumbes = "Your random numbers are: ";
        private const string InvalidInputOneTwo = "Invalid input. Please select either 1 or 2.";
        private const string SelectAlgo = "Now select the sorting algorithm you want to use: ";
        private const string BubbleSortAlgo = "Bubble-Sort-Algorithm:";
        private const string BubbleSortOne = "1. Bubble Sort Low to High";
        private const string BubbleSortTwo = "2. Bubble Sort High to Low";
        private const string BubbleSortThree = "3. Bubble Sort Zig-Zag";
        private const string InsertionSortAlgo = "Insertion-Sort-Algorithm:";
        private const string InsertionSortFour = "4. Insertion Sort Low to High";
        private const string InsertionSortFive = "5. Insertion Sort High to Low";
        private const string InsertionSortSix = "6. Insertion Sort Zig-Zag";
        private const string SelectionSortAlgo = "Selection-Sort-Algorithm:";
        private const string SelectionSortSeven = "7. Selection Sort Low to High";
        private const string SelectionSortEight = "8. Selection Sort High to Low";
        private const string SelectionSortNine = "9. Selection Sort Zig-Zag";
        private const string InvalidOneNine = "Invalid input. Please use the process of 1 to 9.";
        #endregion

        /// <summary>
        /// Will initialize an array with the user chosen size
        /// and numbers. The input of the user will be checked,
        /// through the ValidateUserInputNumbers method.
        /// </summary>
        /// <param name="size">The size of the array</param>
        /// <returns>An array with valid user picked numbers</returns>
        static int[] GetUserInput(int size)
        {
            //Array will be as big as previously defined
            int[] inputArray = new int[size];
            for (int i = 0; i < size; i++)
            {
                //Depending on how big size is, the usert will enter
                //numbers through the ValidateUserInputNumbers method
                inputArray[i] = ValidateUserInputNumbers($"Number {i + 1}");
            }
            return inputArray;
        }

        /// <summary>
        /// This method will initiate the creation of an array with random numbers.
        /// </summary>
        /// <param name="size">The user defined size of the array</param> 
        /// <param name="min">the smallest allowed number that can be generated</param> 
        /// <param name="max">the biggest allowed number that can be generated</param> 
        /// <returns>An array with random numbers</returns>
        static int[] GenerateRandom(int size, int min, int max)
        {
            //New random object, to create random numbers
            Random random = new Random();

            //Will initialize an array with user defined size
            int[] randomArray = new int[size];
            for (int i = 0; i < size; i++)
            {
                //This will give the array the random numbers
                randomArray[i] = random.Next(min, max);
            }
            //Will return the finished array, with the random numbers
            return randomArray;
        }

        /// <summary>
        /// The user will enter a number to define how big he wants the array to be.
        /// Only if the input is a valid int between 4 and 20, the method will return the value,
        /// otherwise the user will get an invalid input message and the process will loop. 
        /// I came up with this method, with the help of "Perplexity AI"! https://www.perplexity.ai/hub/getting-started
        /// </summary>
        /// <param name="userSize">Will be displayed to the user</param>
        /// <returns>A valid int between 4 and 20 for the array size</returns>
        static int ValidateUserInputSize(string userSize)
        {
            int value = 0;
            while (true)
            {
                Console.Write($"{userSize}: ");
                if (int.TryParse(Console.ReadLine(), out value) && value >= 4 && value <= 20) // Validating the input
                {
                    return value;
                }
                Console.WriteLine(InvalidInput);
            }
        }

        /// <summary>
        /// The user will enter the number that should be part of the array.
        /// Only if the input is a valid int between -5000 and 5000, the method will return the value,
        /// otherwise the user will get an invalid input message and the process will loop.
        /// I came up with this method, with the help of "Perplexity AI"! https://www.perplexity.ai/hub/getting-started
        /// </summary>
        /// <param name="userNumber">Will be displayed to the user</param>
        /// <returns>A valid int between -5000 and 5000</returns>
        static int ValidateUserInputNumbers(string userNumber)
        {
            int value = 0;
            while (true)
            {
                Console.Write($"{userNumber}: ");
                if (int.TryParse(Console.ReadLine(), out value) && value >= -5000 && value <= 5000) 
                {
                    return value;
                }
                Console.WriteLine(InvalidInput);
            }
        }

        /// <summary>
        /// Will print the array.
        /// </summary>
        /// <param name="array">The array to be displayed</param>
        //From here on, the code (this method)
        //is from the OVL "Algorithmen und Datenstrukturen - Chapter 2 - Abends"
        //https://sae-gsa.cloud.panopto.eu/Panopto/Pages/Viewer.aspx?id=3bc94ba1-2078-4803-97ce-b23a01209a8e
        static void PrintArray(int[] array)
        {
            for (int i = 0; i < array.Length; i++)
            {
                Console.Write($"{array[i]} ");
            }
        }
        //End of the code from the OVL

        #region Text and Selection
        /// <summary>
        /// Allows the user to choose between entering own numbers or generated random numbers.
        /// </summary>
        static void NumberSelection()
        {
            Console.WriteLine(Welcome);
            Console.WriteLine();
            Console.WriteLine(SelectOne);
            Console.WriteLine(SelectTwo);
            Console.WriteLine();
            Console.WriteLine(PressEsc);
            ConsoleKeyInfo keyInfo = Console.ReadKey();

            switch (keyInfo.Key)
            {
                //If the user wishes to enter their own numbers
                case ConsoleKey.D1: 
                case ConsoleKey.NumPad1:
                    Console.Clear();
                    Console.WriteLine(HowMany);
                    sizeValue = ValidateUserInputSize(Size);
                    Console.Clear();
                    Console.WriteLine($"Please enter {sizeValue} numbers from -5000 to 5000");
                    numbers = GetUserInput(sizeValue);
                    Console.WriteLine(YourNumbers);
                    PrintArray(numbers);
                    Console.ReadKey();
                    Console.Clear();
                    break;

                //If the user wishes to generate random numbers
                case ConsoleKey.D2: 
                case ConsoleKey.NumPad2:
                    Console.Clear();
                    Console.WriteLine(HowMany);
                    sizeValue = ValidateUserInputSize(Size);
                    Console.Clear();
                    numbers = GenerateRandom(sizeValue, -5000, 5000);
                    Console.WriteLine(YourRndmNumbes);
                    PrintArray(numbers);
                    Console.ReadKey();
                    Console.Clear();
                    break;

                //User can exit program
                case ConsoleKey.Escape:
                    Console.Clear();
                    Environment.Exit(0);
                    break;

                //Will loop when input is invalid
                default:
                    Console.Clear();
                    Console.WriteLine(InvalidInputOneTwo);
                    Console.ReadKey();
                    Console.Clear();
                    NumberSelection();
                    break;
            }
        }

        /// <summary>
        /// Will display the text wich asks the user to select a sorting algorithm.
        /// </summary>
        static void AlgorithmSelection()
        {
            Console.Clear();
            Console.WriteLine(SelectAlgo);
            Console.WriteLine();
            Console.WriteLine(BubbleSortAlgo);
            Console.WriteLine(BubbleSortOne);
            Console.WriteLine(BubbleSortTwo);
            Console.WriteLine(BubbleSortThree);
            Console.WriteLine();
            Console.WriteLine(InsertionSortAlgo);
            Console.WriteLine(InsertionSortFour);
            Console.WriteLine(InsertionSortFive);
            Console.WriteLine(InsertionSortSix);
            Console.WriteLine();
            Console.WriteLine(SelectionSortAlgo);
            Console.WriteLine(SelectionSortSeven);
            Console.WriteLine(SelectionSortEight);
            Console.WriteLine(SelectionSortNine);
            Console.WriteLine();
            Console.WriteLine(PressEsc);
        }

        // <summary>
        /// Allows the user to choose a sorting algorithm and sorting order
        /// The user can select between Bubble Sort, Insertion Sort, and Selection Sort.
        /// Sorting either low to high, high to low, or in zig-zag order.
        /// </summary>
        static void SelectSortingProcess()
        {
            keyInfo = Console.ReadKey();
            switch (keyInfo.Key)
            {
                case ConsoleKey.D1:
                case ConsoleKey.NumPad1:
                    Console.Clear();
                    BubbleSort.SortLowToHigh(numbers);
                    PrintArray(numbers);
                    Console.ReadKey();
                    Console.Clear();
                    break;

                case ConsoleKey.D2:
                case ConsoleKey.NumPad2:
                    Console.Clear();
                    BubbleSort.SortHighToLow(numbers);
                    PrintArray(numbers);
                    Console.ReadKey();
                    Console.Clear();
                    break;

                case ConsoleKey.D3:
                case ConsoleKey.NumPad3:
                    Console.Clear();
                    BubbleSort.SortZigZag(numbers);
                    Console.ReadKey();
                    Console.Clear();
                    break;

                case ConsoleKey.D4:
                case ConsoleKey.NumPad4:
                    Console.Clear();
                    InsertionSort.SortLowToHigh(numbers);
                    PrintArray(numbers);
                    Console.ReadKey();
                    Console.Clear();
                    break;

                case ConsoleKey.D5:
                case ConsoleKey.NumPad5:
                    Console.Clear();
                    InsertionSort.SortHighToLow(numbers);
                    PrintArray(numbers);
                    Console.ReadKey();
                    Console.Clear();
                    break;

                case ConsoleKey.D6:
                case ConsoleKey.NumPad6:
                    Console.Clear();
                    InsertionSort.SortZigZag(numbers);
                    Console.ReadKey();
                    Console.Clear();
                    break;

                case ConsoleKey.D7:
                case ConsoleKey.NumPad7:
                    Console.Clear();
                    SelectionSort.SortLowToHigh(numbers);
                    PrintArray(numbers);
                    Console.ReadKey();
                    Console.Clear();
                    break;

                case ConsoleKey.D8:
                case ConsoleKey.NumPad8:
                    Console.Clear();
                    SelectionSort.SortHighToLow(numbers);
                    PrintArray(numbers);
                    Console.ReadKey();
                    Console.Clear();
                    break;

                case ConsoleKey.D9:
                case ConsoleKey.NumPad9:
                    Console.Clear();
                    SelectionSort.SortZigZag(numbers);
                    Console.ReadKey();
                    Console.Clear();
                    break;

                //User can exit program
                case ConsoleKey.Escape:
                    Console.Clear();
                    Environment.Exit(0);
                    break;

                //Will loop when input is invalid
                default:
                    Console.Clear();
                    Console.WriteLine(InvalidOneNine);
                    Console.ReadKey();
                    Console.Clear();
                    AlgorithmSelection();
                    SelectSortingProcess();
                    break;
            }
        }
        #endregion
        /// <summary>
        /// Contains the main logic of the program.
        /// </summary>
        static void StartProgram()
        {
            NumberSelection();

            AlgorithmSelection();

            SelectSortingProcess();
        }

        static void Main(string[] args)
        {
            while (true)
            {
                StartProgram();
            }
        }
    }
}

