USE [master]
GO

/****** Object:  Database [GameShopDb]    Script Date: 11/14/2026 2:31:21 PM ******/
CREATE DATABASE [GameShopDb]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'GameShopDb', FILENAME = N'/var/opt/mssql/data/GameShopDb.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'GameShopDb_log', FILENAME = N'/var/opt/mssql/data/GameShopDb_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO

IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [GameShopDb].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO

ALTER DATABASE [GameShopDb] SET ANSI_NULL_DEFAULT OFF 
GO

ALTER DATABASE [GameShopDb] SET ANSI_NULLS OFF 
GO

ALTER DATABASE [GameShopDb] SET ANSI_PADDING OFF 
GO

ALTER DATABASE [GameShopDb] SET ANSI_WARNINGS OFF 
GO

ALTER DATABASE [GameShopDb] SET ARITHABORT OFF 
GO

ALTER DATABASE [GameShopDb] SET AUTO_CLOSE OFF 
GO

ALTER DATABASE [GameShopDb] SET AUTO_SHRINK OFF 
GO

ALTER DATABASE [GameShopDb] SET AUTO_UPDATE_STATISTICS ON 
GO

ALTER DATABASE [GameShopDb] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO

ALTER DATABASE [GameShopDb] SET CURSOR_DEFAULT  GLOBAL 
GO

ALTER DATABASE [GameShopDb] SET CONCAT_NULL_YIELDS_NULL OFF 
GO

ALTER DATABASE [GameShopDb] SET NUMERIC_ROUNDABORT OFF 
GO

ALTER DATABASE [GameShopDb] SET QUOTED_IDENTIFIER OFF 
GO

ALTER DATABASE [GameShopDb] SET RECURSIVE_TRIGGERS OFF 
GO

ALTER DATABASE [GameShopDb] SET  DISABLE_BROKER 
GO

ALTER DATABASE [GameShopDb] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO

ALTER DATABASE [GameShopDb] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO

ALTER DATABASE [GameShopDb] SET TRUSTWORTHY OFF 
GO

ALTER DATABASE [GameShopDb] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO

ALTER DATABASE [GameShopDb] SET PARAMETERIZATION SIMPLE 
GO

ALTER DATABASE [GameShopDb] SET READ_COMMITTED_SNAPSHOT OFF 
GO

ALTER DATABASE [GameShopDb] SET HONOR_BROKER_PRIORITY OFF 
GO

ALTER DATABASE [GameShopDb] SET RECOVERY FULL 
GO

ALTER DATABASE [GameShopDb] SET  MULTI_USER 
GO

ALTER DATABASE [GameShopDb] SET PAGE_VERIFY CHECKSUM  
GO

ALTER DATABASE [GameShopDb] SET DB_CHAINING OFF 
GO

ALTER DATABASE [GameShopDb] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO

ALTER DATABASE [GameShopDb] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO

ALTER DATABASE [GameShopDb] SET DELAYED_DURABILITY = DISABLED 
GO

ALTER DATABASE [GameShopDb] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO

ALTER DATABASE [GameShopDb] SET QUERY_STORE = ON
GO

ALTER DATABASE [GameShopDb] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO

ALTER DATABASE [GameShopDb] SET  READ_WRITE 
GO

USE [GameShopDb]
GO

CREATE TABLE [dbo].[ConsoleCategories] (
    [Id]         INT             IDENTITY (1, 1) NOT NULL,
    [Name]       NVARCHAR (50)   NOT NULL,
    [HourlyRate] DECIMAL (18, 2) NOT NULL,
    [IsDeleted]  BIT             NOT NULL,
    CONSTRAINT [PK__ConsoleC__3214EC07D0D3906E] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

CREATE TABLE [dbo].[GameConsoles] (
    [Id]            INT           IDENTITY (1, 1) NOT NULL,
    [ConsoleNumber] NVARCHAR (20) NOT NULL,
    [CategoryId]    INT           NOT NULL,
    [CurrentStatus] NVARCHAR (20) NOT NULL CONSTRAINT [DF_GameConsoles_CurrentStatus] DEFAULT ('Available'),
    [IsDeleted]     BIT           NOT NULL,
    CONSTRAINT [PK__GameCons__3214EC07F3110803] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [UQ__GameCons__749C9D56C737B748] UNIQUE NONCLUSTERED ([ConsoleNumber] ASC),
    CONSTRAINT [FK_GameConsoles_ConsoleCategories] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[ConsoleCategories] ([Id])
);
GO

CREATE TABLE [dbo].[Games] (
    [Id]             INT            IDENTITY (1, 1) NOT NULL,
    [Title]          NVARCHAR (150) NOT NULL,
    [CategoryId]     INT            NULL,
    [TotalStock]     INT            NOT NULL,
    [AvailableStock] INT            NOT NULL,
    [IsDeleted]      BIT            NOT NULL,
    CONSTRAINT [PK__Games__3214EC071F6EF7E9] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Games_ConsoleCategories] FOREIGN KEY ([CategoryId]) REFERENCES [dbo].[ConsoleCategories] ([Id])
);
GO

