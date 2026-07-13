CREATE DATABASE Taxi_System ;
GO
USE Taxi_System; 
GO
------------------------------------------------------------------------------------------------------
CREATE TABLE Driver(
driver_id int identity (1,1),
first_name varchar(30) not null ,
last_name varchar(30)not null,
phone_number varchar(11) unique not null,
age int not null,
certificate_number varchar(10)unique not null,
experience int not null,
nationalcode varchar(10) unique not null,
register_date datetime not null 
				default getdate() ,
end_of_cooperation_date datetime,
constraint pk_driver primary key(driver_id),
constraint age_checker
				check( age > 18 ),
constraint experince_checker
				check(experience > 0)
);
drop table Driver
go
------------------------------------------------------------------------------------------------------
CREATE TABLE Passenger(
passenger_id int identity(1,1),
first_name varchar(30) not null ,
last_name varchar(30)not null,
phone_number varchar(11) unique not null,
register_date datetime not null 
		default getdate(),
wallet_balance decimal(18,0),

constraint pk_passenger primary key(passenger_id),
constraint wallet_checker
			check(wallet_balance >= 0)
); 

drop table Passenger

-----------------------------------------------------------------------------------------------------
CREATE TABLE Car(
car_id int identity(1,1),
model varchar(30) not null ,
licenseplate_number varchar(8) unique not null,
driver_id int unique not null,
current_status varchar(20),
car_color varchar(20),

constraint pk_car primary key(car_id),
constraint fk_car_driver foreign key(driver_id) references Driver(driver_id) ,
constraint current_status_options
			check (current_status in ('busy' , 'free','under repaire'))
);

drop table Car;
-------------------------------------------------------------------------------------------------------
CREATE TABLE Trip(
trip_id int identity(1,1),
driver_id int not null,
car_id int not null,
passenger_id int not null,
origin varchar(50) not null ,
destination varchar(50) not null ,
distance decimal(5,3) not null ,
cost money not null ,
start_time datetime not null
	default getdate(),
end_time datetime,
trip_status varchar(20) not null,
 
constraint pk_trip primary key(trip_id),
constraint fk_trip_driver foreign key(driver_id) references Driver(driver_id),
constraint fk_trip_car foreign key(car_id) references Car(car_id),
constraint fk_trip_passenger foreign key(passenger_id) references Passenger(passenger_id),
constraint trip_status_checker
			check (trip_status in ('WaitingForDriver','InProgress','Completed','Cancelled')),
constraint distance_checker
				check(distance > 0),
constraint cost_checker
				check(cost > 0)

);

drop table Trip;

----------------------------------------------------------------------------------------------------
go
CREATE PROCEDURE Driver_Register
	
	@first_name varchar(30)  ,
	@last_name varchar(30),
	@phone_number varchar(11),
	@age int ,
	@certificate_number varchar(10),
	@experience int,
	@nationalcode varchar(10) 
	
AS

BEGIN

INSERT INTO Driver
(
	first_name,
	last_name,
	phone_number,
	age,
	certificate_number,
	experience,
	nationalcode
)
VALUES
(
	@first_name,
	@last_name ,
	@phone_number ,
	@age  ,
	@certificate_number ,
	@experience ,
	@nationalcode  
)
END;
go

drop PROCEDURE Driver_Register;
----------------------------------------------------------------------------------------------------
go
CREATE PROCEDURE Passenger_Register
	
	@first_name varchar(30)  ,
	@last_name varchar(30) ,
	@phone_number varchar(11) ,
	@wallet_balance decimal(18,0)

AS 
BEGIN
INSERT INTO Passenger
(
	first_name,
	last_name,
	phone_number,
	wallet_balance 
)
VALUES
(
	@first_name,
	@last_name,
	@phone_number,
	@wallet_balance 
)
END;
go
----------------------------------------------------------------------------------------------------
CREATE PROCEDURE Car_Register

	@model varchar(30)  ,
	@licenseplate_number varchar(8) ,
	@driver_id int,
	@current_status varchar(20),
	@car_color varchar(20)

AS
BEGIN
INSERT INTO Car 
(
	model,
	licenseplate_number,
	driver_id,
	current_status,
	car_color
	
)
VALUES
(
	@model,
	@licenseplate_number,
	@driver_id,
	@current_status,
	@car_color
)
END;
go
------------------------------------------------------------------------------------------------------
CREATE PROCEDURE Trip_Register
	
	@driver_id int,
	@car_id int,
	@passenger_id int ,
	@origin varchar(50),
	@destination varchar(50),
	@distance decimal(5,3),
	@cost money,
	@trip_status varchar(20)
AS
BEGIN
INSERT INTO Trip
(
	driver_id,
	car_id,
	passenger_id,
	origin,
	destination,
	distance,
	cost,
	trip_status
)
VALUES 
(
	@driver_id,
	@car_id,
	@passenger_id,
	@origin,
	@destination,
	@distance,
	@cost,
	@trip_status
)
END;
go

delete from Driver 
where driver_id = 1;
------------------------------------------------------------------------------------------------------
go
CREATE PROCEDURE Update_Driver
	@driver_id int,
	@first_name varchar(30),
	@last_name varchar(30),
	@phone_number varchar(11),
	@age int ,
	@certificate_number varchar(10),
	@experience int,
	@nationalcode varchar(10) 
AS
BEGIN
UPDATE  Driver
 SET
 
	first_name = @first_name,
	last_name = @last_name ,
	phone_number = @phone_number,
	age = @age ,
	certificate_number = @certificate_number ,
	experience = @experience ,
	nationalcode = @nationalcode
WHERE driver_id = @driver_id;
END;
GO
------------------------------------------------------------------------------------------------------
CREATE PROCEDURE Updater_Passenger
	@passenger_id int,
	@first_name varchar(30)  ,
	@last_name varchar(30) ,
	@phone_number varchar(11) 
AS
BEGIN 
UPDATE Passenger
SET 
	first_name = @first_name ,
	last_name = @last_name ,
	phone_number = @phone_number
WHERE passenger_id = @passenger_id;
END;
GO
--------------------------------------------------------------------------------------------------------
CREATE PROCEDURE Updater_Car
	@car_id int,
	@model varchar(30)  ,
	@licenseplate_number varchar(8) ,
	@driver_id int,
	@current_status varchar(20),
	@car_color varchar(20)
AS
BEGIN
UPDATE Car
SET
	model = @model,
	licenseplate_number = @licenseplate_number,
	driver_id = @driver_id,
	current_status = @current_status,
	car_color = @car_color
WHERE car_id = @car_id;
END;
GO
--------------------------------------------------------------------------------------------------------
CREATE PROCEDURE Updater_Trip
	@trip_id int,
	@driver_id int,
	@car_id int,
	@passenger_id int ,
	@origin varchar(50),
	@destination varchar(50),
	@distance decimal(5,3),
	@cost money,
	@trip_status varchar(20)
AS 
BEGIN
UPDATE Tripe
SET
	driver_id = @driver_id ,
	car_id = @car_id ,
	passenger_id = @passenger_id ,
	origin = @origin ,
	destination = @destination ,
	distance = @distance ,
	cost = @cost ,
	trip_status =  @trip_status
WHERE trip_id = @trip_id;
END;