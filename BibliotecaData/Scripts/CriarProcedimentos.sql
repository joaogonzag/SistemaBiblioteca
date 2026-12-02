
use DBBiblioteca

go
--- PROCEDIMENTOS PARA CATEGORIAS ---
create procedure sp_listarCategorias
as
begin
 select IdCategoria,Nome,convert(char(10),DataCriacao,103)[DataCriacao] from Categoria
end
go

create procedure sp_buscarCategoria(
@IdCategoria int)
as
begin
 select IdCategoria,Nome,convert(char(10),DataCriacao,103)[DataCriacao] from Categoria
 where IdCategoria = @IdCategoria
end

go

create procedure sp_salvarCategoria
(
@Nome varchar(100),
@msgError varchar(100) OUTPUT
)
as
begin
	set @msgError = ''

	if(not exists(select idcategoria from Categoria where Nome = @Nome))
		insert into Categoria(Nome) values(@Nome)
	else
		set @msgError = 'Categoria já existente'
end

go

create procedure sp_editarCategoria
(
@IdCategoria int,
@Nome varchar(100),
@msgError varchar(100) OUTPUT
)
as
begin
	set @msgError = ''
	if(not exists(select idcategoria from Categoria where Nome = @Nome and IdCategoria != @IdCategoria))
		update Categoria set
		Nome = @Nome
		where IdCategoria = @IdCategoria
	else
		set @msgError = 'Categoria já existente'
end

go

create procedure sp_excluirCategoria
(
@IdCategoria int
)
as
begin
 delete top (1) from Categoria
 where IdCategoria = @IdCategoria
end

go

--- PROCEDIMENTOS PARA LIVROS ---
create procedure sp_listarLivros
as
begin
	select l.IdLivro,c.Nome[NomeCategoria],l.Codigo,l.Titulo,l.Autor,
	convert(char(10),l.DataPublicacao,103)DataPublicacao,l.Quantidade,
	convert(char(10),l.DataCriacao,103)DataCriacao 
	from Livro l
	inner join Categoria c on c.IdCategoria = l.IdCategoria
end

go

create procedure sp_buscarLivro(
@IdLivro int
)
as
begin
	select l.IdLivro,c.IdCategoria,l.Codigo,l.Titulo,l.Autor,
	convert(char(10),l.DataPublicacao,103)DataPublicacao,l.Quantidade,
	convert(char(10),l.DataCriacao,103)DataCriacao 
	from Livro l
	inner join Categoria c on c.IdCategoria = l.IdCategoria
	where l.IdLivro = @IdLivro
end

go

create procedure sp_salvarLivro
(
@IdCategoria int,
@Titulo varchar(100),
@Autor varchar(100),
@DataPublicacao varchar(10),
@Quantidade int,
@msgError varchar(100) OUTPUT
)
as
begin
	set dateformat dmy
	declare @dashboard int
	declare @codigo varchar(6)
	set @msgError = ''

	BEGIN TRY
		
		BEGIN TRAN
		if(not exists(select IdLivro from Livro where Titulo = @Titulo))
		begin
		
			update Dashboard set
			@dashboard = UltimoNumero = UltimoNumero + 1
			where Prefixo = 'LV'

			set @codigo = (select Prefixo + RIGHT(CONCAT(REPLICATE('0', Comprimento),CONVERT(VARCHAR(10),@dashboard)),Comprimento - LEN(Prefixo)) from Dashboard where Prefixo = 'LV')

			insert into Livro(IdCategoria,Codigo,Titulo,Autor,DataPublicacao,Quantidade) values
			(@IdCategoria,@codigo,@Titulo,@Autor,convert(date,@DataPublicacao),@Quantidade)
		end
		else
			set @msgError = 'Livro já existente'

		COMMIT TRAN
	END TRY  
	BEGIN CATCH
		ROLLBACK TRAN
		set @msgError = 'Erro ao salvar o livro'
	END CATCH  

end

go

create procedure sp_editarLivro
(
@IdLivro int,
@IdCategoria int,
@Titulo varchar(100),
@Autor varchar(100),
@DataPublicacao varchar(10),
@Quantidade int,
@msgError varchar(100) OUTPUT
)
as
begin
	set dateformat dmy
	set @msgError = ''

	BEGIN TRY
		
		BEGIN TRAN
		if(not exists(select IdLivro from Livro where Titulo = @Titulo and IdLivro != @IdLivro))
		begin
		
			update Livro set
			IdCategoria = @IdCategoria,
			Titulo = @Titulo,
			Autor = @Autor,
			DataPublicacao = @DataPublicacao,
			Quantidade = @Quantidade
			where IdLivro = @IdLivro
		end
		else
			set @msgError = 'Livro já existente'

		COMMIT TRAN
	END TRY  
	BEGIN CATCH
		ROLLBACK TRAN
		set @msgError = 'Erro ao editar o livro'
	END CATCH  

