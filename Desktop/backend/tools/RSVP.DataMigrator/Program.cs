using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Npgsql;

namespace RSVP.DataMigrator
{
    internal class Program
    {
        private const string SqlServerConnectionString = 
            "Server=tcp:elegantvisit-db-marat.database.windows.net,1433;Initial Catalog=ElegantVisitdb;User ID=adminmarat;Password=56RRFFGHY6543EFRTY765432356YTFGHJUIUYTREDSCV654GF465F$;TrustServerCertificate=True;Encrypt=True;";

        private const string PostgresConnectionString = 
            "Host=ep-royal-pine-aswk77x3.c-4.eu-central-1.aws.neon.tech;Database=neondb;Username=neondb_owner;Password=npg_nuiH4mf0QAja;SSL Mode=Require;Trust Server Certificate=true;";

        static async Task<int> Main(string[] args)
        {
            Console.WriteLine("=================================================");
            Console.WriteLine(" ElegantVisit One-Time Data Migration Tool");
            Console.WriteLine(" SQL Server (Azure) -> Neon PostgreSQL");
            Console.WriteLine("=================================================");
            Console.WriteLine();

            try
            {
                // 1. Test Connections
                Console.WriteLine("[1/6] Testing database connections...");
                using var sqlConn = new SqlConnection(SqlServerConnectionString);
                await sqlConn.OpenAsync();
                Console.WriteLine("  [SUCCESS] Connected to Azure SQL Server.");

                using var pgConn = new NpgsqlConnection(PostgresConnectionString);
                await pgConn.OpenAsync();
                Console.WriteLine("  [SUCCESS] Connected to Neon PostgreSQL.");
                Console.WriteLine();

                // 2. Inspect Existing Neon Tables State
                Console.WriteLine("[2/6] Checking existing state of Neon PostgreSQL tables...");
                var tablesToMigrate = new[] { "Admins", "Categories", "Templates", "Orders" };
                foreach (var table in tablesToMigrate)
                {
                    long count = await GetCountAsync(pgConn, $"SELECT COUNT(*) FROM \"{table}\"");
                    if (count > 0)
                    {
                        Console.WriteLine($"  [WARNING] Target table \"{table}\" already contains {count} record(s).");
                    }
                    else
                    {
                        Console.WriteLine($"  [OK] Target table \"{table}\" is empty.");
                    }
                }
                Console.WriteLine();

                // 3. Migrate Tables in FK-dependency Order
                Console.WriteLine("[3/6] Starting data transfer...");

                // 3.1 Admins
                int adminsMigrated = await MigrateAdminsAsync(sqlConn, pgConn);

                // 3.2 Categories
                int categoriesMigrated = await MigrateCategoriesAsync(sqlConn, pgConn);

                // 3.3 Templates
                int templatesMigrated = await MigrateTemplatesAsync(sqlConn, pgConn);

                // 3.4 ProductImages (Check if exists in SQL Server)
                int productImagesMigrated = await MigrateProductImagesIfExistsAsync(sqlConn, pgConn);

                // 3.5 Orders
                int ordersMigrated = await MigrateOrdersAsync(sqlConn, pgConn);

                Console.WriteLine();

                // 4. Update Sequences in PostgreSQL
                Console.WriteLine("[4/6] Updating PostgreSQL auto-increment ID sequences...");
                await ResetSequenceAsync(pgConn, "Admins");
                await ResetSequenceAsync(pgConn, "Categories");
                await ResetSequenceAsync(pgConn, "Templates");
                await ResetSequenceAsync(pgConn, "Orders");
                if (await TableExistsPgAsync(pgConn, "ProductImages"))
                {
                    await ResetSequenceAsync(pgConn, "ProductImages");
                }
                Console.WriteLine("  [SUCCESS] All sequences reset.");
                Console.WriteLine();

                // 5. Verify Row Counts
                Console.WriteLine("[5/6] Verifying row counts...");
                bool allCountsMatch = true;

                allCountsMatch &= await VerifyCountAsync(sqlConn, pgConn, "Admins");
                allCountsMatch &= await VerifyCountAsync(sqlConn, pgConn, "Categories");
                allCountsMatch &= await VerifyCountAsync(sqlConn, pgConn, "Templates");
                allCountsMatch &= await VerifyCountAsync(sqlConn, pgConn, "Orders");

                if (await TableExistsSqlAsync(sqlConn, "ProductImages") && await TableExistsPgAsync(pgConn, "ProductImages"))
                {
                    allCountsMatch &= await VerifyCountAsync(sqlConn, pgConn, "ProductImages");
                }

                Console.WriteLine();

                // 6. Summary Report
                Console.WriteLine("[6/6] MIGRATION REPORT SUMMARY");
                Console.WriteLine("-------------------------------------------------");
                Console.WriteLine($"  - Admins transferred         : {adminsMigrated}");
                Console.WriteLine($"  - Categories transferred     : {categoriesMigrated}");
                Console.WriteLine($"  - Templates transferred      : {templatesMigrated}");
                Console.WriteLine($"  - ProductImages transferred  : {productImagesMigrated}");
                Console.WriteLine($"  - Orders transferred         : {ordersMigrated}");
                Console.WriteLine("-------------------------------------------------");
                if (allCountsMatch)
                {
                    Console.WriteLine("RESULT: DATA MIGRATION COMPLETED SUCCESSFULLY WITH 100% MATCH!");
                }
                else
                {
                    Console.WriteLine("RESULT: MIGRATION COMPLETED WITH COUNT DISCREPANCIES (Check warnings above).");
                }

                return 0;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine();
                Console.WriteLine($"[FATAL ERROR] Migration failed: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                Console.ResetColor();
                return 1;
            }
        }

        private static async Task<int> MigrateAdminsAsync(SqlConnection sqlConn, NpgsqlConnection pgConn)
        {
            Console.WriteLine("  Migrating [Admins]...");
            using var cmdSelect = new SqlCommand(
                "SELECT Id, Username, PasswordHash, CreatedAt, TelegramChatId, TelegramUsername, TelegramConnectedAt, TelegramConnectToken, TelegramConnectTokenExpiresAt FROM Admins ORDER BY Id", 
                sqlConn);
            using var reader = await cmdSelect.ExecuteReaderAsync();

            int count = 0;
            while (await reader.ReadAsync())
            {
                int id = reader.GetInt32(0);
                string username = reader.GetString(1);
                string passwordHash = reader.GetString(2);
                DateTime createdAt = reader.GetDateTime(3);
                long? telegramChatId = reader.IsDBNull(4) ? null : reader.GetInt64(4);
                string? telegramUsername = reader.IsDBNull(5) ? null : reader.GetString(5);
                DateTime? telegramConnectedAt = reader.IsDBNull(6) ? null : reader.GetDateTime(6);
                string? telegramConnectToken = reader.IsDBNull(7) ? null : reader.GetString(7);
                DateTime? telegramConnectTokenExpiresAt = reader.IsDBNull(8) ? null : reader.GetDateTime(8);

                using var cmdInsert = new NpgsqlCommand(
                    @"INSERT INTO ""Admins"" (""Id"", ""Username"", ""PasswordHash"", ""CreatedAt"", ""TelegramChatId"", ""TelegramUsername"", ""TelegramConnectedAt"", ""TelegramConnectToken"", ""TelegramConnectTokenExpiresAt"")
                      VALUES (@id, @username, @passwordHash, @createdAt, @telegramChatId, @telegramUsername, @telegramConnectedAt, @telegramConnectToken, @telegramConnectTokenExpiresAt)
                      ON CONFLICT (""Id"") DO UPDATE SET
                        ""Username"" = EXCLUDED.""Username"",
                        ""PasswordHash"" = EXCLUDED.""PasswordHash"",
                        ""CreatedAt"" = EXCLUDED.""CreatedAt"",
                        ""TelegramChatId"" = EXCLUDED.""TelegramChatId"",
                        ""TelegramUsername"" = EXCLUDED.""TelegramUsername"",
                        ""TelegramConnectedAt"" = EXCLUDED.""TelegramConnectedAt"",
                        ""TelegramConnectToken"" = EXCLUDED.""TelegramConnectToken"",
                        ""TelegramConnectTokenExpiresAt"" = EXCLUDED.""TelegramConnectTokenExpiresAt"";", pgConn);

                cmdInsert.Parameters.AddWithValue("id", id);
                cmdInsert.Parameters.AddWithValue("username", username);
                cmdInsert.Parameters.AddWithValue("passwordHash", passwordHash);
                cmdInsert.Parameters.AddWithValue("createdAt", DateTime.SpecifyKind(createdAt, DateTimeKind.Utc));
                cmdInsert.Parameters.AddWithValue("telegramChatId", (object?)telegramChatId ?? DBNull.Value);
                cmdInsert.Parameters.AddWithValue("telegramUsername", (object?)telegramUsername ?? DBNull.Value);
                cmdInsert.Parameters.AddWithValue("telegramConnectedAt", telegramConnectedAt.HasValue ? (object)DateTime.SpecifyKind(telegramConnectedAt.Value, DateTimeKind.Utc) : DBNull.Value);
                cmdInsert.Parameters.AddWithValue("telegramConnectToken", (object?)telegramConnectToken ?? DBNull.Value);
                cmdInsert.Parameters.AddWithValue("telegramConnectTokenExpiresAt", telegramConnectTokenExpiresAt.HasValue ? (object)DateTime.SpecifyKind(telegramConnectTokenExpiresAt.Value, DateTimeKind.Utc) : DBNull.Value);

                await cmdInsert.ExecuteNonQueryAsync();
                count++;
            }

            Console.WriteLine($"  [DONE] Admins: {count} rows migrated.");
            return count;
        }

        private static async Task<int> MigrateCategoriesAsync(SqlConnection sqlConn, NpgsqlConnection pgConn)
        {
            Console.WriteLine("  Migrating [Categories]...");
            using var cmdSelect = new SqlCommand("SELECT Id, Name FROM Categories ORDER BY Id", sqlConn);
            using var reader = await cmdSelect.ExecuteReaderAsync();

            int count = 0;
            while (await reader.ReadAsync())
            {
                int id = reader.GetInt32(0);
                string name = reader.GetString(1);

                using var cmdInsert = new NpgsqlCommand(
                    @"INSERT INTO ""Categories"" (""Id"", ""Name"")
                      VALUES (@id, @name)
                      ON CONFLICT (""Id"") DO UPDATE SET ""Name"" = EXCLUDED.""Name"";", pgConn);

                cmdInsert.Parameters.AddWithValue("id", id);
                cmdInsert.Parameters.AddWithValue("name", name);

                await cmdInsert.ExecuteNonQueryAsync();
                count++;
            }

            Console.WriteLine($"  [DONE] Categories: {count} rows migrated.");
            return count;
        }

        private static async Task<int> MigrateTemplatesAsync(SqlConnection sqlConn, NpgsqlConnection pgConn)
        {
            Console.WriteLine("  Migrating [Templates]...");
            
            // Check if Prices_* columns exist in SQL Server Templates table
            bool hasPricesEn = await ColumnExistsSqlAsync(sqlConn, "Templates", "Prices_En");

            string query = hasPricesEn
                ? "SELECT Id, Title, Description, Price, ImageUrl, CategoryId, AdminId, CreatedAt, Prices_En, Prices_Hy, Prices_Ka, Prices_Ru FROM Templates ORDER BY Id"
                : "SELECT Id, Title, Description, Price, ImageUrl, CategoryId, AdminId, CreatedAt FROM Templates ORDER BY Id";

            using var cmdSelect = new SqlCommand(query, sqlConn);
            using var reader = await cmdSelect.ExecuteReaderAsync();

            int count = 0;
            while (await reader.ReadAsync())
            {
                int id = reader.GetInt32(0);
                string title = reader.GetString(1);
                string description = reader.GetString(2);
                decimal price = reader.GetDecimal(3);
                string imageUrl = reader.GetString(4);
                int categoryId = reader.GetInt32(5);
                int? adminId = reader.IsDBNull(6) ? null : reader.GetInt32(6);
                DateTime createdAt = reader.GetDateTime(7);

                decimal pricesEn = hasPricesEn && !reader.IsDBNull(8) ? reader.GetDecimal(8) : 0m;
                decimal pricesHy = hasPricesEn && !reader.IsDBNull(9) ? reader.GetDecimal(9) : 0m;
                decimal pricesKa = hasPricesEn && !reader.IsDBNull(10) ? reader.GetDecimal(10) : 0m;
                decimal pricesRu = hasPricesEn && !reader.IsDBNull(11) ? reader.GetDecimal(11) : 0m;

                using var cmdInsert = new NpgsqlCommand(
                    @"INSERT INTO ""Templates"" (""Id"", ""Title"", ""Description"", ""Price"", ""ImageUrl"", ""CategoryId"", ""AdminId"", ""CreatedAt"", ""Prices_En"", ""Prices_Hy"", ""Prices_Ka"", ""Prices_Ru"")
                      VALUES (@id, @title, @description, @price, @imageUrl, @categoryId, @adminId, @createdAt, @pricesEn, @pricesHy, @pricesKa, @pricesRu)
                      ON CONFLICT (""Id"") DO UPDATE SET
                        ""Title"" = EXCLUDED.""Title"",
                        ""Description"" = EXCLUDED.""Description"",
                        ""Price"" = EXCLUDED.""Price"",
                        ""ImageUrl"" = EXCLUDED.""ImageUrl"",
                        ""CategoryId"" = EXCLUDED.""CategoryId"",
                        ""AdminId"" = EXCLUDED.""AdminId"",
                        ""CreatedAt"" = EXCLUDED.""CreatedAt"",
                        ""Prices_En"" = EXCLUDED.""Prices_En"",
                        ""Prices_Hy"" = EXCLUDED.""Prices_Hy"",
                        ""Prices_Ka"" = EXCLUDED.""Prices_Ka"",
                        ""Prices_Ru"" = EXCLUDED.""Prices_Ru"";", pgConn);

                cmdInsert.Parameters.AddWithValue("id", id);
                cmdInsert.Parameters.AddWithValue("title", title);
                cmdInsert.Parameters.AddWithValue("description", description);
                cmdInsert.Parameters.AddWithValue("price", price);
                cmdInsert.Parameters.AddWithValue("imageUrl", imageUrl);
                cmdInsert.Parameters.AddWithValue("categoryId", categoryId);
                cmdInsert.Parameters.AddWithValue("adminId", (object?)adminId ?? DBNull.Value);
                cmdInsert.Parameters.AddWithValue("createdAt", DateTime.SpecifyKind(createdAt, DateTimeKind.Utc));
                cmdInsert.Parameters.AddWithValue("pricesEn", pricesEn);
                cmdInsert.Parameters.AddWithValue("pricesHy", pricesHy);
                cmdInsert.Parameters.AddWithValue("pricesKa", pricesKa);
                cmdInsert.Parameters.AddWithValue("pricesRu", pricesRu);

                await cmdInsert.ExecuteNonQueryAsync();
                count++;
            }

            Console.WriteLine($"  [DONE] Templates: {count} rows migrated.");
            return count;
        }

        private static async Task<int> MigrateProductImagesIfExistsAsync(SqlConnection sqlConn, NpgsqlConnection pgConn)
        {
            if (!await TableExistsSqlAsync(sqlConn, "ProductImages"))
            {
                Console.WriteLine("  [INFO] Table [ProductImages] does not exist in Azure SQL Server. Skipping.");
                return 0;
            }

            if (!await TableExistsPgAsync(pgConn, "ProductImages"))
            {
                Console.WriteLine("  [INFO] Table \"ProductImages\" does not exist in Neon PostgreSQL. Skipping.");
                return 0;
            }

            Console.WriteLine("  Migrating [ProductImages]...");
            using var cmdSelect = new SqlCommand("SELECT Id, ImageUrl, TemplateId FROM ProductImages ORDER BY Id", sqlConn);
            using var reader = await cmdSelect.ExecuteReaderAsync();

            int count = 0;
            while (await reader.ReadAsync())
            {
                int id = reader.GetInt32(0);
                string imageUrl = reader.GetString(1);
                int templateId = reader.GetInt32(2);

                using var cmdInsert = new NpgsqlCommand(
                    @"INSERT INTO ""ProductImages"" (""Id"", ""ImageUrl"", ""TemplateId"")
                      VALUES (@id, @imageUrl, @templateId)
                      ON CONFLICT (""Id"") DO UPDATE SET
                        ""ImageUrl"" = EXCLUDED.""ImageUrl"",
                        ""TemplateId"" = EXCLUDED.""TemplateId"";", pgConn);

                cmdInsert.Parameters.AddWithValue("id", id);
                cmdInsert.Parameters.AddWithValue("imageUrl", imageUrl);
                cmdInsert.Parameters.AddWithValue("templateId", templateId);

                await cmdInsert.ExecuteNonQueryAsync();
                count++;
            }

            Console.WriteLine($"  [DONE] ProductImages: {count} rows migrated.");
            return count;
        }

        private static async Task<int> MigrateOrdersAsync(SqlConnection sqlConn, NpgsqlConnection pgConn)
        {
            Console.WriteLine("  Migrating [Orders]...");
            
            bool hasIsAttending = await ColumnExistsSqlAsync(sqlConn, "Orders", "IsAttending");
            bool hasGuestCount = await ColumnExistsSqlAsync(sqlConn, "Orders", "GuestCount");

            string query = "SELECT Id, CustomerName, Phone, Email, EventType, EventDate, Comment, TemplateId, Status, CreatedAt";
            if (hasIsAttending) query += ", IsAttending";
            if (hasGuestCount) query += ", GuestCount";
            query += " FROM Orders ORDER BY Id";

            using var cmdSelect = new SqlCommand(query, sqlConn);
            using var reader = await cmdSelect.ExecuteReaderAsync();

            int count = 0;
            while (await reader.ReadAsync())
            {
                int id = reader.GetInt32(0);
                string customerName = reader.GetString(1);
                string phone = reader.GetString(2);
                string email = reader.GetString(3);
                string eventType = reader.GetString(4);
                DateTime eventDate = reader.GetDateTime(5);
                string comment = reader.GetString(6);
                int templateId = reader.GetInt32(7);
                string status = reader.GetString(8);
                DateTime createdAt = reader.GetDateTime(9);

                int idx = 10;
                bool isAttending = hasIsAttending && !reader.IsDBNull(idx) ? reader.GetBoolean(idx++) : true;
                int guestCount = hasGuestCount && !reader.IsDBNull(idx) ? reader.GetInt32(idx) : 1;

                using var cmdInsert = new NpgsqlCommand(
                    @"INSERT INTO ""Orders"" (""Id"", ""CustomerName"", ""Phone"", ""Email"", ""EventType"", ""EventDate"", ""Comment"", ""TemplateId"", ""Status"", ""CreatedAt"", ""IsAttending"", ""GuestCount"")
                      VALUES (@id, @customerName, @phone, @email, @eventType, @eventDate, @comment, @templateId, @status, @createdAt, @isAttending, @guestCount)
                      ON CONFLICT (""Id"") DO UPDATE SET
                        ""CustomerName"" = EXCLUDED.""CustomerName"",
                        ""Phone"" = EXCLUDED.""Phone"",
                        ""Email"" = EXCLUDED.""Email"",
                        ""EventType"" = EXCLUDED.""EventType"",
                        ""EventDate"" = EXCLUDED.""EventDate"",
                        ""Comment"" = EXCLUDED.""Comment"",
                        ""TemplateId"" = EXCLUDED.""TemplateId"",
                        ""Status"" = EXCLUDED.""Status"",
                        ""CreatedAt"" = EXCLUDED.""CreatedAt"",
                        ""IsAttending"" = EXCLUDED.""IsAttending"",
                        ""GuestCount"" = EXCLUDED.""GuestCount"";", pgConn);

                cmdInsert.Parameters.AddWithValue("id", id);
                cmdInsert.Parameters.AddWithValue("customerName", customerName);
                cmdInsert.Parameters.AddWithValue("phone", phone);
                cmdInsert.Parameters.AddWithValue("email", email);
                cmdInsert.Parameters.AddWithValue("eventType", eventType);
                cmdInsert.Parameters.AddWithValue("eventDate", DateTime.SpecifyKind(eventDate, DateTimeKind.Utc));
                cmdInsert.Parameters.AddWithValue("comment", comment);
                cmdInsert.Parameters.AddWithValue("templateId", templateId);
                cmdInsert.Parameters.AddWithValue("status", status);
                cmdInsert.Parameters.AddWithValue("createdAt", DateTime.SpecifyKind(createdAt, DateTimeKind.Utc));
                cmdInsert.Parameters.AddWithValue("isAttending", isAttending);
                cmdInsert.Parameters.AddWithValue("guestCount", guestCount);

                await cmdInsert.ExecuteNonQueryAsync();
                count++;
            }

            Console.WriteLine($"  [DONE] Orders: {count} rows migrated.");
            return count;
        }

        private static async Task ResetSequenceAsync(NpgsqlConnection pgConn, string tableName)
        {
            using var cmd = new NpgsqlCommand(
                $@"SELECT setval(pg_get_serial_sequence('""{tableName}""', 'Id'), COALESCE((SELECT MAX(""Id"") FROM ""{tableName}""), 1));", 
                pgConn);
            await cmd.ExecuteNonQueryAsync();
        }

        private static async Task<long> GetCountAsync(IDbConnection conn, string sql)
        {
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            var result = await ((dynamic)cmd).ExecuteScalarAsync();
            return Convert.ToInt64(result);
        }

        private static async Task<bool> VerifyCountAsync(SqlConnection sqlConn, NpgsqlConnection pgConn, string tableName)
        {
            long sqlCount = await GetCountAsync(sqlConn, $"SELECT COUNT(*) FROM [{tableName}]");
            long pgCount = await GetCountAsync(pgConn, $"SELECT COUNT(*) FROM \"{tableName}\"");

            if (sqlCount == pgCount)
            {
                Console.WriteLine($"  [MATCH] {tableName}: Azure SQL Server ({sqlCount}) == Neon PostgreSQL ({pgCount})");
                return true;
            }
            else
            {
                Console.WriteLine($"  [MISMATCH] {tableName}: Azure SQL Server ({sqlCount}) != Neon PostgreSQL ({pgCount})");
                return false;
            }
        }

        private static async Task<bool> TableExistsSqlAsync(SqlConnection sqlConn, string tableName)
        {
            using var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_NAME = @tbl", sqlConn);
            cmd.Parameters.AddWithValue("tbl", tableName);
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result) > 0;
        }

        private static async Task<bool> TableExistsPgAsync(NpgsqlConnection pgConn, string tableName)
        {
            using var cmd = new NpgsqlCommand(
                "SELECT COUNT(*) FROM information_schema.tables WHERE table_name = @tbl", pgConn);
            cmd.Parameters.AddWithValue("tbl", tableName);
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result) > 0;
        }

        private static async Task<bool> ColumnExistsSqlAsync(SqlConnection sqlConn, string tableName, string columnName)
        {
            using var cmd = new SqlCommand(
                "SELECT COUNT(*) FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = @tbl AND COLUMN_NAME = @col", sqlConn);
            cmd.Parameters.AddWithValue("tbl", tableName);
            cmd.Parameters.AddWithValue("col", columnName);
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result) > 0;
        }
    }
}
