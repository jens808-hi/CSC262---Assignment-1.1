// Allows the use of a stopwatch for performance timing and Hashset to track unique pickups
using System.Diagnostics;
using System.Collections.Generic;

/* The main class of my program "Doom Meets Marvel Pickup Simulator." Program generates unique weapon,         
   ammo, or ability based on user input, sorts them, and checks for duplicates.
   Also measures performance time of generating and sorting pickups using a stopwatch */
class DoomMeetsMarvel // Pickup Simulator Game
{
    // Method to generate pickups (weapons/ammo) based on the number of pickups the user wants
    static int[] GeneratePickups(int pickupCount)
    {
        // Seed this random number generator with a constant seed value to ensure repeated results
        Random random = new Random();

        // Hashset to track only unique item (epic) pickups; ensuring no duplicates
        HashSet<int> epicPickups = new HashSet<int>();

        // Creates an array to hold random numbers (pickups) generated based on user input
        int[] pickups = new int[pickupCount];
        int index = 0; // used to fill the array with pickups

        // Adjusts the range of random numbers based on how many pickups the user requests
        int maxRange = pickupCount * 2;

        // Loop to generate random numbers (representing pickup types) until the array is full
        while (index < pickupCount)
        {
            // Generates a random number which represents the pickup type (weapon, ammo, ability)
            int pickup = random.Next(0, maxRange); // Range set for a variety of pickup types
            // Add to array only if unique
            if (epicPickups.Add(pickup))
            {
                // Stores the unique pickup in the array
                pickups[index] = pickup;
                // Increments the index to fill the next spot in the array
                index++;
            }
        }
        // returns the array of of weapon, ammo, or ability types
        return pickups;
    }

    // Main method where the user interacts with the program 
    static void Main()
    {

        // Loop to allow for rerunning the simulator multiple times
        bool runAgain = true;

        // Continue running the program as long as the user wants
        while (runAgain)
        {
            // Displays the title of my program
            Console.WriteLine("************ DOOM - MARVEL Style Pickup Simulator ************");

            // Prompts the user to enter the number of pickups they want to generate
            Console.WriteLine("Enter number of pickups (1 - 50000): ");
            // Variable to store the user's input
            int pickupCount;
            // Reads and validates the user input 
            bool isValidInput = int.TryParse(Console.ReadLine(), out pickupCount);

            // Checks if user input is a valid number within the range 
            if (!isValidInput || pickupCount <= 0 || pickupCount >= 50000)
            {
                // Displays invalid message and exits
                Console.WriteLine("Invalid input! Please enter a number between 1 and 50,000.");
                // Exit if the input is not valid
                return;
            }

            // Begin "throwaway results" to prevent just-in-time compilation from artificially slowing down code; stalling  
            Console.WriteLine("\nRunning throwaway results so complier can catch up...");
            // Throwaway run for generator
            GeneratePickups(pickupCount);
            // Throwaway run for sorting 
            Array.Sort(GeneratePickups(pickupCount));

            // Added in an additional throwaway run for generator to the random number generator not fully catching up
            for (int i = 0; i < 5; i++) // Runs the generator 5 times 
            {
                // Throwaway run for generator
                GeneratePickups(pickupCount);
            }
            // Added in an additional throwaway run for sorting due to the random number generator not fully catching up
            for (int i = 0; i < 5; i++) // Runs the generator 5 times 
            {
                // Throwaway run for sorting
                Array.Sort(GeneratePickups(pickupCount));
            }

            // Stopwatch to measure the time it takes to generate and sort pickups
            Stopwatch stopwatch = new Stopwatch();

            // Time pickup generator
            stopwatch.Start(); // Starts the stopwatch to begin measuring how long it takes to generate the pickup inventory array 
            // Calls the GeneratePickups method which creates the random array of integers that represent weapon, ammo, ability pickups
            int[] pickupInventory = GeneratePickups(pickupCount); 
            // Stops the stopwatch immediately after generation is complete so nothing else is measured
            stopwatch.Stop();
            // Stores the elapsed time in milliseconds to make it more readable
            double generationTime = stopwatch.Elapsed.TotalMilliseconds;

            // Time sorting the inventory 
            stopwatch.Restart(); // Restarts the stopwatch to reset the time to 0, allowing us to measure sorting separately from generation
            // Sorts the pickupInventory array from smallest to largest using the Array.Sort method
            Array.Sort(pickupInventory);
            // Stops the stopwatch immediately after sorting is complete
            stopwatch.Stop();
            // Stores the sorting time in milliseconds to make it more readable
            double sortTime = stopwatch.Elapsed.TotalMilliseconds;

            // Outputs the results 
            Console.WriteLine($"\nPickups Generated: {pickupCount}"); // Displays how many pickups were generated based on user input
            // Displays how long it took to generate pickups, using F4 to format the number to 4 decimal places
            Console.WriteLine($"Generation Time: {generationTime:F4} ms"); 
            // Displays how long it took to sort the pickups
            Console.WriteLine($"Sorting Time: {sortTime:F4} ms");

            // Displays a message to the user that only the first 20 sorted pickups will be shown
            Console.WriteLine("\nTop 20 sorted Pickups (Weapon/Ammo Strenghts):");
            // Loops through the first 20 of the sorted array, using Math.Min to ensure we don't go over if the array size < 20
            for (int i = 0; i < Math.Min(20, pickupInventory.Length); i++)
            {
                // Matching numbers to pickup types (weapon, ammo, ability)
                string pickupType = PickupType(pickupInventory[i]); // Converts numeric value to the weapon, ammo, or ability name, using the PickupType method; which uses modulus mapping
                // Displays the rank rating, numeric value, and corresponding pickup type
                Console.WriteLine($"[{i + 1}] {pickupInventory[i]} - {pickupType}"); 
            }

            // Creates a HashSet from the array to store only unique values, checks if there are duplicates in the final inventory
            HashSet<int> legendaryPickups = new HashSet<int>(pickupInventory);

            // Compares the count of the HashSet (unique values) to the original array length; if different, duplicates exist
            if (legendaryPickups.Count < pickupInventory.Length)
            {
                // Displays message that duplicates were found
                Console.WriteLine("\nWarning: Duplicate pickups found in the inventory!");
            }
            else
            {
                // Displays message that all values were unique so no duplicates were found
                Console.WriteLine("\nNo duplicates in the inventory.");
            }
            // Asks user if they want to run the simulator again
            Console.WriteLine("\nDo you want to run the simulator again? (Y/N): ");
            // Reads user input, removes extra spaces, and converts to upppercase to ensure input is handled correctly, regardless if it's "y", "Y", or " Y"
            string userResponse = Console.ReadLine().Trim().ToUpper();

            // If the user doesn't enter "Y"
            if (userResponse != "Y")
            {
                // Exit the loop and end the program 
                runAgain = false;
                // Displays the exit message
                Console.WriteLine("Exiting simulator...Goodbye!");
            }
        }
    }


