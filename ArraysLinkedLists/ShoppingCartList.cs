using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace ArraysLinkedLists
{
    class Item 
    {
        public String name;
        public Item nextItem;

        /* initialize shopping cart with first item */
        public Item(String name)
        {
            this.name = name;
            this.nextItem = null; //this is a pointer to the next item in the list.  
        }
    }

   class ShoppingCartList
    {
        public Item firstItem;
        public Item lastItem;

        public ShoppingCartList()
        {
            this.firstItem = null;
            this.lastItem = null;
        }

        /* Add a new item to the stack  - This method just updates the pointers to the next item*/
        public void Add(String name)
        {
            try 
            {
                
                //Create a new item to be added to the shopping cart list
                Item item = new Item(name);            

                //Check to see if the first item is empty. 
                if (this.firstItem == null)
                {  
                    this.firstItem = item;  //set first item in the list
                    this.lastItem = item;    
                }
                else 
                {
                    Item current = this.firstItem;  //grab the current first item 
 
                    //Create a loop to push items down the list - starting with the first item
                    while (current.nextItem != null) //While the next item isn't null
                    {
                        current = current.nextItem; //set current to next item 
                    }
                     current.nextItem = item; //set the next item to the new node  

                    //Set overarching values for the cart
                     this.lastItem = item; //the new item is the last item in 
                }
            }
            catch(Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
        public void displayCart()
        {
            Item current = this.firstItem;

            while (current != null)
            {
                Console.WriteLine( current.name);
                current = current.nextItem;
            } 
        }
    }
}
