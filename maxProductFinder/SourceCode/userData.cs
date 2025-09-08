using System;

namespace CSharp_Assignment_Q2_maximumProductFinder
{
    public class UserInputDynamicLayout
    {
        public static int Computation(string data)
        {
            long number = Convert.ToInt64(data);
            return ProductCalculator.FindMaxProduct(number);
        }

    }
}