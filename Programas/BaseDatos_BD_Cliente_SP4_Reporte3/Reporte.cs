using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Reporting.WinForms;


namespace _20261026_BaseDatos
{
    public partial class Reporte : Form
    {
        private ReportViewer reportviewer1;
        public Reporte(DataTable dt)
        {
            InitializeComponent();
            reportviewer1 = new ReportViewer();
            reportviewer1.Dock = DockStyle.Fill;
            reportviewer1.ProcessingMode = ProcessingMode.Local;
            reportviewer1.ShowPrintButton = true;
            reportviewer1.ShowExportButton = true;
            reportviewer1.ShowRefreshButton = true;
            reportviewer1.ShowZoomControl = true;
            reportviewer1.ZoomMode = ZoomMode.PageWidth;
            this.Controls.Add(reportviewer1);
            reportviewer1.BringToFront();
            reportviewer1.LocalReport.ReportPath = Application.StartupPath + @"\Reporte\cliente.rdlc";
            reportviewer1.LocalReport.SetParameters(new ReportParameter("rp_numero", "338239"));
            ReportDataSource rds = new ReportDataSource("DataSet1", dt);
            reportviewer1.LocalReport.DataSources.Add(rds);
            reportviewer1.RefreshReport();
        }
    }
}
