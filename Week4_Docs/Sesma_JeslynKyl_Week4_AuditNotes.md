### Test 1: Apostrophe in name
- **What I did:** `AddStudent("O'Brien", "BSIT", "2")`
- **What happened:** The program printed Done., but the table still had only Maria and Juan. No row was added and I saw no error.
- **Cause:** The SQL is built by joining text together. The apostrophe in O'Brien ends the quoted text early, so SQL Server receives a broken statement and rejects it. The empty catch (Exception) { } swallows the error, so the program carries on as if nothing went wrong.
- **Why it matters:** Real names like O'Brien or D'Souza can't be saved, and the user is told nothing. Joining user input into SQL also allows SQL injection, where someone types SQL commands into a text box and the database runs them.
- **Correction:** Use a parameterized query (@name) so input is always treated as data, not as SQL. Catch SqlException and show a clear message.
- **Retest:** Add O'Brien again and check that the row appears.

**Evidence:**
![Test 1: O'Brien not saved, Done. printed](Sesma_JeslynKyl_Week4_Audit1_Apostrophe.png)



### Test 2: Nonnumeric year
- **What I did:** AddStudent("Ana Reyes", "BSIT", "abc")
- **What happened:** The program crashed with FormatException: The input string 'abc' was not in a correct format.
- **Cause:** int.Parse(year) throws an exception when the text isn't a number. It runs before the try block, so nothing catches it and the whole program stops.
- **Why it matters:** A simple typing mistake crashes the app. A real user sees a crash instead of "Please enter a number from 1 to 4".
- **Correction:** Use int.TryParse, check the result is between 1 and 4, and show a friendly message if not. No exception is needed.
- **Retest:** Enter abc and check that a message appears and the program keeps running.

**Evidence:**
![Test 2: FormatException on abc](Sesma_JeslynKyl_Week4_Audit2_Abc.png)



### Test 3: Year out of range
- **What I did:** AddStudent("Ana Reyes", "BSIT", "9")
- **What happened:** The program printed Done. and the table still had only 2 rows. No row was added and no error appeared.
- **Cause:** 9 is a valid integer, so int.Parse accepts it. The code has no range check. The database's CHECK (YearLevel BETWEEN 1 AND 4) rule rejects the row, which throws an exception, but the empty catch hides it.
- **Why it matters:** The database protected the data, but the user was never told. The program says "Done" even though the save failed.
- **Correction:** Check the range (1 to 4) in code before the query, and also catch SqlException so any database rejection is shown clearly. The database rule stays as a second safety net.
- **Retest:** Enter 9 and check that a range message appears. Enter 4 and check that it saves.

**Evidence:**
![Test 3: year 9 silently rejected](Sesma_JeslynKyl_Week4_Audit3_Year9.png)



### Test 4: Unsafe update
- **What I did:** UpdateCourse(1, "BSCS")
- **What happened:** Both Maria and Juan changed to BSCS. Maria went from BSIT to BSCS, even though I only asked for student 1.
- **Cause:** The SQL is UPDATE Students SET Course = '...' with no WHERE clause, so it changes every row. The id parameter is never used.
- **Why it matters:** This silently corrupts data. With only two rows it's easy to miss, but in a real table one click could overwrite every student's record.
- **Correction:** Use UPDATE Students SET Course = @course WHERE StudentId = @id with parameters. Check the number of rows affected, and report "not found" if it's 0.
- **Retest:** Update student 1 only, and check that student 2 is unchanged.

**Evidence:**
![Test 4: both students changed to BSCS](Sesma_JeslynKyl_Week4_Audit4_Update.png)
