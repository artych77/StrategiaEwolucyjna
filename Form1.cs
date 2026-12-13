using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace StrategiaEwolucyjna
{
    public partial class Form1 : Form
    {
        private readonly Random los = new Random();
        private List<PointF> rodzice = new List<PointF>();

        private const int mu = 4;
        private const int lambda = 3;
        private const int rozmiarTurnieju = 2;
        private const double mutacja = 3;
        private const int limitIteracji = 13;

        private int iteracja;

        public Form1()
        {
            InitializeComponent();

            button1.Text = "Losuj";
            button2.Text = "Następna";
            button2.Enabled = false;

            pictureBox1.BackColor = Color.White;
            pictureBox1.Paint += RysujWykres;
            pictureBox1.Resize += (s, e) => pictureBox1.Invalidate();

            dataGridView1.ColumnCount = 5;
            dataGridView1.Columns[0].Name = "Iteracja";
            dataGridView1.Columns[1].Name = "Miejsce";
            dataGridView1.Columns[2].Name = "x1";
            dataGridView1.Columns[3].Name = "x2";
            dataGridView1.Columns[4].Name = "F";

            dataGridView1.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.DefaultCellStyle.Format = "F4";

            dataGridView1.Columns[0].DefaultCellStyle.Format = "0";
            dataGridView1.Columns[1].DefaultCellStyle.Format = "0";

            foreach (DataGridViewColumn kolumna in dataGridView1.Columns)
                kolumna.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        private double Funkcja(PointF p)
        {
            return Math.Sin(p.X * 0.05)
                + Math.Sin(p.Y * 0.05)
                + 0.4 * Math.Sin(p.X * 0.15) * Math.Sin(p.Y * 0.15);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            iteracja = 0;
            rodzice.Clear();

            for (int i = 0; i < mu; i++)
            {
                rodzice.Add(new PointF(
                    (float)(los.NextDouble() * 100),
                    (float)(los.NextDouble() * 100)));
            }

            rodzice.Sort((a, b) => Funkcja(b).CompareTo(Funkcja(a)));

            dataGridView1.Rows.Clear();
            button2.Enabled = true;

            ZapiszWynik();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (rodzice.Count == 0 || iteracja >= limitIteracji) return;

            var potomkowie = new List<PointF>();

            for (int i = 0; i < lambda; i++)
            {
                PointF potomek = Turniej();

                potomek.X = Mutuj(potomek.X);
                potomek.Y = Mutuj(potomek.Y);

                potomkowie.Add(potomek);
            }

            var wspolnaPula = new List<PointF>(rodzice);
            wspolnaPula.AddRange(potomkowie);

            wspolnaPula.Sort(
                (a, b) => Funkcja(b).CompareTo(Funkcja(a)));

            rodzice = wspolnaPula.GetRange(0, mu);

            iteracja++;
            button2.Enabled = iteracja < limitIteracji;

            ZapiszWynik();
        }

        private PointF Turniej()
        {
            var wybrane = new HashSet<int>();
            PointF najlepszy = new PointF();
            double najlepszaOcena = double.NegativeInfinity;

            while (wybrane.Count < rozmiarTurnieju)
            {
                int indeks = los.Next(rodzice.Count);

                if (!wybrane.Add(indeks)) continue;

                PointF kandydat = rodzice[indeks];
                double ocena = Funkcja(kandydat);

                if (ocena > najlepszaOcena)
                {
                    najlepszy = kandydat;
                    najlepszaOcena = ocena;
                }
            }

            return najlepszy;
        }

        private float Mutuj(float wspolrzedna)
        {
            double zmiana = (2 * los.NextDouble() - 1) * mutacja;
            double wynik = wspolrzedna + zmiana;

            return (float)Math.Max(0, Math.Min(100, wynik));
        }

        private void ZapiszWynik()
        {
            for (int i = 0; i < rodzice.Count; i++)
            {
                dataGridView1.Rows.Add(
                    iteracja,
                    i + 1,
                    rodzice[i].X,
                    rodzice[i].Y,
                    Funkcja(rodzice[i]));
            }

            dataGridView1.FirstDisplayedScrollingRowIndex =
                dataGridView1.Rows.Count - mu;

            Text = $"Strategia µ+λ — iteracja {iteracja}, "
                + $"najlepsze F = {Funkcja(rodzice[0]):F4}";

            pictureBox1.Invalidate();
        }

        private void RysujWykres(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(Color.White);

            float bok = Math.Min(
                pictureBox1.ClientSize.Width - 80,
                pictureBox1.ClientSize.Height - 70);

            if (bok <= 0) return;

            Func<double, float> ekranX =
                x => 45 + (float)(x / 100.0) * bok;

            Func<double, float> ekranY =
                y => 20 + (float)((100 - y) / 100.0) * bok;

            for (int x1 = 0; x1 < 100; x1++)
            {
                for (int x2 = 0; x2 < 100; x2++)
                {
                    double wartosc = Funkcja(
                        new PointF(x1 + 0.5f, x2 + 0.5f));

                    double t = (wartosc + 2.4) / 4.8;

                    Color kolor = Color.FromArgb(
                        (int)(255 * t),
                        (int)(255 * t),
                        (int)(255 * (1 - t)));

                    using (var pedzel = new SolidBrush(kolor))
                    {
                        g.FillRectangle(
                            pedzel,
                            ekranX(x1),
                            ekranY(x2 + 1),
                            bok / 100f + 0.5f,
                            bok / 100f + 0.5f);
                    }
                }
            }

            g.DrawRectangle(Pens.Black, 45, 20, bok, bok);

            for (int i = 0; i <= 100; i += 20)
            {
                g.DrawString(i.ToString(), Font, Brushes.Black,
                    ekranX(i) - 10, 25 + bok);

                g.DrawString(i.ToString(), Font, Brushes.Black,
                    12, ekranY(i) - 8);
            }

            g.DrawString("x1", Font, Brushes.Black,
                50 + bok, 20 + bok);

            g.DrawString("x2", Font, Brushes.Black, 25, 2);

            for (int i = 0; i < rodzice.Count; i++)
            {
                float x = ekranX(rodzice[i].X);
                float y = ekranY(rodzice[i].Y);

                Brush kolor = i == 0 ? Brushes.Red : Brushes.White;

                g.FillEllipse(kolor, x - 5, y - 5, 10, 10);
                g.DrawEllipse(Pens.Black, x - 5, y - 5, 10, 10);

                g.DrawString((i + 1).ToString(),
                    Font, Brushes.Black, x + 6, y - 8);
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(
            object sender, DataGridViewCellEventArgs e)
        {
        }
    }
}