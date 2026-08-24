using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_05
{
    internal class Driver
    {
        private int driverId;
        private string fullName;
        private int phoneNumber;

        public Driver(int driverId, string fullName, int phoneNumber)
        {
            this.driverId = driverId;
            this.fullName = fullName;
            this.phoneNumber = phoneNumber;
        }

        public int DriverId
        {
            get { return driverId; }
            set { driverId = value; }
        }

        public string FullName
        {
            get { return fullName; }
            set { fullName = value; }
        }

        public int PhoneNumber
        {
            get { return phoneNumber; }
            set { phoneNumber = value; }
        }
    }
}
