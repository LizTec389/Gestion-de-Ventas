using System;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
namespace Gestion_de_Ventas
{
    public partial class Form1 : Form
    {
        DataTable tablaVentas = new DataTable();
        public Form1()
        {
            InitializeComponent();
            InicializarTabla();
            InicializarCategorias();

        }
        void InicializarTabla()
        {
            tablaVentas.Columns.Add("Producto");
            tablaVentas.Columns.Add("Categoría");
            tablaVentas.Columns.Add("Cantidad", typeof(int));
            tablaVentas.Columns.Add("Precio", typeof(decimal));
            tablaVentas.Columns.Add("Total", typeof(decimal));

            dgvVentas.DataSource = tablaVentas;
        }
        void InicializarCategorias()
        {
            cbCategoria.Items.Add("Electrónica");
            cbCategoria.Items.Add("Accesorios");
            cbCategoria.Items.Add("Papelería");
            cbCategoria.SelectedIndex = 0;
        }

        private void cbCategoria_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void chart1_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            decimal total = nudCantidad.Value * nudPrecio.Value;

            tablaVentas.Rows.Add(
                txtProducto.Text,
                cbCategoria.Text,
                nudCantidad.Value,
                nudPrecio.Value,
                total
            );

            ActualizarGrafica();
            LimpiarCampos();
        }
        void LimpiarCampos()
        {
            txtProducto.Clear();
            nudCantidad.Value = 1;
            nudPrecio.Value = 1;
        }
        void ActualizarGrafica()
        {
            chartVentas.Series.Clear();
            chartVentas.Series.Add("Ventas");

            var resumen = tablaVentas.AsEnumerable()
                .GroupBy(r => r["Categoría"])
                .Select(g => new {
                    Categoria = g.Key.ToString(),
                    Total = g.Sum(x => Convert.ToDecimal(x["Total"]))
                });

            foreach (var item in resumen)
            {
                chartVentas.Series["Ventas"].Points.AddXY(item.Categoria, item.Total);
            }
        }

        private void btnExportar_Click(object sender, EventArgs e)
        {

            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Archivo Excel (*.csv)|*.csv|Archivo PDF (*.pdf)|*.pdf|Archivo TXT (*.txt)|*.txt";
            sfd.Title = "Exportar reporte de ventas";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                string extension = Path.GetExtension(sfd.FileName);

                if (extension == ".csv")
                    ExportarExcel(sfd.FileName);
                else if (extension == ".txt")
                    ExportarTxt(sfd.FileName);
                else if (extension == ".pdf")
                    ExportarPdf(sfd.FileName);

                MessageBox.Show("Reporte exportado correctamente ✅");
            }
            void ExportarExcel(string ruta)
            {
                using (StreamWriter sw = new StreamWriter(ruta))
                {
                    sw.WriteLine("REPORTE DE VENTAS");
                    sw.WriteLine("Jerarquía: Categoría → Producto");
                    sw.WriteLine();

                    sw.WriteLine("Producto,Categoría,Cantidad,Precio,Total");

                    foreach (DataRow row in tablaVentas.Rows)
                    {
                        sw.WriteLine($"{row["Producto"]},{row["Categoría"]},{row["Cantidad"]},{row["Precio"]},{row["Total"]}");
                    }
                }
            }

            void ExportarTxt(string ruta)
            {
                using (StreamWriter sw = new StreamWriter(ruta))
                {
                    sw.WriteLine("REPORTE DE VENTAS");
                    sw.WriteLine("Jerarquía de información");
                    sw.WriteLine("------------------------");

                    foreach (DataRow row in tablaVentas.Rows)
                    {
                        sw.WriteLine(
                            $"Categoría: {row["Categoría"]}\n" +
                            $"  Producto: {row["Producto"]}\n" +
                            $"  Total: ${row["Total"]}\n"
                        );
                    }
                }
            }

            void ExportarPdf(string ruta)
            {
                using (StreamWriter sw = new StreamWriter(ruta))
                {
                    sw.WriteLine("REPORTE PDF DE VENTAS");
                    sw.WriteLine("Jerarquía aplicada");
                    sw.WriteLine("===================");

                    foreach (DataRow row in tablaVentas.Rows)
                    {
                        sw.WriteLine($"{row["Categoría"]} > {row["Producto"]} > ${row["Total"]}");
                    }
                }
            }
        }
    }
}
