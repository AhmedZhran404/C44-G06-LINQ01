using Day_01_G01;
using Demo01.Data;
using System.Runtime.Intrinsics.Arm;
using System.Threading;
using static Day_01_G01.ListGenerator;
namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region LINQ – Transformation Operators


            #region Q1

            /*
             1. Return a sequence of just the names of a list of products.
             */

            // var result = ProductList.Select(Product => Product.ProductName);
            //
            // foreach (var item in result)
            // {
            //     Console.WriteLine(item);
            // }

            #endregion


            #region Q2

            /*
             2. Produce a sequence of the uppercase and lowercase versions of each word in the original array 
                (Anonymous Types). 
             */
            //  string [] words = {"aPPLE", "BlUeBeRrY", "cHeRry"};
            //
            //  var result = words.Select(word => new { Upper = word.ToUpper() , Lower = word.ToLower()});
            //
            //  foreach ( var word in result)                                                // [Upper: APPLE , Lower: apple]
            //  {                                                                            // [Upper: BLUEBERRY , Lower: blueberry]
            //      Console.WriteLine($"[Upper: {word.Upper} , Lower: {word.Lower}]");  // [Upper: CHERRY , Lower: cherry]
            //  }



            #endregion

            #region Q3

            /*
             3. Returns all pairs of numbers from both arrays such that the number from numbersA is less 
                than the number from numbersB. 
             */

            //   int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 }; 
            //   int[] numbersB = { 1, 3, 5, 7, 8 }; 
            //   
            //   var result = from numA in numbersA
            //                from numB in numbersB
            //                where numA < numB
            //                select new { numA, numB };
            //
            //   foreach (var pair in result)
            //   {
            //       Console.WriteLine($"{pair.numA} is Less Than {pair.numB}");
            //   }

            // Answer
            //0 is Less Than 1
            //0 is Less Than 3
            //0 is Less Than 5
            //0 is Less Than 7
            //0 is Less Than 8
            //2 is Less Than 3
            //2 is Less Than 5
            //2 is Less Than 7
            //2 is Less Than 8
            //4 is Less Than 5
            //4 is Less Than 7
            //4 is Less Than 8
            //5 is Less Than 7
            //5 is Less Than 8
            //6 is Less Than 7
            //6 is Less Than 8
            #endregion

            #region Q4

            /*
             4. Select all orders where the order total is less than 500.00
             */

            // var result = CustomerList.SelectMany(c => c.Orders).Where(o => o.Total < 500);
            //
            // foreach (var order in result)
            // {
            //     Console.WriteLine(order);
            // }

            #endregion


            #region Q5
            /*
              
             5.Determine if the value of int in an array match their position in the array. 
               //5: False 
               //4: False 
               //1: False 
               //3: True    . . . . . . . . . . . . 

             */
            // int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //
            // var result = Arr.Select( (num , index) => new {num = num , IsMatch = (num == index)});
            //
            // foreach ( var item in result )
            // {
            //     Console.WriteLine($"{item.num}: {item.IsMatch}");
            // }

            // 5: False
            // 4: False
            // 1: False
            // 3: True
            // 9: False
            // 8: False
            // 6: True
            // 7: True
            // 2: False
            // 0: False

            #endregion


            #endregion

            #region LINQ - Restriction Operators<>

            #region Q1
            /*
             * 1. Find all products that are out of stock. 
             */

            // var result = ProductList.Where(product => product.UnitsInStock == 0);
            // 
            // foreach (var item in result)
            // {
            //     Console.WriteLine(item);
            // }


            #endregion

            #region Q2

            /*
             2. Find all products that are in stock and cost more than 3.00 per unit. 
             */

            // var result = ProductList.Where(product => product.UnitsInStock > 0 && product.UnitPrice > 3);
            // 
            // foreach (var item in result)
            // {
            //     Console.WriteLine(item);
            // }

            #endregion

            #region Q3

            /*
             3.Returns Numbers whose Position is Match their value  int[] Arr = {3,4,2,0,1,5,6};
             */
            // int[] Arr = { 3, 4, 2, 0, 1, 5, 6 };
            // var result = Arr.Select((num, index) => new { num = num, IsMatch = (num == index) });
            //
            //
            // foreach( var i in result)
            // {
            //     Console.WriteLine(i);
            // }




            #endregion


            #region Q4

            /*
               4.Produce a sequence containing some properties of Products, including UnitPrice which is 
               renamed to Price in the result  
            */

            //  var result = ProductList.Select(product => new { product.ProductID, product.ProductName, Price = product.UnitPrice });
            //
            //
            //  foreach (var item in result)
            //  {
            //      Console.WriteLine(item);
            //  }



            #endregion

            #region Q5

            /*
             * 5.Select all orders where the order was made in 1998 or later. 
             */

            //  var result = CustomerList.SelectMany(c => c.Orders).Where(o => o.OrderDate.Year < 1998);
            //
            //
            //  foreach (var order in result)
            //  {
            //      Console.WriteLine(order);
            //  }

            #endregion

            #endregion

            #region LINQ - Ordering Operators

            #region Q1
            /*1. Sort a list of products by name*/

            // var result = ProductList.OrderBy(product => product.ProductName);
            // 
            // foreach (var item in result)
            // {
            //     Console.WriteLine(item);
            // }

            #endregion

            #region Q2

            /*
             2. Sort a list of products by units in stock from highest to lowest.
             */

            // var result = ProductList.OrderByDescending(product => product.UnitsInStock);
            // 
            // foreach (var item in result)
            // {
            //     Console.WriteLine(item);
            // }

            #endregion

            #region Q3

            /*
             3. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
             */

            // string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //
            // var result = from str in Arr
            //              orderby str.Length , str
            //              select str;
            //
            // foreach (var item in result)
            // {
            //     Console.WriteLine(item);
            // }
            // one
            // six
            // two
            // five
            // four
            // nine
            // zero
            // eight
            // seven
            // three


            #endregion

            #region Q4

            /*
             4. Sort a list of products, first by category, and then by unit price, from highest to lowest.
             */

            //  var result = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            //
            //  foreach (var item in result)
            //  {
            //      Console.WriteLine(item);
            //  }

            #endregion

            #region Q5

            /*
             5. Sort first by-word length and then by a case-insensitive descending sort of the words in an 
                array. 
                String [] Arr = {"aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry"}; 
             */
            // string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };



            // var result = Arr.OrderBy(str => str.Length).ThenByDescending(str => str, StringComparer.OrdinalIgnoreCase);
            // 
            // 
            // foreach (var item in result)
            // {
            //     Console.WriteLine(item);
            // }
            #endregion

            #region Q6

            /*
             6. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in 
                the original array. 
                string [] Arr = {“zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine”};
             */

            // string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            // 
            // var result = Arr.Where(str => str[1] == 'i').Reverse();
            // 
            // foreach (var item in result)   // nine
            // {                              // eight
            //     Console.WriteLine(item);   // six
            // }                              // five


            #endregion
            #endregion

        }
    }
}
