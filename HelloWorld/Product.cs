using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HelloWorld
{
    class Product
    {
        int prodId;
        string prodName;
        float prod_price,quantity,stock_value;

        public void cal_stockValue()
        {
            stock_value = quantity * prod_price;
        }

        public void upd_prodQty(float newQty)
        {
            if(newQty>0)
            {
                quantity = newQty;
                Console.WriteLine("Quantity updated Successfully");
            }
            else
            {
                Console.WriteLine("Invalid quantity");
            }
        }
        public void displayProd(int id,string name,float price)
        {
            this.prodId = id;
            this.prodName = name;
            this.prod_price = price;
            cal_stockValue();
            Console.WriteLine("Product ID : "+prodId);
            Console.WriteLine("Product Name : "+prodName);
            Console.WriteLine("Product price : " + prod_price);
            Console.WriteLine("Product qty : " + quantity);
            Console.WriteLine("Product stock : " + stock_value);
        }
    }
}
