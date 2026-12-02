let tableData;
let idLeitorEditar = 0;
$(document).ready(function () {
    
    tableData = $('#tbLeitor').DataTable({
        responsive: true,
        scrollX: true,
        "ajax": {
            "url": "/Leitor/Listar",
            "type": "GET",
            "datatype": "json"
        },
        "columns": [
            { title: "Código", "data": "codigo" },
            { title: "Nome", "data": "nome" },
            { title: "Sobrenome", "data": "sobrenome" },
            {
                title: "", "data": "idLeitor", render: function (data, type, row) {
                    return `<button type="button" class="btn btn-sm btn-outline-primary me-1" onclick="tbEditarLeitor(${data});"><i class="fas fa-pen-to-square"></i></button>` +
                        `<button type="button" class="btn btn-sm btn-outline-danger me-1" onclick="tbExcluirLeitor(${data});"><i class="fas fa-trash"></i></button>`
                }
            }
        ],
        language: {
            url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/pt-BR.json"
        },
    });
});

function tbEditarLeitor(id) {

    fetch(`/Leitor/Buscar?IdLeitor=${id}`, {
        method: "GET",
        headers: { 'Content-Type': 'application/json;charset=utf-8' }
    }).then(response => {
        return response.ok ? response.json() : Promise.reject(response);
    }).then(responseJson => {
        if (responseJson.data.idLivro != 0) {
            const leitor = responseJson.data;
            idLeitorEditar = leitor.idLeitor;
            $("#txtNome").val(leitor.nome);
            $("#txtSobrenome").val(leitor.sobrenome);
            $('#mdLeitor').modal('show');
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

$("#btnNovoLeitor").on("click", function () {
    idLeitorEditar = 0;
    $("#txtNome").val("");
    $("#txtSobrenome").val("");

    $('#mdLeitor').modal('show');
})

function tbExcluirLeitor(id) {

    Swal.fire({
        text: "Deseja excluir o leitor?",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Sim, continuar.",
        cancelButtonText: "Não, voltar."
    }).then((result) => {
        if (result.isConfirmed) {

            fetch(`/Leitor/Excluir?IdLeitor=${id}`, {
                method: "DELETE",
                headers: { 'Content-Type': 'application/json;charset=utf-8' }
            }).then(response => {
                return response.ok ? response.json() : Promise.reject(response);
            }).then(responseJson => {
                if (responseJson.data == 1) {
                    Swal.fire({
                        title: "Excluído!",
                        text: "O leitor foi excluído.",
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


    if ($("#txtNome").val() == "" ||
        $("#txtSobrenome").val().trim() == ""
    ) {
        Swal.fire({
            title: "Erro!",
            text: "Faltam completar informações.",
            icon: "warning"
        });
        return;
    }

    const objeto = {
        IdLeitor: idLeitorEditar,
        Nome: $("#txtNome").val(),
        Sobrenome: $("#txtSobrenome").val()
    }

    if (idLeitorEditar != 0) {

        fetch(`/Leitor/Editar`, {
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
                $('#mdLeitor').modal('hide');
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
        fetch(`/Leitor/Salvar`, {
            method: "POST",
            headers: { 'Content-Type': 'application/json;charset=utf-8' },
            body: JSON.stringify(objeto)
        }).then(response => {
            return response.ok ? response.json() : Promise.reject(response);
        }).then(responseJson => {
            if (responseJson.data == "") {
                Swal.fire({
                    text: "Leitor registrado!",
                    icon: "success"
                });
                $('#mdLeitor').modal('hide');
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