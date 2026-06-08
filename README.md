# MeasureExecutionTime
If you are running performance-critical code or tracking timings in hot paths, creating Stopwatch instances can cause garbage collection overhead. Instead, you can use the static Stopwatch.GetTimestamp() method which operates purely with long numbers on the stack.
