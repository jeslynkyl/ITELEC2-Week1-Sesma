# Product Inventory: System Documentation (Draft)

**Name:** Jeslyn Kyl Sesma  **Section:** BSIT 3.5  **Course:** IT Electives II, Weeks 7-8 (solo)

## 1. Overview
Product Inventory is a Windows Forms app that helps a store clerk keep a list of products (name, price, stock) in a database. All data is fictional.

## 2. Requirements
| Priority | Feature | Status |
|---|---|---|
| Must | Log in so that only authorized people can change records | Done |
| Must | Add, view, update and delete products | Done |
| Must | Search products by name | Done (Week 7) |
| Should | Show low-stock items | Not built |
| Could | Export products to CSV for Excel | Done |
| Won't (this time) | Barcode scanning | Left out |

## 3. Prerequisites
- Windows
- .NET 10 SDK
- SQL Server Express LocalDB
- `sqlcmd` command-line tool
- Git

## 4. Installation and database setup
Run these in a terminal:
```
git clone https://github.com/jeslynkyl/ITELEC2-Week1-Sesma.git
cd ITELEC2-Week1-Sesma
sqllocaldb start MSSQLLocalDB
sqlcmd -S "(localdb)\MSSQLLocalDB" -C -i Week4_Database\Week4_Setup.sql
dotnet run --project Week3_Prototype
```
The script creates the `Week4Db` database and sample products. It is safe to run again. The connection uses Windows sign-in, so there is no database password in the code.

## 5. User workflows

### Create an account and log in
On the first run, create an account with a password of at least 8 characters. After that, log in with it. A wrong username or password is refused, and the last username is filled in for you.

![Wrong password is refused](Sesma_JeslynKyl_Week7-8_T1.png)

### View products
The list loads when you log in.

![Product list](Sesma_JeslynKyl_Week7-8_T2.png)

### Add a product
Type the name, price and stock, then click **Add Product**.

![Product added](Sesma_JeslynKyl_Week7-8_T3.png)

### Update a product
Click the product, change its values, then click **Update Selected**.

![Product updated](Sesma_JeslynKyl_Week7-8_T4.png)

### Search by name
Type part of a name in **Search name**. The list filters as you type. Clear the box to see everything.

![Search results](Sesma_JeslynKyl_Week7-8_Search.png)

### Export a report
Click **Export Report**, choose where to save, and open the CSV file in Excel.

![Report saved](Sesma_JeslynKyl_Week7-8_T7.png)

### Remove a product
Click the product, click **Remove Selected**, then confirm with **Yes**.

![Product removed](Sesma_JeslynKyl_Week7-8_T8.png)

## 6. Architecture
```mermaid
flowchart TD
    Login[LoginForm] --> Users[UserRepository]
    Login --> Hasher[PasswordHasher]
    Login --> Settings[AppSettings]
    Login -->|after sign-in| Main[Form1]
    Main --> Validator[ProductValidator]
    Main --> Repo[ProductRepository]
    Main --> Report[ProductReport]
    Users --> DB[(Week4Db)]
    Repo --> DB
```
| Part | Job |
|---|---|
| `LoginForm`, `Form1` | Windows that read input and show messages. They contain no SQL |
| `ProductRepository`, `UserRepository` | All SQL, using parameters |
| `ProductValidator` | Checks name, price and stock |
| `PasswordHasher` | Salted PBKDF2 password hashes |
| `ProductReport`, `AppSettings`, `AppLog` | CSV report, remembered username, log file |

| Table | Columns |
|---|---|
| `Products` | `ProductId`, `Name`, `Price`, `Stock` |
| `Users` | `UserId`, `Username`, `Salt`, `Hash` |

## 7. Testing

