using System;
using System.Data.SqlClient;
using System.IO;
using System.Linq;

namespace Punk_Stocks.Services
{
    internal static class DatabaseInitializer
    {
        private const string LocalDb = @"Data Source=(LocalDB)\MSSQLLocalDB;Integrated Security=True";

        //sql server error: the file was made by a newer version of sql server
        private const int NewerVersionError = 948;

        //same tables as Docs/punk-stocks_db.sql
        private const string Schema = @"
CREATE TABLE Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(100) NOT NULL,
    CashBalance DECIMAL(18,2) NOT NULL DEFAULT 0,
    Theme INT NOT NULL DEFAULT 0,
    Language INT NOT NULL DEFAULT 0,
    IsAdmin BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    StartingCash DECIMAL(18,2) NOT NULL DEFAULT 0
);
CREATE TABLE Stocks (
    StockID INT IDENTITY(1,1) PRIMARY KEY,
    Symbol NVARCHAR(10) NOT NULL UNIQUE,
    CompanyName NVARCHAR(100) NOT NULL,
    Sector NVARCHAR(50) NOT NULL,
    CurrentPrice DECIMAL(18,2) NOT NULL CHECK (CurrentPrice > 0),
    Volatility DECIMAL(9,4) NOT NULL DEFAULT 0.02,
    DividendYield DECIMAL(9,4) NOT NULL DEFAULT 0,
    Description NVARCHAR(300) NOT NULL DEFAULT ''
);
CREATE TABLE Holdings (
    HoldingID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
    StockID INT NOT NULL REFERENCES Stocks(StockID),
    Quantity INT NOT NULL CHECK (Quantity > 0),
    AvgCost DECIMAL(18,2) NOT NULL,
    UNIQUE (UserID, StockID)
);
CREATE TABLE Transactions (
    TransactionID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
    StockID INT NOT NULL REFERENCES Stocks(StockID),
    TransactionType INT NOT NULL CHECK (TransactionType IN (0,1)),
    Quantity INT NOT NULL CHECK (Quantity > 0),
    PricePerShare DECIMAL(18,2) NOT NULL,
    ExecutedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);
CREATE TABLE WatchlistItems (
    WatchlistItemID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
    StockID INT NOT NULL REFERENCES Stocks(StockID),
    AddedAt DATETIME2 NOT NULL DEFAULT GETDATE(),
    UNIQUE (UserID, StockID)
);
CREATE TABLE Alerts (
    AlertID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
    StockID INT NOT NULL REFERENCES Stocks(StockID),
    TargetPrice DECIMAL(18,2) NOT NULL,
    Direction INT NOT NULL CHECK (Direction IN (0,1)),
    IsTriggered BIT NOT NULL DEFAULT 0
);
CREATE TABLE PriceHistories (
    PriceHistoryID INT IDENTITY(1,1) PRIMARY KEY,
    StockID INT NOT NULL REFERENCES Stocks(StockID),
    Price DECIMAL(18,2) NOT NULL,
    RecordedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);
CREATE TABLE Dividends (
    DividendID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL REFERENCES Users(UserID) ON DELETE CASCADE,
    StockID INT NOT NULL REFERENCES Stocks(StockID),
    Amount DECIMAL(18,2) NOT NULL,
    PaidAt DATETIME2 NOT NULL DEFAULT GETDATE()
);";

        public static void Initialize()
        {
            string folder = AppDomain.CurrentDomain.BaseDirectory;
            string mdf = Path.Combine(folder, "PunkStocksDB.mdf");
            string ldf = Path.Combine(folder, "PunkStocksDB_log.ldf");

            if (File.Exists(mdf) && CanOpen(mdf))
                return;

            //file is kept as a backup
            if (File.Exists(mdf))
            {
                File.Copy(mdf, Path.Combine(folder, "PunkStocksDB_old.mdf"), true);
                File.Delete(mdf);
            }
            if (File.Exists(ldf))
                File.Delete(ldf);

            CreateDatabase(mdf, ldf);
            StockSeeder.SeedIfEmpty();
            AddAccounts();
        }

        private static bool CanOpen(string mdf)
        {
            try
            {
                using (var connection = new SqlConnection(LocalDb + ";AttachDbFilename=" + mdf))
                    connection.Open();
                return true;
            }
            catch (SqlException ex) when (ex.Number == NewerVersionError)
            {
                return false;
            }
        }

        private static void CreateDatabase(string mdf, string ldf)
        {
            string name = "PunkStocks_" + Guid.NewGuid().ToString("N");

            using (var connection = new SqlConnection(LocalDb))
            {
                connection.Open();

                try
                {
                    Execute(connection, "IF DB_ID(@path) IS NOT NULL BEGIN DECLARE @drop NVARCHAR(400) = N'DROP DATABASE ' + QUOTENAME(@path); EXEC(@drop); END", mdf);
                }
                catch (SqlException)
                {
                }

                Execute(connection, "CREATE DATABASE [" + name + "] ON (NAME = N'PunkStocksDB', FILENAME = N'" + mdf.Replace("'", "''") + "') " + "LOG ON (NAME = N'PunkStocksDB_log', FILENAME = N'" + ldf.Replace("'", "''") + "')", null);
                Execute(connection, "USE [" + name + "];" + Schema, null);
                Execute(connection, "USE master; ALTER DATABASE [" + name + "] SET SINGLE_USER WITH ROLLBACK IMMEDIATE; EXEC sp_detach_db N'" + name + "';", null);
            }
        }

        private static void Execute(SqlConnection connection, string sql, string path)
        {
            using (var command = new SqlCommand(sql, connection))
            {
                if (path != null)
                    command.Parameters.AddWithValue("@path", path);
                command.ExecuteNonQuery();
            }
        }

        private static void AddAccounts()
        {
            using (var db = new PunkStocksDBEntities())
            {
                if (db.Users.Any())
                    return;

                db.Users.Add(NewUser("admin", true));
                db.Users.Add(NewUser("demo", false));
                db.SaveChanges();
            }
        }

        private static User NewUser(string username, bool isAdmin)
        {
            return new User
            {
                Username = username,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("1234", 12),
                CashBalance = 10000m,
                StartingCash = 10000m,
                IsAdmin = isAdmin,
                CreatedAt = DateTime.Now
            };
        }
    }
}
