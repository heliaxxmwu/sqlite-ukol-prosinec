


using System;
using System.Data.SQLite;

namespace ConsoleApp4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string dbFile = "test_database.sqlite";

            if (!System.IO.File.Exists(dbFile))
                SQLiteConnection.CreateFile(dbFile);

            string connectionString = $"Data Source={dbFile};Version=3;";



            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string sql = @"CREATE TABLE IF NOT EXISTS Books (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title TEXT NOT NULL
                );";

                using (var cmd = new SQLiteCommand(sql, connection))
                    cmd.ExecuteNonQuery();

                string sql2 = @"CREATE TABLE IF NOT EXISTS Students (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Name TEXT NOT NULL,
                    Age INTEGER NOT NULL
                );";

                using (var cmd = new SQLiteCommand(sql2, connection))
                    cmd.ExecuteNonQuery();

                using (var cmd = new SQLiteCommand("DELETE FROM Students", connection))
                {
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SQLiteCommand(
                    "INSERT INTO Students (Name, Age) VALUES (@Name, @Age)", connection))
                {
                    cmd.Parameters.AddWithValue("@Name", "Eva");
                    cmd.Parameters.AddWithValue("@Age", 19);
                    cmd.ExecuteNonQuery();

                    cmd.Parameters["@Name"].Value = "Alice";
                    cmd.Parameters["@Age"].Value = 22;
                    cmd.ExecuteNonQuery();

                    cmd.Parameters["@Name"].Value = "Bob";
                    cmd.Parameters["@Age"].Value = 24;
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SQLiteCommand(
                    "SELECT Name FROM Students WHERE Age > 20", connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        Console.WriteLine(reader["Name"]);
                }

                using (var cmd = new SQLiteCommand(
                    "UPDATE Students SET Age = 20 WHERE Name = 'Eva'", connection))
                {
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SQLiteCommand(
                    "SELECT Name, Age FROM Students WHERE Name = 'Eva'", connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        Console.WriteLine($"{reader["Name"]}, {reader["Age"]}");
                }

                using (var cmd = new SQLiteCommand(
                    "DELETE FROM Students WHERE Name = @Name", connection))
                {
                    cmd.Parameters.AddWithValue("@Name", "Bob");
                    cmd.ExecuteNonQuery();
                }

                using (var cmd = new SQLiteCommand(
                    "SELECT * FROM Students", connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        Console.WriteLine($"{reader["Id"]}: {reader["Name"]}, {reader["Age"]}");
                }

                CreateTables(connection);

                int google = InsertCompany(connection, "Google");
                int apple = InsertCompany(connection, "Apple");

                InsertEmployee(connection, google, "Alice");
                InsertEmployee(connection, google, "Bob");
                InsertEmployee(connection, apple, "Charlie");

                InsertCompany(connection, "Microsoft");
                ShowCompaniesWithEmployees(connection);

                using (var cmd = new SQLiteCommand(
                    @"SELECT Employees.Name, Companies.Name
                      FROM Employees
                      JOIN Companies ON Employees.CompanyId = Companies.Id", connection))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        Console.WriteLine($"{reader[0]} - {reader[1]}");
                }
            }


            Console.ReadKey();
        }

        static void CreateTables(SQLiteConnection conn)
        {
            new SQLiteCommand("PRAGMA foreign_keys = ON;", conn).ExecuteNonQuery();

            new SQLiteCommand(@"CREATE TABLE IF NOT EXISTS Companies (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL
            );", conn).ExecuteNonQuery();

            new SQLiteCommand(@"CREATE TABLE IF NOT EXISTS Employees (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                CompanyId INTEGER NOT NULL,
                Name TEXT NOT NULL,
                FOREIGN KEY (CompanyId) REFERENCES Companies(Id)
            );", conn).ExecuteNonQuery();
        }

        static int InsertCompany(SQLiteConnection conn, string name)
        {
            string sql = "INSERT INTO Companies(Name) VALUES(@Name); SELECT last_insert_rowid();";

            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Name", name);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        static void InsertEmployee(SQLiteConnection conn, int companyId, string name)
        {
            string sql = "INSERT INTO Employees(CompanyId, Name) VALUES(@CompanyId, @Name)";

            using (var cmd = new SQLiteCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@CompanyId", companyId);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.ExecuteNonQuery();
            }
        }

        static void ShowCompaniesWithEmployees(SQLiteConnection conn)
        {
            string sql = @"SELECT c.Name AS Company, e.Name AS Employee
                            FROM Companies c
                            LEFT JOIN Employees e ON e.CompanyId = c.Id;";

            using (var cmd = new SQLiteCommand(sql, conn))
            using (var r = cmd.ExecuteReader())
            {
                while (r.Read())
                    Console.WriteLine($"{r["Company"]} - {r["Employee"]}");
            }
        }
    }
}

