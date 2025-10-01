using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    internal class TypeA
    {
        private int x;
        internal int y;
        public int z;

        public TypeA()
        {
            x = 1; // Private is accessible within its
            y = 2; // Internal is accessible within its
            z = 3; // Public is accessible within its
        }
    }
}
