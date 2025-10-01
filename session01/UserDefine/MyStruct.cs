using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session01.UserDefine
{
    internal struct MyStruct
    {
        //What we can write inside class
        //1-attributes
        int myAttribute; //default access modifier is private
        //2-functions
        internal void MyFunction()
        {
            Console.WriteLine("MyFunction");
        }
        //3-properties
        public int MyProperty { get; set; }
        //4-event
    }
}
