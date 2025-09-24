using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Airchiet: 1 = Martivi davalebebi, 2 = Sashualo davalebebi");
        int choice = Convert.ToInt32(Console.ReadLine());

        if (choice == 1)
        {
            EasyTasks();
        }
        else if (choice == 2)
        {
            MediumTasks();
        }
        else
        {
            Console.WriteLine("Araswori archevani!");
        }
    }

   
    static void EasyTasks()
    {
     
        int[] arr1 = { 10, 20, 30, 40, 50 };
        Console.WriteLine("Masivis elementebi:");
        for (int i = 0; i < arr1.Length; i++)
        {
            Console.WriteLine(arr1[i]);
        }

       
        int[] arr2 = { 5, 9, 2, 12, 7 };
        int max = arr2[0];
        for (int i = 1; i < arr2.Length; i++)
        {
            if (arr2[i] > max)
                max = arr2[i];
        }
        Console.WriteLine("Maximaluri = " + max);

        
        int min = arr2[0];
        for (int i = 1; i < arr2.Length; i++)
        {
            if (arr2[i] < min)
                min = arr2[i];
        }
        Console.WriteLine("Minimaluri = " + min);

        
        int sum = 0;
        for (int i = 0; i < arr2.Length; i++)
        {
            sum += arr2[i];
        }
        Console.WriteLine("Jami = " + sum);

     
        Console.WriteLine("Masivi shualedidan:");
        for (int i = arr2.Length - 1; i >= 0; i--)
        {
            Console.WriteLine(arr2[i]);
        }

        
        int evenCount = 0, oddCount = 0;
        for (int i = 0; i < arr2.Length; i++)
        {
            if (arr2[i] % 2 == 0) evenCount++;
            else oddCount++;
        }
        Console.WriteLine("Luwebi: " + evenCount + ", Kentebi: " + oddCount);

        
        Console.Write("Sheiyvanet ricxvi sabazod: ");
        int num = Convert.ToInt32(Console.ReadLine());
        bool found = false;
        for (int i = 0; i < arr2.Length; i++)
        {
            if (arr2[i] == num)
            {
                found = true;
                break;
            }
        }
        if (found) Console.WriteLine("Ricxvi moidzebna!");
        else Console.WriteLine("Ricxvi ver moidzebna!");

        
        int[] copyArr = new int[arr2.Length];
        for (int i = 0; i < arr2.Length; i++)
        {
            copyArr[i] = arr2[i];
        }
        Console.WriteLine("Dakopirebuli masivi:");
        for (int i = 0; i < copyArr.Length; i++)
        {
            Console.Write(copyArr[i] + " ");
        }
        Console.WriteLine();

        
        int first = int.MinValue, second = int.MinValue;
        for (int i = 0; i < arr2.Length; i++)
        {
            if (arr2[i] > first)
            {
                second = first;
                first = arr2[i];
            }
            else if (arr2[i] > second && arr2[i] != first)
            {
                second = arr2[i];
            }
        }
        Console.WriteLine("Meore didi = " + second);

       
        Console.WriteLine("Elementebis xshiradoba:");
        for (int i = 0; i < arr2.Length; i++)
        {
            int count = 1;
            bool alreadyCounted = false;

            for (int j = 0; j < i; j++)
            {
                if (arr2[i] == arr2[j])
                {
                    alreadyCounted = true;
                    break;
                }
            }

            if (!alreadyCounted)
            {
                for (int k = i + 1; k < arr2.Length; k++)
                {
                    if (arr2[i] == arr2[k])
                        count++;
                }
                Console.WriteLine(arr2[i] + " gamoshveba " + count + "-jer");
            }
        }
    }

    // midlevel sakitxebi aqedan iwyeba
    static void MediumTasks()
    {
        
        int[] arr = { 1, 2, 3, 4, 5 ,6 };
        int k = 2; 
        Console.WriteLine("Masivi rotacia marjvniv:");
        for (int i = 0; i < arr.Length; i++)
        {
            Console.Write(arr[(i + k) % arr.Length] + " ");
        }
        Console.WriteLine();

        
        int[] arr2 = { 5, 2, 9, 1, 7, 8 };
        for (int i = 0; i < arr2.Length - 1; i++)
        {
            for (int j = 0; j < arr2.Length - i - 1; j++)
            {
                if (arr2[j] > arr2[j + 1])
                {
                    int temp = arr2[j];
                    arr2[j] = arr2[j + 1];
                    arr2[j + 1] = temp;
                }
            }
        }
        Console.WriteLine("Dalartebuli masivi:");
        foreach (int x in arr2) Console.Write(x + " ");
        Console.WriteLine();

        
        int[] arr3 = { 1, 2, 2, 3, 4, 4, 5 };
        Console.WriteLine("Unikaluri elementebi:");
        for (int i = 0; i < arr3.Length; i++)
        {
            bool duplicate = false;
            for (int j = 0; j < i; j++)
            {
                if (arr3[i] == arr3[j])
                {
                    duplicate = true;
                    break;
                }
            }
            if (!duplicate)
                Console.Write(arr3[i] + " ");
        }
        Console.WriteLine();

        
        int[] a = { 1, 3, 5 };
        int[] b = { 2, 4, 6 };
        int[] c = new int[a.Length + b.Length];
        int i1 = 0, i2 = 0, i3 = 0;
        while (i1 < a.Length && i2 < b.Length)
        {
            if (a[i1] < b[i2]) c[i3++] = a[i1++];
            else c[i3++] = b[i2++];
        }
        while (i1 < a.Length) c[i3++] = a[i1++];
        while (i2 < b.Length) c[i3++] = b[i2++];
        Console.WriteLine("Sheertebuli masivi:");
        foreach (int x in c) Console.Write(x + " ");
        Console.WriteLine();

        
        int[] arr4 = { 1, 2, 3, 4, 5 };
        int pos = 2, val = 99;
        int[] newArr = new int[arr4.Length + 1];
        for (int i = 0; i < pos; i++) newArr[i] = arr4[i];
        newArr[pos] = val;
        for (int i = pos; i < arr4.Length; i++) newArr[i + 1] = arr4[i];
        Console.WriteLine("MasIvi shemdeg chawerebit:");
        foreach (int x in newArr) Console.Write(x + " ");
        Console.WriteLine();

        
        int del = 3;
        int[] arr5 = { 1, 2, 3, 4, 5 };
        int[] arrDel = new int[arr5.Length - 1];
        int idx = 0;
        for (int i = 0; i < arr5.Length; i++)
        {
            if (arr5[i] != del)
            {
                arrDel[idx++] = arr5[i];
            }
        }
        Console.WriteLine("Masivi shemdeg washlebit:");
        foreach (int x in arrDel) Console.Write(x + " ");
        Console.WriteLine();


        int[] arr6 = { 1, 2, 3, 4, 5, 6 };
        int target = 7;
        Console.WriteLine("Jufti romlis jami = " + target);
        for (int i = 0; i < arr6.Length; i++)
        {
            for (int j = i + 1; j < arr6.Length; j++)
            {
                if (arr6[i] + arr6[j] == target)
                    Console.WriteLine(arr6[i] + " + " + arr6[j]);
            }
        }

     
        int[] arr7 = { 1, 2, 3, 2, 1 };
        bool isPal = true;
        for (int i = 0; i < arr7.Length / 2; i++)
        {
            if (arr7[i] != arr7[arr7.Length - 1 - i])
            {
                isPal = false;
                break;
            }
        }
        if (isPal) Console.WriteLine("Masivi aris palindromi");
        else Console.WriteLine("Masivi ar aris palindromi");

        
        int[] arr8 = { 1, 2, 4, 5 }; 
        int n = arr8.Length + 1;
        int totalSum = n * (n + 1) / 2;
        int sum2 = 0;
        for (int i = 0; i < arr8.Length; i++) sum2 += arr8[i];
        Console.WriteLine("Dasakldeli ricxvi = " + (totalSum - sum2));

        
        int[] arr9 = { 1, 1, 2, 2, 2, 3, 3 };
        int maxCount = 1, currentCount = 1, maxElement = arr9[0];
        for (int i = 1; i < arr9.Length; i++)
        {
            if (arr9[i] == arr9[i - 1]) currentCount++;
            else currentCount = 1;

            if (currentCount > maxCount)
            {
                maxCount = currentCount;
                maxElement = arr9[i];
            }
        }
        Console.WriteLine("Elementi " + maxElement + " igivea " + maxCount + "-jer mxolod");
    }
}
