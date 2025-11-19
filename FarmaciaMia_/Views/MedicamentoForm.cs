using FarmaciaMia_.Controllers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FarmaciaMia_.Views
{
    public partial class MedicamentoForm : Form
    {
        private readonly MedicamentoController _medicamentoController;

        public MedicamentoForm(MedicamentoController medicamentoController)
        {
            InitializeComponent();
            _medicamentoController = medicamentoController;
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {

        }
    }
}
