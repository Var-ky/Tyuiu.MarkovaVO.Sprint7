using System.Diagnostics.Contracts;
using System.Text;

namespace Tyuiu.MarkovaVO.Sprint7.ProjectV15.Lib
{
    public class DataService
    {
        public Contract[] LoadFromFile(string path)
        {
            int count = 0;

            using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
            {
                reader.ReadLine();

                string? line;
                while ((line = reader.ReadLine()) != null)
                {
                    if (line != "")
                    {
                        count++;
                    }
                }
            }

            Contract[] array = new Contract[count];
            int index = 0;

            using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
            {
                reader.ReadLine();

                string? line;
                while ((line = reader.ReadLine()) != null)
                {

                    if (line == "")
                    {
                        continue;
                    }
                    if (string.IsNullOrWhiteSpace(line)) continue;


                    string[] parts = line.Split(';');
                    if (parts.Length < 5)
                    {
                        continue;
                    }
                    Contract contract = new Contract();
                    contract.Code = parts[0];
                    contract.Organization = parts[1];
                    contract.ContractType = parts[2];
                    contract.Amount = Convert.ToDouble(parts[3]);
                    contract.IsCompleted = parts[4] == "Да";

                    array[index] = contract;
                    index++;
                }
            }
            return array;
        }

        public void SaveToFile(string path, Contract[] array)
        {
            using (StreamWriter writer = new StreamWriter(path, false, System.Text.Encoding.UTF8))
            {
                writer.WriteLine("Шифр;Организация;ВидДоговора;Сумма;Выполнен");

                for (int i = 0; i < array.Length; i++)
                {
                    Contract c = array[i];
                    string completed = c.IsCompleted ? "Да" : "Нет";

                    writer.WriteLine(c.Code + ";" + c.Organization + ";" + c.ContractType + ";" + c.Amount + ";" +
                                     completed );
                }
            }
        }

        public double GetSum(double[] numbers)
        {
            double sum = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                sum += numbers[i];
            }
            return Math.Round(sum, 2);
        }

        public double GetAverage(double[] numbers)
        {
            if (numbers.Length == 0)
            {
                return 0;
            }
            return Math.Round(GetSum(numbers) / numbers.Length, 2);
        }

        public double GetMin(double[] numbers)
        {
            if (numbers.Length == 0)
            {
                return 0;
            }

            double min = numbers[0];
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] < min)
                {
                    min = numbers[i];
                }
            }
            return min;
        }

        public double GetMax(double[] numbers)
        {
            if (numbers.Length == 0)
            {
                return 0;
            }

            double max = numbers[0];
            for (int i = 1; i < numbers.Length; i++)
            {
                if (numbers[i] > max)
                {
                    max = numbers[i];
                }
            }
            return max;
        }

        public int GetIndexOf(double[] numbers, double value)
        {
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] == value)
                {
                    return i;
                }
            }
            return -1;
        }

        public int GetCompletedCount(Contract[] array)
        {
            int count = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (array[i].IsCompleted)
                {
                    count++;
                }
            }
            return count;
        }

        public string GetFieldText(Contract c, int column)
        {
            switch (column)
            {
                case 1: return c.Code;
                case 2: return c.Organization;
                case 3: return c.ContractType;
                case 4: return c.Amount.ToString();
                case 5: return c.IsCompleted ? "Да" : "Нет";
                default: return "";
            }
        }

        private bool Matches(Contract c, int column, string text)
        {
            if (column == 0)
            {
                for (int k = 1; k <= 8; k++)
                {
                    if (GetFieldText(c, k).ToLower().Contains(text))
                    {
                        return true;
                    }
                }
                return false;
            }
            return GetFieldText(c, column).ToLower().Contains(text);
        }

        public Contract[] Search(Contract[] array, int column, string text)
        {
            text = text.Trim().ToLower();

            int count = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (Matches(array[i], column, text))
                {
                    count++;
                }
            }

            Contract[] result = new Contract[count];
            int index = 0;
            for (int i = 0; i < array.Length; i++)
            {
                if (Matches(array[i], column, text))
                {
                    result[index] = array[i];
                    index++;
                }
            }
            return result;
        }
    }
}
