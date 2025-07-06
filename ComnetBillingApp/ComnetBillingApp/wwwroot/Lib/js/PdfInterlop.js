window.downloadPdf = function (base64, fileName) {
    const link = document.createElement("a");
    link.href = "data:application/pdf;base64," + base64;
    link.download = fileName;
    document.body.appendChild(link);
    link.click();
    document.body.removeChild(link);
};

//actvity status
window.initActivityChart = function (data) {
    const canvas = document.getElementById('statusChart');
    if (!canvas) {
        console.error("Canvas element with ID 'statusChart' not found.");
        return;
    }

    const ctx = canvas.getContext('2d');
    console.log("Initializing chart with data:", data);
    console.log("chart data", data);

    new Chart(ctx, {
        type: 'bar',
        data: {
            labels: ['Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat', 'Sun'],
            datasets: [
                {
                    label: 'Accepted',
                    data: data.Accepted,
                    backgroundColor: 'rgba(75, 192, 192, 0.6)'
                },
                {
                    label: 'Completed',
                    data: data.Completed,
                    backgroundColor: 'rgba(54, 162, 235, 0.6)'
                },
                {
                    label: 'Pending',
                    data: data.Pending,
                    backgroundColor: 'rgba(255, 206, 86, 0.6)'
                }
            ]
        },
        options: {
            responsive: true,
            scales: {
                y: {
                    beginAtZero: true,
                    ticks: {
                        stepSize: 10
                    }
                }
            }
        }
    });
};
