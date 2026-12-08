# Design Decisions

Notes on why some certain decisions were made

**1 - BakeryItem is abstract (StandardItem + SeasonalItem under it)**
seasonal items need their own "is this available" check. each one overrides `IsAvailableOn(date)` so the menu doesn't have to check what type of item it is, it just asks.

**2 - Person is abstract (Customer + Administrator)**
both of them sign in so id, name, password hash all go in the base class instead of writing it twice.

**3 - interfaces for pricing, scheduling, storage**
OrderService gets IPricingService, ISchedulingService and IDataStore passed into the constructor. that way i can swap one out without touching OrderService.

**4 - all the rule numbers are in VariantCard**
if a rule changes i only change one file. also the tests pull from the same numbers as the app so they can't get out of sync.

**5 - discount is >= $50, tax goes on after the discount, rounding is half up**
"$50 or more" means $50 counts. tax is on what they actually pay. had to set the rounding manually bc C# rounds to the even cent by default (banker's rounding, found that out the hard way).
weird side effect: $49.50 order ends up $53.46 but a $50.00 order is $48.60. so spending more costs less. that's just how the rule works

**6 - scheduling gets the booked count passed in**
SchedulingService doesn't read any files itself. makes it way easier to test the capacity edges (T6, T7) bc i can just give it exact numbers.

**7 - text files for storage**
it's one PC, nothing extra to install, and you can open the files in notepad. wouldn't work for multiple PCs at once but that's not needed right now.

**8 - allergy flag can't be turned off**
`NeedsAllergyReview` isn't stored, it gets calculated. true if the box is checked OR there's notes OR there's nut items in the order. if the customer saved allergies on their account those fill in on every order automatically.

**9 - seasonal stuff uses the pickup date not the order date**
what matters is when it gets baked, not when they ordered it.

---
didn't get to: editing the menu from inside the app, pickup reminders, multi-PC
