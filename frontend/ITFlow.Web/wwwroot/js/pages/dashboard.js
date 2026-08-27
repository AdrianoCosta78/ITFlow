document.addEventListener("DOMContentLoaded", function () {

    const canvas = document.getElementById("graficoChamadosStatus");

    if (!canvas) {
        return;
    }

    new Chart(canvas, {
        type: "doughnut",

        data: {
            labels: [
                "Abertos",
                "Em atendimento",
                "Aguardando usuário",
                "Resolvidos",
                "Cancelados"
            ],

            datasets: [
                {
                    data: [37, 12, 8, 86, 4],

                    backgroundColor: [
                        "#0d6efd",
                        "#0dcaf0",
                        "#ffc107",
                        "#198754",
                        "#dc3545"
                    ],

                    borderWidth: 0
                }
            ]
        },

        options: {
            responsive: true,
            maintainAspectRatio: false,

            plugins: {
                legend: {
                    position: "bottom"
                }
            }
        }
    });

});
