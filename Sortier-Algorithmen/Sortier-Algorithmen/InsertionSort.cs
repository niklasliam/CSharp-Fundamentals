using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sortier_Algorithmen
{
    internal class InsertionSort
    {
        /// <summary>
        /// The InsertionSort algorithm sorts, by dividing the array into a sorted and unsorted part.
        /// This method sorts from low to high.
        /// This algortihm was taught and explained in the 
        /// OVL: "Algorithmen und Datenstrukturen - Chapter 2 - Abends"
        /// https://sae-gsa.cloud.panopto.eu/Panopto/Pages/Viewer.aspx?id=3bc94ba1-2078-4803-97ce-b23a01209a8e
        /// </summary>
        /// <param name="array">The array to be sorted</param>
        public static void SortLowToHigh(int[] array) 
        {
            //The current element to be sorted for the outer for-loop,
            //will take care of the border, between the sorted
            //and unsorted parts of the array
            int i;

            //A temporary variable that is used for swapping,
            //and will keep the value of the current element
            int temp;

            //The counter variable for the inner while-loop,
            //it's used to go backwards through the sorted part
            //of the array, to find the correct position for the
            //insertion of the current element
            int j;

            //Will start at the second position of the array,
            //the first element will be considered sorted
            //This for-loop will be executed until i is smaller
            //than the length of the array
            //After each iteration, i will be increased by 1
            for (i = 1; i < array.Length; i++)
            {
                //The current element will be saved,
                //in the temporary variable
                temp = array[i];

                //Is neceassary to find the correct insertion
                //position, for the in temp saved element
                j = i;

                //Makes it impossible for j to go out of bounds of the array
                //The element at the position j-1 will be compared to the temp element
                //If it's bigger than the temp value, the element at position j-1 must
                //be moved to the position to the right
                while (j > 0 && array[j - 1] > temp)
                {
                    //When the condition of the while-loop is fullfilled,
                    //the element at position j-1 will be moved to the right
                    array[j] = array[j - 1];

                    //j will be decreased by 1, so it can move backwards
                    j--;
                }

                //Will check if the while-loop was executed
                //When j equals i, moving isn't necessary
                //and temp was allready at the correct position
                //all along
                if (j != i)
                {
                    //The element from temp will be inserted in the correct j position
                    array[j] = temp;
                }
            }
        }

        /// <summary>
        /// The InsertionSort algorithm sorts, by dividing the array into a sorted and unsorted part.
        /// This method sorts from high to low.
        /// </summary>
        /// <param name="array">The array to be sorted</param>
        public static void SortHighToLow(int[] array)
        {
            int i;
            int temp;
            int j;
            for (i = 1; i < array.Length; i++)
            {
                temp = array[i];
                j = i;

                //When the previous element is smaller than the value of temp,
                //shift it  to the right
                while (j > 0 && array[j - 1] < temp)
                {
                    array[j] = array[j - 1];
                    j--;
                }

                if (j != i)
                {
                    array[j] = temp;
                }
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