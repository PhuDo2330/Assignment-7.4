using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{

 
    public class ParkingSystem 

    {
        // declare parking space type 
        private int bigSlot;
        private int mediumSlot;
        private int smallSlot;
        //declare car types. Use const to assign value 
        private const int Big = 1;
        private const int Medium = 2;
        private const int Small = 3;


       
        //Constructor to assign values to parking Space Type per input

        public ParkingSystem(int big, int medium , int small )
        {
            bigSlot = big;
            mediumSlot = medium;
            smallSlot = small;

        }
        public bool AddCar(int carType)
        {
            switch (carType)
            {
                case Big:
                    if (bigSlot > 0) { bigSlot--; return true; }
                    return false;

                case Medium:
                    if (mediumSlot > 0) { mediumSlot--; return true; }
                    return false;

                case Small:
                    if (smallSlot > 0) { smallSlot--; return true; }
                    return false;

                default:
                    return false; 
            }
        }






    }
    internal class Program
    {
        static void Main(string[] args)
        {



        }
    }
}
