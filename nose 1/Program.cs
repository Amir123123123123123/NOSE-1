// // // if (6 >= 3)
// // // {
// // //     Console.WriteLine("Hello, World!");
// // // }

// // ///////////////////////////////////////////////////////////////////////////////////

// // // Console.WriteLine("Enter username:");
// // // string username = Console.ReadLine();

// // // Console.WriteLine("Enter password:");
// // // string password = Console.ReadLine();

// // // if (username == "kalleanka" && password == "6767")
// // // {
// // //     Console.WriteLine("Welcome!");
// // // }
// // // else
// // // {
// // //     Console.WriteLine("Wrong password or username");
// // // }

// // /////////////////////////////////////////////////////////////////////////////////
// // // for (int i = 0; i < 32; i++)
// // // {
// // //     Console.WriteLine("Hello, World");
// // // }

// // //////////////////////////////////////////////////////////////////////////////////

// // // string password = "";

// // // while (password != "6767")
// // // {
// // //     Console.WriteLine("Enter password:");
// // //     password = Console.ReadLine();
// // // }

// // // Console.WriteLine("Welcome!");


// // /////////////////////////////////////////////////////////////////////////////////////

// // // for (int i = 0; i < 5; i++)
// // // {
// // //     Console.WriteLine("Enter a number:");
// // //     int number = int.Parse(Console.ReadLine());

// // //     if (number > 5)
// // //     {
// // //         Console.WriteLine("högre än 5!");
// // //     }   
// // // }
// // // Console.ReadLine();

// // /////////////////////////////////////////////////////////////////////////////////////////

// // // Console.WriteLine("Skriv ett tal:");
// // // string text = Console.ReadLine();

// // // int tal = int.Parse(text);

// // // Console.WriteLine(tal * 2);

// // // Console.ReadLine();

// // /////////////////////////////////////////////////////////////////////////////////////////Console.WriteLine("Skriv ett tal:");
// // // string text = Console.ReadLine();

// // // bool lyckades = int.TryParse(text, out int tal);

// // // if (lyckades)
// // // {
// // //     Console.WriteLine(tal * 2);
// // // }
// // // else
// // // {
// // //     Console.WriteLine("Det där är inte en siffra!");
// // // }
// // Console.ReadLine();
// // /////////////////////////////////////////////////////////////////////

// // for (int i = 0; i < 5; i++)
// // {
// //     Console.WriteLine("Skriv ett tal:");
// //     string text = Console.ReadLine();

// //     bool lyckades = int.TryParse(text, out int tal);

// //     if (lyckades)
// //     {
// //         if (tal > 5)
// //         {
// //             Console.WriteLine("Högre än 5!");
// //         }
// //     }
// //     else
// //     {
// //         Console.WriteLine("Det där är inte en siffra!");
// //     }
// // }
// // Console.ReadLine();

// //////////////////////////////////////////////////////


// // Console.WriteLine("Skriv ett tal:");
// // string text = Console.ReadLine();

// // bool lyckades = int.TryParse(text, out int tal);

// // while (!lyckades)
// // {
// //     Console.WriteLine("Det där är inte en siffra! Försök igen:");
// //     text = Console.ReadLine();

// //     lyckades = int.TryParse(text, out tal);
// // }

// // Console.WriteLine("Du skrev ett giltigt tal: " + tal);

// // Console.ReadLine();

// /////////////////////////////////////////////////////////////////
// /// 
// /// 
// int rattTal = 67;
// int gissning = 0;

// while (gissning != rattTal)
// {
//     Console.WriteLine("Gissa ett tal:");

//     string input = Console.ReadLine();

//     if (int.TryParse(input, out gissning))
//     {
//         if (gissning > rattTal)
//         {
//             Console.WriteLine("För högt!");
//         }
//         else if (gissning < rattTal)
//         {
//             Console.WriteLine("För lågt!");
//         }
//         else
//         {
//             Console.WriteLine("Rätt! Du gissade talet!");
//         }
//     }
//     else
//     {
//         Console.WriteLine("Skriv ett giltigt heltal!");
//     }
// }
// Console.ReadLine();
//bruce kom i clutch på den här Vouch







