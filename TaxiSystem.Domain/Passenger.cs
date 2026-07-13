using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiSystem.Domain
{
    public class Passenger : Person
    {
        private decimal WalletBalance;
        public decimal _walletbalance 
        {
            get { return WalletBalance ; }
            set 
            {
                if (value < 0) 
                {
                    throw new ArgumentException(nameof(WalletBalance),"the wallet balance has a problem");
                }   
                WalletBalance = value ; 
            }

        }

        public Passenger(string firstname, string lasttname, string phonenumber ):base(firstname, lasttname, phonenumber)
        {s
        }
        public override string ToString()
        {
            return $"Name: {_firstname + " " + _lasttname} ,  Phone number : {_phonenumber} , Wallet Balance : {_walletbalance}";
        }
    }
}
