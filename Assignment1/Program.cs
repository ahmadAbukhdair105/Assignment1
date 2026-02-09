// See https://aka.ms/new-console-template for more information
using Assignment1;
Console.Write("Enter the Bill Amount :");
decimal totalvalue =Convert.ToDecimal(Console.ReadLine());
clsbill bill = new clsbill(totalvalue);
Console.WriteLine($"\nFinal Price = {bill.BillAmount}");