    // Method to match the number to a pickup type (ammo/weapon)
    static string PickupType(int value)
    {
        /* Using the modulus operator (%) to spread the items out evenly into equal-sized groups.
           This way every number, regardless of how large it is, is evenly distributed into a smaller
           range of 0-11 slot types; each weapon has about same chance of appearing */
        if (value % 12 == 0) // If the remainder is 0 when dividing by 12
            return "Hawkeye's Precision Arrows"; // Avengers: Hawkeye's classic bow and arrows
        if (value % 12 == 1) // If the remainder is 1 when dividing by 12
            return "Black Widow's Bite Bracelet"; // Avengers: Black Widow's electroshock weapon
        if (value % 12 == 2) // If the remainder is 2 when dividing by 12
            return "Rocket's Plasma Blaster"; // Guardians of the Galaxy: Rocket's weapon of choice
        if (value % 12 == 3) // If the remainder is 3 when dividing by 12
            return "Thor's Hammer (Mjolnir)"; // Avengers: Thor's 2nd weapon of choice
        if (value % 12 == 4) // If the remainder is 4 when dividing by 12
            return "Captain America's Shield"; // Avengers: Captain America's defensive shield/throwable weapon
        if (value % 12 == 5) // If the remainder is 5 when dividing by 12
            return "Star-Lord's Fire Element Gun"; // Guardians of the Galaxy: Star-Lord's fire element blaster
        if (value % 12 == 6) // If the remainder is 6 when dividing by 12
            return "Thor's Stormbreaker"; // Avengers: Thor's 1st weapon of choice, more powerful than Mjolnir
        if (value % 12 == 7) // If the remainder is 7 when dividing by 12
            return "Black Panther's Vibranium Ammo"; // Avengers: Black Panthers High-tech rare ammo
        if (value % 12 == 8) // If the remainder is 8 when dividing by 12
            return "Mantis' Sleep"; // Guardians of the Galaxy: Mantis' sleep ability weapon
        if (value % 12 == 9) // If the remainder is 9 when dividing by 12
            return "Scarlet Witch's Psychic Burst"; // Avengers: Scarlet Witch's psychic attack; major damage energy based attack
        if (value % 11 == 10) // If the remainder is 10 when dividing by 12
            return "Iron Man's Mark VII Suit with Repulsor Rays"; // Avenger's: Iron Man's Mark VII advanced tech suit with repulsor rays weapon
        return "Bucky's Super Solider Serum"; // Avengers: Winter Soldier's (Bucky Barnes) Superhuman powers & cybernetic arm; type 11
    }

}









