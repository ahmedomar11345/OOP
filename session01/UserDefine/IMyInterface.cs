using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session01.UserDefine
{
    internal interface IMyInterface
    {
        //What we can write inside interface
        //1- Signature of method
        public void MyFunction();

        //2- Signature of property
        public int MyProperty { get; set; }

        //3- Fully Implemented method ==> C# 8.0
        public void MyFunction02()
        {
            Console.WriteLine("Hello std");
        }
    }
}
