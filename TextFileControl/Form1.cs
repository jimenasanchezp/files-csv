using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace TextFileControl
{
    public partial class Form1 : Form
    {
        private List<string[]> csvData;
        private string[] encabezados;
        private bool enModoEdicion = false;
        private int filaSeleccionada = -1;

        public Form1()
        {
            InitializeComponent();
            ConfigurarDataGridView();
        }

        private void ConfigurarDataGridView()
        {
            // Habilitar modo virtual para mejor rendimiento
            dataGridView1.VirtualMode = true;
            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;

            // Optimizaciones de rendimiento
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;

            // Eventos del modo virtual
            dataGridView1.CellValueNeeded += DataGridView1_CellValueNeeded;
            dataGridView1.CellValuePushed += DataGridView1_CellValuePushed;
        }

        private void CargarCSV(string rutaArchivo)
        {
            try
            {
                Cursor = Cursors.WaitCursor;
                //Leer la primera línea 
                string? firstLine = File.ReadLines(rutaArchivo).FirstOrDefault();

                // Validar si el archivo está vacío
                if (string.IsNullOrEmpty(firstLine))
                {
                    MessageBox.Show("El archivo está vacío.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                string[] firstLineColumns = firstLine.Split(',');

                // Leer todas las líneas del CSV
                csvData = File.ReadAllLines(rutaArchivo)
                              .Skip(1) // Saltar encabezado si existe
                              .Select(line => line.Split(','))
                              .ToList();

                // Configurar columnas (ajustar según tu CSV)
                dataGridView1.Columns.Clear();

                for (int i = 0; i < firstLineColumns.Length; i++)
                {
                    dataGridView1.Columns.Add($"Column{i}", firstLineColumns[i]);
                }

                // Establecer número de filas
                dataGridView1.RowCount = csvData.Count;


                MessageBox.Show($"Se cargaron {csvData.Count:N0} registros exitosamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar el archivo: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                Cursor = Cursors.Default;
            }
        }

        private void DataGridView1_CellValueNeeded(object sender,
            DataGridViewCellValueEventArgs e)
        {
            // Solo proporcionar datos cuando se necesiten (virtualización)
            if (csvData != null && e.RowIndex < csvData.Count)
            {
                var row = csvData[e.RowIndex];
                if (e.ColumnIndex < row.Length)
                {
                    e.Value = row[e.ColumnIndex];
                }
            }
        }
        private void DataGridView1_CellValuePushed(object sender, DataGridViewCellValueEventArgs e)
        {
            // Este método es el que guarda lo que escribes en la pantalla dentro de tu lista csvData
            //if (csvData != null && e.RowIndex < csvData.Count)
            //{
            //    var row = csvData[e.RowIndex];
            //    if (e.ColumnIndex < row.Length)
            //    {
            //        row[e.ColumnIndex] = e.Value?.ToString() ?? "";
            //    }
            //}
            // Solo permitimos guardar el cambio si es la fila que decidimos editar
            if (enModoEdicion && e.RowIndex == filaSeleccionada)
            {
                if (csvData != null && e.RowIndex < csvData.Count)
                {
                    csvData[e.RowIndex][e.ColumnIndex] = e.Value?.ToString() ?? "";
                }
            }
        }

        private void LoadFile()
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Archivos CSV|*.csv|Todos los archivos|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    CargarCSV(ofd.FileName);
                }
            }
        }

        private void btnLoadFile_Click(object sender, EventArgs e)
        {
            LoadFile();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Verificamos que haya una fila seleccionada
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un renglón primero.");
                return;
            }

            if (!enModoEdicion)
            {
                // ACTIVAR EDICIÓN
                // Solo permitimos editar una fila a la vez
                enModoEdicion = true;
                filaSeleccionada = dataGridView1.CurrentRow.Index; // Guardamos cuál estamos editando
                dataGridView1.ReadOnly = false; // Desbloqueamos el grid
                // Hacemos todas las demás filas de solo lectura
                btnEdit.Text = "Finalizar";
                MessageBox.Show("Los cambios se aplicarán a las columnas existentes.");
            }
            else
            {
                // FINALIZAR EDICIÓN
                // Desactivamos el modo edición
                enModoEdicion = false;
                filaSeleccionada = -1;
                dataGridView1.ReadOnly = true; // Bloqueamos de nuevo

                btnEdit.Text = "Edit";
                dataGridView1.Refresh(); // Refrescamos la vista
                MessageBox.Show("Edición  finalizada.");
            }


        }

        private void btnGuardar_Click_1(object sender, EventArgs e)
        {

            if (csvData == null || csvData.Count == 0) return;
            // Guardar el archivo CSV editado
            using (SaveFileDialog sfd = new SaveFileDialog())
            {

                sfd.Filter = "Archivo CSV|*.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // Preparamos las líneas para guardar
                        List<string> contenido = new List<string>();

                        // 1. Obtener encabezados de las columnas actuales
                        string headers = string.Join(",", dataGridView1.Columns
                            .Cast<DataGridViewColumn>()
                            .Select(c => c.HeaderText));
                        contenido.Add(headers);

                        // 2. Obtener los datos de csvData (que ya tienen los cambios)
                        foreach (string[] fila in csvData)
                        {
                            contenido.Add(string.Join(",", fila));
                        }

                        File.WriteAllLines(sfd.FileName, contenido);
                        MessageBox.Show("El archivo editado se ha guardado correctamente.");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error al guardar: " + ex.Message);
                    }
                }
            }
        }

            

        private void btnEliminarRenglon_Click(object sender, EventArgs e)
        {
            // Verificamos que haya una fila seleccionada
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Selecciona un renglón primero.");
                return;
            }
            // Obtenemos el índice de la fila a eliminar
            int filaAEliminar = dataGridView1.CurrentRow.Index;
            // Eliminamos la fila de los datos
            csvData.RemoveAt(filaAEliminar);
            // Actualizamos el DataGridView
            dataGridView1.RowCount = csvData.Count;
            dataGridView1.Refresh();
            MessageBox.Show("Renglón eliminado.");

        }

        private void btnNuevoRenglon_Click(object sender, EventArgs e)
        {

            // . Validar que la lista de datos esté inicializada
            if (csvData == null)
            {
                MessageBox.Show("Primero debes cargar un archivo o inicializar los datos.", "Aviso");
                return;
            }

            // . Validar que los campos no estén vacíos (Opcional, pero recomendado)
            if (string.IsNullOrWhiteSpace(txtState.Text) || string.IsNullOrWhiteSpace(txtCity.Text))
            {
                MessageBox.Show("Por favor, completa al menos el Estado y la Ciudad.");
                return;
            }

            // . Crear el nuevo arreglo con el orden exacto de tus columnas del CSV
            // El orden debe coincidir con como se muestran en el DataGridView
            string[] nuevoRenglon = new string[]
            {
txtState.Text,
txtCity.Text,
txtYear.Text,
txtMonth.Text,
txtDay.Text,
txtStoreType.Text,
txtPricePerKilogram.Text
            };

            // . Insertar en la lista de datos (al inicio para verlo rápido)
            // csvData.Insert(0, nuevoRenglon);
            csvData.Add(nuevoRenglon); // Agregar al final para evitar problemas de índices en modo virtual
                                       // Desplazar hacia el nuevo renglón al final

            //// Actualizamos el DataGridView
            dataGridView1.VirtualMode = false;
            dataGridView1.RowCount = csvData.Count;
            dataGridView1.VirtualMode = true;
            //dataGridView1.Refresh();

            //// Desplazar hacia el nuevo renglón al final
            int nuevoIndice = csvData.Count - 1;
            dataGridView1.FirstDisplayedScrollingRowIndex = nuevoIndice;
            dataGridView1.CurrentCell = dataGridView1.Rows[nuevoIndice].Cells[0];

            // . Refrescar la vista y limpiar los campos
            dataGridView1.Refresh();
            LimpiarCampos();

            MessageBox.Show("Registro agregado exitosamente al inicio de la tabla.");
        }
        private void LimpiarCampos()
        {
            txtState.Clear();
            txtCity.Clear();
            txtYear.Clear();
            txtMonth.Clear();
            txtDay.Clear();
            txtStoreType.Clear();
            txtPricePerKilogram.Clear();
            txtState.Focus(); // Pone el cursor de nuevo en el primer campo
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