### Regression tests (Dec 14, 2026)
| # | Test | Expected | Actual | Result | Evidence |
|---|---|---|---|---|---|
| T1 | Wrong password | Refused with a message | "Invalid username or password." | Pass | [T1](Sesma_JeslynKyl_Week7-8_T1.png) |
| T2 | Correct login | Product list opens | List opened | Pass | [T2](Sesma_JeslynKyl_Week7-8_T2.png) |
| T3 | Add Test Pen, 15, 20 | Appears in list | "Added: Test Pen." | Pass | [T3](Sesma_JeslynKyl_Week7-8_T3.png) |
| T4 | Change price to 18 | Shows 18.00 | Showed 18.00 | Pass | [T4](Sesma_JeslynKyl_Week7-8_T4.png) |
| T5 | Price `abc` | Rejected | "Price must be a number." | Pass | [T5](Sesma_JeslynKyl_Week7-8_T5.png) |
| T6 | Stock 100001 | Rejected | "Stock must be between 0 and 100,000." | Pass | [T6](Sesma_JeslynKyl_Week7-8_T6.png) |
| T7 | Export Report | File saved | "Report saved: ProductReport_2026-12-14.csv" | Pass | [T7](Sesma_JeslynKyl_Week7-8_T7.png) |
| T8 | Remove Test Pen | Removed | "Deleted product 13." | Pass | [T8](Sesma_JeslynKyl_Week7-8_T8.png) |
| T9 | Reopen and log in | Username pre-filled, Test Pen still gone | As expected | Pass | [T9.1](Sesma_JeslynKyl_Week7-8_T9.1.png), [T9.2](Sesma_JeslynKyl_Week7-8_T9.2.png) |

### User acceptance testing (Dec 14, 2026)
Two testers were given goals and worked without being guided. I asked their permission to take notes. Names are not recorded.

| Scenario | Success means | Tester A | Tester B |
|---|---|---|---|
| S1 Record a new USB drive | It appears in the list | Done | Done |
| S2 Find how many HDMI cables are left | Answers 5 within a minute | Done | Done |
| S3 Change the charger price to 350 | Price shows 350.00 | Done | Done |
| S4 Get the product list into Excel | File opens in Excel | Done | Done |
| S5 Remove the USB drive | Gone from the list | Done | Done |

| Question | Tester A | Tester B |
|---|---|---|
| What was easy? | "Yes" | "Yes" |
| What was confusing? | "None" | "None" |
| What was missing? | "None" | "None" |
| Would you use this? | "Yes, because it is simple and easy to use." | "Yes, because it is user friendly and simple to navigate" |

| Finding | Severity | Action | Retest |
|---|---|---|---|
| No problems reported by either tester | None | No fix needed | Not needed |

Evidence: [Tester A notes](Sesma_JeslynKyl_Week7-8_UAT_A.png), [Tester B notes](Sesma_JeslynKyl_Week7-8_UAT_B.png)

**Limit of this test:** only two testers, so it may not show every usability problem.

### README check from a test copy (Dec 15, 2026)
I followed the setup commands myself in a separate copy of the repository (no other person was available). The `readme-check` folder already existed, so `git clone` was skipped and that copy was used. The database script ran, the app opened, and searching `lap` showed Laptop. This was on my own laptop, where the tools and database were already installed.

Evidence: [screenshot](Sesma_JeslynKyl_Week7-8_ReadmeCheck.png)

## 8. Known limitations
- Low-stock items are not highlighted.
- The installed ClickOnce release (1.0.1) was published before search was added. Run from the source code to use search.
- The app is not signed.
- There is no limit on failed logins.
- Only one account can be created in the app, with no roles or password reset.
- A product name starting with `=` may run as a formula in Excel.
- The database connection text is fixed in the code.
- No other person has reviewed the code. Pull request #1 was self-reviewed.

## 9. Maintenance
- Report a problem with the version, the steps, what was expected, what happened, and a screenshot. Never send a password.
- Logs are in `%AppData%\ProductInventory\app.log`.
- Data loss or security problems are handled within 1 day, others within 1 week.
- Before release: test, back up the database, raise the version, tag the commit, and publish.

Full details: [maintenance and patching plan](../Week6_Docs/Sesma_JeslynKyl_Week6_MaintenancePlan.md)

## 10. Planning and collaboration
- [Task board (Trello)](https://trello.com/b/pLGREZkp/itelec2-week-7-8-product-inventory)
- [Task board screenshot](Sesma_JeslynKyl_Week7-8_TaskBoard.png)
- [Pull request #1: product search](https://github.com/jeslynkyl/ITELEC2-Week1-Sesma/pull/1), with [screenshot](Sesma_JeslynKyl_Week7-8_PullRequest.png)

### Check-in log
| Date | Done | Next | Blocker |
|---|---|---|---|
| Dec 14 | Task board, search feature, pull request, regression tests, UAT | Documentation and submission | No teammate to review code, so I self-reviewed |
| Dec 15 | Documentation, UAT evidence, README check | Submit the activity | None |
