# CS260 Lab 7: Library Book GUI App

The application manages books through an Avalonia desktop window. It loads `books.txt` automatically on startup. Each book appears in the read-only results TextBox with its ISBN, title, author, year, genre, and availability.

## Adding a book

The user enters ISBN `9780000000001`, title `Learning C#`, author `Alex Student`, year `2020`, and genre `Programming`, and checks **Available**. Clicking **Add Book** validates the input, creates a book through `BookFactory`, and adds it to the singleton repository. The results show the four starter books and the newly added book. The message at the bottom confirms the addition and reminds the user to click **Save**.

## Combining filters Other operations

The user enters a year range of `1990` through `2020`, genre `pRoGrAmMiNg`, and availability **Available**, then clicks **Filter**. The search boxes are empty. The delegates combine these rules with AND, so each displayed book must satisfy every rule. The results contain **Clean Code (2008)** and **Learning C# (2020)**. This also demonstrates that genre matching ignores letter case.

![Combining the year range, genre, and availability filters]



- **Search:** Enter part of a title or author and click Search. Matching ignores letter case. When both fields are entered, both must match. Leave both empty to show all books.
- **Save:** Writes the complete collection to `books.txt`, including books hidden by the current filters.
- **Load:** Reads the file again and replaces the collection after validating every record. Unsaved additions are replaced by the file contents on a successful load.
- **Errors:** Empty fields, invalid years, duplicate ISBNs, missing files, and invalid file data produce messages in the bottom TextBlock. Invalid file data leaves the current collection intact.

These images capture the application's actual Avalonia controls during automated execution, without operating-system window borders. The window was resized taller for readability. The demonstration adds a fifth book; the included starter `books.txt` contains four books. You can repeat these steps and capture your own desktop screenshots for submission.
