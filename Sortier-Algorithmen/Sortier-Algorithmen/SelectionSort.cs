using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortier_Algorithmen
{
    internal class SelectionSort
    {
        /// <summary>
        /// The SelectionSort sorts the array by keeping on to put the smallest number
        /// in the fitting postion of the array.
        /// This method sorts from low to high.
        /// I used the website "CodeMaze" to understand this algorithm!
        /// https://code-maze.com/csharp-selection-sort/
        /// </summary>
        /// <param name="array">The array to be sorted</param>
        public static void SortLowToHigh(int[] array)
        {
            //Saves the value of the smallest index
            //that can be found in the unsorted array
            int smallestIndex;

            //The counter variable for the outer for-loop
            //is responsible for the boarder between the
            //sorted and unsorted parts of the array
            int i;

            //The counter variable for the inner for-loop,
            //is responsible to find the smallest element
            //in the unsorted parts of the array
            int j;

            //A temporary variable that is used for swapping
            int temp;

            //Will iterate through the array, but stop before the last element
            //It will iterate until the whole array is sorted
            for (i = 0; i < array.Length - 1; i++)
            {
                //At the beginning of every iteration, it's assumed,
                //that the current index is the smallest
                smallestIndex = i;

                //Will iterate through the unsorted parts of the array from i+1 till the end
                //and search for a smaller element
                for (j = i + 1; j < array.Length; j++)
                {
                    //If a smaller element is found, it's index will be 
                    //taken as the new smallest index
                    if (array[j] < array[smallestIndex]) 
                    {
                        //Change the smallest index
                        smallestIndex = j; 
                    }
                }
                //The smallest element that was found, will be put in the fitting position
                //Temp is used for this swapping process
                temp = array[smallestIndex];
                array[smallestIndex] = array[i];
                array[i] = temp;
            }
        }

        /// <summary>
        /// This algorithm sorts the array by keeping on to put the biggest number
        /// in the fitting postion of the array.
        /// This method sorts from high to low.
        /// </summary>
        /// <param name="array">The array to be sorted</param>
        public static void SortHighToLow(int[] array)
        {
            int biggestIndex;
            int i;
            int j;
            int temp;

            for (i = 0; i < array.Length - 1; i++)
            {
                //At the beginning of every iteration, it's assumed,
                //that the current index is the biggest
                biggestIndex = i; 
                for (j = i + 1; j < array.Length; j++)
                {
                    //If a bigger element is found, it's index will be 
                    //taken as the new biggest index
                    if (array[j] > array[biggestIndex]) 
                    {
                        //Change the biggest index
                        biggestIndex = j;  
                    }
                }
                //The biggest element that was found, will be put in the fitting position
                temp = array[biggestIndex];
                array[biggestIndex] = array[i];
                array[i] = temp;
            }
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