using System;

namespace LabaSort
{
    class Program
    {
        static void bubbleSort(int[] array, int size)
        {
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size - i - 1; j++)
                {
                    if (array[j] > array[j + 1])
                    {
                        int temp = array[j];
                        array[j] = array[j+1];
                        array[j + 1] = temp;
                    }
                }
            }
        }

        static void insertSort(int[] array, int size)
        {
            for (int i = 1; i < size; i++)
            {
                int key = array[i];
                int j = i - 1;

                while(j >= 0 && array[j] > key)
                {
                    array[j + 1] = array[j];
                    j--;
                }
                array[j + 1] = key;
            }
        }

        static void selectSort(int[] array, int size)
        {
            for( int i = 0;  i < size; i++)
            {
                int minIndex = i;
                for (int j = i + 1; j < size; j++)
                {
                    if (array[j] < array[minIndex])
                    {
                        minIndex = j;
                    }
                }
                int temp = array[minIndex];
                array[minIndex] = array[i];
                array[i] = temp;
            }
        }

        static void Main()
        {
            Console.Write("Введите размер массива: ");
            int size = int.Parse(Console.ReadLine());

            int[] array = new int[size];
            Console.WriteLine($"Заполните массив с размером {size}");

            for (int i = 0; i < size; i++)
            {
                array[i] = int.Parse(Console.ReadLine());
            }

            int[] bubbleArray = array;
            int[] insertArray = array;
            int[] selectArray = array;

            bubbleSort(bubbleArray, size);

            Console.Write("\nBubble sort: ");

            for(int i = 0; i < size; i++)
            {
                Console.Write(bubbleArray[i] + " ");
            }

            insertSort(insertArray, size);

            Console.Write("\nInsert sort: ");

            for (int i = 0; i < size; i++)
            {
                Console.Write(insertArray[i] + " ");
            }

            selectSort(selectArray, size);

            Console.Write("\nSelect sort: ");

            for (int i = 0; i < size; i++)
            {
                Console.Write(selectArray[i] + " ");
            }
        }
    }
}