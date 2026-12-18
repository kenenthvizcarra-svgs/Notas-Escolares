using System.ComponentModel;
using System.Text;
using Microsoft.EntityFrameworkCore;
using NotasEscolares.Data;
using NotasEscolares.Models;

namespace NotasEscolares;

public partial class MainForm : Form
{
    private record Item(int Id, string Nombre);

    private class FilaReporte
    {
        public string Cedula { get; set; }
        public string Estudiante { get; set; }
        [DisplayName("Parcial 1")] public decimal? Parcial1 { get; set; }
        [DisplayName("Parcial 2")] public decimal? Parcial2 { get; set; }
        [DisplayName("Examen Final")] public decimal? ExamenFinal { get; set; }
        public decimal Promedio { get; set; }
        public string Estado { get; set; }
    }

    private static readonly string[] Periodos = { "Parcial 1", "Parcial 2", "Examen Final" };

    private int _estId, _matId, _notaId;   
    private bool _cargando;
    private List<FilaReporte> _filas = new();
    private string _codigoReporte = "";

    public MainForm()
    {
        InitializeComponent();
        ConfigurarTema();
        Load += MainForm_Load;

        btnEstNuevo.Click += (s, e) => LimpiarEstudiante();
        btnEstGuardar.Click += (s, e) => GuardarEstudiante();
        btnEstEliminar.Click += (s, e) => EliminarEstudiante();
        btnBuscarEst.Click += (s, e) => CargarEstudiantes();
        txtBuscarEst.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { CargarEstudiantes(); e.SuppressKeyPress = true; } };
        dgvEst.SelectionChanged += (s, e) => SeleccionarEstudiante();

