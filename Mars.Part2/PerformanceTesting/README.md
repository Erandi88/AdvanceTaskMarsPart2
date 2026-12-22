# Mars Part 2 performance testing

Run the plan locally while Mars is running. The plan was tested with JMeter 5.6.3.

1. Create a local `mars-users.csv` next to `Mars-Part2.jmx` with the header `email,password,firstName`.
2. Add one test account per user. Keep the populated CSV out of Git.
3. From this folder, run the following command with JMeter on your PATH.

```cmd
jmeter.bat -n -t Mars-Part2.jmx -l mars-local-check.jtl
```

The saved plan uses two users and one workflow per user. The local check on 23 December 2026 completed 44 samples with zero errors.

The performance workbook records the load, endurance and volume results. Open the `index.html` inside each report folder to view that run.
