create database SE08203_Bookstores

use SE08203_Bookstores

-- Tạo bảng Books
create table Books(
	BookID int, 
	Title varchar(100),
	PublicationYear int,
	Price decimal(10,2)
)

-- Cập nhật bảng Books: thiết lập ràng buộc 'not null' cho cột BookID 
alter table Books
alter column BookID int not null

-- Cập nhật bảng Books: thiết lập BookID làm khóa chính
alter table Books
add constraint PK_Books primary key (BookID)

-- Tạo bảng Authors
create table Authors(
	AuthorID int primary key,
	AuthorName varchar(100)
)

-- Cập nhật bảng Books: thêm cột AuthorID
alter table Books
add AuthorID int 

-- Cập nhật bảng Books: thiết lập khóa ngoại từ bảng Books đến 
                     -- bảng Authors (tham chiếu qua cột AuthorID)
alter table Books
add constraint FK_Books_Authors foreign key (AuthorID)
references Authors(AuthorID)

-- Thêm dữ liệu vào bảng Authors
insert into Authors values (1, 'Author 1')
insert into Authors values (2, 'Author 2')
insert into Authors values (3, 'Author 3')


-- Thêm dữ liệu vào bảng Books
insert into Books values(1, 'Book 1', 2020, 25.99, 1, 1)
insert into Books values(3, 'Book 3', 2021, 16.39, 3, 2)
insert into Books values(2, 'Book 2', 2019, 30.55, 2, 1)

--1. where clause
--a, toan tu so sanh 
select * from Books where price < 30

select * from Books where price > 30

select * from Authors where AuthorID <> 2

--b, toan tu logic 
--lay toan bo sach xuat ban truoc 2020 va co gia < 30
select * from Books where PublicationYear > 2020 and price > 30

--lay toan bo sach xuat ban sau 2020 va co gia < 30
select * from Books where PublicationYear < 2020 and price < 30

--lay toan bo sach xuat ban truoc 2020 hoac co gia < 30
select * from Books where PublicationYear < 2020 or price < 30

--lay toan bo sach khong xuat ban vao nam 2020
select * from Books where not PublicationYear = 2020

--c, in va not in
select * from Books where BookID in (1,2,3)

select * from Books where BookID not in (1,2,3)

--d, between
 select * from Books where PublicationYear between 2015 and 2021

 --e, like 
 --lay toan bo sach co title bat dau bang "book"
 select * from Books where Title like 'Book%'

  --lay toan bo sach co title ket thuc bang "1"
 select * from Books where Title like '%1'

  --lay toan bo sach co title chua 1 ki tu truoc "o"
 select * from Books where Title like '_o%'

 --lay toan bo sach co title chua 2 ki tu truoc "o"
 select * from Books where Title like '__o%'

 --2. order by 
 --a, sap xep theo 1 cot 
 select * from Books order by Price

 select * from Books order by Price asc

 select * from Books order by Price desc 

 --b, sap xep theo nhieu cot 
  select * from Books order by Price asc, PublicationYear desc

  --3. join 
  --a, inner join 
  select b. Title, a. AuthorName 
  from Books b
  inner join Authors a
  on b.AuthorID = a.AuthorID

  --b, left join 