        btnMatNuevo.Click += (s, e) => LimpiarMateria();
        btnMatGuardar.Click += (s, e) => GuardarMateria();
        btnMatEliminar.Click += (s, e) => EliminarMateria();
        btnBuscarMat.Click += (s, e) => CargarMaterias();
        txtBuscarMat.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { CargarMaterias(); e.SuppressKeyPress = true; } };
        dgvMat.SelectionChanged += (s, e) => SeleccionarMateria();

        btnNotaNuevo.Click += (s, e) => LimpiarNota();
        btnNotaGuardar.Click += (s, e) => GuardarNota();
        btnNotaEliminar.Click += (s, e) => EliminarNota();
        cmbFiltroMat.SelectedIndexChanged += (s, e) => { if (!_cargando) CargarNotas(); };
        dgvNota.SelectionChanged += (s, e) => SeleccionarNota();

        btnRepGenerar.Click += (s, e) => GenerarReporte();
        btnRepExportar.Click += (s, e) => ExportarCsv();
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        try
        {
            using var db = new AppDbContext();
            if (!db.Database.CanConnect())
                throw new InvalidOperationException("No se pudo conectar con la base de datos.");
        }
        catch (Exception ex)
        {
            MessageBox.Show("No se pudo conectar a SQL Server.\n\n" +
                "1) Ejecute primero NotasEscolaresDB.sql en SSMS.\n" +
                "2) Revise la cadena de conexión en appsettings.json:\n" + AppConfig.ConnectionString +
                "\n\nDetalle: " + (ex.InnerException?.Message ?? ex.Message),
                "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        cmbPeriodo.Items.AddRange(Periodos);
        cmbPeriodo.SelectedIndex = 0;
        dtpNotaFecha.Value = DateTime.Today;
        dtpNacimiento.Value = DateTime.Today;

        CargarEstudiantes();
        CargarMaterias();
        CargarCombos();
        CargarNotas();
    }

    private static void Aviso(string msg) =>
        MessageBox.Show(msg, "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private static void Error(Exception ex) =>
        MessageBox.Show(ex.InnerException?.Message ?? ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

    private static bool Confirmar(string msg) =>
        MessageBox.Show(msg, "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    private static int IdDe(DataGridView g) =>
        g.CurrentRow?.Cells["Id"].Value is int id ? id : 0;

    private void Enlazar(DataGridView g, object datos, params string[] ocultar)
    {
        _cargando = true;
        try
        {
            g.DataSource = datos;
            foreach (var c in ocultar)
                if (g.Columns.Contains(c)) g.Columns[c].Visible = false;
            g.ClearSelection();
            g.CurrentCell = null;
        }
        finally { _cargando = false; }
    }

    private void CargarEstudiantes()
    {
        try
        {
            using var db = new AppDbContext();
            var f = txtBuscarEst.Text.Trim();
            var q = db.Estudiantes.AsNoTracking();
            if (f != "") q = q.Where(x => x.Cedula.Contains(f) || x.Nombres.Contains(f) || x.Apellidos.Contains(f));

            var lista = q.OrderBy(x => x.Apellidos).ThenBy(x => x.Nombres)
                         .Select(x => new { x.Id, x.Cedula, x.Nombres, x.Apellidos, x.Email, Nacimiento = x.FechaNacimiento, x.Activo })
                         .ToList();
            Enlazar(dgvEst, lista, "Id");
            if (dgvEst.Columns.Contains("Nacimiento")) dgvEst.Columns["Nacimiento"].DefaultCellStyle.Format = "dd/MM/yyyy";
        }
        catch (Exception ex) { Error(ex); }
    }

    private void SeleccionarEstudiante()
    {
        if (_cargando) return;
        int id = IdDe(dgvEst);
        if (id == 0) return;
        using var db = new AppDbContext();
        var e = db.Estudiantes.AsNoTracking().FirstOrDefault(x => x.Id == id);
        if (e == null) return;
        _estId = e.Id;
        txtCedula.Text = e.Cedula; txtNombres.Text = e.Nombres; txtApellidos.Text = e.Apellidos;
        txtEmail.Text = e.Email ?? ""; dtpNacimiento.Value = e.FechaNacimiento; chkActivo.Checked = e.Activo;
    }

    private void LimpiarEstudiante()
    {
        _estId = 0;
        txtCedula.Clear(); txtNombres.Clear(); txtApellidos.Clear(); txtEmail.Clear();
        dtpNacimiento.Value = DateTime.Today; chkActivo.Checked = true;
        _cargando = true; dgvEst.ClearSelection(); dgvEst.CurrentCell = null; _cargando = false;
        txtCedula.Focus();
    }

    private void GuardarEstudiante()
    {
        var ced = txtCedula.Text.Trim(); var nom = txtNombres.Text.Trim();
        var ape = txtApellidos.Text.Trim(); var email = txtEmail.Text.Trim();

        if (ced.Length != 10 || !ced.All(char.IsDigit)) { Aviso("La cédula debe tener exactamente 10 dígitos."); return; }
        if (nom == "" || ape == "") { Aviso("Nombres y apellidos son obligatorios."); return; }
        if (email != "" && !email.Contains('@')) { Aviso("El email no es válido."); return; }

        try
        {
            using var db = new AppDbContext();
            if (db.Estudiantes.Any(x => x.Cedula == ced && x.Id != _estId))
            { Aviso("Ya existe un estudiante con esa cédula."); return; }

            Estudiante est = _estId == 0 ? new Estudiante() : db.Estudiantes.Find(_estId);
            if (est == null) { Aviso("El estudiante no existe."); return; }

            est.Cedula = ced; est.Nombres = nom; est.Apellidos = ape;
            est.Email = email == "" ? null : email;
            est.FechaNacimiento = dtpNacimiento.Value.Date; est.Activo = chkActivo.Checked;
            if (_estId == 0) db.Estudiantes.Add(est);
            db.SaveChanges();
        }
        catch (Exception ex) { Error(ex); return; }

        LimpiarEstudiante(); CargarEstudiantes(); CargarCombos(); CargarNotas();
    }

    private void EliminarEstudiante()
    {
        if (_estId == 0) { Aviso("Seleccione un estudiante de la lista."); return; }
        if (!Confirmar("¿Eliminar al estudiante y TODAS sus notas?")) return;
        try
        {
            using var db = new AppDbContext();
            db.Estudiantes.Where(x => x.Id == _estId).ExecuteDelete(); 
        }
        catch (Exception ex) { Error(ex); return; }

        LimpiarEstudiante(); CargarEstudiantes(); CargarCombos(); CargarNotas();
    }

    private void CargarMaterias()
    {
        try
        {
            using var db = new AppDbContext();
            var f = txtBuscarMat.Text.Trim();
            var q = db.Materias.AsNoTracking();
            if (f != "") q = q.Where(x => x.Codigo.Contains(f) || x.Nombre.Contains(f) || x.Docente.Contains(f));

            var lista = q.OrderBy(x => x.Nombre)
                         .Select(x => new { x.Id, x.Codigo, x.Nombre, x.Docente, x.Creditos }).ToList();
            Enlazar(dgvMat, lista, "Id");
        }
        catch (Exception ex) { Error(ex); }
    }

    private void SeleccionarMateria()
    {
        if (_cargando) return;
        int id = IdDe(dgvMat);
        if (id == 0) return;
        using var db = new AppDbContext();
        var m = db.Materias.AsNoTracking().FirstOrDefault(x => x.Id == id);
        if (m == null) return;
        _matId = m.Id;
        txtCodigo.Text = m.Codigo; txtNombreMat.Text = m.Nombre; txtDocente.Text = m.Docente ?? "";
        numCreditos.Value = Math.Clamp(m.Creditos, (int)numCreditos.Minimum, (int)numCreditos.Maximum);
    }

    private void LimpiarMateria()
    {
        _matId = 0;
        txtCodigo.Clear(); txtNombreMat.Clear(); txtDocente.Clear(); numCreditos.Value = 1;
        _cargando = true; dgvMat.ClearSelection(); dgvMat.CurrentCell = null; _cargando = false;
        txtCodigo.Focus();
    }

    private void GuardarMateria()
    {
        var cod = txtCodigo.Text.Trim(); var nom = txtNombreMat.Text.Trim(); var doc = txtDocente.Text.Trim();
        if (cod == "" || nom == "") { Aviso("Código y nombre son obligatorios."); return; }

        try
        {
            using var db = new AppDbContext();
            if (db.Materias.Any(x => x.Codigo == cod && x.Id != _matId))
            { Aviso("Ya existe una materia con ese código."); return; }

            Materia mat = _matId == 0 ? new Materia() : db.Materias.Find(_matId);
            if (mat == null) { Aviso("La materia no existe."); return; }

            mat.Codigo = cod; mat.Nombre = nom; mat.Docente = doc == "" ? null : doc;
            mat.Creditos = (int)numCreditos.Value;
            if (_matId == 0) db.Materias.Add(mat);
            db.SaveChanges();
        }
        catch (Exception ex) { Error(ex); return; }

        LimpiarMateria(); CargarMaterias(); CargarCombos(); CargarNotas();
    }

    private void EliminarMateria()
    {
        if (_matId == 0) { Aviso("Seleccione una materia de la lista."); return; }
        try
        {
            using var db = new AppDbContext();
            if (db.Notas.Any(n => n.MateriaId == _matId))
            { Aviso("No se puede eliminar: la materia tiene notas registradas."); return; }
            if (!Confirmar("¿Eliminar la materia seleccionada?")) return;
            db.Materias.Where(x => x.Id == _matId).ExecuteDelete();
        }
        catch (Exception ex) { Error(ex); return; }

        LimpiarMateria(); CargarMaterias(); CargarCombos();
    }

    private static void Enlazar(ComboBox c, List<Item> items)
    {
        var anterior = c.SelectedValue;
        c.DataSource = null;
        c.DisplayMember = nameof(Item.Nombre);
        c.ValueMember = nameof(Item.Id);
        c.DataSource = items;
        if (anterior is int id && items.Any(i => i.Id == id)) c.SelectedValue = id;
        else if (items.Count > 0) c.SelectedIndex = 0;
    }

    private void CargarCombos()
    {
        _cargando = true;
        try
        {
            using var db = new AppDbContext();
            var ests = db.Estudiantes.AsNoTracking().OrderBy(e => e.Apellidos).ThenBy(e => e.Nombres)
                         .Select(e => new { e.Id, Nombre = e.Apellidos + " " + e.Nombres }).ToList()
                         .Select(x => new Item(x.Id, x.Nombre)).ToList();
            var mats = db.Materias.AsNoTracking().OrderBy(m => m.Nombre)
                         .Select(m => new { m.Id, m.Nombre }).ToList()
                         .Select(x => new Item(x.Id, x.Nombre)).ToList();

            Enlazar(cmbNotaEst, new List<Item>(ests));
            Enlazar(cmbNotaMat, new List<Item>(mats));
            Enlazar(cmbRepMat, new List<Item>(mats));

            var filtro = new List<Item> { new(0, "(Todas)") };
            filtro.AddRange(mats);
            Enlazar(cmbFiltroMat, filtro);
        }
        catch (Exception ex) { Error(ex); }
        finally { _cargando = false; }
    }

    private void CargarNotas()
    {
        try
        {
            int mid = cmbFiltroMat.SelectedValue is int v ? v : 0;
            using var db = new AppDbContext();
            var lista = db.Notas.AsNoTracking()
                .Where(n => mid == 0 || n.MateriaId == mid)
                .OrderBy(n => n.Materia.Nombre).ThenBy(n => n.Estudiante.Apellidos).ThenBy(n => n.Periodo)
                .Select(n => new
                {
                    n.Id, n.EstudianteId, n.MateriaId,
                    Estudiante = n.Estudiante.Apellidos + " " + n.Estudiante.Nombres,
                    Materia = n.Materia.Nombre, n.Periodo, n.Valor, n.Fecha, n.Observacion
                }).ToList();
            Enlazar(dgvNota, lista, "Id", "EstudianteId", "MateriaId");
            if (dgvNota.Columns.Contains("Fecha")) dgvNota.Columns["Fecha"].DefaultCellStyle.Format = "dd/MM/yyyy";
            if (dgvNota.Columns.Contains("Valor")) dgvNota.Columns["Valor"].DefaultCellStyle.Format = "0.00";
        }
        catch (Exception ex) { Error(ex); }
    }

    private void SeleccionarNota()
    {
        if (_cargando) return;
        int id = IdDe(dgvNota);
        if (id == 0) return;
        using var db = new AppDbContext();
        var n = db.Notas.AsNoTracking().FirstOrDefault(x => x.Id == id);
        if (n == null) return;
        _notaId = n.Id;
        cmbNotaEst.SelectedValue = n.EstudianteId;
        cmbNotaMat.SelectedValue = n.MateriaId;
        cmbPeriodo.SelectedItem = n.Periodo;
        numValor.Value = n.Valor;
        dtpNotaFecha.Value = n.Fecha;
        txtObs.Text = n.Observacion ?? "";
    }

    private void LimpiarNota()
    {
        _notaId = 0;
        if (cmbNotaEst.Items.Count > 0) cmbNotaEst.SelectedIndex = 0;
        if (cmbNotaMat.Items.Count > 0) cmbNotaMat.SelectedIndex = 0;
        cmbPeriodo.SelectedIndex = 0; numValor.Value = 0; dtpNotaFecha.Value = DateTime.Today; txtObs.Clear();
        _cargando = true; dgvNota.ClearSelection(); dgvNota.CurrentCell = null; _cargando = false;
    }

    private void GuardarNota()
    {
        if (cmbNotaEst.SelectedValue is not int estId || cmbNotaMat.SelectedValue is not int matId)
        { Aviso("Seleccione estudiante y materia."); return; }
        var periodo = cmbPeriodo.SelectedItem?.ToString();
        if (string.IsNullOrEmpty(periodo)) { Aviso("Seleccione el periodo."); return; }
        if (numValor.Value < 0 || numValor.Value > 10) { Aviso("La nota debe estar entre 0 y 10."); return; }

        try
        {
            using var db = new AppDbContext();
            if (db.Notas.Any(n => n.Id != _notaId && n.EstudianteId == estId && n.MateriaId == matId && n.Periodo == periodo))
            { Aviso("Ese estudiante ya tiene una nota en esa materia y periodo."); return; }

            Nota nota = _notaId == 0 ? new Nota() : db.Notas.Find(_notaId);
            if (nota == null) { Aviso("La nota no existe."); return; }

            nota.EstudianteId = estId; nota.MateriaId = matId; nota.Periodo = periodo;
            nota.Valor = Math.Round(numValor.Value, 2); nota.Fecha = dtpNotaFecha.Value;
            nota.Observacion = string.IsNullOrWhiteSpace(txtObs.Text) ? null : txtObs.Text.Trim();
            if (_notaId == 0) db.Notas.Add(nota);
            db.SaveChanges();
        }
        catch (Exception ex) { Error(ex); return; }

        LimpiarNota(); CargarNotas();
    }

    private void EliminarNota()
    {
        if (_notaId == 0) { Aviso("Seleccione una nota de la lista."); return; }
        if (!Confirmar("¿Eliminar la nota seleccionada?")) return;
        try
        {
            using var db = new AppDbContext();
            db.Notas.Where(n => n.Id == _notaId).ExecuteDelete();
        }
        catch (Exception ex) { Error(ex); return; }

        LimpiarNota(); CargarNotas();
    }

  
    private void GenerarReporte()
    {
        if (cmbRepMat.SelectedValue is not int matId) { Aviso("Seleccione una materia."); return; }

        try
        {
            using var db = new AppDbContext();
            var mat = db.Materias.AsNoTracking().First(m => m.Id == matId);
            _codigoReporte = mat.Codigo;

            var datos = db.Notas.AsNoTracking().Where(n => n.MateriaId == matId)
                .Select(n => new { n.Estudiante.Cedula, n.Estudiante.Apellidos, n.Estudiante.Nombres, n.Periodo, n.Valor })
                .ToList();

            _filas = datos.GroupBy(x => new { x.Cedula, x.Apellidos, x.Nombres })
                .Select(g =>
                {
                    decimal avg = g.Average(x => x.Valor);
                    decimal? Nota(string p) => g.Where(x => x.Periodo == p).Select(x => (decimal?)x.Valor).FirstOrDefault();
                    return new FilaReporte
                    {
                        Cedula = g.Key.Cedula,
                        Estudiante = g.Key.Apellidos + " " + g.Key.Nombres,
                        Parcial1 = Nota("Parcial 1"), Parcial2 = Nota("Parcial 2"), ExamenFinal = Nota("Examen Final"),
                        Promedio = Math.Round(avg, 2, MidpointRounding.AwayFromZero),
                        Estado = g.Count() < 3 ? "Pendiente" : avg >= 7 ? "Aprobado" : "Reprobado"
                    };
                })
                .OrderBy(f => f.Estudiante, StringComparer.CurrentCulture).ToList();

            dgvRep.DataSource = _filas;
            foreach (var c in new[] { "Parcial1", "Parcial2", "ExamenFinal", "Promedio" })
                if (dgvRep.Columns.Contains(c)) dgvRep.Columns[c].DefaultCellStyle.Format = "0.00";

            if (_filas.Count == 0)
            {
                lblResumen.Text = $"{mat.Codigo} - {mat.Nombre}: no hay notas registradas.";
                return;
            }

            var proms = _filas.Select(f => f.Promedio).ToList();
            lblResumen.Text =
                $"{mat.Codigo} - {mat.Nombre}   |   Estudiantes: {_filas.Count}   |   Promedio general: {Math.Round(proms.Average(), 2):0.00}" +
                $"   |   Máxima: {proms.Max():0.00}   |   Mínima: {proms.Min():0.00}\n" +
                $"Aprobados: {_filas.Count(f => f.Estado == "Aprobado")}   |   " +
                $"Reprobados: {_filas.Count(f => f.Estado == "Reprobado")}   |   " +
                $"Pendientes: {_filas.Count(f => f.Estado == "Pendiente")}";
        }
        catch (Exception ex) { Error(ex); }
    }

    private void ExportarCsv()
    {
        if (_filas.Count == 0) { Aviso("Primero genere el reporte."); return; }
        using var dlg = new SaveFileDialog { Filter = "CSV (*.csv)|*.csv", FileName = $"Reporte_{_codigoReporte}.csv" };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        var sb = new StringBuilder("Cedula;Estudiante;Parcial 1;Parcial 2;Examen Final;Promedio;Estado\n");
        foreach (var f in _filas)
            sb.AppendLine($"{f.Cedula};{f.Estudiante};{f.Parcial1:0.00};{f.Parcial2:0.00};{f.ExamenFinal:0.00};{f.Promedio:0.00};{f.Estado}");
        File.WriteAllText(dlg.FileName, sb.ToString(), new UTF8Encoding(true));
        MessageBox.Show("Reporte exportado correctamente.", "Listo", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
