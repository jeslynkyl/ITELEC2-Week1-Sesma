# Week 6 Part A: Safe Patch Plan (Helpdesk app)

Name: Jeslyn Kyl Sesma, BSIT 3.5

## The bug
I added a ticket titled `Printer, 2nd floor`. The list showed `Printer [ 2nd floor] by ana`. It should show the full title with the status `OPEN`.

## Cause
Line 13 of `Store.cs` saves the title without protecting its commas. Line 20 then splits the line at every comma, so the title breaks into two pieces and its second half is shown as the status.

## Smallest change
In `Store.Add`, replace commas in the title with semicolons before saving:

```csharp
File.AppendAllText(file, who + "," + title?.Replace(",", ";") + ",OPEN\n");
```

I chose this because it is a simple fix. It is a stopgap: it changes what the user typed. It also fixes new tickets only. Ticket lines already saved with a comma stay wrong until someone corrects them by hand, after making a backup.

## How I will test it
| Test | Title typed | Expected in the list |
|---|---|---|
| Failing case | `Printer, 2nd floor` | `Printer; 2nd floor [OPEN] by ana` |
| Normal title | `Printer` | `Printer [OPEN] by ana` |
| Title with quote marks | `Monitor "main" flickers` | `Monitor "main" flickers [OPEN] by ana` |
| Empty title | (press Enter) | ` [OPEN] by ana`, same as before the fix |

## Version and backup
Before editing, I will copy `tickets.csv` and commit the old code in Git as version 1.0.0. After the tests pass, I will commit the fix as version 1.0.1.

## Publish and go back
I will publish 1.0.1 to a new folder and keep the 1.0.0 folder. If the fix causes a problem, users go back to 1.0.0. Tickets are kept in the data file, which I will not overwrite when publishing.

## What I will watch after release
The app has no log, so I will check that new lines in `tickets.csv` have three parts, and ask the user who reported the bug whether the status now shows correctly.

## Other risks (to report, not fix in this patch)
| File | Risk |
|---|---|
| `Program.cs` | Hard-coded admin backdoor lets anyone who knows it sign in |
| `data/users.txt`, `Auth.cs` | Passwords are stored and compared as plain text |
| `Auth.cs`, `Store.cs` | A missing data file crashes the app |
| `Auth.cs`, `Store.cs` | The original file paths work on one computer only |

## Spoken version (about 1 to 2 minutes)
"The bug is that a comma in a ticket title shows the wrong status. I reproduced it with 'Printer, 2nd floor'. The cause is that the app separates fields with commas, so a comma in the title adds an extra field. My smallest fix is to replace commas with semicolons. It is a temporary fix, and old tickets need manual correction. I will test the failing title, a normal title, quote marks and an empty title. I will back up the data and keep the old version so I can go back. I also found an admin backdoor, plain-text passwords and crashes on missing files. I will report those separately."
