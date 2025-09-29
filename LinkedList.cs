using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment6._1._1
{
    internal class LinkedList<HouseNode>
    {
        public HouseNode <House>? Head { get; private set; } // First node in the list
        public int Count { get; private set; } // Number of nodes in the list

        public LinkedList()
        {
            Head = null;
            Count = 0;
        }

        // Add a new node to the beginning of the list
        public void AddFirst(House houseData)
        {
            HouseNode<House> newHouseNode = new (houseData);
            newHouseNode.NextHouse = Head; // New node points to the current head
            Head = newHouseNode;      // New node becomes the new head
            Count++;
        }

        // Add a new node to the end of the list
        public void AddLast(House houseData)
        {
            HouseNode <House> newHouseNode = new (houseData);
            if (Head == null)
            {
                Head = newHouseNode;
            }
            else
            {
                HouseNode <House> current = Head;
                while (current.NextHouse != null)
                {
                    current = current.NextHouse;
                }
                current.NextHouse = newHouseNode;
            }
            Count++;
        }

        // Remove the first node from the list
        public void RemoveFirst()
        {
            if (Head == null)
            {
                throw new InvalidOperationException("List is empty.");
            }
            Head = Head.NextHouse;
            Count--;
        }

        // Remove the last node from the list
        public void RemoveLast()
        {
            if (Head == null)
            {
                throw new InvalidOperationException("List is empty.");
            }
            if (Head.NextHouse == null) // Only one node in the list
            {
                Head = null;
            }
            else
            {
                HouseNode<House> current = Head;
                while (current.NextHouse.NextHouse != null)
                {
                    current = current.NextHouse;
                }
                current.NextHouse = null;
            }
            Count--;
        }

        // Find a node by its data value
        public HouseNode<House> Find (int requestedHouseNumber)
        {
            HouseNode<House> current = Head;
            while (current != null)
            {
                if (current.HouseData.HouseNumber == requestedHouseNumber)
                {
                    return current;
                }
                current = current.NextHouse;
            }
            return null; // Not found
        }

        // Print all elements in the list
        public void PrintList()
        {
            HouseNode<House> current = Head;
            while (current != null)
            {
                Console.Write($"{current.HouseData} -> ");
                current = current.NextHouse;
            }
            Console.WriteLine("null");
        }
    }
}
