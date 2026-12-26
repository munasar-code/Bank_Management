create database Bank
use Bank

create Table Accounts(
	AccountID int primary key identity(1,1),
	FullName varchar(30) not null,
	Deposit int check(deposit>0),
	DateOffCreateAccount date default Getdate()
);
