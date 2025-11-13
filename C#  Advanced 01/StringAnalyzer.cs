using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C___Advanced_01
{
    public class StringAnalyzer
    {
        public int FirstIndex(string input)
        {
            Dictionary<char, int> freq = new Dictionary<char, int>();

            foreach (char c in input)
            {
                if (freq.ContainsKey(c))
                    freq[c]++;
                else
                    freq[c] = 1;
            }

            for (int i = 0; i < input.Length; i++)
            {
                if (freq[input[i]] == 1)
                    return i;
            }

            return -1;
        }
    }

}