end

go

create procedure sp_excluirLivro
(
@IdLivro int
)
as
begin
 delete top (1) from Livro
 where IdLivro = @IdLivro
end

go

--- PROCEDIMENTOS PARA LEITORES ---

create procedure sp_listarLeitor
as
begin
	select IdLeitor,Codigo,Nome,Sobrenome,convert(char(10),DataCriacao,103)[DataCriacao] from Leitor
end

go

create procedure sp_buscarLeitor(
@IdLeitor int
)
as
begin
	select IdLeitor,Codigo,Nome,Sobrenome,convert(char(10),DataCriacao,103)[DataCriacao] from Leitor
	where IdLeitor = @IdLeitor
end

go

create procedure sp_salvarLeitor
(
@Nome varchar(100),
@Sobrenome varchar(100),
@msgError varchar(100) OUTPUT
)
as
begin
	declare @dashboard int
	declare @codigo varchar(6)
	set @msgError = ''

	BEGIN TRY
		
		BEGIN TRAN
		if(not exists(select IdLeitor from Leitor where Nome = @Nome and Sobrenome = @Sobrenome))
		begin
		
			update Dashboard set
			@dashboard = UltimoNumero = UltimoNumero + 1
			where Prefixo = 'LT'

			set @codigo = (select Prefixo + RIGHT(CONCAT(REPLICATE('0', Comprimento),CONVERT(VARCHAR(10),@dashboard)),Comprimento - LEN(Prefixo)) from Dashboard where Prefixo = 'LT')

			insert into Leitor(Codigo,Nome,Sobrenome) values
			(@codigo,@Nome,@Sobrenome)
		end
		else
			set @msgError = 'Leitor já existente'

		COMMIT TRAN
	END TRY  
	BEGIN CATCH
		ROLLBACK TRAN
		set @msgError = 'Erro ao salvar o leitor'
	END CATCH  

end

go

create procedure sp_editarLeitor
(
@IdLeitor int,
@Nome varchar(100),
@Sobrenome varchar(100),
@msgError varchar(100) OUTPUT
)
as
begin
	declare @dashboard int
	declare @codigo varchar(6)
	set @msgError = ''

	BEGIN TRY
		
		BEGIN TRAN
		if(not exists(select IdLeitor from Leitor where Nome = @Nome and Sobrenome = @Sobrenome and IdLeitor != @IdLeitor))
		begin
		
			update Leitor set
			Nome = @Nome,
			Sobrenome = @Sobrenome
			where IdLeitor = @IdLeitor

		end
		else
			set @msgError = 'Leitor já existente'

		COMMIT TRAN
	END TRY  
	BEGIN CATCH
		ROLLBACK TRAN
		set @msgError = 'Erro ao editar o leitor'
	END CATCH  

end

go

create procedure sp_excluirLeitor
(
@IdLeitor int
)
as
begin
 delete top (1) from Leitor
 where IdLeitor = @IdLeitor
end

go

--- PROCEDIMENTOS PARA EMPRESTIMOS ---
create procedure sp_listarEmprestimo
as
begin
	select p.IdEmprestimo, convert(char(10),p.DataEmprestimo,103)[DataEmprestimo],
	e.Codigo[CodigoLeitor],e.Nome,e.Sobrenome,
	l.Codigo[CodigoLivro],l.Titulo,
	convert(char(10),p.DataDevolucao,103)[DataDevolucao],
	p.EstadoEmprestimo
	from Emprestimo p
	inner join Leitor e on e.IdLeitor = p.IdLeitor
	inner join Livro l on l.IdLivro = p.IdLivro
end

GO

create procedure sp_pesquisarLeitor(
@Pesquisar varchar(100)
)
as
begin
	select IdLeitor,Codigo,Nome,Sobrenome from Leitor where CONCAT(Codigo,Nome,Sobrenome) like '%'+@Pesquisar+'%'
end

GO

create procedure sp_pesquisarLivro(
@Pesquisar varchar(100)
)
as
begin
	select IdLivro,Codigo,Titulo from Livro where CONCAT(Codigo,Titulo) like '%'+@Pesquisar+'%'
end

go

