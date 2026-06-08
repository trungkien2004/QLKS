using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLKS
{
    // Form hiển thị báo cáo hóa đơn qua CrystalReportViewer
    public partial class FormInhoadon : Form
    {
     
        public FormInhoadon()
        {
            InitializeComponent();
        }

        private void FormInhoadon_Load(object sender, EventArgs e)
        {

        }

        private void FormInhoadon_Load_1(object sender, EventArgs e)
        {

        }
        // Hàm nhận báo cáo từ Form1 và hiển thị lên CrystalReportViewer
        public void NapBaoCao(RptHoaDon report)
        {
            crystalReportViewerhoadontt.ReportSource = report;
        }
    }
}
