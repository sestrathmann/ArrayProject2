// See https://aka.ms/new-console-template for more information
//A one-dimensional array of strings.

//Ask the user to input some text.

//A loop that iterates through each string in the array and adds the user's text input to the end of each string. This step will not output anything to the console, but will update each array element by appending the user's text.

//Then create a second loop that prints off each string in the array one at a time.

//initializing string array

using System.Runtime.CompilerServices;

string[] words = { "apple", "banana", "cherry", "date", "elderberry" };

//prompting user to enter text
Console.WriteLine("Please enter some text to append to each fruit:");

//grabbing user input
string userInput=Console.ReadLine();

//For loop looking at each element in the array and appending user input to each element
for (int i=0; i < words.Count(); i++)
{
    words[i] = words[i] + userInput;
}

//for loop printing out each element in the array after user input has been appended
for (int i = 0; i<words.Count();i++)

{
    Console.WriteLine(words[i]);
}






//INFINITE LOOP - fixed by adding an end to the loop with i<words.Count(). 
/*for (int i=0;i>=0;i++)
{
    Console.WriteLine("This is an infinite loop.");
}
*/


//fixed infinite loop 
for(int i=0;i<words.Count();i++)
{
    Console.WriteLine("This is not an infinite loop.");
}





//A loop where the comparison that’s used to determine whether to continue iterating the loop is a “<” operator.

string[] planets = { "pluto", "earth", "mercury", "uranus"};
for (int i=0;i<planets.Length;i++)
{
    Console.WriteLine(planets[i]);
};

//Add another loop where the comparison that’s used to determine whether to continue iterating the loop is a “<=” operator.
string[] continents = { "asia", "africa", "europe", "australia"};
for(int i=0;i<=3;i++)
{
    Console.WriteLine(continents[i]);
}
;






//A list of strings where each item in the list is unique.
List<string> guestList = new List<string> { "Shanley", "Jack", "Will", "Anna", "Chris", "Seth" };

//Ask the user to input text to search for in the list.
Console.WriteLine("Input a name to search on the guest list: ");
//receive user input
string userInputTwo = Console.ReadLine();

//A loop that iterates through the guestList list and then displays the index of the list item that contains matching text on the screen.
//setting boolean variable to check against after the loop
bool isFound = false;
for (int i = 0; i < guestList.Count(); i++) 
{
    //check if user input matches any index value in the list
    if (guestList[i].ToLower() == userInputTwo.ToLower())
        {
        //print this statement if the value matches user input
        Console.WriteLine("The name " + guestList[i] + " is on the guest list at index " + i);
        //change the boolean variable to true if a match is found
        isFound = true;
        //stop the loop if a match is found
        break;
    }
}
//check if no match was found after the loop
if (!isFound)
{
    Console.WriteLine("This name is not on the list");
}





//A list of strings that has at least two identical strings in the list. Ask the user to select text to search for in the list.

//Create a loop that iterates through the list and then displays the indices of the items matching the user-selected text. Ensure to remove any break statements that may prevent your code from returning multiple matches.

//Add code to the loop to check if the user put in text that isn't on the list and, if they did, tells the user their input is not on the list. (You do not need to provide any additional chances for the user to enter text.)

//initializing string list
List<string> names = new List<string> { "Shanley", "Jack", "Will", "Anna", "Chris", "Seth", "Anna", "Jack" };
//prompting user to enter a name to search for
Console.WriteLine("Input a name to search in the list: ");
//setting boolean variable to check if name is found
bool isNameFound = false;
//grabbing user input
string userInputName = Console.ReadLine();
//looping through the list to find all indexes matching user input
for (int i=0; i<names.Count; i++)
{
    //checking if the current index within the loop matches user input
    if (names[i].ToLower() == userInputName.ToLower())
    {
        Console.WriteLine("The input name is at index: "+i);
        isNameFound = true;
        //no break statement here to allow for multiple matches
    }
    //no else statement because we don't want a line for every item in the list if it does not match
}
//checking if no matches were found after the loop
if (!isNameFound)
{
    Console.WriteLine("This name is not in the list");
}





//Create a list of strings that has at least two identical strings in the list.

//Create a foreach loop that evaluates each item in the list, and displays a message showing the string and whether or not it has already appeared in the list. For example, if you had a list of letters: {“A”, “B”, “C”, “D”, “C”}, you could have the following print to the screen:

List<string> vegetables = new List<string> {"sqaush","carrot","lettuce","broccoli","carrot","spinach","lettuce"};

//helper list to check for duplicates
List<string> uniqueVegetables = new List<string>();
foreach (string vegetable in vegetables)
{
    //checking if the vegetable is already within the helper list, if so print duplicate message
    if (uniqueVegetables.Contains(vegetable))
    {
        Console.WriteLine(vegetable + ": this item is a duplicate");
    }
    else
    {//if vegetable NOT in helper list, print unique message and add to helper list
        Console.WriteLine(vegetable + ": this item is unique");
        uniqueVegetables.Add(vegetable);
    }
}