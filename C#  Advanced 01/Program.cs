namespace C___Advanced_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q 01

            //Range<int> intRange = new Range<int>(1, 10);
            //Console.WriteLine($"Is 5 in range: {intRange.IsInRange(5)}");
            //Console.WriteLine($"Is 20 in range: {intRange.IsInRange(20)}");

            //Console.WriteLine($"the Length  {intRange.Length()}");
            #endregion


            #region Q 02


            //var array = new int[] { 1, 2, 3, 4, 5 };
            //Console.WriteLine("Array before revers ");


            //foreach (var item in array)
            //{
            //    Console.Write(item + " ");
            //}
            //Console.WriteLine("'");
            //ArrayList.ReverseArray(array);
            //Console.WriteLine("Array after revers ");
            //foreach (var item in array)
            //{
            //    Console.Write(item + " ");
            //}

            #endregion




            #region Q 03


            //List<int> numbers = new List<int>();
            //for (int i = 1; i <= 10; i++)
            //{
            //    numbers.Add(i);
            //}
            //List<int> res = new List<int>();
            //res = ArrayList.EvenNum(numbers);


            //foreach (var item in res)
            //{
            //    Console.Write(item + " ");


            //}

            #endregion



            #region Q 04

            //FixedSizeList<int > list = new FixedSizeList<int>(10);
            //list.Add(1);
            //list.Add(2);
            //list.Add(3);
            //list.Add(4);
            //list.Add(5);
            //list.Add(6);
            //list.Add(7);
            //list.Add(8);
            //list.Add(9);
            //list.Add(10);

            //foreach (int  item in list) 
            //{
            //    Console.Write(item + " ");
            //}
            //Console.WriteLine();

            //Console.WriteLine(list.Get(5));


















            #endregion


            #region MyRegion
            StringAnalyzer analyzer = new StringAnalyzer();
            string test = "khaleedd";
            int index = analyzer.FirstIndex(test);

            if (index != -1)
                Console.WriteLine($"First non-repeated character: '{test[index]}' ");
            else
                Console.WriteLine("No non-repeated character found");
        }
    }

    #endregion

}
