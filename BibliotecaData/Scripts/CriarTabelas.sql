create database DBBiblioteca

go

use DBBiblioteca

go

create table Usuario(
IdUsuario int primary key identity,
NomeCompleto varchar(100),
NomeUsuario varchar(100),
Senha varchar(100),
DataCriacao datetime default getdate()
)

go

create table Leitor(
IdLeitor int primary key identity,
Codigo varchar(100),
Nome varchar(100),
Sobrenome varchar(100),
DataCriacao datetime default getdate()
)

go

create table Categoria(
IdCategoria int primary key identity,
Nome varchar(100),
DataCriacao datetime default getdate()
)
go

create table Livro(
IdLivro int primary key identity,
IdCategoria int references Categoria(IdCategoria),
Codigo varchar(100),
Titulo varchar(100),
Autor varchar(100),
DataPublicacao date,
Quantidade int,
DataCriacao datetime default getdate()
)

go

create table Dashboard(
IdDashboard int primary key identity,
Prefixo varchar(2) not null,
Tipo varchar(100) not null,
UltimoNumero int not null,
Comprimento int not null,
DataCriacao datetime default getdate()
)

go

create table Emprestimo(
IdEmprestimo int primary key identity,
IdLeitor int references Leitor(IdLeitor),
IdLivro int references Livro(IdLivro),
DataEmprestimo datetime default getdate(),
DataDevolucao datetime,
EstadoEmprestimo varchar(50)
)

go


insert into Usuario(NomeCompleto,NomeUsuario,Senha) values
('USER ADMIN','Admin','123')
go

insert into Dashboard(Prefixo,Tipo,UltimoNumero,Comprimento) values
('LT','LEITOR',3,6),
('LV','LIVRO',6,6)

go

SET IDENTITY_INSERT Categoria ON
insert into Categoria(IdCategoria, Nome) values
(1, 'Ficção Científica'),
(2, 'Fantasia'),
(3, 'Romance'),
(4, 'Mistério'),
(5, 'Terror'),
(6, 'Aventura'),
(7, 'Biografia'),
(8, 'Drama'),
(9, 'História'),
(10, 'Poesia')

SET IDENTITY_INSERT Categoria OFF

go
set dateformat dmy

insert into Livro(IdCategoria,Codigo,Titulo,Autor,DataPublicacao,Quantidade) values
(1, 'LV0001', '1984', 'George Orwell', '1949-06-08', 10),
(1, 'LV0002', 'Admirável Mundo Novo', 'Aldous Huxley', '1932-01-01', 8),
(1, 'LV0003', 'Fahrenheit 451', 'Ray Bradbury', '1953-10-19', 12),
(7, 'LV0004', 'O Diário de Anne Frank', 'Anne Frank', '1947-06-25', 10),
(7, 'LV0005', 'Longa Caminhada até a Liberdade', 'Nelson Mandela', '1994-11-12', 8),
(7, 'LV0006', 'Eu Sou Malala', 'Malala Yousafzai', '2013-10-08', 12)

go

insert into Leitor(Codigo,Nome,Sobrenome) values
('LT0001','Rafael','Salomão'),
('LT0002','João Pedro','Machado'),
('LT0003','Nilton','Mattos')

