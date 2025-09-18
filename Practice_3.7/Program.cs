using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice_3._7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {


                int[] arr = { 64, 25, 12, 22, 11 };
                sort(arr);
                Console.WriteLine("Sorted Array");
                printArray(arr);
            }
            catch (Exception e)
            {
                Console.WriteLine($"Error encountered. \n{e.ToString()}");
            }
            finally
            {
                Console.ReadKey();
            }

        }
        static void sort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = i + 1; j < arr.Length; j++)
                {
                    if (arr[i] > arr[j])
                    {
                        int temp = arr[i];
                        arr[i] = arr[j];
                        arr[j] = temp;
                    }
                }
            }
        }
        static void printArray(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n; ++i)
                // if (i < arr.Length - 1) 
                Console.Write(arr[i] + " | ");

            Console.WriteLine();

        }
    }
}


    
    


