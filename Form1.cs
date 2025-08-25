using System.Security.Policy;

namespace Trabajo_Practico_4_y_5__Taller_de_programacion_II
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }



        private void BGenerarFuncion_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TBDesde.Text) || string.IsNullOrWhiteSpace(TBHasta.Text) ||
                !int.TryParse(TBDesde.Text, out int desde) || !int.TryParse(TBHasta.Text, out int hasta))
            {
                MessageBox.Show("Ambos campos deben estar completos y contener solo números.");
                return;
            }

            if (desde >= hasta)
            {
                MessageBox.Show("El valor 'Desde' debe ser menor que 'Hasta'.");
                return;
            }

            RTBLista.Clear();

            for (int i = desde; i <= hasta; i++)
            {
                RTBLista.AppendText(i.ToString() + Environment.NewLine);
            }
        }

        private void BNumerosPares_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TBDesde.Text) || string.IsNullOrWhiteSpace(TBHasta.Text) ||
              !int.TryParse(TBDesde.Text, out int desde) || !int.TryParse(TBHasta.Text, out int hasta))
            {
                MessageBox.Show("Ambos campos deben estar completos y contener solo números.");
                return;
            }
            if (desde >= hasta)
            {
                MessageBox.Show("El valor 'Desde' debe ser menor que 'Hasta'.");
                return;
            }

            RTBLista.Clear();
            for (int i = desde; i <= hasta; i++)
            {
                if (i % 2 == 0)
                {
                    RTBLista.AppendText(i.ToString() + Environment.NewLine);
                }
            }
        }

        private void BNumerosImpares_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TBDesde.Text) || string.IsNullOrWhiteSpace(TBHasta.Text) ||
                 !int.TryParse(TBDesde.Text, out int desde) || !int.TryParse(TBHasta.Text, out int hasta))
            {
                MessageBox.Show("Ambos campos deben estar completos y contener solo números.");
                return;
            }
            if (desde >= hasta)
            {
                MessageBox.Show("El valor 'Desde' debe ser menor que 'Hasta'.");
                return;
            }

            RTBLista.Clear();
            for (int i = desde; i <= hasta; i++)
            {
                if (i % 2 != 0)
                {
                    RTBLista.AppendText(i.ToString() + Environment.NewLine);
                }
            }

        }

        private void BNumerosPrimos_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TBDesde.Text) || string.IsNullOrWhiteSpace(TBHasta.Text) ||
                !int.TryParse(TBDesde.Text, out int desde) || !int.TryParse(TBHasta.Text, out int hasta))
            {
                MessageBox.Show("Ambos campos deben estar completos y contener solo números.");
                return;
            }
            if (desde >= hasta)
            {
                MessageBox.Show("El valor 'Desde' debe ser menor que 'Hasta'.");
                return;
            }

            RTBLista.Clear();
            for (int i = desde; i <= hasta; i++)
            {
                if (i > 1 && Enumerable.Range(2, (int)Math.Sqrt(i) - 1).All(x => i % x != 0))
                {
                    RTBLista.AppendText(i.ToString() + Environment.NewLine);
                }
            }
        }
    }
}
