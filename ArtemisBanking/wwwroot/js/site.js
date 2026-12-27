for (const table of document.querySelectorAll("main table.table")) {
    const headings = Array.from(table.querySelectorAll("thead th"), th => th.textContent.trim());
    const rows = Array.from(table.querySelectorAll("tbody tr"));
    if (!headings.length || !rows.every(row => row.cells.length === headings.length)) continue;
    for (const row of rows) Array.from(row.cells).forEach((cell, i) => cell.dataset.label = headings[i]);
    table.classList.add("stacked");
}
