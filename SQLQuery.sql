use booking_database_01;

--Tabla Usuario
create table [User](
 UserId int primary key identity,
 FirstName varchar(50) not null,
 LastName varchar(50) not null,
 UserName varchar(50) not null,
 Password varchar(10) not null
);


--Tabla cliente
create table [Customer](
  CustomerId int primary key identity,
  FullName varchar(50) not null,
  DocumentNumber varchar(8) not null
);

-- Tabla reserva
create table [Booking](
  BookingId int primary key identity,
  RegisterDate datetime not null,
  Code varchar(50) not null,
  Type varchar(10) not null,
  UserId int not null,
  CustomerId int not null,
  foreign key (UserId) references [User](UserId),
  foreign key (CustomerId) references [Customer](CustomerId)
);




