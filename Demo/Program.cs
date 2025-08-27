using Day_01_G01;
using Demo.Extention_Method;
using Demo01.Data;
using static Day_01_G01.ListGenerator;

namespace Demo
{
    internal class Program
    {
        #region Rules for var and dynamic usage

        static public void print(/*var x --> Invalid*/ dynamic x /* Valid */)
        {
            /// Var
            ///  "Cannot be used as a return type, and cannot be used as an attribute or a property in a class."

            /// Dynamic
            /// "Can be used as a return type, and can be used as an attribute or a property in a class."

        }

        #endregion

        static void Main(string[] args)
        {

            #region Implicitly Typed Local Variable [Var - Dynamic]
            #region Var

            /// Complier Will Detect DataType Based On Initial Value At Compilation Time
            /// Must Be Initialzed
            /// Can Not Initialized With Null
            /// Can Not Change The DataType After Initialization

            //var x = 10;
            // x = "Ahmed"; --> Invalid
            // var y = null; ---> Invalid
            // var z; --> Invalid 
            #endregion


            #region Dynamic

            /// Complier Will Detect DataType Based On Last Value At RunTime
            /// May Be Initialzed
            /// Can  Initialized With Null
            /// Can  Change The DataType After Initialization


            /// dynamic x = 10;
            /// x = "Ahmed"; // Valid
            /// x = null; // Valid
            /// dynamic y; // Valid


            #endregion

            #endregion

            #region Extention Method

            // int x = 456;
            //
            // Console.WriteLine(x.Reverse());


            #endregion


            #region Anonymous Type

            //  var person01 = new { Id = 1, Name = "Test", Age = 20 };
            // 
            //  Console.WriteLine(person01.GetType().Name); // <>f__AnonymousType0`3
            //  // <>f__AnonymousType0`3 ==> [(0) --> Index Of AnonymousType In List && (3) --> Count Of Properties] 
            //  var person02 = new { Id = 2, Name = "Test", Age = 30 };
            //  Console.WriteLine(person01.GetType().Name); // <>f__AnonymousType0`3 --> Same Type Of Person01
            // 
            // 
            //  /// The compiler will generate the same anonymous type as long as:
            //  /// - The number of properties is the same
            //  /// - The property names are the same (case-sensitive)
            //  /// - The properties are defined in the same order
            //  ///  person02.Age = 10;  Invalid As It Readonly
            // 
            // 
            //  var person03 = person02 with { Name = "Mohamed" };
            // 
            //  Console.WriteLine(person03);
            //  Console.WriteLine(person02);
            //  Console.WriteLine(person01);
            //  Console.WriteLine($"Type Person03 {person03.GetType().Name}"); // <>f__AnonymousType0`3




            #endregion


            #region Linq Syntax


            // List<int> nums = [1,2,3,4,5,6,7,8,9];

            #region Fluent Syntax

            /// As a Static Method
            /// var oddNumbers01 = Enumerable.Where(nums, x => x % 2 != 0);


            /// As an Extension Method
            /// var oddNumbers02 = nums.Where(x => x % 2 != 0);

            // foreach ( var n in oddNumbers02)
            // {
            //     Console.Write($"{n} "); // 1 3 5 7 9
            // }


            #endregion

            #region Query Syntax

            /// Must Be Begin With From
            /// Must Be End With Select or Group By

            // var oddNums = from num in nums
            //               where num % 2 !=0
            //               select num;
            //
            // foreach( int num in oddNums)
            // {
            //     Console.WriteLine(num);
            // }



            #endregion


            #endregion


            #region LINQ Execution Ways
            // List<int> nums = [1, 2, 3, 4, 5, 6, 7, 8, 9];

            #region Deferred Excution

            /// var query = nums.Where(x => x % 2 != 0);
            ///
            ///
            /// nums.AddRange([10, 12, 13, 14, 15, 16, 17, 18, 19, 20]);
            ///
            /// foreach (var x in query)
            /// {
            ///     Console.WriteLine(x);
            /// }

            #endregion


            #region Immediate Execution

            /// var query = nums.Where(x => x % 2 != 0).ToList();
            ///
            ///
            /// nums.AddRange([10, 12, 13, 14, 15, 16, 17, 18, 19, 20]);
            ///
            /// foreach (var x in query)    // 1
            /// {                           // 3
            ///                             // 5
            ///     Console.WriteLine(x);   // 7
            ///                             // 9
            /// }


            #endregion

            #endregion


            #region Data Setup

            // Console.WriteLine(ProductList[0]);
            // Console.WriteLine(ProductList[1]);

            #endregion

            #region categories => Filter(Restriction) Operators [where]

            #region ExampleOne

            /// Fluent Syntax
            ///var result = ProductList.Where(product => product.UnitsInStock == 0);

            /// Query Syntax
            /// var result = from product in ProductList
            ///              where product.UnitsInStock == 0
            ///              select product;

            #endregion


            #region ExampleTwo

            /// Indexed Where
            /// index where Is Valid Only Fluent Syntax Can not Be Written Using Query Syntax
            ///  var result = ProductList.Where((product, index) => index < 10 && product.UnitsInStock == 0);

            //foreach ( var unit in result )
            //{
            //    Console.WriteLine(unit);
            //}

            #endregion

            #endregion


            #region Transformation(projection) Operators [Select , SelectMany]


            /// SelectMany --> Fluent Syntax
            /// var result = CustomerList.SelectMany(customer => customer.Orders);
            /// 
            /// 
            /// foreach ( var order in result )
            /// {
            ///     Console.WriteLine( order );
            /// }


            /// SelectMany In Query Syntax
            /// var customerOrders = from customer in CustomerList
            ///                      from order in customer.Orders
            ///                      select order;
            /// 
            /// foreach ( var order in customerOrders )
            /// {
            ///     Console.WriteLine( order );
            /// }


            /// Create a new sequence of anonymous objects containing only 
            /// the ProductID and ProductName for each product in ProductList
            /// var result = ProductList.Select(product => new { Id = product.ProductID , Name = product.ProductName });

            /// Query Syntax
            /// var result = from product in ProductList
            ///              select new
            ///              {
            ///                  Id = product.ProductID,
            ///                  Name = product.ProductName
            ///              };


            /// Example demonstrates how to:
            /// 1. Filter a collection using Where()
            /// 2. Project selected properties into an anonymous type using Select()
            /// 3. Apply calculations (10% discount) directly within the query
            /// This helps in writing concise, readable, and efficient LINQ queries.
            /// var discount = ProductList.Where(product => product.UnitsInStock == 0)
            ///                           .Select(product => new
            ///                           {
            ///                               Id = product.ProductID,
            ///                               Name = product.ProductName,
            ///                               newPrice = product.UnitPrice - (product.UnitPrice * 0.1m)
            ///                           });

            /// index Select
            /// var c = ProductList.Select((product , index) => new { index = index , product.ProductName});

            // Looping
            // foreach ( var item in c)
            // {
            //     Console.WriteLine(item);
            // }

            #endregion


            #region Ordering Operator

             /// Fluent Syntax
            /// var result = ProductList.OrderBy(product => product.UnitsInStock)
            ///                         .ThenBy(product => product.UnitPrice);

             /// Query Syntax
            /// var result = from product in  ProductList
            ///              orderby product.UnitsInStock , product.UnitPrice descending
            ///              select product;

             /// Reverse
            /// var result = ProductList.Where(product => product.UnitsInStock == 0).Reverse();

             // Looping
           // foreach ( var item in result )
           // {
           //     Console.WriteLine(item);
           // }

            #endregion


        }
    }
}
