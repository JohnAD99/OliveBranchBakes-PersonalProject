# Change Log

newest stuff at the top

- 3D (final)
- admin console actually uses the real saved orders now instead of the fake ones. can move an order to the next step, cancel it, and filter to just the allergy ones
- admin login checks a real password now (before it just let you in lol)
- added the Run The Tests button so the test table runs inside the app
- updated the project info screen

- 3C
- added PricingService + SchedulingService, and interfaces for both
- customers can make an account or sign in
- orders actually save now. summary shows the real totals and WHY an order got flagged for allergies, then a confirmation pops up

- 3B
- made BakeryItem and Person abstract
- category browsing
- seasonal items hide when they're out of season
- Cart class - add, change qty, remove, running total at the bottom

- 3A
- VariantCard (all the rule numbers)
- DataStore - saves the seed data and loads it back in when you reopen
- test table, did the math by hand first
