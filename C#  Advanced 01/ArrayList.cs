using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C___Advanced_01
{
    public static class ArrayList
    {
        public static void ReverseArray(Array array)
        {

            int left = 0;
            int right = array.Length - 1;
            while (left < right)
            {
                object temp = array.GetValue(left);
                array.SetValue(array.GetValue(right), left);
                array.SetValue(temp, right);
                left++;
                right--;
            }

        }

        public static List<int> EvenNum(List<int> List)
        {

            List<int> result = new List<int>();
            foreach (int i in List)
            {
                if (i % 2 == 0)
                {
                    result.Add(i);
                }

            }

            return result;

        }
    }
}
