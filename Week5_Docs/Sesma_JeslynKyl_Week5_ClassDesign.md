# Class Design: Product Inventory

**Name:** Jeslyn Kyl Sesma  **Section:** BSIT 3.5

**What the system does:** It helps a store keep its list of products (name, price, stock) saved in a database, using a Windows Forms app.

## How the classes connect

```mermaid
flowchart TD
    Form1["Form1 (the window)"] -->|checks input with| Validator[ProductValidator]
    Form1 -->|asks to save or load| Repo[ProductRepository]
    Form1 -->|shows| Product
    Repo -->|creates| Product
    Repo -->|returns| Result
    Repo -->|parameterized SQL| DB[(Week4Db: Products table)]
```

## Classes

### Product
**Job:** Represents one product.

| Member | Access | Notes |
|---|---|---|
| `Id` | public get and set | The repository fills this in from the database |
| `Name`, `Price` | public get only | Set once, in the constructor |
| `Stock` | public get, private set | Changes only inside `Product` |
| `Product(name, price, stock)` | public | Rejects a negative starting stock |
| `Sell(quantity)`, `Restock(quantity)` | public | Return `false` for an invalid quantity |
| `ToString()` | public override | Controls how a product appears in the list |

### ProductValidator (static)
**Job:** Checks typed input before it reaches the database.

| Member | Access | Notes |
|---|---|---|
| `MaxNameLength`, `MaxPrice`, `MaxStock` | public const | 100 characters, 1,000,000 and 100,000 |
| `TryValidate(...)` | public | Checks name, price and stock, and gives an error message |
| `TryParseId(...)` | public | Checks an ID (used by the Week 4 console app) |

### ProductRepository
**Job:** The only class that talks to the database.

| Member | Access | Notes |
|---|---|---|
| `_connectionString` | private readonly | Cannot change after the object is created |
| `Add`, `GetAll`, `Update`, `Delete` | public | Create, read, update, delete |
| `AddProductParameters` | private | Sends user input as data, never as SQL |
| `Fail`, `Log` | private | Friendly message for the user, details in `error.log` |

### Result (record)
**Job:** Says whether an action worked, with a message.

| Member | Access | Notes |
|---|---|---|
| `Ok`, `Message` | public, set at creation | What happened |
| `Success(...)`, `Fail(...)` | public static | Shortcuts for making a result |

### Form1
**Job:** The window. Reads the text boxes, calls the other classes and shows messages. It contains no SQL.

| Member | Access | Notes |
|---|---|---|
| `_repo` | private readonly | The form's one repository |
| `Form1_Load`, `btnAdd_Click`, `btnUpdate_Click`, `btnRemove_Click`, `lstProducts_SelectedIndexChanged` | private | Respond to user actions |
| `LoadProducts`, `ShowOutcome` | private | Refresh the list and show the message |

## Relationships
- `Form1` **inherits from** `Form`, the Windows Forms base class.
- `Form1` **has a** `ProductRepository`.
- `ProductRepository` **creates** `Product` objects and returns `Result` objects.
- `Product` **overrides** `ToString()`, so the list box shows readable text.
- The Week 4 console app and the Week 5 form **share** the same `Product`, `ProductRepository`, `ProductValidator` and `Result` files.

## One encapsulation decision
- **Choice:** `Stock` has a private setter.
- **Reason:** Other classes cannot simply assign a wrong value such as -5 to a product's stock.
- **Trade-off:** Changing stock on an object needs a method (`Sell` or `Restock`), which is more code than a public field.

## Known limitations
- The form's **Update** button does not call `Sell` or `Restock`. It saves the typed stock through the repository, where `ProductValidator` and the database `CHECK` rule protect the value.
- `Product` itself does not reject a negative price. The validator and the database do.
- The connection string is written in both `Form1.cs` and the console `Program.cs`. It has no password, but a settings file would be better.
