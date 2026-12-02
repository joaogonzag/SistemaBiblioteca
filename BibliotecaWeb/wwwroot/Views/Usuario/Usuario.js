let tableData;
let idUsuarioEditar = 0;
$(document).ready(function () {

    tableData = $('#tbUsuario').DataTable({
        responsive: true,
        scrollX: true,
        "ajax": {
            "url": "/Usuario/Listar",
            "type": "GET",
            "datatype": "json"
        },
        "columns": [
            { title: "Nome Completo", "data": "nomeCompleto" },
            { title: "Nome de Usuário", "data": "nomeUsuario" },
            { title: "Data de Criação", "data": "dataCriacao" },
            {
                title: "", "data": "idUsuario", render: function (data, type, row) {
                    return `<button type="button" class="btn btn-sm btn-outline-primary me-1" onclick="tbEditarUsuario(${data});"><i class="fas fa-pen-to-square"></i></button>` +
                        `<button type="button" class="btn btn-sm btn-outline-danger me-1" onclick="tbExcluirUsuario(${data});"><i class="fas fa-trash"></i></button>`
                }
            }
        ],
        language: {
            url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/pt-BR.json"
        },
    });
});

function tbEditarUsuario(id) {

    fetch(`/Usuario/Buscar?IdUsuario=${id}`, {
        method: "GET",
        headers: { 'Content-Type': 'application/json;charset=utf-8' }
    }).then(response => {
        return response.ok ? response.json() : Promise.reject(response);
    }).then(responseJson => {
        if (responseJson.data.idUsuario != 0) {
            const usuario = responseJson.data;
            idUsuarioEditar = usuario.idUsuario;
            $("#txtNomeCompleto").val(usuario.nomeCompleto);
            $("#txtNomeUsuario").val(usuario.nomeUsuario);
            $("#txtSenha").val(usuario.clave);
            $("#txtRepetirSenha").val(usuario.clave);
            $('#mdUsuario').modal('show');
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

$("#btnNovoUsuario").on("click", function () {
    idUsuarioEditar = 0;
    $("#txtNomeCompleto").val("");
    $("#txtNomeUsuario").val("");
    $("#txtSenha").val("");
    $("#txtRepetirSenha").val("");

    $('#mdUsuario').modal('show');
})
function tbExcluirUsuario(id) {

    Swal.fire({
        text: "Deseja excluir o usuário?",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Sim, continuar.",
        cancelButtonText: "Não, voltar."
    }).then((result) => {
        if (result.isConfirmed) {

            fetch(`/Usuario/Excluir?IdUsuario=${id}`, {
                method: "DELETE",
                headers: { 'Content-Type': 'application/json;charset=utf-8' }
            }).then(response => {
                return response.ok ? response.json() : Promise.reject(response);
            }).then(responseJson => {
                if (responseJson.data == 1) {
                    Swal.fire({
                        title: "Excluído!",
                        text: "O usuário foi excluído.",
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


    if ($("#txtNomeCompleto").val() == "" ||
        $("#txtNomeUsuario").val().trim() == "" ||
        $("#txtSenha").val().trim() == ""
    ) {
        Swal.fire({
            title: "Erro!",
            text: "Faltam completar informações.",
            icon: "warning"
        });
        return;
    }

    if ($("#txtSenha").val().trim() != $("#txtRepetirSenha").val().trim())
    {
        Swal.fire({
            title: "Erro!",
            text: "As senhas não correspondem.",
            icon: "warning"
        });
        return;
    }

    const objeto = {
        IdUsuario: idUsuarioEditar,
        NomeCompleto: $("#txtNomeCompleto").val().trim(),
        NomeUsuario: $("#txtNomeUsuario").val().trim(),
        Senha: $("#txtSenha").val().trim()
    }

    if (idUsuarioEditar != 0) {

        fetch(`/Usuario/Editar`, {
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
                $('#mdUsuario').modal('hide');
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
        fetch(`/Usuario/Salvar`, {
            method: "POST",
            headers: { 'Content-Type': 'application/json;charset=utf-8' },
            body: JSON.stringify(objeto)
        }).then(response => {
            return response.ok ? response.json() : Promise.reject(response);
        }).then(responseJson => {
            if (responseJson.data == "") {
                Swal.fire({
                    text: "Usuário registrado!",
                    icon: "success"
                });
                $('#mdUsuario').modal('hide');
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