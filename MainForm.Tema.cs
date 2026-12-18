namespace NotasEscolares;


public partial class MainForm
{
    private static readonly Color[] ColoresTab =
    {
        Color.FromArgb(13, 110, 253),   
        Color.FromArgb(13, 148, 136),   
        Color.FromArgb(124, 58, 237),   
        Color.FromArgb(25, 135, 84)     
    };

    private static readonly Color Verde = Color.FromArgb(25, 135, 84);
    private static readonly Color Rojo = Color.FromArgb(200, 55, 55);
    private static readonly Color Ambar = Color.FromArgb(200, 130, 0);
    private static readonly Font Negrita = new("Segoe UI", 9.5F, FontStyle.Bold);

    private void ConfigurarTema()
    {
        tabControl.DrawItem += TabControl_DrawItem;
        dgvEst.CellFormatting += DgvEst_CellFormatting;
        dgvNota.CellFormatting += DgvNota_CellFormatting;
        dgvRep.CellFormatting += DgvRep_CellFormatting;
    }

    private void TabControl_DrawItem(object sender, DrawItemEventArgs e)
    {
        var tc = (TabControl)sender;
        bool activa = e.Index == tc.SelectedIndex;
        var color = ColoresTab[e.Index % ColoresTab.Length];

        using (var fondo = new SolidBrush(activa ? color : Color.FromArgb(226, 231, 240)))
            e.Graphics.FillRectangle(fondo, e.Bounds);

        if (!activa)   
            using (var franja = new SolidBrush(color))
                e.Graphics.FillRectangle(franja, e.Bounds.X, e.Bounds.Bottom - 4, e.Bounds.Width, 4);

        TextRenderer.DrawText(e.Graphics, tc.TabPages[e.Index].Text, tc.Font, e.Bounds,
            activa ? Color.White : Color.FromArgb(55, 65, 85),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }

   
    private void DgvEst_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || !dgvEst.Columns.Contains("Activo")) return;
        if (dgvEst.Rows[e.RowIndex].Cells["Activo"].Value is bool activo && !activo)
            e.CellStyle.ForeColor = Color.FromArgb(150, 155, 165);
    }

    private void DgvNota_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.Value is not decimal valor) return;
        if (dgvNota.Columns[e.ColumnIndex].Name != "Valor") return;
        e.CellStyle.ForeColor = valor >= 7 ? Verde : Rojo;
        e.CellStyle.Font = Negrita;
    }

    private void DgvRep_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var col = dgvRep.Columns[e.ColumnIndex].Name;

        if (col is "Parcial1" or "Parcial2" or "ExamenFinal" or "Promedio")
        {
            if (e.Value is decimal v)
            {
                e.CellStyle.ForeColor = v >= 7 ? Verde : Rojo;
                if (col == "Promedio") e.CellStyle.Font = Negrita;
            }
        }
        else if (col == "Estado")
        {
            var estado = e.Value?.ToString();
            Color fuerte, suave;
            switch (estado)
            {
                case "Aprobado": fuerte = Verde; suave = Color.FromArgb(214, 241, 224); break;
                case "Reprobado": fuerte = Rojo; suave = Color.FromArgb(251, 222, 222); break;
                default: fuerte = Ambar; suave = Color.FromArgb(255, 241, 210); break;
            }
            e.CellStyle.ForeColor = fuerte;
            e.CellStyle.BackColor = suave;
            e.CellStyle.SelectionBackColor = fuerte;
            e.CellStyle.SelectionForeColor = Color.White;
            e.CellStyle.Font = Negrita;
            e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
    }
}
