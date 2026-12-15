# Week 6 Part D: Maintenance and Patching Plan

**App:** Product Inventory (Windows Forms, .NET 10)
**Maintainer:** Jeslyn Kyl Sesma, BSIT 3.5

## 1. Release history
| Version | Date | What changed |
|---|---|---|
| 1.0.0 | Dec 14, 2026 | Login with salted password hash, remembered user name, CSV report, version number, log file. First ClickOnce publish |
| 1.0.1 | Dec 14, 2026 | "Export CSV" button renamed to "Export Report". Used to test updating |
| 1.0.2 | Dec 15, 2026 | Adds search by name (from Week 7 pull request #1). Final release |

For future releases, I raise the last number for a small fix and the middle number for new features.

## 2. How users get updates
- **Install location:** `\\KYL-X1\Publish\ProductInventory\` (run `setup.exe`). My laptop must be on and reachable.
- **Build:** Release, win-x64, framework-dependent, so the computer needs the .NET 10 Desktop Runtime.
- **Update setting:** the app checks before it starts. If there is a new version, the user sees "Update Available" and can choose OK or Skip. The app is also available offline.
- **Database:** each Windows account needs LocalDB and must run `Week4_Setup.sql` once.

## 3. Reporting a problem
Users send me a message or email with:
- the version (shown in the title bar)
- the steps they did
- what they expected and what happened
- the time it happened, a screenshot, and `app.log` if possible

Users must never send their password.

## 4. Priority
- **Urgent:** data loss or a security problem. I respond within **1 day**.
- **Everything else:** I respond within **1 week**.

## 5. Patch procedure
1. Reproduce the problem with exact steps.
2. Find the cause, using the code and the log.
3. Make the smallest change that fixes it.
4. Test the failing case, then the things that worked before (login, add, update, remove, report).
5. Back up the database, commit to Git, raise the version in the project file and the Publish version, and tag the commit.
6. Publish. Keep the older version folders in `Application Files`.
7. Watch: check that the update installs and read the log.

## 6. Rollback
- **One user:** in Windows Settings, open installed apps, choose Uninstall on the app, then choose to restore the previous version. ClickOnce keeps only one previous version.
- **All users:** take the last good code from its Git tag, give it a **higher** version number, and publish again.
- Going back does not undo database changes. Version 1.0.1 did not change the database.
- I have not tested either rollback method yet.

## 7. Monitoring
- **Recorded:** time, level, version and message for sign-ins, failed logins (user name only), database errors, and failed report or settings saves.
- **Stored:** `%AppData%\ProductInventory\app.log`, separately for each Windows account.
- **Read by:** me, when a problem is reported and after each release.
- **Never logged:** passwords, salts or hashes.

## 8. Known risks (not yet fixed)
Owner of every item: Jeslyn Kyl Sesma.

| Risk | Effect |
|---|---|
| App is not signed | Windows cannot confirm who published it |
| No limit on failed logins | Someone can keep guessing passwords |
| Whoever runs the app first creates the account | The wrong person could claim a new install |
| Only one account can be created in the app, with no roles or password reset | A forgotten password needs a manual database fix |
| A product name starting with `=` may run as a formula in Excel | An exported report could be unsafe to open |
| Database connection text is fixed in the code (it has no password) | Another database server needs a new build |
| Install location is a shared folder on my laptop | No installs or updates when it is off |
| Tested only on a second account on the same laptop | A different computer may be missing a runtime or LocalDB |

## Results of the install and update test (Dec 14, 2026)
- Installed and ran under a second Windows account (`TestUser`). A saved product stayed after reopening.
- A wrong password was refused.
- Updating to 1.0.1 was offered, applied, and kept the data.
- Setup needs found: the shared folder had to allow the test account to read it, and the database script had to be run for that account.
