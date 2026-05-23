using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CashierApplicaion
{
    public class DiscountedItem : Item
    {
        private double item_discount;
        private double discounted_price;
        private double payment_amount;

        public DiscountedItem(string name, double price, int quantity, double discount)
            : base(name, price, quantity)
        {
            item_discount = discount * 0.01;
        }
        public override double getTotalPrice()
        {
            discounted_price = (item_price * item_quantity) *(1 -  item_discount);
            return discounted_price;
        }
        public void setPayment(double amount)
        {
            payment_amount = amount;
        }
        public double getChange()
        { 
            return payment_amount - discounted_price; 

        }

    }
}
