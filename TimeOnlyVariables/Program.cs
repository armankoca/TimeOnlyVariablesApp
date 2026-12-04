TimeOnly opensAt = TimeOnly.Parse("09:00");
TimeOnly rightNow = TimeOnly.FromDateTime(DateTime.Now);

Console.WriteLine(opensAt);
Console.WriteLine(rightNow);