// using System;
// using System.Collections.Generic;
using Oracle.ManagedDataAccess.Client;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("=== Oracle Metadata Explorer ===\n");

        Console.Write("Enter username: ");
        string username = Console.ReadLine();

        Console.Write("Enter password: ");
        string password = ReadPassword();

        Console.Write("Enter service name (e.g., FREEPDB1 or ORCL): ");
        string serviceName = Console.ReadLine();

        string connectionString = $"User Id={username};Password={password};Data Source=localhost:8521/{serviceName};";

        try
        {
            using var conn = new OracleConnection(connectionString);
            conn.Open();
            Console.WriteLine($"\n✅ً Connected successfully as {username.ToUpper()}!\n");

            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n--- MAIN MENU ---");
                Console.WriteLine("1. Tables");
                Console.WriteLine("2. Views");
                Console.WriteLine("3. Sequences");
                Console.WriteLine("4. Users");
                Console.WriteLine("5. Constraints");
                Console.WriteLine("6. Exit");
                Console.Write("\nEnter choice (1-6): ");
                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1": ShowTables(conn); break;
                        case "2": ShowViews(conn); break;
                        case "3": ShowSequences(conn); break;
                        case "4": ShowUsers(conn); break;
                        case "5": ShowConstraints(conn); break;
                        case "6": exit = true; break;
                        default: Console.WriteLine("❌ Invalid choice.\n"); break;
                    }
                }
                catch (OperationCanceledException ex) when (ex.Message == "MAIN_MENU")
                {
                    continue;
                }

            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\n❌ Error: {ex.Message}");
        }
    }

    // Secure password input
    static string ReadPassword()
    {
        string pass = "";
        ConsoleKeyInfo key;
        do
        {
            key = Console.ReadKey(true);
            if (key.Key != ConsoleKey.Backspace && key.Key != ConsoleKey.Enter)
            {
                pass += key.KeyChar;
                Console.Write("*");
            }
            else if (key.Key == ConsoleKey.Backspace && pass.Length > 0)
            {
                pass = pass[..^1];
                Console.Write("\b \b");
            }
        } while (key.Key != ConsoleKey.Enter);
        Console.WriteLine();
        return pass;
    }

    // ====================== TABLES ======================
    static void ShowTables(OracleConnection conn)
    {
        while (true)
        {
            var cmd = new OracleCommand("SELECT table_name FROM user_tables ORDER BY table_name", conn);
            var reader = cmd.ExecuteReader();

            List<string> tables = new();
            Console.WriteLine("\n📋 Available Tables:");
            int i = 1;
            while (reader.Read())
            {
                tables.Add(reader.GetString(0));
                Console.WriteLine($"{i++}. {reader.GetString(0)}");
            }

            Console.WriteLine($"{i}. 🔙 Back to Main Menu");
            Console.Write("\nSelect table number: ");
            if (!int.TryParse(Console.ReadLine(), out int index) || index < 1 || index > tables.Count + 1)
            {
                Console.WriteLine("❌ Invalid selection.\n");
                continue;
            }

            if (index == tables.Count + 1) return; // back to main menu

            string selectedTable = tables[index - 1];
            TableSubMenu(conn, selectedTable);
        }
    }

    static void TableSubMenu(OracleConnection conn, string table)
    {
        while (true)
        {
            Console.WriteLine($"\n--- {table} Options ---");
            Console.WriteLine("1. Columns");
            Console.WriteLine("2. Constraints");
            Console.WriteLine("3. Indexes");
            Console.WriteLine("4. 🔙 Back to Tables");
            Console.WriteLine("5. 🏠 Back to Main Menu");
            Console.Write("Enter option number: ");
            string opt = Console.ReadLine();

            switch (opt)
            {
                case "1": ShowTableColumns(conn, table); break;
                case "2": ShowTableConstraints(conn, table); break;
                case "3": ShowTableIndexes(conn, table); break;
                case "4": return; // back to tables
                case "5": throw new OperationCanceledException("MAIN_MENU"); // force main menu
                default: Console.WriteLine("❌ Invalid option.\n"); break;
            }
        }
    }

    static void ShowTableColumns(OracleConnection conn, string table)
    {
        Console.WriteLine($"\n🧩 Columns in {table}:");
        string sql = "SELECT column_name, data_type, data_length, nullable FROM user_tab_columns WHERE table_name = :t ORDER BY column_id";
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(":t", table);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            Console.WriteLine($"- {reader["COLUMN_NAME"]} ({reader["DATA_TYPE"]}) LEN={reader["DATA_LENGTH"]}, NULLABLE={reader["NULLABLE"]}");
        }
        Console.WriteLine();
    }

    static void ShowTableConstraints(OracleConnection conn, string table)
    {
        Console.WriteLine($"\n🔒 Constraints in {table}:");
        string sql = "SELECT constraint_name, constraint_type FROM user_constraints WHERE table_name = :t";
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(":t", table);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            Console.WriteLine($"- {reader["CONSTRAINT_NAME"]} ({reader["CONSTRAINT_TYPE"]})");
        }
        Console.WriteLine();
    }

    static void ShowTableIndexes(OracleConnection conn, string table)
    {
        Console.WriteLine($"\n📑 Indexes on {table}:");
        string sql = "SELECT index_name, uniqueness FROM user_indexes WHERE table_name = :t";
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(":t", table);
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
        {
            Console.WriteLine($"- {reader["INDEX_NAME"]} ({reader["UNIQUENESS"]})");
        }
        Console.WriteLine();
    }

    // ====================== VIEWS ======================
    static void ShowViews(OracleConnection conn)
    {
        while (true)
        {
            string sql = "SELECT view_name FROM user_views ORDER BY view_name";
            using var cmd = new OracleCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            List<string> views = new();
            Console.WriteLine("\n👁️ Available Views:");
            int i = 1;
            while (reader.Read())
            {
                views.Add(reader.GetString(0));
                Console.WriteLine($"{i++}. {reader.GetString(0)}");
            }

            Console.WriteLine($"{i}. 🔙 Back to Main Menu");
            Console.Write("\nSelect view number: ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > views.Count + 1)
            {
                Console.WriteLine("❌ Invalid selection.");
                continue;
            }

            if (choice == views.Count + 1) return; // back to main menu

            string selected = views[choice - 1];
            ShowViewDefinition(conn, selected);
        }
    }

    static void ShowViewDefinition(OracleConnection conn, string viewName)
    {
        Console.WriteLine($"\n➡️ You selected: {viewName}");
        Console.WriteLine($"\n📋 View Definition for {viewName}:\n");

        try
        {
            string sql = "SELECT DBMS_METADATA.GET_DDL('VIEW', :v) FROM DUAL";
            using var cmd = new OracleCommand(sql, conn);
            cmd.Parameters.Add(":v", viewName.ToUpper());
            using var reader = cmd.ExecuteReader();

            if (reader.Read())
            {
                var ddl = reader.GetString(0);
                Console.WriteLine(ddl);
            }
            else
            {
                Console.WriteLine("⚠️ No definition found.");
            }
        }
        catch (OracleException ex)
        {
            // هندلة خطأ ORA-31603
            if (ex.Message.Contains("ORA-31603"))
                Console.WriteLine("⚠️ You do not have access to view this object (not in your schema).");
            else
                Console.WriteLine($"❌ Error fetching view definition: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Unexpected error: {ex.Message}");
        }

        Console.WriteLine("\nPress Enter to return to views list...");
        Console.ReadLine();
    }


    // ====================== SEQUENCES ======================
    static void ShowSequences(OracleConnection conn)
    {
        while (true)
        {
            string sql = "SELECT SEQUENCE_NAME FROM USER_SEQUENCES ORDER BY SEQUENCE_NAME";
            using var cmd = new OracleCommand(sql, conn);
            using var reader = cmd.ExecuteReader();

            List<string> seqs = new();
            Console.WriteLine("\n🔢 Available Sequences:");
            int i = 1;
            while (reader.Read())
            {
                seqs.Add(reader.GetString(0));
                Console.WriteLine($"{i++}. {reader.GetString(0)}");
            }

            Console.WriteLine($"{i}. 🔙 Back to Main Menu");
            Console.Write("\nSelect sequence number: ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > seqs.Count + 1)
            {
                Console.WriteLine("❌ Invalid selection.");
                continue;
            }

            if (choice == seqs.Count + 1) return; // back to main menu

            string seqName = seqs[choice - 1];
            ShowSequenceDetails(conn, seqName);
        }
    }

    static void ShowSequenceDetails(OracleConnection conn, string seqName)
    {
        string sql = @"SELECT MIN_VALUE, MAX_VALUE, INCREMENT_BY, CYCLE_FLAG, ORDER_FLAG, CACHE_SIZE, LAST_NUMBER
                       FROM USER_SEQUENCES WHERE SEQUENCE_NAME = :name";
        using var cmd = new OracleCommand(sql, conn);
        cmd.Parameters.Add(new OracleParameter("name", seqName.ToUpper()));
        using var reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            Console.WriteLine("\n📋 Sequence Details:");
            Console.WriteLine($"Min Value: {reader["MIN_VALUE"]}");
            Console.WriteLine($"Max Value: {reader["MAX_VALUE"]}");
            Console.WriteLine($"Increment By: {reader["INCREMENT_BY"]}");
            Console.WriteLine($"Cycle: {reader["CYCLE_FLAG"]}");
            Console.WriteLine($"Order: {reader["ORDER_FLAG"]}");
            Console.WriteLine($"Cache Size: {reader["CACHE_SIZE"]}");
            Console.WriteLine($"Last Number: {reader["LAST_NUMBER"]}");
        }

        Console.WriteLine("\nPress Enter to return to sequences list...");
        Console.ReadLine();
    }

    // ====================== USERS ======================
    static void ShowUsers(OracleConnection conn)
    {
        try
        {
            string sql = "SELECT username, account_status, created FROM dba_users ORDER BY username";
            using var cmd = new OracleCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            Console.WriteLine("\n👤 Users:");
            while (reader.Read())
                Console.WriteLine($"- {reader["USERNAME"]} | STATUS: {reader["ACCOUNT_STATUS"]} | CREATED: {reader["CREATED"]}");
        }
        catch
        {
            string sql = "SELECT username, created FROM user_users ORDER BY username";
            using var cmd = new OracleCommand(sql, conn);
            using var reader = cmd.ExecuteReader();
            Console.WriteLine("\n👤 Users:");
            while (reader.Read())
                Console.WriteLine($"- {reader["USERNAME"]} | CREATED: {reader["CREATED"]}");
        }
        Console.WriteLine();
    }

    // ====================== CONSTRAINTS ======================
    static void ShowConstraints(OracleConnection conn)
    {
        while (true)
        {
            string sqlTables = "SELECT TABLE_NAME FROM USER_TABLES ORDER BY TABLE_NAME";
            using var cmdTables = new OracleCommand(sqlTables, conn);
            using var readerTables = cmdTables.ExecuteReader();

            List<string> tables = new();
            int i = 1;
            Console.WriteLine("\n🧱 Tables with Constraints:");
            while (readerTables.Read())
            {
                tables.Add(readerTables.GetString(0));
                Console.WriteLine($"{i++}. {readerTables.GetString(0)}");
            }

            Console.WriteLine($"{i}. 🔙 Back to Main Menu");
            Console.Write("\nSelect table number: ");
            if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > tables.Count + 1)
            {
                Console.WriteLine("❌ Invalid selection.");
                continue;
            }

            if (choice == tables.Count + 1) return; // back to main menu

            string table = tables[choice - 1];
            Console.WriteLine($"\n➡️ Constraints on table: {table}");

            string sql = @"SELECT CONSTRAINT_NAME, CONSTRAINT_TYPE, STATUS
                           FROM USER_CONSTRAINTS WHERE TABLE_NAME = :tname";
            using var cmd = new OracleCommand(sql, conn);
            cmd.Parameters.Add(new OracleParameter("tname", table.ToUpper()));
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
                Console.WriteLine($"- {reader["CONSTRAINT_NAME"]} ({reader["CONSTRAINT_TYPE"]}) - Status: {reader["STATUS"]}");

            Console.WriteLine("\nPress Enter to return to constraints list...");
            Console.ReadLine();
        }
    }
}
