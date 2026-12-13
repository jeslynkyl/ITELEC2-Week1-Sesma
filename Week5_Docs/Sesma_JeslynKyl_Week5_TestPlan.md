# Test Plan: Product Inventory

**Name:** Jeslyn Kyl Sesma  **Section:** BSIT 3.5  **Date tested:** December 13, 2026
**Tested:** Windows Forms app (`Week3_Prototype`) connected to the `Week4Db` database (SQL Server LocalDB). All data is fictional.

## Results

Inputs are written as Name / Price / Stock.

| Test / task | Expected | Actual | Pass / fail | Evidence |
|---|---|---|---|---|
| T1 Blank name: (blank) / 10 / 1, Add | "Name is required." Nothing added | "Name is required." Nothing added | Pass | [T1](Sesma_JeslynKyl_Week5_T1.png) |
| T2 Invalid price type: Item / abc / 1, Add | "Price must be a number." | "Price must be a number." | Pass | [T2](Sesma_JeslynKyl_Week5_T2.png) |
| T3 Decimal stock: Item / 10 / 2.5, Add | "Stock must be a whole number." | "Stock must be a whole number." | Pass | [T3](Sesma_JeslynKyl_Week5_T3.png) |
| T4 Negative values: Item / -1 / -1, Add | "Price must be between 0 and 1,000,000." (price is checked first) | "Price must be between 0 and 1,000,000." | Pass | [T4](Sesma_JeslynKyl_Week5_T4.png) |
| T5 Above stock limit: Item / 10 / 100001, Add | "Stock must be between 0 and 100,000." | "Stock must be between 0 and 100,000." | Pass | [T5](Sesma_JeslynKyl_Week5_T5.png) |
| T6 Create, apostrophe and stock limit: O'Neil Adapter / 10 / 100000, Add | Product added and listed | "Added: O'Neil Adapter." and it appears in the list | Pass | [T6](Sesma_JeslynKyl_Week5_T6.png) |
| T7 Update: change O'Neil Adapter stock to 5 | Only that product changes | "Updated product 10." Stock shows 5, other rows unchanged | Pass | [T7](Sesma_JeslynKyl_Week5_T7.png) |
| T8 Delete: remove O'Neil Adapter, answer Yes | Only that product is removed | "Deleted product 10." Other rows remain | Pass | [T8](Sesma_JeslynKyl_Week5_T8.png) |
| T9 Database failure: database name changed to `NoSuchDb` | Friendly message, no crash | "Cannot connect to the database. Please try again later." The app stayed open | Pass | [T9](Sesma_JeslynKyl_Week5_T9.png) |
| Read: open the app | Saved products are listed | Saved products are listed | Pass | [T1](Sesma_JeslynKyl_Week5_T1.png) |

## Defects and retests

| Defect | Fix | Retest |
|---|---|---|
| Build warning NU1903: `Microsoft.Bcl.Cryptography` 10.0.15 had a high severity vulnerability | Added version 10.0.16 to `Week3_Prototype` | Build succeeded with no warning |
| Week 4 audit: an apostrophe broke the SQL | Parameterized queries | T6 passed |
| Week 4 audit: typing `abc` for a number crashed the program | `TryParse` validation | T2 passed |
| Week 4 audit: an update changed every row | `WHERE ProductId = @id` | T7 passed |

The Week 4 audit defects were found in the practice code (`Week4_Audit`). The tests above show the inventory app does not repeat them.
