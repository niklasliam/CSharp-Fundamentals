using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Sortier_Algorithmen
{
    internal class BubbleSort
    {
        /// <summary>
        /// The BubbleSort algorithm sorts, by going through the array and comparing neighbouring elements,
        /// and swaps them if it's necessary.
        /// This method sorts from low to high.
        /// This algortihm was taught and explained in the 
        /// OVL: "Algorithmen und Datenstrukturen - Chapter 1 - Abends"
        /// https://sae-gsa.cloud.panopto.eu/Panopto/Pages/Viewer.aspx?id=e05ed7d9-2bb5-46f5-aa10-b2330120742d
        /// </summary>
        /// <param name="array">The array to be sorted</param>
        public static void SortLowToHigh(int[] array) 
        {
            //The counter variable for the inner for-loop
            int i;

            //Will check if any swaps happened in the current iteration
            //of the do-while loop
            bool hasSwapped;

            //A temporary variable that is used for swapping
            int temp;

            //Will be repeated until hasSwapped is false,
            //and the array is therefore sorted
            do
            {
                //When hasSwapped is false, the array is sorted
                hasSwapped = false;

                //Will compare neighbouring elements and swap them if it's necessary
                for (i = 0; i < array.Length - 1; i++)
                {
                    //When the current element is bigger than the upcoming one
                    if (array[i] > array[i + 1])
                    {
                        //Saves the current value into the temporary variable
                        temp = array[i];

                        //Overwrites the current element with the upcoming one
                        array[i] = array[i + 1];

                        //Overwrites the upcoming element with the temporary value
                        array[i + 1] = temp;

                        //A swap happened, therefore hasSwapped is true
                        hasSwapped = true;
                    }
                }
            }
            //Will repeat the do-while-loop,
            //till hasSwapped will turn false
            while (hasSwapped);
        }

        /// <summary>
        /// This algorithm sorts, by going through the array and comparing neighbouring elements,
        /// and swaps them if it's necessary.
        /// This method sorts from high to low.
        /// </summary>
        /// <param name="array">The array to be sorted</param>
        public static void SortHighToLow(int[] array)
        {
            int i;
            bool hasSwapped;
            int temp;
            do
            {
                hasSwapped = false;

                for (i = 0; i < array.Length - 1; i++)
                {
                    //When the current element is smaller than the upcoming one
                    if (array[i] < array[i + 1])
                    {
                        temp = array[i];
                        array[i] = array[i + 1];
                        array[i + 1] = temp;

                        hasSwapped = true;
                    }
                }
            } 
            while (hasSwapped);
        }

        /// <summary>
        /// Sorts the array in ascending order and rearranges it into a zig-zag pattern,  
        /// swaping between the highest and lowest remaining values.
        /// </summary>
        /// <param name="array">The array to be sorted</param>
        public static void SortZigZag(int[] array)
        {
            //Take the array and sort it from low to high,
            //with the method from before
            SortLowToHigh(array);

            //For the smallest unsorted element
            int left = 0;

            //For the biggest unsorted element
            int right = array.Length - 1;

            //Will determine if the bigger or smaller element,
            //needs to be printed 
            bool printBig = true;

            //This while-loop will execute as long,
            //as the left int isn't bigger than the right int
            while (left <= right)
            {
                //When true, will print the biggest available element
                if (printBig)
                {
                    Console.Write($"{array[right]} ");

                    //The right int will be decreased by one
                    right--;
                }
                //When false, will print the smallest available element
                else
                {
                    Console.Write($"{array[left]} ");

                    //The left int will be increased by one
                    left++;
                }
                //Will swap the bool value every iteration
                printBig = !printBig;
            }
        }
    }
}