create procedure sp_salvarEmprestimo(
@IdLeitor int,
@IdLivro int,
@msgError varchar(100) OUTPUT
)
as
begin
	set @msgError = ''

	if((select Quantidade from Livro where IdLivro = @IdLivro) < 1)
	begin
		set @msgError = 'O livro não está disponível'
	end

	if((select count(*) from Emprestimo where IdLeitor = @IdLeitor and EstadoEmprestimo = 'Pendente') >= 3)
	begin
		set @msgError = 'O leitor tem 3 empréstimos pendentes'
	end

	if(@msgError='')
	begin
		update Livro set
		Quantidade = Quantidade - 1
		where IdLivro = @IdLivro

		insert into Emprestimo(IdLeitor,IdLivro,EstadoEmprestimo) values(@IdLeitor,@IdLivro,'Pendente')
	end
		
end

go

create procedure sp_devolverEmprestimo(
@IdEmprestimo int
)
as
begin
	declare @IdLivro int = (select IdLivro from Emprestimo where IdEmprestimo = @IdEmprestimo)

	update Livro set
	Quantidade = Quantidade + 1
	where IdLivro = @IdLivro
	
	update Emprestimo set 
	EstadoEmprestimo = 'Devolvido',
	DataDevolucao = GETDATE()
	where IdEmprestimo = @IdEmprestimo
end
go

create procedure sp_cancelarEmprestimo(
@IdEmprestimo int
)
as
begin
	declare @IdLivro int = (select IdLivro from Emprestimo where IdEmprestimo = @IdEmprestimo)

	update Livro set
	Quantidade = Quantidade + 1
	where IdLivro = @IdLivro
	
	update Emprestimo set 
	EstadoEmprestimo = 'Cancelado'
	where IdEmprestimo = @IdEmprestimo
end

go

--- PROCEDIMENTOS PARA USUARIO ---
create procedure sp_listarUsuario
as
begin
	select u.IdUsuario,u.NomeCompleto,u.NomeUsuario,u.Senha,
	convert(char(10),u.DataCriacao,103)[DataCriacao]
	from Usuario u
end

go

create procedure sp_loginUsuario(
@NomeUsuario varchar(100),
@Senha varchar(100)
)
as
begin
	select u.IdUsuario,u.NomeCompleto,u.NomeUsuario,u.Senha,
	convert(char(10),u.DataCriacao,103)[DataCriacao]
	from Usuario u where u.NomeUsuario = @NomeUsuario and u.Senha = @Senha
end

go

create procedure sp_buscarUsuario(
@IdUsuario int
)
as
begin
	select u.IdUsuario,u.NomeCompleto,u.NomeUsuario,u.Senha,
	convert(char(10),u.DataCriacao,103)[DataCriacao]
	from Usuario u where u.IdUsuario  =@IdUsuario
end

GO

create procedure sp_salvarUsuario
(
@NomeCompleto varchar(100),
@NomeUsuario varchar(100),
@Senha varchar(100),
@msgError varchar(100) OUTPUT
)
as
begin
	set @msgError = ''

	if(not exists(select IdUsuario from Usuario where NomeUsuario = @NomeUsuario))
		insert into Usuario(NomeCompleto,NomeUsuario,Senha) values(@NomeCompleto,@NomeUsuario,@Senha)
	else
		set @msgError = 'Usuário já existente'
end

go

create procedure sp_editarUsuario
(
@IdUsuario int,
@NomeCompleto varchar(100),
@NomeUsuario varchar(100),
@Senha varchar(100),
@msgError varchar(100) OUTPUT
)
as
begin
	set @msgError = ''
	if(not exists(select IdUsuario from Usuario where NomeUsuario = @NomeUsuario and IdUsuario != @IdUsuario))
		update Usuario set
		NomeCompleto = @NomeCompleto,
		NomeUsuario = @NomeUsuario,
		Senha = @Senha
		where IdUsuario = @IdUsuario
	else
		set @msgError = 'Usuário já existente'
end

go

create procedure sp_excluirUsuario
(
@IdUsuario int
)
as
begin
 delete top (1) from Usuario
 where IdUsuario = @IdUsuario
end


go

--- PROCEDIMENTOS PARA DASHBOARD ---

create procedure sp_buscarDashboard
as
begin
	select
	(select count(*) from Livro)[TotalLivros],
	(select count(*) from Leitor)[TotalLeitor],
	(select count(*) from Emprestimo where EstadoEmprestimo != 'Cancelado')[TotalEmprestimos],
	(select count(*) from Emprestimo where EstadoEmprestimo = 'Devolvido')[TotalDevolvido]
end