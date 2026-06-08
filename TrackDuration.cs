long startTime = Stopwatch.GetTimestamp();

MyTargetMethod();

long endTime = Stopwatch.GetTimestamp();

// Convert the timestamp delta into a readable TimeSpan
TimeSpan elapsed = Stopwatch.GetElapsedTime(startTime, endTime);

Console.WriteLine($"Execution Time: {elapsed.TotalMilliseconds} ms");
