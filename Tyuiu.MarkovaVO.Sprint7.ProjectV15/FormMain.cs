
using Tyuiu.MarkovaVO.Sprint7.ProjectV15.Lib;

namespace Tyuiu.MarkovaVO.Sprint7.ProjectV15
{
    public partial class FormMain : Form
    {
        private DataService _ds = new DataService();
        private Contract[] _contracts = new Contract[0];
        private string _currentFile = "";

        public FormMain()
        {
            InitializeComponent();
        }

        private void buttonLoad_MVO_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                _currentFile = ofd.FileName;
                _contracts = _ds.LoadFromFile(_currentFile);
                ShowTable(_contracts);
            }
        }

        private void buttonSave_MVO_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "CSV files (*.csv)|*.csv";
            sfd.FileName = "contracts.csv";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                _ds.SaveToFile(sfd.FileName, _contracts);
                MessageBox.Show("Данные сохранены!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
        private void ShowTable(Contract[] array)
        {
            dataGridViewContracts_MVO.Rows.Clear();
            dataGridViewContracts_MVO.ColumnCount = 8;

            dataGridViewContracts_MVO.Columns[0].Name = "Шифр";
            dataGridViewContracts_MVO.Columns[1].Name = "Организация";
            dataGridViewContracts_MVO.Columns[2].Name = "Вид договора";
            dataGridViewContracts_MVO.Columns[3].Name = "Сумма";
            dataGridViewContracts_MVO.Columns[4].Name = "Выполнен";

            for (int i = 0; i < array.Length; i++)
            {
                dataGridViewContracts_MVO.Rows.Add(
                    array[i].Code,
                    array[i].Organization,
                    array[i].ContractType,
                    array[i].Amount,
                    array[i].IsCompleted ? "Да" : "Нет"
                );
            }
        }

        private void buttonSearch_MVO_Click(object sender, EventArgs e)
        {
            if (_contracts.Length == 0)
            {
                MessageBox.Show("Сначала загрузите данные!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int column = 0;
            int.TryParse(textBoxNumber_MVO.Text, out column);

            Contract[] filtered = _ds.Search(_contracts, column, textBoxFilter_MVO.Text);
            ShowTable(filtered);
        }

        private void buttonStatistics_MVO_Click(object sender, EventArgs e)
        {
            if (_contracts.Length == 0) return;

            double[] amounts = new double[_contracts.Length];
            for (int i = 0; i < _contracts.Length; i++)
            {
                amounts[i] = _contracts[i].Amount;
            }

            double sum = _ds.GetSum(amounts);
            double avg = _ds.GetAverage(amounts);
            double min = _ds.GetMin(amounts);
            double max = _ds.GetMax(amounts);
            int completed = _ds.GetCompletedCount(_contracts);

            MessageBox.Show(
                $"Количество договоров: {_contracts.Length}\n" +
                $"Выполнено: {completed}\n" +
                $"Сумма: {sum}\n" +
                $"Средняя сумма: {avg}\n" +
                $"Мин. сумма: {min}\n" +
                $"Макс. сумма: {max}",
                "Статистика",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void buttonAbout_MVO_Click(object sender, EventArgs e)
        {
            FormAbout formAbout = new FormAbout();
            formAbout.ShowDialog();
        }
    }

}

