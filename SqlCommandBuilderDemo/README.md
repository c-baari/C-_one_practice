# Contact Book - SqlCommandBuilder Demo (ADO.NET)

A small C# Windows Forms app that shows how **SqlCommandBuilder** works.
We write only **one** SQL statement (`SELECT`). The builder creates the
**INSERT, UPDATE and DELETE** statements for us automatically.

## What is SqlCommandBuilder?

- It generates SQL statements automatically, so we don't have to write extra SQL
  beyond the first `SELECT` used to get the records.
- Its main purpose is to **reduce the amount of SQL code** the programmer writes.
- It creates **INSERT**, **UPDATE** and **DELETE** statements based on the
  `SELECT` statement used by the `SqlDataAdapter`.

### Rules
1. It works only with data that comes from a **single database table**.
2. The table must have a **primary key** (a value that uniquely identifies each row).

### Architecture

```
Database
   ↑
SqlDataAdapter
   ↑
SqlCommandBuilder
   ↑
DataSet / DataTable
```

### Real-life example
A teacher grading exams.
- **Without assistant:** the teacher writes every Insert / Update / Delete form by hand.
- **With assistant:** the assistant prepares all the paperwork automatically.
  Here, the assistant is `SqlCommandBuilder`.

## How the code works

```csharp
adapter = new SqlDataAdapter("SELECT * FROM contact", con); // only SQL we write
builder = new SqlCommandBuilder(adapter);                   // generates INSERT/UPDATE/DELETE
table   = new DataTable();
adapter.Fill(table);                                        // database -> DataTable
dataGridViewContact.DataSource = table;
```

| Action | What the code does |
|--------|--------------------|
| Insert | `table.Rows.Add(...)` then `adapter.Update(table)` |
| Update | change the row's values, then `adapter.Update(table)` |
| Delete | `row.Delete()` then `adapter.Update(table)` |

`adapter.Update(table)` sends all local changes to the database using the SQL
that the builder generated.

This is **disconnected mode**: data is copied into memory, the connection
closes automatically, and we only reconnect when we call `Update`.

## Project files

| File | Purpose |
|------|---------|
| `database.sql` | Creates `ContactDB` and the `contact` table |
| `Program.cs` | Starts the app |
| `Form1.cs` | The form and all the ADO.NET code |
| `ContactApp.csproj` | Project file |
| `screenshots/` | Screenshots of the running app |

## How to run

1. Open **SQL Server Management Studio**, open `database.sql`, and click **Execute**.
2. Open `ContactApp.csproj` in **Visual Studio** (2019 or newer, with the
   ".NET desktop development" workload).
3. In `Form1.cs`, check the connection string. If you use SQL Server Express,
   change `(local)` to `.\SQLEXPRESS`.
4. Press **F5**.

## How to use

1. The grid shows all contacts when the app starts.
2. **Insert:** type ID, Name and Mobile, then click **Insert**.
3. **Update:** click a row in the grid, change the Name or Mobile, then click **Update**.
4. **Delete:** click a row, click **Delete**, then confirm with **Yes**.

## Screenshots

| Step | Image |
|------|-------|
| 1. App loaded with data | ![Loaded](screenshots/01-loaded.png) |
| 2. After Insert | ![Insert](screenshots/02-insert.png) |
| 3. After Update | ![Update](screenshots/03-update.png) |
| 4. Delete confirmation | ![Delete confirm](screenshots/04-delete-confirm.png) |
| 5. After Delete | ![Deleted](screenshots/05-deleted.png) |

> Take these screenshots on your computer and save them in the `screenshots`
> folder using exactly these file names.

## Technologies

- C# (.NET Framework 4.8), Windows Forms
- ADO.NET (`System.Data.SqlClient`)
- SQL Server

## Author

Your Name - Your Student ID
