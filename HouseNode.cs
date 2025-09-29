using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6._1._1
{
    internal class HouseNode<House>
    {
        public House HouseData { get; set; }
        public HouseNode <House>? NextHouse { get; set; }

        public HouseNode(House houseData)
        {
            HouseData = houseData;
            NextHouse = null; // Initially, a new node points to nothing
        }
    }
}
