$(document).ready(function () {

    fetch(`/Home/Dashboard`, {
        method: "GET",
        headers: { 'Content-Type': 'application/json;charset=utf-8' }
    }).then(response => {
        return response.ok ? response.json() : Promise.reject(response);
    }).then(responseJson => {
        const data = responseJson.data;
        $("#hLivros").text(data.totalLivro);
        $("#hLeitor").text(data.totalLeitor);
        $("#hEmprestimos").text(data.totalEmprestimos);
        $("#hDevolucoes").text(data.totalDevolvido);
    }).catch((error) => {
        Swal.fire({
            title: "Erro!",
            text: "Nenhuma equivalência encontrada.",
            icon: "warning"
        });
    })
})