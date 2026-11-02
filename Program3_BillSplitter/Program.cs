int totalbill = 250;
int friends = 4;

int wholeshare = totalbill / friends;
int leftover = totalbill % friends;
double exactshare = (double) totalbill / friends;

Console.WriteLine($"Total Bill: PHP {totalbill}");
Console.WriteLine($"Number of Friends: PHP {friends}");
Console.WriteLine($"Each pays (integer division): PHP {wholeshare}");
Console.WriteLine($"Leftover pesos: PHP {leftover}");
Console.WriteLine($"Total Bill: PHP {exactshare:F2}");