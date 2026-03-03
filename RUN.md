# How to Run SPAM4.net

This guide provides step-by-step instructions for setting up and running the SPAM4.net accounting software on your machine.

## Table of Contents
- [Prerequisites](#prerequisites)
- [Database Setup](#database-setup)
- [Project Configuration](#project-configuration)
- [Building the Project](#building-the-project)
- [Running the Application](#running-the-application)
- [Troubleshooting](#troubleshooting)
- [First Time Setup](#first-time-setup)

---

## Prerequisites

Before you can run this project, ensure you have the following installed on your machine:

### Required Software

1. **.NET Framework 3.5**
   - Download: [Microsoft .NET Framework 3.5](https://dotnet.microsoft.com/download/dotnet-framework/third-party)
   - Windows 7/8/10/11: Available through Windows Features
   - Enable via: Control Panel → Programs → Turn Windows features on or off → .NET Framework 3.5

2. **Visual Studio 2008 or later** (for development)
   - Visual Studio 2008, 2010, 2012, 2013, 2015, 2017, 2019, or 2022
   - Must include .NET Framework 3.5 development tools
   - Community Edition (free) is sufficient

3. **SQL Server 2005 or later**
   - Options:
     - **SQL Server Express** (free, recommended for development)
       - Download: [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-editions-express)
     - **Full SQL Server** (for production)
     - **Developer Edition** (free, full features)
   - Minimum version: SQL Server 2005

4. **SQL Server Management Studio (SSMS)** (optional but recommended)
   - For managing database and running scripts
   - Download: [SSMS Download](https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms)

### System Requirements

- **OS**: Windows XP, Vista, 7, 8, 10, or 11
- **RAM**: 2GB minimum (4GB recommended)
- **Disk Space**: 500MB for application + additional space for database
- **Processor**: 1GHz or faster

---

## Database Setup

### Step 1: Install SQL Server

If you don't have SQL Server installed:

1. **Download SQL Server Express** (recommended)
   ```bash
   # Download from: https://www.microsoft.com/en-us/sql-server/sql-server-editions-express
   # Choose "SQL Server 2022 Express" or latest version
   ```

2. **Run the installer**
   - Accept license terms
   - Choose "Basic" installation type
   - Note the instance name (default: `SQLEXPRESS`)
   - Set authentication mode (Windows Authentication recommended)
   - Complete installation

3. **Verify installation**
   - Open SQL Server Configuration Manager
   - Ensure SQL Server services are running

### Step 2: Create the Database

1. **Open SQL Server Management Studio (SSMS)**

2. **Connect to your SQL Server instance**
   ```
   Server Name: .\SQLEXPRESS (or your instance name)
   Authentication: Windows Authentication
   ```

3. **Create a new database**
   ```sql
   -- Right-click on "Databases" → New Database
   -- Database Name: FA
   -- Click OK
   ```

   Or run this SQL query:
   ```sql
   CREATE DATABASE FA;
   GO
   ```

### Step 3: Run Database Scripts

1. **Navigate to the SQLScript folder**
   ```
   C:\Users\amith\OneDrive\Desktop\Projects\Accounting software clone\SPAM4.net\SQLScript\
   ```

2. **Open and execute SQL scripts** in order:
   - Create the tables:
     ```sql
     -- Create FAGroup table
     CREATE TABLE FAGroup (
         A_CODE VARCHAR(10) PRIMARY KEY,
         A_DESC VARCHAR(100),
         A_TYPE VARCHAR(10),
         A_CURRB DECIMAL(18, 2)
     );

     -- Create FASubGroup table
     CREATE TABLE FASubGroup (
         S_CODE VARCHAR(10) PRIMARY KEY,
         S_DESC VARCHAR(100),
         S_TYPE VARCHAR(10)
     );

     -- Create JournalMaster table
     CREATE TABLE JournalMaster (
         J_ID VARCHAR(20) PRIMARY KEY,
         J_TYPE VARCHAR(10),
         J_DATE DATETIME,
         J_STATUS INT,
         J_NARR VARCHAR(500)
     );

     -- Create JournalDetail table
     CREATE TABLE JournalDetail (
         J_ID VARCHAR(20),
         J_CODE VARCHAR(10),
         J_DRCR VARCHAR(5),
         J_AMOUNT DECIMAL(18, 2),
         PRIMARY KEY (J_ID, J_CODE),
         FOREIGN KEY (J_ID) REFERENCES JournalMaster(J_ID),
         FOREIGN KEY (J_CODE) REFERENCES FASubGroup(S_CODE)
     );
     ```

3. **Create stored procedures** (if provided in SQLScript folder):
   ```sql
   -- Example stored procedures
   CREATE PROCEDURE spCreateFAGroup
         @A_CODE VARCHAR(10),
         @A_DESC VARCHAR(100),
         @A_TYPE VARCHAR(10),
         @A_CURRB DECIMAL(18, 2)
   AS
   BEGIN
       INSERT INTO FAGroup (A_CODE, A_DESC, A_TYPE, A_CURRB)
       VALUES (@A_CODE, @A_DESC, @A_TYPE, @A_CURRB);
   END;
   GO

   CREATE PROCEDURE spGetFAGroup
         @A_CODE VARCHAR(10)
   AS
   BEGIN
       SELECT * FROM FAGroup WHERE A_CODE = @A_CODE;
   END;
   GO

   CREATE PROCEDURE spDeleteFAGroup
         @A_CODE VARCHAR(10)
   AS
   BEGIN
       DELETE FROM FAGroup WHERE A_CODE = @A_CODE;
   END;
   GO

   CREATE PROCEDURE spUpdateFAGroup
         @A_CODE VARCHAR(10),
         @A_DESC VARCHAR(100),
         @A_TYPE VARCHAR(10),
         @A_CURRB DECIMAL(18, 2)
   AS
   BEGIN
       UPDATE FAGroup
       SET A_DESC = @A_DESC,
           A_TYPE = @A_TYPE,
           A_CURRB = @A_CURRB
       WHERE A_CODE = @A_CODE;
   END;
   GO

   CREATE PROCEDURE spListFAGroup
   AS
   BEGIN
       SELECT * FROM FAGroup;
   END;
   GO

   CREATE PROCEDURE spGetJMaster
         @J_ID VARCHAR(20)
   AS
   BEGIN
       SELECT * FROM JournalMaster WHERE J_ID = @J_ID;
   END;
   GO
   ```

4. **Verify database setup**
   ```sql
   -- Check if tables exist
   SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_CATALOG = 'FA';

   -- Check if stored procedures exist
   SELECT ROUTINE_NAME FROM INFORMATION_SCHEMA.ROUTINES WHERE ROUTINE_SCHEMA = 'dbo';
   ```

---

## Project Configuration

### Step 1: Update Connection Strings

The project currently uses localhost SQL Server. If you need different settings:

#### Option A: Using Local SQL Server Express (Default)

No changes needed! The project is configured for:
```
Data Source=.\SQLEXPRESS;Initial Catalog=FA;Integrated Security=True
```

#### Option B: Using Named SQL Server Instance

If your SQL Server has a different instance name:

1. **Edit Config/DbConfig.cs** (C:\Users\amith\OneDrive\Desktop\Projects\Accounting software clone\SPAM4.net\Config\DbConfig.cs)
   ```csharp
   // Line 16 - Update connection string
   string con_str = @"Data Source=YOUR_SERVER_NAME\INSTANCE_NAME;Initial Catalog=FA;Integrated Security=True";
   ```

2. **Edit SAP/app.config** (C:\Users\amith\OneDrive\Desktop\Projects\Accounting software clone\SPAM4.net\SAP\app.config)
   ```xml
   <!-- Line 6 - Update connection string -->
   <add name="SAP.Properties.Settings.FAConnectionString"
        connectionString="Data Source=YOUR_SERVER_NAME\INSTANCE_NAME;Initial Catalog=FA;Integrated Security=True"
        providerName="System.Data.SqlClient" />
   ```

#### Option C: Using SQL Authentication

If you're using SQL Server authentication (username/password):

```csharp
// In Config/DbConfig.cs
string con_str = @"Data Source=YOUR_SERVER;Initial Catalog=FA;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;";
```

```xml
<!-- In SAP/app.config -->
<add name="SAP.Properties.Settings.FAConnectionString"
     connectionString="Data Source=YOUR_SERVER;Initial Catalog=FA;User Id=YOUR_USERNAME;Password=YOUR_PASSWORD;"
     providerName="System.Data.SqlClient" />
```

#### Option D: Using Remote SQL Server

If your database is on a different machine:

```csharp
// In Config/DbConfig.cs
string con_str = @"Data Source=REMOTE_SERVER_IP\INSTANCE_NAME;Initial Catalog=FA;Integrated Security=True";
```

### Step 2: Verify SQL Server is Running

1. **Open SQL Server Configuration Manager**
2. **Check SQL Server Services**
   - Ensure "SQL Server (SQLEXPRESS)" or your instance is running
   - Start service if stopped

3. **Enable TCP/IP** (if needed)
   - SQL Server Configuration Manager → SQL Server Network Configuration
   - Protocols for SQLEXPRESS → Enable TCP/IP
   - Restart SQL Server service

---

## Building the Project

### Method 1: Using Visual Studio (Recommended)

1. **Open the solution**
   - Launch Visual Studio
   - File → Open → Project/Solution
   - Navigate to: `SAP.sln`

2. **Select build configuration**
   - Debug: For development and testing
   - Release: For production deployment

3. **Build the solution**
   - Press `F6` or click Build → Build Solution
   - Check Output window for build status

4. **Verify build**
   - Look for "Build succeeded" message
   - Check for any errors in Error List

### Method 2: Using MSBuild (Command Line)

1. **Open Developer Command Prompt**
   - Start → Visual Studio → Developer Command Prompt

2. **Navigate to project directory**
   ```bash
   cd "C:\Users\amith\OneDrive\Desktop\Projects\Accounting software clone\SPAM4.net"
   ```

3. **Build the solution**
   ```bash
   # Debug build
   msbuild SAP.sln /p:Configuration=Debug

   # Release build
   msbuild SAP.sln /p:Configuration=Release
   ```

### Method 3: Using .NET Framework SDK

```bash
# Build each project individually
cd BizLayer
csc /target:library /reference:System.dll /reference:System.Data.dll *.cs
```

---

## Running the Application

### Method 1: From Visual Studio

1. **Set startup project**
   - Solution Explorer → Right-click "SAP" → Set as StartUp Project

2. **Run the application**
   - Press `F5` or click Debug → Start Debugging
   - Or press `Ctrl+F5` to run without debugging

### Method 2: From Compiled Executable

1. **Locate the compiled executable**
   ```
   Debug build:
   SAP\bin\Debug\SAP.exe

   Release build:
   SAP\bin\Release\SAP.exe
   ```

2. **Run the executable**
   - Double-click `SAP.exe`
   - Or run from command line:
     ```bash
   cd "C:\Users\amith\OneDrive\Desktop\Projects\Accounting software clone\SPAM4.net\SAP\bin\Debug"
   SAP.exe
   ```

### Method 3: Create Desktop Shortcut

1. **Right-click on `SAP.exe`**
2. **Create shortcut**
3. **Rename to "SPAM4.net"**
4. **Move to Desktop**

---

## First Time Setup

### Initial Configuration

1. **Launch the application**
   - Main window should appear

2. **Configure Chart of Accounts**
   - Click "Account Type" → Manage account types
   - Click "Chart of Accounts" → Create account groups and sub-groups

3. **Test Database Connection**
   - Try creating a test account group
   - If successful, database connection is working

### Sample Data (Optional)

```sql
-- Insert sample account types
INSERT INTO FAGroup (A_CODE, A_DESC, A_TYPE, A_CURRB) VALUES ('1000', 'Assets', '10', 0);
INSERT INTO FAGroup (A_CODE, A_DESC, A_TYPE, A_CURRB) VALUES ('2000', 'Liabilities', '30', 0);
INSERT INTO FAGroup (A_CODE, A_DESC, A_TYPE, A_CURRB) VALUES ('3000', 'Revenue', '50', 0);
INSERT INTO FAGroup (A_CODE, A_DESC, A_TYPE, A_CURRB) VALUES ('4000', 'Expenses', '80', 0);

-- Insert sample sub-groups
INSERT INTO FASubGroup (S_CODE, S_DESC, S_TYPE) VALUES ('1001', 'Cash', '10');
INSERT INTO FASubGroup (S_CODE, S_DESC, S_TYPE) VALUES ('1002', 'Bank', '10');
INSERT INTO FASubGroup (S_CODE, S_DESC, S_TYPE) VALUES ('2001', 'Accounts Payable', '30');
INSERT INTO FASubGroup (S_CODE, S_DESC, S_TYPE) VALUES ('3001', 'Sales Revenue', '50');
INSERT INTO FASubGroup (S_CODE, S_DESC, S_TYPE) VALUES ('4001', 'Rent Expense', '80');
```

---

## Troubleshooting

### Common Issues and Solutions

#### Issue 1: "Cannot connect to SQL Server"

**Symptoms**:
- Application fails to start
- Error: "A network-related or instance-specific error occurred"

**Solutions**:

1. **Check SQL Server is running**
   ```bash
   # Command prompt
   sc query MSSQL$SQLEXPRESS
   ```

2. **Verify connection string**
   - Ensure instance name matches: `.\SQLEXPRESS`
   - Check server name if using named instance

3. **Enable SQL Server authentication**
   - SSMS → Server Properties → Security → SQL Server and Windows Authentication mode
   - Restart SQL Server

4. **Check firewall**
   - Allow SQL Server through Windows Firewall
   - Port: 1433 (default SQL Server port)

5. **Enable TCP/IP**
   - SQL Server Configuration Manager → Protocols for SQLEXPRESS
   - Enable TCP/IP
   - Restart SQL Server service

#### Issue 2: "Database 'FA' does not exist"

**Symptoms**:
- Application starts but can't perform operations
- Error: "Invalid object name 'FA...'"

**Solutions**:

1. **Create the database**
   ```sql
   CREATE DATABASE FA;
   GO
   ```

2. **Run all SQL scripts** from SQLScript folder

3. **Verify database exists**
   ```sql
   USE master;
   SELECT name FROM sys.databases WHERE name = 'FA';
   ```

#### Issue 3: ".NET Framework 3.5 not installed"

**Symptoms**:
- Application won't launch
- Error: "To run this application, you must install .NET Framework 3.5"

**Solutions**:

1. **Enable .NET Framework 3.5** (Windows 7/8/10/11)
   ```bash
   # Command Prompt (Administrator)
   dism /online /enable-feature /featurename:NetFX3 /All /Source:D:\sources\sxs /LimitAccess
   ```

2. **Download and install .NET Framework 3.5**
   - Visit: https://dotnet.microsoft.com/download/dotnet-framework/third-party
   - Download and run the installer

3. **Verify installation**
   ```bash
   # Command Prompt
   reg query "HKLM\SOFTWARE\Microsoft\NET Framework Setup\NDP\v3.5"
   ```

#### Issue 4: "Stored procedure not found"

**Symptoms**:
- Error: "Could not find stored procedure 'sp...'"

**Solutions**:

1. **Run stored procedure creation scripts** from SQLScript folder

2. **Verify stored procedures exist**
   ```sql
   SELECT ROUTINE_NAME FROM INFORMATION_SCHEMA.ROUTINES
   WHERE ROUTINE_SCHEMA = 'dbo' AND ROUTINE_TYPE = 'PROCEDURE';
   ```

3. **Check for typos** in stored procedure names in code

#### Issue 5: "Access denied" or "Permission denied"

**Symptoms**:
- Error: "Cannot open database 'FA' requested by the login"
- Error: "Execute permission denied"

**Solutions**:

1. **Grant database permissions**
   ```sql
   -- In SSMS
   -- Right-click database FA → Properties → Permissions
   -- Add your Windows user
   -- Grant: SELECT, INSERT, UPDATE, DELETE, EXECUTE
   ```

2. **Run Visual Studio as Administrator**
   - Right-click Visual Studio → Run as administrator

3. **Use SQL Server authentication** with appropriate permissions

#### Issue 6: Build Errors

**Symptoms**:
- Visual Studio shows compilation errors
- Missing references

**Solutions**:

1. **Restore missing packages**
   - Right-click solution → Restore NuGet Packages
   - (if using NuGet)

2. **Check project references**
   - Right-click project → Properties → References
   - Ensure all references are present

3. **Clean and rebuild**
   - Build → Clean Solution
   - Build → Rebuild Solution

#### Issue 7: Application crashes on startup

**Symptoms**:
- Application opens but immediately closes
- Unhandled exception

**Solutions**:

1. **Enable detailed error logging**
   - Check Debug output in Visual Studio
   - Add try-catch blocks around initialization

2. **Check database connection**
   - Verify connection string is correct
   - Test connection with SSMS

3. **Verify all dependencies**
   - Ensure all referenced DLLs are present
   - Check for missing runtime dependencies

### Getting Help

If you encounter issues not covered here:

1. **Check the README.md** for architecture and known issues
2. **Review error messages** carefully
3. **Enable debug logging** if possible
4. **Verify all prerequisites** are installed correctly
5. **Test database connection** independently using SSMS

---

## Quick Reference

### Connection String Format

```
Windows Authentication (Local):
Data Source=.\SQLEXPRESS;Initial Catalog=FA;Integrated Security=True

Windows Authentication (Remote):
Data Source=SERVER_NAME\INSTANCE;Initial Catalog=FA;Integrated Security=True

SQL Authentication:
Data Source=SERVER_NAME\INSTANCE;Initial Catalog=FA;User Id=username;Password=password;

LocalDB:
Data Source=(LocalDB)\v11.0;Initial Catalog=FA;Integrated Security=True
```

### File Locations

- **Solution File**: `SAP.sln`
- **Main Executable**: `SAP\bin\Debug\SAP.exe` or `SAP\bin\Release\SAP.exe`
- **Database Config**: `Config\DbConfig.cs`
- **Connection String Config**: `SAP/app.config`
- **SQL Scripts**: `SQLScript\`

### Key Commands

```bash
# Build
msbuild SAP.sln /p:Configuration=Debug

# Run
cd SAP\bin\Debug
SAP.exe

# Test database connection
sqlcmd -S .\SQLEXPRESS -d FA -E -Q "SELECT @@VERSION"
```

---

## Next Steps

After successfully running the application:

1. **Explore the features** through the main menu
2. **Create sample data** for testing
3. **Generate reports** to verify functionality
4. **Customize configuration** for your needs
5. **Review README.md** for architecture details

---

## System Requirements Summary

| Component | Minimum | Recommended |
|-----------|----------|-------------|
| Operating System | Windows XP | Windows 10/11 |
| .NET Framework | 3.5 | 3.5 SP1 |
| SQL Server | 2005 Express | 2019/2022 Express |
| RAM | 2 GB | 4 GB |
| Disk Space | 500 MB | 1 GB |
| Processor | 1 GHz | 2 GHz+ |

---

## Support and Resources

- **Documentation**: See `README.md` for detailed project information
- **Database Scripts**: Located in `SQLScript\` folder
- **Microsoft Documentation**: [.NET Framework 3.5](https://docs.microsoft.com/en-us/dotnet/framework/)
- **SQL Server Help**: [SQL Server Documentation](https://docs.microsoft.com/en-us/sql/)

---

**Last Updated**: March 3, 2026
**Version**: 1.0