CREATE TABLE [dbo].[Customers] (
    [Id]                  INT            IDENTITY (1, 1) NOT NULL,
    [CustomerName]        NVARCHAR (60)  NULL,
    [CustomerPhoneNumber] VARCHAR (30)   NULL,
    [CustomerEmail]       VARCHAR (120)  NULL,
    [IsDeleted]           BIT            NOT NULL CONSTRAINT [DF_Customers_IsDeleted] DEFAULT (0),
    CONSTRAINT [PK_Customers] PRIMARY KEY CLUSTERED ([Id] ASC)
);
GO

CREATE TABLE [dbo].[Bookings] (
    [Id]            INT             IDENTITY (1, 1) NOT NULL,
    [ConsoleId]     INT             NOT NULL,
    [CustomerId]    INT             NOT NULL,
    [StartTime]     DATETIME2       NOT NULL,
    [EndTime]       DATETIME2       NOT NULL,
    [TotalHours]    DECIMAL (4, 2)  NOT NULL,
    [TotalAmount]   DECIMAL (18, 2) NOT NULL,
    [DepositAmount] DECIMAL (18, 2) NOT NULL,
    [BookingStatus] NVARCHAR (20)   NOT NULL,
    [CreatedAt]     DATETIME2       NOT NULL CONSTRAINT [DF_Bookings_CreatedAt] DEFAULT (SYSDATETIME()),
    [UpdatedAt]     DATETIME2       NOT NULL CONSTRAINT [DF_Bookings_UpdatedAt] DEFAULT (SYSDATETIME()),
    [IsDeleted]     BIT             NOT NULL,
    CONSTRAINT [PK__Bookings__3214EC07029DEA9A] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_Bookings_GameConsoles] FOREIGN KEY ([ConsoleId]) REFERENCES [dbo].[GameConsoles] ([Id]),
    CONSTRAINT [FK_Bookings_Customers] FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers] ([Id])
);
GO

CREATE TABLE [dbo].[GameSessions] (
    [Id]          INT             IDENTITY (1, 1) NOT NULL,
    [BookingId]   INT             NULL,
    [CustomerId]  INT             NOT NULL,
    [ConsoleId]   INT             NOT NULL,
    [GameId]      INT             NULL,
    [StartTime]   DATETIME2       NOT NULL,
    [EndTime]     DATETIME2       NOT NULL,
    [TotalHours]  DECIMAL (4, 2)  NOT NULL,
    [TotalAmount] DECIMAL (18, 2) NOT NULL,
    [PaidAmount]  DECIMAL (18, 2) NOT NULL,
    [CreatedAt]   DATETIME2       NOT NULL CONSTRAINT [DF_GameSessions_CreatedAt] DEFAULT (SYSDATETIME()),
    [UpdatedAt]   DATETIME2       NOT NULL CONSTRAINT [DF_GameSessions_UpdatedAt] DEFAULT (SYSDATETIME()),
    [IsActive]    BIT             NOT NULL CONSTRAINT [DF_GameSessions_IsActive] DEFAULT (1),
    [IsDeleted]   BIT             NOT NULL,
    CONSTRAINT [PK__GameSess__3214EC07F082BB3C] PRIMARY KEY CLUSTERED ([Id] ASC),
    CONSTRAINT [FK_GameSessions_Bookings] FOREIGN KEY ([BookingId]) REFERENCES [dbo].[Bookings] ([Id]),
    CONSTRAINT [FK_GameSessions_Customers] FOREIGN KEY ([CustomerId]) REFERENCES [dbo].[Customers] ([Id]),
    CONSTRAINT [FK_GameSessions_GameConsoles] FOREIGN KEY ([ConsoleId]) REFERENCES [dbo].[GameConsoles] ([Id]),
    CONSTRAINT [FK_GameSessions_Games] FOREIGN KEY ([GameId]) REFERENCES [dbo].[Games] ([Id])
);
GO

