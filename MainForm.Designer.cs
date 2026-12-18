using System.Drawing;
using System.Windows.Forms;

namespace NotasEscolares
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            tabControl = new TabControl();
            tabEst = new TabPage(); tabMat = new TabPage(); tabNota = new TabPage(); tabRep = new TabPage();
            pnlHeader = new Panel(); lblTitulo = new Label(); lblSubtitulo = new Label();

            // ---- Estudiantes ----
            pnlEstTop = new Panel(); dgvEst = new DataGridView();
            lblCedula = new Label(); txtCedula = new TextBox();
            lblNombres = new Label(); txtNombres = new TextBox();
            lblApellidos = new Label(); txtApellidos = new TextBox();
            lblEmail = new Label(); txtEmail = new TextBox();
            lblNacimiento = new Label(); dtpNacimiento = new DateTimePicker();
            chkActivo = new CheckBox();
            btnEstNuevo = new Button(); btnEstGuardar = new Button(); btnEstEliminar = new Button();
            lblBuscarEst = new Label(); txtBuscarEst = new TextBox(); btnBuscarEst = new Button();

            // ---- Materias ----
            pnlMatTop = new Panel(); dgvMat = new DataGridView();
            lblCodigo = new Label(); txtCodigo = new TextBox();
            lblNombreMat = new Label(); txtNombreMat = new TextBox();
            lblDocente = new Label(); txtDocente = new TextBox();
            lblCreditos = new Label(); numCreditos = new NumericUpDown();
            btnMatNuevo = new Button(); btnMatGuardar = new Button(); btnMatEliminar = new Button();
            lblBuscarMat = new Label(); txtBuscarMat = new TextBox(); btnBuscarMat = new Button();

            // ---- Notas ----
            pnlNotaTop = new Panel(); dgvNota = new DataGridView();
            lblNotaEst = new Label(); cmbNotaEst = new ComboBox();
            lblNotaMat = new Label(); cmbNotaMat = new ComboBox();
            lblPeriodo = new Label(); cmbPeriodo = new ComboBox();
            lblValor = new Label(); numValor = new NumericUpDown();
            lblFecha = new Label(); dtpNotaFecha = new DateTimePicker();
            lblObs = new Label(); txtObs = new TextBox();
            btnNotaNuevo = new Button(); btnNotaGuardar = new Button(); btnNotaEliminar = new Button();
            lblFiltroMat = new Label(); cmbFiltroMat = new ComboBox();

            // ---- Reporte ----
            pnlRepTop = new Panel(); pnlRepBottom = new Panel(); dgvRep = new DataGridView();
            lblRepMat = new Label(); cmbRepMat = new ComboBox();
            btnRepGenerar = new Button(); btnRepExportar = new Button(); lblResumen = new Label();

            ((System.ComponentModel.ISupportInitialize)dgvEst).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvMat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvNota).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvRep).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numCreditos).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numValor).BeginInit();
            pnlHeader.SuspendLayout(); tabControl.SuspendLayout(); tabEst.SuspendLayout(); tabMat.SuspendLayout();
            tabNota.SuspendLayout(); tabRep.SuspendLayout();
            pnlEstTop.SuspendLayout(); pnlMatTop.SuspendLayout(); pnlNotaTop.SuspendLayout();
            pnlRepTop.SuspendLayout(); pnlRepBottom.SuspendLayout();
            SuspendLayout();

            // ================= pnlHeader =================
            pnlHeader.Dock = DockStyle.Top; pnlHeader.Height = 62; pnlHeader.Name = "pnlHeader"; pnlHeader.BackColor = Color.FromArgb(33, 62, 107);
            lblTitulo.AutoSize = true; lblTitulo.Name = "lblTitulo"; lblTitulo.Location = new Point(18, 7); lblTitulo.Text = "Sistema de Registro de Notas Escolares";
            lblTitulo.Font = new Font("Segoe UI", 15F, FontStyle.Bold); lblTitulo.ForeColor = Color.White; lblTitulo.BackColor = Color.Transparent;
            lblSubtitulo.AutoSize = true; lblSubtitulo.Name = "lblSubtitulo"; lblSubtitulo.Location = new Point(20, 37); lblSubtitulo.Text = "Estudiantes  •  Materias  •  Notas  •  Reportes";
            lblSubtitulo.Font = new Font("Segoe UI", 9.5F); lblSubtitulo.ForeColor = Color.FromArgb(176, 201, 240); lblSubtitulo.BackColor = Color.Transparent;
            pnlHeader.Controls.Add(lblTitulo); pnlHeader.Controls.Add(lblSubtitulo);

            // ================= tabControl =================
            tabControl.Dock = DockStyle.Fill; tabControl.Name = "tabControl"; tabControl.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            tabControl.DrawMode = TabDrawMode.OwnerDrawFixed; tabControl.SizeMode = TabSizeMode.Fixed; tabControl.ItemSize = new Size(190, 38);
            tabControl.Padding = new Point(14, 6);
            tabControl.Controls.Add(tabEst); tabControl.Controls.Add(tabMat); tabControl.Controls.Add(tabNota); tabControl.Controls.Add(tabRep);
            tabEst.Name = "tabEst"; tabEst.Text = "Estudiantes"; tabEst.Padding = new Padding(3); tabEst.UseVisualStyleBackColor = false; tabEst.BackColor = Color.White;
            tabMat.Name = "tabMat"; tabMat.Text = "Materias"; tabMat.Padding = new Padding(3); tabMat.UseVisualStyleBackColor = false; tabMat.BackColor = Color.White;
            tabNota.Name = "tabNota"; tabNota.Text = "Notas"; tabNota.Padding = new Padding(3); tabNota.UseVisualStyleBackColor = false; tabNota.BackColor = Color.White;
            tabRep.Name = "tabRep"; tabRep.Text = "Reporte por materia"; tabRep.Padding = new Padding(3); tabRep.UseVisualStyleBackColor = false; tabRep.BackColor = Color.White;

            // ================= ESTUDIANTES =================
            pnlEstTop.Dock = DockStyle.Top; pnlEstTop.Height = 175; pnlEstTop.Name = "pnlEstTop"; pnlEstTop.BackColor = Color.FromArgb(228, 238, 255);
            dgvEst.Name = "dgvEst"; dgvEst.Dock = DockStyle.Fill; dgvEst.ReadOnly = true; dgvEst.AllowUserToAddRows = false; dgvEst.AllowUserToDeleteRows = false;
            dgvEst.MultiSelect = false; dgvEst.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvEst.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvEst.RowHeadersVisible = false; dgvEst.BackgroundColor = Color.White; dgvEst.BorderStyle = BorderStyle.None; dgvEst.GridColor = Color.FromArgb(222, 228, 238);
            dgvEst.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; dgvEst.RowTemplate.Height = 28; dgvEst.ColumnHeadersHeight = 34;
            dgvEst.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvEst.EnableHeadersVisualStyles = false; dgvEst.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvEst.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(10, 70, 170); dgvEst.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvEst.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(10, 70, 170); dgvEst.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvEst.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 246, 255);
            dgvEst.DefaultCellStyle.SelectionBackColor = Color.FromArgb(13, 110, 253); dgvEst.DefaultCellStyle.SelectionForeColor = Color.White;
            lblCedula.AutoSize = true; lblCedula.Location = new Point(15, 12); lblCedula.Name = "lblCedula"; lblCedula.Text = "Cédula";
            lblCedula.ForeColor = Color.FromArgb(10, 70, 170); lblCedula.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtCedula.Location = new Point(15, 32); txtCedula.Name = "txtCedula"; txtCedula.Size = new Size(150, 25); txtCedula.BackColor = Color.White; txtCedula.BorderStyle = BorderStyle.FixedSingle; txtCedula.MaxLength = 10;
            lblNombres.AutoSize = true; lblNombres.Location = new Point(180, 12); lblNombres.Name = "lblNombres"; lblNombres.Text = "Nombres";
            lblNombres.ForeColor = Color.FromArgb(10, 70, 170); lblNombres.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtNombres.Location = new Point(180, 32); txtNombres.Name = "txtNombres"; txtNombres.Size = new Size(210, 25); txtNombres.BackColor = Color.White; txtNombres.BorderStyle = BorderStyle.FixedSingle; txtNombres.MaxLength = 80;
            lblApellidos.AutoSize = true; lblApellidos.Location = new Point(405, 12); lblApellidos.Name = "lblApellidos"; lblApellidos.Text = "Apellidos";
            lblApellidos.ForeColor = Color.FromArgb(10, 70, 170); lblApellidos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtApellidos.Location = new Point(405, 32); txtApellidos.Name = "txtApellidos"; txtApellidos.Size = new Size(210, 25); txtApellidos.BackColor = Color.White; txtApellidos.BorderStyle = BorderStyle.FixedSingle; txtApellidos.MaxLength = 80;
            lblEmail.AutoSize = true; lblEmail.Location = new Point(15, 72); lblEmail.Name = "lblEmail"; lblEmail.Text = "Email";
            lblEmail.ForeColor = Color.FromArgb(10, 70, 170); lblEmail.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtEmail.Location = new Point(15, 92); txtEmail.Name = "txtEmail"; txtEmail.Size = new Size(375, 25); txtEmail.BackColor = Color.White; txtEmail.BorderStyle = BorderStyle.FixedSingle; txtEmail.MaxLength = 120;
            lblNacimiento.AutoSize = true; lblNacimiento.Location = new Point(405, 72); lblNacimiento.Name = "lblNacimiento"; lblNacimiento.Text = "Fecha de nacimiento";
            lblNacimiento.ForeColor = Color.FromArgb(10, 70, 170); lblNacimiento.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dtpNacimiento.Location = new Point(405, 92); dtpNacimiento.Name = "dtpNacimiento"; dtpNacimiento.Size = new Size(160, 25); dtpNacimiento.Format = DateTimePickerFormat.Short; dtpNacimiento.CalendarTitleBackColor = Color.FromArgb(13, 110, 253);
            chkActivo.AutoSize = true; chkActivo.Name = "chkActivo"; chkActivo.Text = "Activo"; chkActivo.Checked = true; chkActivo.Location = new Point(585, 95); chkActivo.ForeColor = Color.FromArgb(25, 135, 84); chkActivo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEstNuevo.Location = new Point(15, 130); btnEstNuevo.Name = "btnEstNuevo"; btnEstNuevo.Size = new Size(100, 30); btnEstNuevo.Text = "Nuevo";
            btnEstNuevo.FlatStyle = FlatStyle.Flat; btnEstNuevo.FlatAppearance.BorderSize = 0; btnEstNuevo.UseVisualStyleBackColor = false; btnEstNuevo.Cursor = Cursors.Hand;
            btnEstNuevo.BackColor = Color.FromArgb(108, 117, 125); btnEstNuevo.ForeColor = Color.White; btnEstNuevo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEstNuevo.FlatAppearance.MouseOverBackColor = Color.FromArgb(83, 92, 100); btnEstNuevo.FlatAppearance.MouseDownBackColor = Color.FromArgb(58, 67, 75);
            btnEstGuardar.Location = new Point(125, 130); btnEstGuardar.Name = "btnEstGuardar"; btnEstGuardar.Size = new Size(100, 30); btnEstGuardar.Text = "Guardar";
            btnEstGuardar.FlatStyle = FlatStyle.Flat; btnEstGuardar.FlatAppearance.BorderSize = 0; btnEstGuardar.UseVisualStyleBackColor = false; btnEstGuardar.Cursor = Cursors.Hand;
            btnEstGuardar.BackColor = Color.FromArgb(25, 135, 84); btnEstGuardar.ForeColor = Color.White; btnEstGuardar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEstGuardar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 110, 59); btnEstGuardar.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 85, 34);
            btnEstEliminar.Location = new Point(235, 130); btnEstEliminar.Name = "btnEstEliminar"; btnEstEliminar.Size = new Size(100, 30); btnEstEliminar.Text = "Eliminar";
            btnEstEliminar.FlatStyle = FlatStyle.Flat; btnEstEliminar.FlatAppearance.BorderSize = 0; btnEstEliminar.UseVisualStyleBackColor = false; btnEstEliminar.Cursor = Cursors.Hand;
            btnEstEliminar.BackColor = Color.FromArgb(200, 55, 55); btnEstEliminar.ForeColor = Color.White; btnEstEliminar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnEstEliminar.FlatAppearance.MouseOverBackColor = Color.FromArgb(175, 30, 30); btnEstEliminar.FlatAppearance.MouseDownBackColor = Color.FromArgb(150, 5, 5);
            lblBuscarEst.AutoSize = true; lblBuscarEst.Location = new Point(680, 12); lblBuscarEst.Name = "lblBuscarEst"; lblBuscarEst.Text = "Buscar (cédula, nombre o apellido)";
            lblBuscarEst.ForeColor = Color.FromArgb(10, 70, 170); lblBuscarEst.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtBuscarEst.Location = new Point(680, 32); txtBuscarEst.Name = "txtBuscarEst"; txtBuscarEst.Size = new Size(230, 25); txtBuscarEst.BackColor = Color.White; txtBuscarEst.BorderStyle = BorderStyle.FixedSingle;
            btnBuscarEst.Location = new Point(920, 30); btnBuscarEst.Name = "btnBuscarEst"; btnBuscarEst.Size = new Size(80, 28); btnBuscarEst.Text = "Buscar";
            btnBuscarEst.FlatStyle = FlatStyle.Flat; btnBuscarEst.FlatAppearance.BorderSize = 0; btnBuscarEst.UseVisualStyleBackColor = false; btnBuscarEst.Cursor = Cursors.Hand;
            btnBuscarEst.BackColor = Color.FromArgb(13, 110, 253); btnBuscarEst.ForeColor = Color.White; btnBuscarEst.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBuscarEst.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 85, 228); btnBuscarEst.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 60, 203);
            pnlEstTop.Controls.AddRange(new Control[] { lblCedula, txtCedula, lblNombres, txtNombres, lblApellidos, txtApellidos,
                lblEmail, txtEmail, lblNacimiento, dtpNacimiento, chkActivo, btnEstNuevo, btnEstGuardar, btnEstEliminar,
                lblBuscarEst, txtBuscarEst, btnBuscarEst });
            tabEst.Controls.Add(dgvEst); tabEst.Controls.Add(pnlEstTop);

            // ================= MATERIAS =================
            pnlMatTop.Dock = DockStyle.Top; pnlMatTop.Height = 175; pnlMatTop.Name = "pnlMatTop"; pnlMatTop.BackColor = Color.FromArgb(224, 244, 240);
            dgvMat.Name = "dgvMat"; dgvMat.Dock = DockStyle.Fill; dgvMat.ReadOnly = true; dgvMat.AllowUserToAddRows = false; dgvMat.AllowUserToDeleteRows = false;
            dgvMat.MultiSelect = false; dgvMat.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvMat.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvMat.RowHeadersVisible = false; dgvMat.BackgroundColor = Color.White; dgvMat.BorderStyle = BorderStyle.None; dgvMat.GridColor = Color.FromArgb(222, 228, 238);
            dgvMat.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; dgvMat.RowTemplate.Height = 28; dgvMat.ColumnHeadersHeight = 34;
            dgvMat.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvMat.EnableHeadersVisualStyles = false; dgvMat.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvMat.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(10, 100, 92); dgvMat.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvMat.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(10, 100, 92); dgvMat.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvMat.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(238, 249, 247);
            dgvMat.DefaultCellStyle.SelectionBackColor = Color.FromArgb(13, 148, 136); dgvMat.DefaultCellStyle.SelectionForeColor = Color.White;
            lblCodigo.AutoSize = true; lblCodigo.Location = new Point(15, 12); lblCodigo.Name = "lblCodigo"; lblCodigo.Text = "Código";
            lblCodigo.ForeColor = Color.FromArgb(10, 100, 92); lblCodigo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtCodigo.Location = new Point(15, 32); txtCodigo.Name = "txtCodigo"; txtCodigo.Size = new Size(150, 25); txtCodigo.BackColor = Color.White; txtCodigo.BorderStyle = BorderStyle.FixedSingle; txtCodigo.MaxLength = 10;
            lblNombreMat.AutoSize = true; lblNombreMat.Location = new Point(180, 12); lblNombreMat.Name = "lblNombreMat"; lblNombreMat.Text = "Nombre";
            lblNombreMat.ForeColor = Color.FromArgb(10, 100, 92); lblNombreMat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtNombreMat.Location = new Point(180, 32); txtNombreMat.Name = "txtNombreMat"; txtNombreMat.Size = new Size(300, 25); txtNombreMat.BackColor = Color.White; txtNombreMat.BorderStyle = BorderStyle.FixedSingle; txtNombreMat.MaxLength = 100;
            lblDocente.AutoSize = true; lblDocente.Location = new Point(15, 72); lblDocente.Name = "lblDocente"; lblDocente.Text = "Docente";
            lblDocente.ForeColor = Color.FromArgb(10, 100, 92); lblDocente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtDocente.Location = new Point(15, 92); txtDocente.Name = "txtDocente"; txtDocente.Size = new Size(465, 25); txtDocente.BackColor = Color.White; txtDocente.BorderStyle = BorderStyle.FixedSingle; txtDocente.MaxLength = 100;
            lblCreditos.AutoSize = true; lblCreditos.Location = new Point(500, 72); lblCreditos.Name = "lblCreditos"; lblCreditos.Text = "Créditos";
            lblCreditos.ForeColor = Color.FromArgb(10, 100, 92); lblCreditos.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            numCreditos.Location = new Point(500, 92); numCreditos.Name = "numCreditos"; numCreditos.Size = new Size(80, 25); numCreditos.Minimum = 1; numCreditos.Maximum = 20; numCreditos.Value = 1; numCreditos.BackColor = Color.White;
            btnMatNuevo.Location = new Point(15, 130); btnMatNuevo.Name = "btnMatNuevo"; btnMatNuevo.Size = new Size(100, 30); btnMatNuevo.Text = "Nuevo";
            btnMatNuevo.FlatStyle = FlatStyle.Flat; btnMatNuevo.FlatAppearance.BorderSize = 0; btnMatNuevo.UseVisualStyleBackColor = false; btnMatNuevo.Cursor = Cursors.Hand;
            btnMatNuevo.BackColor = Color.FromArgb(108, 117, 125); btnMatNuevo.ForeColor = Color.White; btnMatNuevo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMatNuevo.FlatAppearance.MouseOverBackColor = Color.FromArgb(83, 92, 100); btnMatNuevo.FlatAppearance.MouseDownBackColor = Color.FromArgb(58, 67, 75);
            btnMatGuardar.Location = new Point(125, 130); btnMatGuardar.Name = "btnMatGuardar"; btnMatGuardar.Size = new Size(100, 30); btnMatGuardar.Text = "Guardar";
            btnMatGuardar.FlatStyle = FlatStyle.Flat; btnMatGuardar.FlatAppearance.BorderSize = 0; btnMatGuardar.UseVisualStyleBackColor = false; btnMatGuardar.Cursor = Cursors.Hand;
            btnMatGuardar.BackColor = Color.FromArgb(25, 135, 84); btnMatGuardar.ForeColor = Color.White; btnMatGuardar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMatGuardar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 110, 59); btnMatGuardar.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 85, 34);
            btnMatEliminar.Location = new Point(235, 130); btnMatEliminar.Name = "btnMatEliminar"; btnMatEliminar.Size = new Size(100, 30); btnMatEliminar.Text = "Eliminar";
            btnMatEliminar.FlatStyle = FlatStyle.Flat; btnMatEliminar.FlatAppearance.BorderSize = 0; btnMatEliminar.UseVisualStyleBackColor = false; btnMatEliminar.Cursor = Cursors.Hand;
            btnMatEliminar.BackColor = Color.FromArgb(200, 55, 55); btnMatEliminar.ForeColor = Color.White; btnMatEliminar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnMatEliminar.FlatAppearance.MouseOverBackColor = Color.FromArgb(175, 30, 30); btnMatEliminar.FlatAppearance.MouseDownBackColor = Color.FromArgb(150, 5, 5);
            lblBuscarMat.AutoSize = true; lblBuscarMat.Location = new Point(680, 12); lblBuscarMat.Name = "lblBuscarMat"; lblBuscarMat.Text = "Buscar (código, nombre o docente)";
            lblBuscarMat.ForeColor = Color.FromArgb(10, 100, 92); lblBuscarMat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtBuscarMat.Location = new Point(680, 32); txtBuscarMat.Name = "txtBuscarMat"; txtBuscarMat.Size = new Size(230, 25); txtBuscarMat.BackColor = Color.White; txtBuscarMat.BorderStyle = BorderStyle.FixedSingle;
            btnBuscarMat.Location = new Point(920, 30); btnBuscarMat.Name = "btnBuscarMat"; btnBuscarMat.Size = new Size(80, 28); btnBuscarMat.Text = "Buscar";
            btnBuscarMat.FlatStyle = FlatStyle.Flat; btnBuscarMat.FlatAppearance.BorderSize = 0; btnBuscarMat.UseVisualStyleBackColor = false; btnBuscarMat.Cursor = Cursors.Hand;
            btnBuscarMat.BackColor = Color.FromArgb(13, 148, 136); btnBuscarMat.ForeColor = Color.White; btnBuscarMat.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnBuscarMat.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 123, 111); btnBuscarMat.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 98, 86);
            pnlMatTop.Controls.AddRange(new Control[] { lblCodigo, txtCodigo, lblNombreMat, txtNombreMat, lblDocente, txtDocente,
                lblCreditos, numCreditos, btnMatNuevo, btnMatGuardar, btnMatEliminar, lblBuscarMat, txtBuscarMat, btnBuscarMat });
            tabMat.Controls.Add(dgvMat); tabMat.Controls.Add(pnlMatTop);

            // ================= NOTAS =================
            pnlNotaTop.Dock = DockStyle.Top; pnlNotaTop.Height = 195; pnlNotaTop.Name = "pnlNotaTop"; pnlNotaTop.BackColor = Color.FromArgb(240, 232, 254);
            dgvNota.Name = "dgvNota"; dgvNota.Dock = DockStyle.Fill; dgvNota.ReadOnly = true; dgvNota.AllowUserToAddRows = false; dgvNota.AllowUserToDeleteRows = false;
            dgvNota.MultiSelect = false; dgvNota.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvNota.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvNota.RowHeadersVisible = false; dgvNota.BackgroundColor = Color.White; dgvNota.BorderStyle = BorderStyle.None; dgvNota.GridColor = Color.FromArgb(222, 228, 238);
            dgvNota.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; dgvNota.RowTemplate.Height = 28; dgvNota.ColumnHeadersHeight = 34;
            dgvNota.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvNota.EnableHeadersVisualStyles = false; dgvNota.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvNota.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(88, 40, 170); dgvNota.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvNota.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(88, 40, 170); dgvNota.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvNota.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 243, 255);
            dgvNota.DefaultCellStyle.SelectionBackColor = Color.FromArgb(124, 58, 237); dgvNota.DefaultCellStyle.SelectionForeColor = Color.White;
            lblNotaEst.AutoSize = true; lblNotaEst.Location = new Point(15, 12); lblNotaEst.Name = "lblNotaEst"; lblNotaEst.Text = "Estudiante";
            lblNotaEst.ForeColor = Color.FromArgb(88, 40, 170); lblNotaEst.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cmbNotaEst.Location = new Point(15, 32); cmbNotaEst.Name = "cmbNotaEst"; cmbNotaEst.Size = new Size(290, 25); cmbNotaEst.DropDownStyle = ComboBoxStyle.DropDownList; cmbNotaEst.FlatStyle = FlatStyle.Flat; cmbNotaEst.BackColor = Color.White;
            lblNotaMat.AutoSize = true; lblNotaMat.Location = new Point(320, 12); lblNotaMat.Name = "lblNotaMat"; lblNotaMat.Text = "Materia";
            lblNotaMat.ForeColor = Color.FromArgb(88, 40, 170); lblNotaMat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cmbNotaMat.Location = new Point(320, 32); cmbNotaMat.Name = "cmbNotaMat"; cmbNotaMat.Size = new Size(230, 25); cmbNotaMat.DropDownStyle = ComboBoxStyle.DropDownList; cmbNotaMat.FlatStyle = FlatStyle.Flat; cmbNotaMat.BackColor = Color.White;
            lblPeriodo.AutoSize = true; lblPeriodo.Location = new Point(565, 12); lblPeriodo.Name = "lblPeriodo"; lblPeriodo.Text = "Periodo";
            lblPeriodo.ForeColor = Color.FromArgb(88, 40, 170); lblPeriodo.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cmbPeriodo.Location = new Point(565, 32); cmbPeriodo.Name = "cmbPeriodo"; cmbPeriodo.Size = new Size(150, 25); cmbPeriodo.DropDownStyle = ComboBoxStyle.DropDownList; cmbPeriodo.FlatStyle = FlatStyle.Flat; cmbPeriodo.BackColor = Color.White;
            lblValor.AutoSize = true; lblValor.Location = new Point(15, 72); lblValor.Name = "lblValor"; lblValor.Text = "Nota (0 - 10)";
            lblValor.ForeColor = Color.FromArgb(88, 40, 170); lblValor.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            numValor.Location = new Point(15, 92); numValor.Name = "numValor"; numValor.Size = new Size(100, 25); numValor.DecimalPlaces = 2; numValor.Minimum = 0; numValor.Maximum = 10; numValor.Increment = 0.1M; numValor.BackColor = Color.White;
            lblFecha.AutoSize = true; lblFecha.Location = new Point(130, 72); lblFecha.Name = "lblFecha"; lblFecha.Text = "Fecha";
            lblFecha.ForeColor = Color.FromArgb(88, 40, 170); lblFecha.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dtpNotaFecha.Location = new Point(130, 92); dtpNotaFecha.Name = "dtpNotaFecha"; dtpNotaFecha.Size = new Size(140, 25); dtpNotaFecha.Format = DateTimePickerFormat.Short; dtpNotaFecha.CalendarTitleBackColor = Color.FromArgb(124, 58, 237);
            lblObs.AutoSize = true; lblObs.Location = new Point(285, 72); lblObs.Name = "lblObs"; lblObs.Text = "Observación";
            lblObs.ForeColor = Color.FromArgb(88, 40, 170); lblObs.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtObs.Location = new Point(285, 92); txtObs.Name = "txtObs"; txtObs.Size = new Size(430, 25); txtObs.BackColor = Color.White; txtObs.BorderStyle = BorderStyle.FixedSingle; txtObs.MaxLength = 250;
            btnNotaNuevo.Location = new Point(15, 140); btnNotaNuevo.Name = "btnNotaNuevo"; btnNotaNuevo.Size = new Size(100, 30); btnNotaNuevo.Text = "Nuevo";
            btnNotaNuevo.FlatStyle = FlatStyle.Flat; btnNotaNuevo.FlatAppearance.BorderSize = 0; btnNotaNuevo.UseVisualStyleBackColor = false; btnNotaNuevo.Cursor = Cursors.Hand;
            btnNotaNuevo.BackColor = Color.FromArgb(108, 117, 125); btnNotaNuevo.ForeColor = Color.White; btnNotaNuevo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNotaNuevo.FlatAppearance.MouseOverBackColor = Color.FromArgb(83, 92, 100); btnNotaNuevo.FlatAppearance.MouseDownBackColor = Color.FromArgb(58, 67, 75);
            btnNotaGuardar.Location = new Point(125, 140); btnNotaGuardar.Name = "btnNotaGuardar"; btnNotaGuardar.Size = new Size(100, 30); btnNotaGuardar.Text = "Guardar";
            btnNotaGuardar.FlatStyle = FlatStyle.Flat; btnNotaGuardar.FlatAppearance.BorderSize = 0; btnNotaGuardar.UseVisualStyleBackColor = false; btnNotaGuardar.Cursor = Cursors.Hand;
            btnNotaGuardar.BackColor = Color.FromArgb(25, 135, 84); btnNotaGuardar.ForeColor = Color.White; btnNotaGuardar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNotaGuardar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 110, 59); btnNotaGuardar.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 85, 34);
            btnNotaEliminar.Location = new Point(235, 140); btnNotaEliminar.Name = "btnNotaEliminar"; btnNotaEliminar.Size = new Size(100, 30); btnNotaEliminar.Text = "Eliminar";
            btnNotaEliminar.FlatStyle = FlatStyle.Flat; btnNotaEliminar.FlatAppearance.BorderSize = 0; btnNotaEliminar.UseVisualStyleBackColor = false; btnNotaEliminar.Cursor = Cursors.Hand;
            btnNotaEliminar.BackColor = Color.FromArgb(200, 55, 55); btnNotaEliminar.ForeColor = Color.White; btnNotaEliminar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnNotaEliminar.FlatAppearance.MouseOverBackColor = Color.FromArgb(175, 30, 30); btnNotaEliminar.FlatAppearance.MouseDownBackColor = Color.FromArgb(150, 5, 5);
            lblFiltroMat.AutoSize = true; lblFiltroMat.Location = new Point(760, 12); lblFiltroMat.Name = "lblFiltroMat"; lblFiltroMat.Text = "Filtrar por materia";
            lblFiltroMat.ForeColor = Color.FromArgb(88, 40, 170); lblFiltroMat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cmbFiltroMat.Location = new Point(760, 32); cmbFiltroMat.Name = "cmbFiltroMat"; cmbFiltroMat.Size = new Size(230, 25); cmbFiltroMat.DropDownStyle = ComboBoxStyle.DropDownList; cmbFiltroMat.FlatStyle = FlatStyle.Flat; cmbFiltroMat.BackColor = Color.White;
            pnlNotaTop.Controls.AddRange(new Control[] { lblNotaEst, cmbNotaEst, lblNotaMat, cmbNotaMat, lblPeriodo, cmbPeriodo,
                lblValor, numValor, lblFecha, dtpNotaFecha, lblObs, txtObs, btnNotaNuevo, btnNotaGuardar, btnNotaEliminar,
                lblFiltroMat, cmbFiltroMat });
            tabNota.Controls.Add(dgvNota); tabNota.Controls.Add(pnlNotaTop);

            // ================= REPORTE =================
            pnlRepTop.Dock = DockStyle.Top; pnlRepTop.Height = 75; pnlRepTop.Name = "pnlRepTop"; pnlRepTop.BackColor = Color.FromArgb(226, 244, 233);
            pnlRepBottom.Dock = DockStyle.Bottom; pnlRepBottom.Height = 80; pnlRepBottom.Name = "pnlRepBottom"; pnlRepBottom.BackColor = Color.FromArgb(18, 95, 60);
            dgvRep.Name = "dgvRep"; dgvRep.Dock = DockStyle.Fill; dgvRep.ReadOnly = true; dgvRep.AllowUserToAddRows = false; dgvRep.AllowUserToDeleteRows = false;
            dgvRep.MultiSelect = false; dgvRep.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgvRep.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRep.RowHeadersVisible = false; dgvRep.BackgroundColor = Color.White; dgvRep.BorderStyle = BorderStyle.None; dgvRep.GridColor = Color.FromArgb(222, 228, 238);
            dgvRep.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal; dgvRep.RowTemplate.Height = 28; dgvRep.ColumnHeadersHeight = 34;
            dgvRep.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRep.EnableHeadersVisualStyles = false; dgvRep.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvRep.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(18, 95, 60); dgvRep.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvRep.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(18, 95, 60); dgvRep.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvRep.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 249, 243);
            dgvRep.DefaultCellStyle.SelectionBackColor = Color.FromArgb(25, 135, 84); dgvRep.DefaultCellStyle.SelectionForeColor = Color.White;
            lblRepMat.AutoSize = true; lblRepMat.Location = new Point(15, 12); lblRepMat.Name = "lblRepMat"; lblRepMat.Text = "Materia";
            lblRepMat.ForeColor = Color.FromArgb(18, 95, 60); lblRepMat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            cmbRepMat.Location = new Point(15, 32); cmbRepMat.Name = "cmbRepMat"; cmbRepMat.Size = new Size(320, 25); cmbRepMat.DropDownStyle = ComboBoxStyle.DropDownList; cmbRepMat.FlatStyle = FlatStyle.Flat; cmbRepMat.BackColor = Color.White;
            btnRepGenerar.Location = new Point(355, 29); btnRepGenerar.Name = "btnRepGenerar"; btnRepGenerar.Size = new Size(140, 32); btnRepGenerar.Text = "Generar reporte";
            btnRepGenerar.FlatStyle = FlatStyle.Flat; btnRepGenerar.FlatAppearance.BorderSize = 0; btnRepGenerar.UseVisualStyleBackColor = false; btnRepGenerar.Cursor = Cursors.Hand;
            btnRepGenerar.BackColor = Color.FromArgb(13, 110, 253); btnRepGenerar.ForeColor = Color.White; btnRepGenerar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRepGenerar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 85, 228); btnRepGenerar.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 60, 203);
            btnRepExportar.Location = new Point(505, 29); btnRepExportar.Name = "btnRepExportar"; btnRepExportar.Size = new Size(130, 32); btnRepExportar.Text = "Exportar CSV";
            btnRepExportar.FlatStyle = FlatStyle.Flat; btnRepExportar.FlatAppearance.BorderSize = 0; btnRepExportar.UseVisualStyleBackColor = false; btnRepExportar.Cursor = Cursors.Hand;
            btnRepExportar.BackColor = Color.FromArgb(25, 135, 84); btnRepExportar.ForeColor = Color.White; btnRepExportar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnRepExportar.FlatAppearance.MouseOverBackColor = Color.FromArgb(0, 110, 59); btnRepExportar.FlatAppearance.MouseDownBackColor = Color.FromArgb(0, 85, 34);
            lblResumen.Name = "lblResumen"; lblResumen.Dock = DockStyle.Fill; lblResumen.Font = new Font("Segoe UI", 10F, FontStyle.Bold); lblResumen.ForeColor = Color.White;
            lblResumen.BackColor = Color.Transparent; lblResumen.Padding = new Padding(12, 8, 8, 8); lblResumen.Text = "Seleccione una materia y pulse \"Generar reporte\".";
            pnlRepTop.Controls.AddRange(new Control[] { lblRepMat, cmbRepMat, btnRepGenerar, btnRepExportar });
            pnlRepBottom.Controls.Add(lblResumen);
            tabRep.Controls.Add(dgvRep); tabRep.Controls.Add(pnlRepBottom); tabRep.Controls.Add(pnlRepTop);

            // ================= Form =================
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 247, 252);
            ClientSize = new Size(1100, 680);
            MinimumSize = new Size(1050, 600);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema de Registro de Notas Escolares";
            Name = "MainForm";
            Controls.Add(tabControl); Controls.Add(pnlHeader);

            ((System.ComponentModel.ISupportInitialize)dgvEst).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvMat).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvNota).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvRep).EndInit();
            ((System.ComponentModel.ISupportInitialize)numCreditos).EndInit();
            ((System.ComponentModel.ISupportInitialize)numValor).EndInit();
            pnlHeader.ResumeLayout(false); pnlHeader.PerformLayout();
            pnlEstTop.ResumeLayout(false); pnlEstTop.PerformLayout();
            pnlMatTop.ResumeLayout(false); pnlMatTop.PerformLayout();
            pnlNotaTop.ResumeLayout(false); pnlNotaTop.PerformLayout();
            pnlRepTop.ResumeLayout(false); pnlRepTop.PerformLayout();
            pnlRepBottom.ResumeLayout(false);
            tabEst.ResumeLayout(false); tabMat.ResumeLayout(false);
            tabNota.ResumeLayout(false); tabRep.ResumeLayout(false);
            tabControl.ResumeLayout(false);
            ResumeLayout(false);
        }
        #endregion

        private Panel pnlHeader; private Label lblTitulo, lblSubtitulo;
        private TabControl tabControl;
        private TabPage tabEst, tabMat, tabNota, tabRep;
        // Estudiantes
        private Panel pnlEstTop; private DataGridView dgvEst;
        private Label lblCedula, lblNombres, lblApellidos, lblEmail, lblNacimiento, lblBuscarEst;
        private TextBox txtCedula, txtNombres, txtApellidos, txtEmail, txtBuscarEst;
        private DateTimePicker dtpNacimiento; private CheckBox chkActivo;
        private Button btnEstNuevo, btnEstGuardar, btnEstEliminar, btnBuscarEst;
        // Materias
        private Panel pnlMatTop; private DataGridView dgvMat;
        private Label lblCodigo, lblNombreMat, lblDocente, lblCreditos, lblBuscarMat;
        private TextBox txtCodigo, txtNombreMat, txtDocente, txtBuscarMat;
        private NumericUpDown numCreditos;
        private Button btnMatNuevo, btnMatGuardar, btnMatEliminar, btnBuscarMat;
        // Notas
        private Panel pnlNotaTop; private DataGridView dgvNota;
        private Label lblNotaEst, lblNotaMat, lblPeriodo, lblValor, lblFecha, lblObs, lblFiltroMat;
        private ComboBox cmbNotaEst, cmbNotaMat, cmbPeriodo, cmbFiltroMat;
        private NumericUpDown numValor; private DateTimePicker dtpNotaFecha; private TextBox txtObs;
        private Button btnNotaNuevo, btnNotaGuardar, btnNotaEliminar;
        // Reporte
        private Panel pnlRepTop, pnlRepBottom; private DataGridView dgvRep;
        private Label lblRepMat, lblResumen; private ComboBox cmbRepMat;
        private Button btnRepGenerar, btnRepExportar;
    }
}
