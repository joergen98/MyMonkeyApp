using System;
using System.Linq;
using MyMonkeyApp.Helpers;

static void ShowMenu()
{
	Console.Clear();
	Console.WriteLine("MyMonkeyApp — Monkey Menu\n");
	Console.WriteLine("1) List all monkeys");
	Console.WriteLine("2) Get details for a monkey by name");
	Console.WriteLine("3) Get a random monkey");
	Console.WriteLine("4) Exit\n");
	Console.Write("Choose an option (1-4): ");
}

string monkeyFaceArt =
@"  _._
 (o o)
  / \\
 (___)";

while (true)
{
	ShowMenu();
	var choice = Console.ReadLine()?.Trim();
	switch (choice)
	{
		case "1":
		{
			Console.Clear();
			var list = MonkeyHelper.GetMonkeys();
			Console.WriteLine("--- All Monkeys ---\n");
			foreach (var m in list)
			{
				var count = MonkeyHelper.GetMonkeyAccessCount(m.Name);
				Console.WriteLine($"- {m.Name} ({m.Location ?? "—"}) — accessed: {count}");
			}

			Console.WriteLine();
			Console.WriteLine("Press Enter to return to menu...");
			Console.ReadLine();
			break;
		}

		case "2":
		{
			Console.Clear();
			Console.Write("Enter monkey name: ");
			var name = Console.ReadLine();
			var m = MonkeyHelper.GetMonkeyByName(name ?? string.Empty);
			if (m is null)
			{
				Console.WriteLine("Monkey not found.");
			}
			else
			{
				Console.WriteLine("--- Monkey Details ---\n");
				Console.WriteLine(m);
				Console.WriteLine();
				Console.WriteLine(monkeyFaceArt);
				Console.WriteLine();
				Console.WriteLine($"Accessed: {MonkeyHelper.GetMonkeyAccessCount(m.Name)} times");
			}

			Console.WriteLine();
			Console.WriteLine("Press Enter to return to menu...");
			Console.ReadLine();
			break;
		}

		case "3":
		{
			Console.Clear();
			var m = MonkeyHelper.GetRandomMonkey();
			if (m is null)
			{
				Console.WriteLine("No monkeys available.");
			}
			else
			{
				Console.WriteLine("--- Random Monkey ---\n");
				Console.WriteLine(m);
				Console.WriteLine();
				Console.WriteLine(monkeyFaceArt);
				Console.WriteLine();
				Console.WriteLine($"Accessed: {MonkeyHelper.GetMonkeyAccessCount(m.Name)} times");
			}

			Console.WriteLine();
			Console.WriteLine("Press Enter to return to menu...");
			Console.ReadLine();
			break;
		}

		case "4":
		{
			Console.WriteLine("Goodbye!");
			return;
		}

		default:
		{
			Console.WriteLine("Invalid choice. Press Enter to try again...");
			Console.ReadLine();
			break;
		}
	}
}
