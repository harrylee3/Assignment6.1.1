using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6._1._1
{
    internal class House
    {
        public int HouseNumber { get; set; }
        public string? HouseAddress { get; set; }
        public string? HouseType { get; set; }
        public House (int houseNumber, string houseAddress, string houseType)
        {
            HouseNumber = houseNumber;
            HouseAddress = houseAddress;
            HouseType = houseType;
        }

    }
}
