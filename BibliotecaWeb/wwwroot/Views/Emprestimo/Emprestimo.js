let tableData;
$(document).ready(function () {

    $('#cboLeitor').select2({
        theme: 'bootstrap-5',
        dropdownParent: $('#mdEmprestimo'),
        placeholder: 'Buscar leitor',
        minimumInputLength: 1,
        allowClear: true,
        ajax: {
            url: '/Emprestimo/PesquisarLeitor',
            delay: 700,
            data: function (params) {
                var query = {
                    buscar: params.term
                }
                return query;
            },
            processResults: function (data) {
                let items = [];
                data.forEach((leitor) => {
                    items.push({
                        id: leitor.idLeitor,
                        text: `${leitor.codigo} - ${leitor.nome} ${leitor.sobrenome}`
                    })
                });

                return {
                    results: items
                };
            },
        }
    });

    $('#cboLivro').select2({
        theme: 'bootstrap-5',
        dropdownParent: $('#mdEmprestimo'),
        placeholder: 'Buscar livro',
        minimumInputLength: 1,
        allowClear:true,
        ajax: {
            url: '/Emprestimo/PesquisarLivro',
            delay: 700,
            data: function (params) {
                var query = {
                    buscar: params.term
                }
                return query;
            },
            processResults: function (data) {
                let items = [];
                data.forEach((livro) => {
                    items.push({
                        id: livro.idLivro,
                        text: `${livro.codigo} - ${livro.titulo}`
                    })
                });

                return {
                    results: items
                };
            },
        },
        language: {
            url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/pt-BR.json"
        },
    });


    tableData = $('#tbEmprestimo').DataTable({
        responsive: true,
        scrollX: true,
        "ajax": {
            "url": "/Emprestimo/Listar",
            "type": "GET",
            "datatype": "json"
        },
        "columns": [
            { title: "Data Empréstimo", "data": "dataEmprestimo" },
            {
                title: "Código Leitor", "data": "oLeitor", render: function (data, type, row) {
                    return data.codigo
                }
            },
            {
                title: "Leitor", "data": "oLeitor", render: function (data, type, row) {
                    return data.nome + " " + data.sobrenome
                }
            },
            {
                title: "Código Livro", "data": "oLivro", render: function (data, type, row) {
                    return data.codigo
                }
            },
            {
                title: "Título", "data": "oLivro", render: function (data, type, row) {
                    return data.titulo
                }
            }, 
            { title: "Data Devolução", "data": "dataDevolucao" },
            {
                title: "Situação Empréstimo", "data": "estadoEmprestimo", render: function (data, type, row) {
                    let etiqueta = "";
                    switch (data) {
                        case 'Pendente':
                            etiqueta = `<span class="badge bg-warning">${data}</span>`
                            break;
                        case 'Cancelado':
                            etiqueta = `<span class="badge bg-danger">${data}</span>`
                            break;
                        default:
                            etiqueta = `<span class="badge bg-success">${data}</span>`
                    }
                    return etiqueta;
                }
            },
            {
                title: "", "data": "idEmprestimo", width: "100px", render: function (data, type, row) {
                    let disabled = row.estadoEmprestimo == "Pendente" ? "" : "disabled";
                    return `<button type="button" class="btn btn-sm btn-outline-primary me-1" ${disabled} onclick="devolverEmprestimo(${data});"><i class="fas fa-rotate-left"></i></button>` +
                        `<button type="button" class="btn btn-sm btn-outline-danger me-1" ${disabled} onclick="cancelarEmprestimo(${data});"><i class="fas fa-file-circle-minus"></i></button>`
                }
            }
        ],
        language: {
            url: "https://cdn.datatables.net/plug-ins/1.11.5/i18n/pt-BR.json"
        },
    });
});


$("#btnNovoEmprestimo").on("click", function () {
    $('#cboLeitor').val(null).trigger('change');
    $('#cboLivro').val(null).trigger('change');
    $('#mdEmprestimo').modal('show');
})


$("#btnSalvar").on("click", function () {

    if ($("#cboLeitor").val() == null ||
        $("#cboLivro").val() == null
    ) {
        Swal.fire({
            title: "Erro!",
            text: "Faltam completar informações.",
            icon: "warning"
        });
        return;
    }

    const objeto = {
        oLeitor: {
            IdLeitor: $("#cboLeitor").val()
        },
        oLivro: {
            IdLivro: $("#cboLivro").val()
        }
    }

    fetch(`/Emprestimo/Salvar`, {
        method: "POST",
        headers: { 'Content-Type': 'application/json;charset=utf-8' },
        body: JSON.stringify(objeto)
    }).then(response => {
        return response.ok ? response.json() : Promise.reject(response);
    }).then(responseJson => {
        if (responseJson.data == "") {
            Swal.fire({
                text: "Empréstimo registrado!",
                icon: "success"
            });
            $('#mdEmprestimo').modal('hide');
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
});

function devolverEmprestimo(id) {
    Swal.fire({
        text: "Deseja realizar a devolução?",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Sim, continuar.",
        cancelButtonText: "Não, voltar."
    }).then((result) => {
        if (result.isConfirmed) {

            fetch(`/Emprestimo/Devolver?IdEmprestimo=${id}`, {
                method: "GET",
                headers: { 'Content-Type': 'application/json;charset=utf-8' }
            }).then(response => {
                return response.ok ? response.json() : Promise.reject(response);
            }).then(responseJson => {
                if (responseJson.data == 1) {
                    Swal.fire({
                        text: "Devolvido!",
                        icon: "success"
                    });
                    tableData.ajax.reload();
                } else {
                    Swal.fire({
                        title: "Erro!",
                        text: "Não foi possível devolver.",
                        icon: "warning"
                    });
                }
            }).catch((error) => {
                Swal.fire({
                    title: "Erro!",
                    text: "Não foi possível devolver.",
                    icon: "warning"
                });
            })
        }
    });
}

function cancelarEmprestimo(id) {

    Swal.fire({
        text: "Deseja cancelar o empréstimo?",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Sim, continuar.",
        cancelButtonText: "Não, voltar."
    }).then((result) => {
        if (result.isConfirmed) {

            fetch(`/Emprestimo/Cancelar?IdEmprestimo=${id}`, {
                method: "GET",
                headers: { 'Content-Type': 'application/json;charset=utf-8' }
            }).then(response => {
                return response.ok ? response.json() : Promise.reject(response);
            }).then(responseJson => {
                if (responseJson.data == 1) {
                    Swal.fire({
                        text: "Cancelado!",
                        icon: "success"
                    });
                    tableData.ajax.reload();
                } else {
                    Swal.fire({
                        title: "Erro!",
                        text: "Não foi possível cancelar.",
                        icon: "warning"
                    });
                }
            }).catch((error) => {
                Swal.fire({
                    title: "Erro!",
                    text: "Não foi possível cancelar.",
                    icon: "warning"
                });
            })
        }
    });
}