using System;
using System.Collections.Generic;
using System.Text;

namespace Cw34_1
{
    internal class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        public DateOnly createdDate { get; set; }
    }
}
