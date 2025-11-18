using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Week_4
{
    internal class ParameterDemo
    {

        // Method 1: Increase number using ref
        public void Increase(ref int number)
        {
            number += 10;
        }

        // Method 2: Assign fullname using out
        public void GetFullName(out string fullname)
        {
            fullname = "Your Full Name";
        }

        // Method 3: Sum all numbers using params
        public int SumAll(params int[] numbers)
        {
            int sum = 0;
            foreach (int num in numbers)
            {
                sum += num;
            }
            return sum;
        }
    }
}