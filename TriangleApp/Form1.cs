using System;
using System.Windows.Forms;

namespace TriangleApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Triangle triangle1 = new Triangle(3, 4, 5);
            Triangle triangle2 = new Triangle(1, 2, 4);

            listBoxTriangles.Items.Add(triangle1.PrintSides());
            listBoxTriangles.Items.Add($"Существует: {triangle1.IsValid()}");
            listBoxTriangles.Items.Add("");
            listBoxTriangles.Items.Add(triangle2.PrintSides());
            listBoxTriangles.Items.Add($"Существует: {triangle2.IsValid()}");
        }

        public class Triangle
        {
            public double a;
            public double b;
            public double c;

            public Triangle(double a, double b, double c)
            {
                this.a = a;
                this.b = b;
                this.c = c;
            }

            public bool IsValid()
            {
                return (a + b > c) && (a + c > b) && (b + c > a);
            }

            public string PrintSides()
            {
                return $"Стороны: a = {a}, b = {b}, c = {c}";
            }
        }
    }
}