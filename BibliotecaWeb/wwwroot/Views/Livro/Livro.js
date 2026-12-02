let tableData;
let idLeitorEditar = 0;
$(document).ready(function () {
    
    buscarCategorias();
    tableData = $('#tbLivro').DataTable({
        responsive: true,
        scrollX: true,
        "ajax": {
            "url": "/Livro/Listar",
            "type": "GET",
            "datatype": "json"
        },
        "columns": [
            { title: "Código", "data": "codigo" },
            { title: "Título", "data": "titulo" },
            { title: "Autor", "data": "autor" },
            {
                title: "Categoria", "data": "oCategoria", render: function (data, type, row) {
                    return data.nome
                }
            },
            { title: "Data de Publicação", "data": "dataPublicacao" },
            { title: "Quantidade", "data": "quantidade" },
            { title: "Data de Criação", "data": "dataCriacao" },
            {
                title: "", "data": "idLivro", render: function (data, type, row) {
                    return `<button type="button" class="btn btn-sm btn-outline-primary me-1" onclick="tbEditarLivro(${data});"><i class="fas fa-pen-to-square"></i></button>` +
                        `<button type="button" class="btn btn-sm btn-outline-danger me-1" onclick="tbExcluirLivro(${data});"><i class="fas fa-trash"></i></button>`
                }
            }
        ],
        language: {
            url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/pt-BR.json"
        },
    });
});

function buscarCategorias() {
    fetch(`/Categoria/Listar`, {
        method: "GET",
        headers: { 'Content-Type': 'application/json;charset=utf-8' }
    }).then(response => {
        return response.ok ? response.json() : Promise.reject(response);
    }).then(responseJson => {
        if (responseJson.data.length > 0) {
            $("#cboCategoria").append($("<option>").val("").text(""));
            responseJson.data.forEach((item) => {
                $("#cboCategoria").append($("<option>").val(item.idCategoria).text(item.nome));
            });
            $('#cboCategoria').select2({
                theme: 'bootstrap-5',
                dropdownParent: $('#mdLivro'),
                placeholder: "Selecionar"
            });
        }
    }).catch((error) => {
        Swal.fire({
            title: "Erro!",
            text: "Nenhuma equivalência encontrada.",
            icon: "warning"
        });
    })
}

function tbEditarLivro(id) {

    fetch(`/Livro/Buscar?IdLivro=${id}`, {
        method: "GET",
        headers: { 'Content-Type': 'application/json;charset=utf-8' }
    }).then(response => {
        return response.ok ? response.json() : Promise.reject(response);
    }).then(responseJson => {
        if (responseJson.data.idLivro != 0) {
            const livro = responseJson.data;
            idLeitorEditar = livro.idLivro;
            $("#txtCodigo").val(livro.codigo);
            $("#txtTitulo").val(livro.titulo);
            $("#txtAutor").val(livro.autor);
            $("#cboCategoria").select2("val", livro.oCategoria.idCategoria.toString());
            $("#txtDataPublicacao").val(moment(livro.dataPublicacao, "DD/MM/YYYY").format('YYYY-MM-DD'));
            $("#txtQuantidade").val(livro.quantidade);
            $('#mdLivro').modal('show');
        } else {
            Swal.fire({
                title: "Erro!",
                text: "Nenhuma equivalência encontrada.",
                icon: "warning"
            });
        }
    }).catch((error) => {
        Swal.fire({
            title: "Erro!",
            text: "Nenhuma equivalência encontrada.",
            icon: "warning"
        });
    })

    
}

$("#btnNovoLivro").on("click", function () {
    idLeitorEditar = 0;
    $("#txtCodigo").val("");
    $("#txtTitulo").val("");
    $("#txtAutor").val("");
    $("#cboCategoria").select2("val", "");
    $("#txtDataPublicacao").val(moment().format("YYYY-MM-DD"));
    $("#txtQuantidade").val(1);

    $('#mdLivro').modal('show');
})

function tbExcluirLivro(id) {

    Swal.fire({
        text: "Deseja excluir o livro?",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Sim, continuar.",
        cancelButtonText: "Não, voltar."
    }).then((result) => {
        if (result.isConfirmed) {

            fetch(`/Livro/Excluir?IdLivro=${id}`, {
                method: "DELETE",
                headers: { 'Content-Type': 'application/json;charset=utf-8' }
            }).then(response => {
                return response.ok ? response.json() : Promise.reject(response);
            }).then(responseJson => {
                if (responseJson.data == 1) {
                    Swal.fire({
                        title: "Excluído!",
                        text: "O livro foi excluído.",
                        icon: "success"
                    });
                    tableData.ajax.reload();
                } else {
                    Swal.fire({
                        title: "Erro!",
                        text: "Não foi possível excluir",
                        icon: "warning"
                    });
                }
            }).catch((error) => {
                Swal.fire({
                    title: "Erro!",
                    text: "Não foi possível excluir",
                    icon: "warning"
                });
            })
        }
    });
}

$("#btnSalvar").on("click", function () {


    if ($("#cboCategoria").val() == "" ||
        $("#txtTitulo").val().trim() == "" ||
        $("#txtAutor").val().trim() == "" 
    ) {
        Swal.fire({
            title: "Erro!",
            text: "Faltam completar informações.",
            icon: "warning"
        });
        return;
    }

    const objeto = {
        IdLivro: idLeitorEditar,
        oCategoria: {
            IdCategoria: $("#cboCategoria").val()
        },
        Titulo: $("#txtTitulo").val(),
        Autor: $("#txtAutor").val(),
        DataPublicacao: moment($("#txtDataPublicacao").val()).format("DD/MM/YYYY"),
        Quantidade: $("#txtQuantidade").val(),
    }

    if (idLeitorEditar != 0) {

        fetch(`/Livro/Editar`, {
            method: "PUT",
            headers: { 'Content-Type': 'application/json;charset=utf-8' },
            body: JSON.stringify(objeto)
        }).then(response => {
            return response.ok ? response.json() : Promise.reject(response);
        }).then(responseJson => {
            if (responseJson.data == "") {
                Swal.fire({
                    text: "As alterações foram salvas!",
                    icon: "success"
                });
                $('#mdLivro').modal('hide');
                tableData.ajax.reload();
            } else {
                Swal.fire({
                    title: "Erro!",
                    text: responseJson.data,
                    icon: "warning"
                });
            }
        }).catch((error) => {
            Swal.fire({
                title: "Erro!",
                text: "Não foi possível editar",
                icon: "warning"
            });
        })
    } else {
        fetch(`/Livro/Salvar`, {
            method: "POST",
            headers: { 'Content-Type': 'application/json;charset=utf-8' },
            body: JSON.stringify(objeto)
        }).then(response => {
            return response.ok ? response.json() : Promise.reject(response);
        }).then(responseJson => {
            if (responseJson.data == "") {
                Swal.fire({
                    text: "Livro registrado!",
                    icon: "success"
                });
                $('#mdLivro').modal('hide');
                tableData.ajax.reload();
            } else {
                Swal.fire({
                    title: "Erro!",
                    text: responseJson.data,
                    icon: "warning"
                });
            }
        }).catch((error) => {
            Swal.fire({
                title: "Erro!",
                text: "Não foi possível salvar.",
                icon: "warning"
            });
        })
    }
});