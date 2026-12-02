let tableData;
let idCategoriaEditar = 0;
$(document).ready(function () {

    tableData = $('#tbCategoria').DataTable({
        responsive: true,
        "ajax": {
            "url": "/Categoria/Listar",
            "type": "GET",
            "datatype": "json"
        },
        "columns": [
            { title:"Nome", "data": "nome" },
            { title: "Data de Criação", "data": "dataCriacao" },
            { title: "", "data": "idCategoria", width:"100px", render: function (data, type, row) {
                    return `<button type="button" class="btn btn-sm btn-outline-primary me-1" onclick="tbEditarCategoria(${data});"><i class="fas fa-pen-to-square"></i></button>` + 
                        `<button type="button" class="btn btn-sm btn-outline-danger me-1" onclick="tbExcluirCategoria(${data});"><i class="fas fa-trash"></i></button>`
                }
            }
        ],
        language: {
            url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/pt-BR.json"
        },
    });
});

function tbEditarCategoria(idCategoria) {

    fetch(`/Categoria/Buscar?IdCategoria=${idCategoria}`, {
        method: "GET",
        headers: { 'Content-Type': 'application/json;charset=utf-8' }
    }).then(response => {
        return response.ok ? response.json() : Promise.reject(response);
    }).then(responseJson => {
        if (responseJson.data.idCategoria != 0) {
            idCategoriaEditar = responseJson.data.idCategoria;
            $("#txtNome").val(responseJson.data.nome);
            $('#mdCategoria').modal('show');
        }
    }).catch((error) => {
        Swal.fire({
            title: "Erro!",
            text: "Nenhuma equivalência encontrada.",
            icon: "warning"
        });
    })

    
}

$("#btnNovaCategoria").on("click", function () {
    idCategoriaEditar = 0;
    $("#txtNome").val("")
    $('#mdCategoria').modal('show');
})


function tbExcluirCategoria(id) {

    Swal.fire({
        text: "Deseja excluir a categoria?",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Sim, continuar.",
        cancelButtonText: "Não, voltar."
    }).then((result) => {
        if (result.isConfirmed) {

            fetch(`/Categoria/Excluir?IdCategoria=${id}`, {
                method: "DELETE",
                headers: { 'Content-Type': 'application/json;charset=utf-8' }
            }).then(response => {
                return response.ok ? response.json() : Promise.reject(response);
            }).then(responseJson => {
                if (responseJson.data == 1) {
                    Swal.fire({
                        title: "Excluído!",
                        text: "A categoria foi excluída.",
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
    if ($("#txtNome").val().trim() =="") {
        Swal.fire({
            title: "Erro!",
            text: "Deve informar um nome.",
            icon: "warning"
        });
        return
    }

    let objeto = {
        IdCategoria: idCategoriaEditar,
        Nome: $("#txtNome").val().trim()
    }

    if (idCategoriaEditar != 0) {

        fetch(`/Categoria/Editar`, {
            method: "PUT",
            headers: { 'Content-Type': 'application/json;charset=utf-8' },
            body: JSON.stringify(objeto)
        }).then(response => {
            return response.ok ? response.json() : Promise.reject(response);
        }).then(responseJson => {
            if (responseJson.data == "") {
                idCategoriaEditar = 0;
                Swal.fire({
                    text: "As alterações foram salvas!",
                    icon: "success"
                });
                $('#mdCategoria').modal('hide');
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
        fetch(`/Categoria/Salvar`, {
            method: "POST",
            headers: { 'Content-Type': 'application/json;charset=utf-8' },
            body: JSON.stringify(objeto)
        }).then(response => {
            return response.ok ? response.json() : Promise.reject(response);
        }).then(responseJson => {
            if (responseJson.data == "") {
                Swal.fire({
                    text: "Categoria registrada!",
                    icon: "success"
                });
                $('#mdCategoria').modal('hide');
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