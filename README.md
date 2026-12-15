# ITELEC2-Week1-Sesma
Name: JESLYN KYL SESMA Section: BSIT 3.5

## Product Inventory (Weeks 2 to 8)
A Windows Forms app that helps a store keep its list of products (name, price, stock) in a database. It can add, list, search, update and delete products, and it checks input before saving. All data is fictional.

## What you need
- Windows
- .NET 10 SDK (for the form) and .NET 11 SDK (for the Week 4 console projects)
- SQL Server Express LocalDB

## Set up the database
Run these in the repository folder:
```
sqllocaldb start MSSQLLocalDB
sqlcmd -S "(localdb)\MSSQLLocalDB" -C -i Week4_Database\Week4_Setup.sql
```
The script creates `Week4Db` with sample products (and `Week4AuditDb` for the audit exercise). It is safe to run again.

## Run the app
```
dotnet run --project Week3_Prototype
```
The database connection uses Windows sign-in, so no database password is in the code.

## Using the app (Week 6)
- On the first run, create an account (password of at least 8 characters). Only a salt and a hash of the password are saved.
- **Search name** filters the product list by part of a name.
- **Export Report** saves the product list to a file that opens in Excel.
- The last user name and the log (`app.log`) are kept in `%AppData%\ProductInventory`.

## Install (ClickOnce)
The current release is 1.0.2 (tag `v1.0.2`). Publish from Visual Studio 2026 (Release, win-x64), then run `setup.exe` from the publish folder. The computer needs the .NET 10 Desktop Runtime, LocalDB and the database script above. See the [maintenance and patching plan](Week6_Docs/Sesma_JeslynKyl_Week6_MaintenancePlan.md).

| Version | What changed |
|---|---|
| 1.0.0 | Login, CSV report, version number, log file |
| 1.0.1 | "Export CSV" button renamed to "Export Report" |
| 1.0.2 | Adds search by name. Final Week 9 release |

## Folders
| Folder | Contents |
|---|---|
| `Week2_Prototype` | First `Product` class |
| `Week3_Prototype` | The Windows Forms app (main system) |
| `Week4_Crud` | Database, validation and result classes (shared with the form), plus a console version |
| `Week4_Audit` | Deliberately broken practice code used for the Week 4 audit. Not part of the app |
| `Week4_Database` | Database setup script (products and users) |
| `Week4_Docs` | Audit notes and evidence |
| `Week5_Docs` | [Class design](Week5_Docs/Sesma_JeslynKyl_Week5_ClassDesign.md) and [test plan](Week5_Docs/Sesma_JeslynKyl_Week5_TestPlan.md) |
| `Week7-8_Docs` | [System documentation](Week7-8_Docs/Sesma_JeslynKyl_Week7-8_Documentation.md), test and UAT evidence |
| `Week9_Docs` | Final release check: screenshots of the installed 1.0.2 app |

(Week 6 [patch plan](Week6_Docs/Sesma_JeslynKyl_Week6_PatchPlan.md) and evidence are in `Week6_Docs`.)

## Week 1 Programs:

- Program 1_Hello: prints a greeting and my details.
- Program 2_Profile: stores a student profile in variables and prints it.
- Program 3_BillSplitter: shows integer division, remainder, and exact division.

## What I Learned in Week 1:

- Compile errors I triggered: CS1002("; expected"): I deleted the semicolon at the end of a statement, so the compiler could not tell where the statement ended.

- My prediction for 250/4 with int values was 55 and the result was 62 because dividing two ints drops the decimal part. Casting one value to double gives 62.50, and 250 % 4 gives the leftover 2.
