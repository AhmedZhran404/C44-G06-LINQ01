using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo.Extention_Method
{
    static class IntExtentionMethod
    {
        public static int Reverse(this int num)
        {
            int result = 0;
            while(num != 0)
            {
                result =  result * 10 + num % 10;
                num /= 10;
            }

            return result;
        }
    }
}
