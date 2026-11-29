using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C__Advanced.Reflection.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class InRangeAttribute:Attribute
    {
        public int min { get; set; }
        public int max { get; set; }

        public InRangeAttribute(int min, int max)
        {
            this.min = min;
            this.max = max;
        }
    }
}
