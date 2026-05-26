using ArraysLinkedLists;

Console.WriteLine("**** Learning About Linked Lists Vs Arrays ****");
//Declare Local Array
Console.WriteLine("- Initial Array ");
String[] localArray = { "watermelon", "grape", "cherry"};
displayArray(localArray);

/*
//Try changing value in the center
localArray[1] = "orange";
displayArray(localArray);

//Try adding new element
localArray[3] = "rose";
displayArray(localArray);
*/

//Create function to add new elements to an array
Console.WriteLine("- Add New Elements");
localArray = updateArray(localArray, 3, "kumquats");
displayArray(localArray);

//Now let's try this with linked lists
Console.WriteLine("**** Linked Lists *****");
LinkedList<String> fruit = new LinkedList<String>();
fruit.AddLast("kiwi");
fruit.AddLast("lime");
fruit.AddLast("lemon");
Console.WriteLine("- Initial List");
displayList(fruit);

//Add new item
Console.WriteLine("- Add New Item");
fruit.AddLast("tangerine");
displayList(fruit);

Console.WriteLine("- Insert New Item");
fruit.AddAfter(fruit.Find("lime"),"kumquat");
displayList(fruit);
 

//Create custom linked list/shopping cart list
Console.WriteLine("** Create Linked List from Scratch ***");
ShoppingCartList cart = new ShoppingCartList();
cart.Add("Book");
cart.Add("Computer");
cart.Add("Microwave");
Console.WriteLine("- Create Initial Shopping Cart");
cart.displayCart();

//Display first and last items from shopping cart
Console.WriteLine("Display Head: " + cart.firstItem.name);
Console.WriteLine("Display Tail: " + cart.lastItem.name);

static void displayArray(String[] ary)
{
    foreach (var e in ary)
        Console.WriteLine(e);
}

/* Create a function that returns a new array */
static String[] updateArray(String[] parameterArray,int position, String newValue)
{
    //Verify position exists within array or at the beginning\end
    if (position > parameterArray.Length || position < 0)
        return parameterArray;

    try
    {
        //Create a new array - set to the brand new size
        string[] internalArray = new string[parameterArray.Length + 1];

        //Copy the elements from the previous array
        for (int i = 0; i < position; i++)
            internalArray[i] = parameterArray[i];

        //Add the new element at the new position
        internalArray[position] = newValue;

        //Copy the remaining elements
        for (int i = position + 1; i <= parameterArray.Length; i++)
            internalArray[i] = parameterArray[i - 1];

        return internalArray;
    }
    catch (Exception e) 
    {
        Console.WriteLine(e.Message);
        return parameterArray;
    }

}

static void displayList(LinkedList<String> list)
{
    foreach (var l in list)
        Console.WriteLine(l);
}
 