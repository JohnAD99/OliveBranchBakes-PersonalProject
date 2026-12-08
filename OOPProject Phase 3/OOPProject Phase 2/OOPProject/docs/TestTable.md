# Test Table

did the expected values by hand BEFORE writing the pricing/scheduling code.

to run them in the app: Staff Portal -> log in as `owner` / `OliveBranch1` -> hit **Run The Tests**
(demo customer logins if needed: phone 205-555-0101, 0102 or 0103, pw is `bake1234`)

rules (these come from VariantCard.cs):
- pricing - $50.00 or more = 10% off, then 8% tax on the discounted amount, round half up to the cent
- scheduling - max 60 items a day, need 24 hrs notice, pickup 7am-4pm, closed sundays
- seasonal - Pumpkin Spice Loaf Sep 15 to Nov 30, Gingerbread Cookie Box Dec 1 to Jan 6

prices: focaccia 8.00, sourdough 9.50, baguette 4.50, cinnamon rolls 12.00, pecan buns 13.50

## pricing

| # | testing what | order | subtotal | discount | tax | expected |
|---|---|---|---|---|---|---|
| T1 | normal small order | 1 focaccia | 8.00 | 0 | 0.64 | **$8.64** |
| T2 | right under $50 | 11 baguettes | 49.50 | 0 | 3.96 | **$53.46** |
| T3 | exactly $50 | 3 pecan + 1 sourdough | 50.00 | 5.00 | 3.60 | **$48.60** |
| T4 | just over, tax has to round up | 1 pecan + 2 sourdough + 4 baguette | 50.50 | 5.05 | 3.636 -> 3.64 | **$49.09** |
| T5 | big order | 10 cinnamon rolls | 120.00 | 12.00 | 8.64 | **$116.64** |

## scheduling

all placed Mon Dec 7 2026 9am unless it says otherwise

| # | testing what | pickup | already booked | new | expected |
|---|---|---|---|---|---|
| T6 | right at the limit | Tue Dec 15 10am | 55 | 5 | **Allowed** |
| T7 | 1 over the limit | Tue Dec 15 10am | 55 | 6 | **Rejected** |
| T8 | only 23 hrs notice (placed Tue Dec 8 10am) | Wed Dec 9 9am | 0 | 1 | **Rejected** |
| T9 | exactly 24 hrs (placed Tue Dec 8 10am) | Wed Dec 9 10am | 0 | 1 | **Allowed** |
| T10 | sunday, closed | Sun Dec 13 10am | 0 | 1 | **Rejected** |
| T11 | hour after last pickup | Tue Dec 15 5pm | 0 | 1 | **Rejected** |

## seasonal

| # | testing what | item | date | expected |
|---|---|---|---|---|
| T12 | last day of the season | Pumpkin Spice Loaf | Nov 30 2026 | **Visible** |
| T13 | day after it ends | Pumpkin Spice Loaf | Dec 1 2026 | **Hidden** |
| T14 | season goes past new years | Gingerbread Cookie Box | Jan 6 2027 | **Visible** |

result: 14/14 passed
