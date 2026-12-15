# Week 9: Value Statement and Reflection

**Name:** Jeslyn Kyl Sesma  **Section:** BSIT 3.5
**System:** Product Inventory v1.0.2 (tag `v1.0.2`)

## Value statement
- **Situation:** A small neighborhood store with one staff member and one computer keeps its product list in a notebook.
- **Problem:** Prices and stock counts are written by hand, so wrong entries (a typo in a price, a negative stock) slip in and nobody can quickly find a product.
- **Concept:** A `Product` class with private data, database add/update/delete using parameterized queries, input validation, a login that stores only a salted hash, and a ClickOnce install.
- **Solution:** A Windows Forms app where the owner signs in, then adds, searches, updates and removes products. It rejects bad input and exports the list to Excel.

## Reflection
- **Week 1 to now:** In Week 1 I could only print text and divide numbers in a console program. Now I can connect a form to a database and add, search, update and delete records safely using parameterized queries. I can also publish the app so it installs and updates on another account. Proof: Product Inventory v1.0.2, tag `v1.0.2`, Week 6 install and update test.
- **Enjoyed most (documentation):** Writing the README, test plan and maintenance plan made me understand my own system and let another person set it up without me. Proof: README, `Week7-8_Docs`, maintenance plan.
- **Career pathway (technical support):** Reproducing a bug, reading `app.log` and writing clear steps for users are skills I used in Week 6 and want to keep using. Proof: Week 6 patch plan, log file, "Reporting a problem" section of the maintenance plan.
- **Next learning goal (teamwork with Git and pull requests):** I worked alone and reviewed my own pull request #1 because I had no reviewer. Next I want to practice branches and reviews with another person.

## Known limitations
No low-stock warning. The app is not signed. There is no limit on failed logins and no password reset. It is tested only on a second account of one laptop.
