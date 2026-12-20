namespace Vektor_Mathematik
{
    #region Vector_Creation_And_Operation

    /// <summary>
    /// The struct that is responsible for
    /// the logic and math behind the vectors.
    /// </summary>
    internal struct VectorStruct
    {
        public float X { get; set; }
        public float Y { get; set; }
        public float Z { get; set; }

        //Sets the three components to 0
        public VectorStruct()
        {
            X = 0;
            Y = 0;
            Z = 0;
        }

        //Initalizes the 3 components
        public VectorStruct(float x, float y, float z)
        {
            X = x;
            Y = y;
            Z = z;
        }

        /// <summary>
        /// Adds two vectors together, by using the addition operation
        /// for the same components of the two different vectors.
        /// </summary>
        /// <param name="a">The first vector</param>
        /// <param name="b">The second vector</param>
        /// <returns>A new vector that is the result of the sum from the two input vectors</returns>
        public static VectorStruct operator +(VectorStruct a, VectorStruct b)
        {
            return new VectorStruct(a.X + b.X, a.Y + b.Y, a.Z + b.Z);
        }

        /// <summary>
        /// Substracts two vectors from each other, by using the substraction
        /// operation for the same components of the two different vectors.
        /// </summary>
        /// <param name="a">The first vector</param>
        /// <param name="b">The second vector</param>
        /// <returns>A new vector result by the difference of the two input vectors</returns>
        public static VectorStruct operator -(VectorStruct a, VectorStruct b)
        {
            return new VectorStruct(a.X - b.X, a.Y - b.Y, a.Z - b.Z);
        }


        /// <summary>
        /// Multiplies a vector with a scalar, by using the multiplication 
        /// operation. Every component of the vector will each be multiplied
        /// with the scalar.
        /// </summary>
        /// <param name="a">The first vector</param>
        /// <param name="scalar">The scalar value to multiply the vector by</param>
        /// <returns>A new vector where each component is multiplied by the scalar</returns>
        public static VectorStruct operator *(VectorStruct a, float scalar)
        {
            return new VectorStruct(a.X * scalar, a.Y * scalar, a.Z * scalar);
        }

        /// <summary>
        /// Static method to calculate the distance between two vectors.
        /// Will start by substracting each componant of the two vectors 
        /// with each other and will take the square of that result.
        /// All of the three squared results will then be added together,
        /// and the result of this will be squarerooted.
        /// </summary>
        /// <param name="a">The first vector</param>
        /// <param name="b">The second vector</param>
        /// <returns>The distance between the two vectors in form of a float number</returns>
        public static float Distance(VectorStruct a, VectorStruct b)
        {
            return (float)Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2) + Math.Pow(a.Z - b.Z, 2));
        }

        /// <summary>
        /// Non-Static method to calculate the distance between two vectors.
        /// "this." will reference the existing vector a object and will then
        /// start by substracting each componant of the two vectors 
        /// with each other and will take the square of that result.
        /// All of the three squared results will then be added together,
        /// and the result of this will be squarerooted.
        /// </summary>
        /// <param name="b">The second vector</param>
        /// <returns>The distance between two vectors in form of a float number</returns>
        public float Distance(VectorStruct b)
        {
            return (float)Math.Sqrt(Math.Pow(this.X - b.X, 2) + Math.Pow(this.Y - b.Y, 2) + Math.Pow(this.Z - b.Z, 2));
        }

        /// <summary>
        /// Calculates the length of the existing vector object,
        /// by multiplying each component with themselves, then 
        /// adding the results together and finnaly taking the square root
        /// of that result.
        /// </summary>
        /// <returns>The length of the vector as a float number</returns>
        public float Length()
        {
            return (float)Math.Sqrt((X * X) + (Y * Y) + (Z * Z));
        }

        /// <summary>
        /// Calculates the length of the existing vector object,
        /// by multiplying each component with themselves, then 
        /// adding the results together.
        /// </summary>
        /// <returns>The length of the vector as a float number</returns>
        public float LengthSquared()
        {
            return ((X * X) + (Y * Y) + (Z * Z));
        }
    }
    #endregion
    internal class Program
    {
        #region Variables
        private static float vectorX1;
        private static float vectorY1;
        private static float vectorZ1;
        private static float vectorX2;
        private static float vectorY2;
        private static float vectorZ2;
        private static float result;
        private static bool isRunning = true;
        private static bool startOver;
        private static VectorStruct vector1;
        private static ConsoleKeyInfo keyInfo;
        #endregion

        #region Constants
        private const string InvalidInput = "Invalid input. Please enter a valid number.";
        private const string Welcome = "Welcome to the Vector-Calculator!";
        private const string PleaseSelect = "Please select the first vector for the calculation.";
        private const string OnlyUse = "(Only use numbers from -100 to 100)";
        private const string X = "X";
        private const string Y = "Y";
        private const string Z = "Z";
        private const string WhatWould = "What would you like to do with your first Vector?";
        private const string Add = "1. Add another Vector";
        private const string Substract = "2. Subtract with another Vector";
        private const string Multiply = "3. Multiply the Vector with a Scalar";
        private const string Distance = "4. Calculate the Distance between 2 Vectors";
        private const string Length = "5. Calculate the Length of the Vector";
        private const string SquaredLength = "6. Calculate the Squared Length of the Vector";
        private const string Restart = "7. Choose new first Vector (Restarts Program)";
        private const string Esc = "Press the 'Esc' key to quit Program";
        private const string Enter = "Please enter the number of the operation you would like to perform: ";
        private const string PleaseSelectSecond = "Please select the second vector for the calculation";
        private const string EnterScalar = "Please enter the scalar you would like to multiply the vector with";
        private const string PressAny = "Invalid input. Please enter a valid number. (Press any key to continue)";
        #endregion

        #region Choosing_Vector_And_Operation

        /// <summary>
        /// Validates user input for each component, 
        /// to put together the user defiened vector.
        /// User input must be a number between -100 and 100.
        /// Invalid user input will cause the loop to repeat. 
        /// I came up with this method, with the help of "Perplexity AI"! https://www.perplexity.ai/hub/getting-started
        /// </summary>
        /// <param name="vectorInput">Name of the current vector component</param>
        /// <returns>A valid value within the range of -100, 100</returns>
        static float ValidateUserInput(string vectorInput)
        {
            float value;
            while (true)
            {
                //Will print the current vector component
                Console.Write($"{vectorInput}: ");
                //Will check if the user input is a valid float (only numbers from -100 to 100 are valid Inputs).
                //If it is, it will return the value, if not it will Print the error message and 
                //ask the user to enter a valid input
                if (float.TryParse(Console.ReadLine(), out value) && value >= -100 && value <= 100) 
                {
                    //When executed will return value,
                    //end the loop and the method for current stat
                    return value;
                }
                //Will be printed when user input is invalid
                Console.WriteLine(InvalidInput);
            }
        }

        /// <summary>
        /// Firstly the user is greeted and will be asked
        /// to creat the first vector.
        /// Then the user will assign the prefered float numbers,
        /// for each component of the vector, those will then be
        /// used to create the first vector object.
        /// </summary>
        static void SetFirstVector()
        {
            Console.WriteLine(Welcome);
            Console.WriteLine();
            Console.WriteLine(PleaseSelect);
            Console.WriteLine(OnlyUse);
            Console.WriteLine();
            vectorX1 = ValidateUserInput(X);
            vectorY1 = ValidateUserInput(Y);
            vectorZ1 = ValidateUserInput(Z);
            vector1 = new VectorStruct(vectorX1, vectorY1, vectorZ1);
            Console.Clear();
            //Will show the user the created vector
            Console.WriteLine($"Your first Vector has the following stats: ({vectorX1}, {vectorY1}, {vectorZ1})");
            Console.WriteLine();
            //Will be used to handle a loop, that will check
            //if the user wants to create a new first vector
            startOver = false;
        }

        /// <summary>
        /// The user is asked what kind of operation should
        /// be performed with the just created vector.
        /// </summary>
        static void ChooseOperation()
        {
            Console.WriteLine(WhatWould);
            Console.WriteLine(Add);
            Console.WriteLine(Substract);
            Console.WriteLine(Multiply);
            Console.WriteLine(Distance);
            Console.WriteLine(Length);
            Console.WriteLine(SquaredLength);
            Console.WriteLine(Restart);
            Console.WriteLine(Esc);
            Console.WriteLine();
            Console.Write(Enter);
            keyInfo = Console.ReadKey();
        }
        #endregion

        #region Operations

        /// <summary>
        /// User needs to create a second vector object 
        /// and the program performs an addition between the
        /// two existing vectors.
        /// </summary>
        static void AddVector()
        {
            Console.Clear();
            Console.WriteLine(PleaseSelectSecond);
            vectorX2 = ValidateUserInput(X);
            vectorY2 = ValidateUserInput(Y);
            vectorZ2 = ValidateUserInput(Z);
            //Vector 2 is created
            VectorStruct vector2Addition = new VectorStruct(vectorX2, vectorY2, vectorZ2);
            //Will perform the addition between the two vectors
            VectorStruct sum = vector1 + vector2Addition;
            Console.Clear();
            Console.WriteLine($"The sum of the two vectors is: ({sum.X}, {sum.Y}, {sum.Z})");
            Console.ReadKey();
            Console.Clear();
            //So user can keep on using the first vector
            startOver = false;
        }

        /// <summary>
        /// User needs to create a second vector object 
        /// and the program performs a sustraction between the
        /// two existing vectors.
        /// </summary>
        static void SubstractVector()
        {
            Console.Clear();
            Console.WriteLine(PleaseSelectSecond);
            vectorX2 = ValidateUserInput(X);
            vectorY2 = ValidateUserInput(Y);
            vectorZ2 = ValidateUserInput(Z);
            //Vector 2 is created
            VectorStruct vector2Substraction = new VectorStruct(vectorX2, vectorY2, vectorZ2);
            //Will perform the substraction between the two vectors
            VectorStruct difference = vector1 - vector2Substraction;
            Console.Clear();
            Console.WriteLine($"The difference of the two vectors is: ({difference.X}, {difference.Y}, {difference.Z})");
            Console.ReadKey();
            //So user can keep on using the first vector
            startOver = false;
            Console.Clear();
        }

        /// <summary>
        /// The user needs to enter a valid float number,
        /// this is the scalar that will be multiplied
        /// with the existing vector.
        /// </summary>
        static void MultiplyScalar()
        {
            Console.Clear();
            Console.Write(EnterScalar);
            //Will ask the user for a valid float number
            float scalar = ValidateUserInput("");
            //The product from multiplying the first vector
            //with the scalar is created
            VectorStruct product = vector1 * scalar;
            Console.Clear();
            Console.WriteLine($"The product of the vector and the scalar is: ({product.X}, {product.Y}, {product.Z})");
            Console.ReadKey();
            Console.Clear();
            //So user can keep on using the first vector
            startOver = false;
        }

        /// <summary>
        /// User needs to enter a second vector and the program,
        /// performs a calculation between the distance of the two vectors.
        /// </summary>
        static void CalculateDistance()
        {
            Console.WriteLine(PleaseSelectSecond);
            vectorX2 = ValidateUserInput(X);
            vectorY2 = ValidateUserInput(Y);
            vectorZ2 = ValidateUserInput(Z);
            //Vector 2 is created
            VectorStruct vector2Distance = new VectorStruct(vectorX2, vectorY2, vectorZ2);
            Console.Clear();
            //Will use the non static method to reference the
            //existing first vector and then calculate the distance
            //between it and the just created second vector
            Console.WriteLine(vector1.Distance(vector2Distance));
            Console.ReadKey();
            Console.Clear();
            //So user can keep on using the first vector
            startOver = false;
        }

        /// <summary>
        /// The first vector is used to calculate
        /// it's own length.
        /// </summary>
        static void CalculateLength()
        {
            Console.Clear();
            Console.WriteLine($"The length of the vector is: {vector1.Length()}");
            Console.ReadKey();
            Console.Clear();
            //So user can keep on using the first vector
            startOver = false;
        }

        /// <summary>
        /// The first vector is used to calculate
        /// it's own squared length.
        /// </summary>
        static void CalculateSquaredLength()
        {
            Console.Clear();
            Console.WriteLine($"The squared length of the vector is: {vector1.LengthSquared()}");
            Console.ReadKey();
            Console.Clear();
            //So user can keep on using the first vector
            startOver = false;
        }
        #endregion

        #region Program_Start
        /// <summary>
        /// contains all the components of the calculator
        /// and manages them.
        /// </summary>
        static void StartProgram() 
        {
            while (isRunning)
            {
                SetFirstVector();
                //The user can only creat a
                //new first vector by selecting 7
                while (!startOver)
                {
                    ChooseOperation();

                    switch (keyInfo.Key)
                    {
                        case ConsoleKey.D1:
                            AddVector();
                            break;

                        case ConsoleKey.D2:
                            SubstractVector();
                            break;

                        case ConsoleKey.D3:
                            MultiplyScalar();
                            break;

                        case ConsoleKey.D4:
                            Console.Clear();
                            CalculateDistance();
                            break;

                        case ConsoleKey.D5:
                            CalculateLength();
                            break;

                        case ConsoleKey.D6:
                            CalculateSquaredLength();
                            break;

                            //When user wants to use a different
                            //first vector
                        case ConsoleKey.D7:
                            Console.Clear();
                            StartProgram();
                            break;

                            //Exits the program
                        case ConsoleKey.Escape:
                            Console.Clear();
                            Environment.Exit(0);
                            break;

                        default:
                            Console.Clear();
                            Console.WriteLine(PressAny);
                            Console.ReadKey();
                            Console.Clear();
                            break;
                    }
                }
            }
        }
        #endregion

        static void Main(string[] args)
        {
            StartProgram();
        }
    }
}
