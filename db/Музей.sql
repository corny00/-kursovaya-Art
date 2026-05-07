Create database Museum
use Museum


Create table [TicketsTypes] (
	[IDType] Integer Identity NOT NULL,
	[Name] Nvarchar(30) NOT NULL,
Primary Key  ([IDType])
) 
go

Create table [Employees] (
	[IDEmployee] Integer Identity NOT NULL,
	[IdPost] Integer NOT NULL,
	[Name] Nvarchar(50) NOT NULL,
	[FirstName] Nvarchar(50) NOT NULL,
	[ContactData] Nvarchar(50) NOT NULL,
Primary Key  ([IDEmployee])
) 
go

Create table [Tickets] (
	[IdTicket] Integer Identity NOT NULL,
	[IDType] Integer NOT NULL,
	[IdVisitors] Integer NOT NULL,
	[IdExhibition] Integer NOT NULL,
	[IDEmployee] Integer NOT NULL,
	[IdCosts] Integer NOT NULL,
	[VisitDates] Datetime NOT NULL,
Primary Key  ([IdTicket])
) 
go

Create table [ExhibitsOnExhibitions] (
	[IdExhibitOnExhibition] Integer Identity NOT NULL,
	[IdExhibit] Integer NOT NULL,
	[IdExhibition] Integer NOT NULL,
Primary Key  ([IdExhibitOnExhibition])
) 
go

Create table [Authors] (
	[IdAuthor] Integer Identity NOT NULL,
	[FullName] Nvarchar(60) NOT NULL,
	[Birthbay] Datetime NULL,
	[DateOfDeath] Datetime NULL,
	[Biography] Nvarchar(300) NULL,
Primary Key  ([IdAuthor])
) 
go

Create table [Posts] (
	[IdPost] Integer Identity NOT NULL,
	[Name] Nvarchar(20) NOT NULL,
Primary Key  ([IdPost])
) 
go

Create table [Vsitors] (
	[IdVisitors] Integer Identity NOT NULL,
	[Name] Nvarchar(50) NOT NULL,
	[FirstName] Nvarchar(50) NOT NULL,
	[Email] Nvarchar(50) NOT NULL,
	[Phone] Nvarchar(20) NOT NULL,
Primary Key  ([IdVisitors])
) 
go

Create table [Exhibitions] (
	[IdExhibition] Integer Identity NOT NULL,
	[IdStatus] Integer NOT NULL,
	[Name] Nvarchar(100) NOT NULL,
	[DateStart] Datetime NOT NULL,
	[DateEnd] Datetime NOT NULL,
	[Description] Nvarchar(200) NULL,
	[IdHall] Integer NOT NULL,
Primary Key  ([IdExhibition])
) 
go

Create table [Exhibits] (
	[IdExhibit] Integer Identity NOT NULL,
	[IdStatus] Integer NOT NULL,
	[Name] Nvarchar(50) NOT NULL,
	[Number] Integer NOT NULL UNIQUE,
	[Type] Nvarchar(40) NOT NULL,
	[DateCreation] Datetime NULL,
	[Description] Nvarchar(200) NULL,
	[Status] Nvarchar(50) NOT NULL,
	[AccessDate] Char(10) NOT NULL,
	[IdAuthor] Integer NOT NULL,
Primary Key  ([IdExhibit])
) 
go

Create table [Costs] (
	[IdCosts] Integer Identity NOT NULL,
	[TicketCost] Decimal(7,2) NOT NULL,
	[Quantity] Integer NOT NULL,
	[Currency] Nvarchar(30) NOT NULL,
	[CurrencySymbol] Char(2) NOT NULL,
Primary Key  ([IdCosts])
) 
go

Create table [ExhibitionsStatuses] (
	[IdStatus] Integer Identity NOT NULL,
	[StatusName] Nvarchar(30) NOT NULL,
Primary Key  ([IdStatus])
) 
go

Create table [ExhibitsStatuses] (
	[IdStatus] Integer Identity NOT NULL,
	[StatusName] Nvarchar(30) NOT NULL,
Primary Key  ([IdStatus])
) 
go

Create table [Halls] (
	[IdHall] Integer Identity NOT NULL,
	[Name] Nvarchar(50) NOT NULL,
	[HallNumber] Integer NOT NULL,
	[Floor] Nvarchar(10) NOT NULL,
	[Description] Nvarchar(200) NULL,
Primary Key  ([IdHall])
) 
go


Alter table [Tickets] add  foreign key([IDType]) references [TicketsTypes] ([IDType]) 
go
Alter table [Tickets] add  foreign key([IDEmployee]) references [Employees] ([IDEmployee]) 
go
Alter table [Exhibits] add  foreign key([IdAuthor]) references [Authors] ([IdAuthor]) 
go
Alter table [Employees] add  foreign key([IdPost]) references [Posts] ([IdPost]) 
go
Alter table [Tickets] add  foreign key([IdVisitors]) references [Vsitors] ([IdVisitors]) 
go
Alter table [Tickets] add  foreign key([IdExhibition]) references [Exhibitions] ([IdExhibition]) 
go
Alter table [ExhibitsOnExhibitions] add  foreign key([IdExhibition]) references [Exhibitions] ([IdExhibition]) 
go
Alter table [ExhibitsOnExhibitions] add  foreign key([IdExhibit]) references [Exhibits] ([IdExhibit]) 
go
Alter table [Tickets] add  foreign key([IdCosts]) references [Costs] ([IdCosts]) 
go
Alter table [Exhibitions] add  foreign key([IdStatus]) references [ExhibitionsStatuses] ([IdStatus]) 
go
Alter table [Exhibits] add  foreign key([IdStatus]) references [ExhibitsStatuses] ([IdStatus]) 
go
Alter table [Exhibitions] add  foreign key([IdHall]) references [Halls] ([IdHall]) 
go


Set quoted_identifier on
go

Set quoted_identifier off
go



