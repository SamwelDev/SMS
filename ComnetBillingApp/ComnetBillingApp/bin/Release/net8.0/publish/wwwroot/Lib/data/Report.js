async function exportTableToPDF(tableId, filename) {
    if (!window.jspdf || !window.jspdf.jsPDF) {
        console.error("jsPDF is not loaded. Ensure the jsPDF script is properly included.");
        return;
    }

    const { jsPDF } = window.jspdf; 
    const table = document.getElementById(tableId);

    if (!table) {
        console.error("Table not found!");
        return;
    }

    const canvas = await html2canvas(table, { scale: 2 });
    const imgData = canvas.toDataURL("image/png");

    const pdf = new jsPDF();
    const pageWidth = pdf.internal.pageSize.getWidth();
    const imgHeight = (canvas.height / canvas.width) * pageWidth;

    pdf.addImage(imgData, "PNG", 0, 0, pageWidth, imgHeight);
    pdf.save(filename);
}
