using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MathNet.Numerics.LinearAlgebra.Double;

namespace MatrixSolver
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                StringBuilder sb = new StringBuilder();
                var culture = CultureInfo.InvariantCulture;

                // 1. инициализация на матрица 
                var matrix = DenseMatrix.OfArray(new double[,]
                {
                    { ParseInput(m11.Text), ParseInput(m12.Text), ParseInput(m13.Text) },
                    { ParseInput(m21.Text), ParseInput(m22.Text), ParseInput(m23.Text) },
                    { ParseInput(m31.Text), ParseInput(m32.Text), ParseInput(m33.Text) }
                });

                var matrix2 = DenseMatrix.OfMatrix(matrix);

                // 2. намиране на детерминантата
                var determinant = matrix.Determinant();
                sb.AppendLine($"Determinant: {determinant.ToString("F2", culture)}");
                sb.AppendLine();

                // 3. инициализация на вектор
                var vector = new DenseVector(new[]
                {
                    ParseInput(v1.Text),
                    ParseInput(v2.Text),
                    ParseInput(v3.Text)
                });

                // 4. решаване на системата от уравнения
                if (Math.Abs(determinant) < 1e-10)
                {
                    sb.AppendLine("Solution: No unique solution (Determinant is 0)");
                }
                else
                {
                    var solution = matrix.Solve(vector);
                    sb.AppendLine("Solution: " + string.Join(", ", solution.Select(x => x.ToString("F2", culture))));
                }
                sb.AppendLine();

                // 5. умножаване на матрицата с число
                double scalar = ParseInput(txtScalar.Text);
                matrix = matrix * scalar;

                sb.AppendLine("Scaled matrix: ");
                for (int i = 0; i < matrix.RowCount; i++)
                {
                    for (int j = 0; j < matrix.ColumnCount; j++)
                    {
                        sb.Append(matrix[i, j].ToString("F2", culture) + "\t");
                    }
                    sb.AppendLine();
                }
                sb.AppendLine();

                // 6. резултат от пресмятанията
                var matrix3 = matrix2 + matrix;
                sb.AppendLine("Matrix Addition Result: ");
                for (int i = 0; i < matrix3.RowCount; i++)
                {
                    for (int j = 0; j < matrix3.ColumnCount; j++)
                    {
                        sb.Append(matrix3[i, j].ToString("F2", culture) + "\t");
                    }
                    sb.AppendLine();
                }

                txtOutput.Text = sb.ToString();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please make sure every box contains a digit in the correct format.", "Input Error");
            }
        }

        private double ParseInput(string text)
        {
            return double.Parse(text.Replace(',', '.'), CultureInfo.InvariantCulture);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            m11.Clear(); m12.Clear(); m13.Clear();
            m21.Clear(); m22.Clear(); m23.Clear();
            m31.Clear(); m32.Clear(); m33.Clear();

            v1.Clear(); v2.Clear(); v3.Clear();
            txtScalar.Clear();
            txtOutput.Clear();
        }

        private void grpInputs_Enter(object sender, EventArgs e)
        {

        }
    }
}
