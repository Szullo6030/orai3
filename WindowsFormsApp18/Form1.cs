using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using WindowsFormsApp18;

namespace WindowsFormsApp18
{
    public partial class Form1 : Form
    {
        List<Auto> kolcsonzesek = new List<Auto>();
        string fajlNev = "kolcsonzesek.csv";

        DataGridView dgv;
        TextBox txtUgyfel, txtRendszam, txtMarka, txtModell, txtNapiDij, txtSzuro;
        DateTimePicker dtMettol, dtMeddig;
        Label lblStats;

        public Form1()
        {
            InitUI();
            Betoltes();
            Frissites();
        }

        void InitUI()
        {
            this.Width = 1100;
            this.Height = 700;

            MenuStrip menu = new MenuStrip();
            var statMenu = new ToolStripMenuItem("Statisztikák");
            statMenu.DropDownItems.Add("Kölcsönzések száma", null, (s, e) => MessageBox.Show(kolcsonzesek.Count.ToString()));
            statMenu.DropDownItems.Add("Legdrágább kölcsönzés", null, Legdragabb);
            statMenu.DropDownItems.Add("Legnépszerűbb márka", null, LegnepszerubbMarka);
            menu.Items.Add(statMenu);
            this.Controls.Add(menu);

            dgv = new DataGridView();
            dgv.Width = 1050;
            dgv.Height = 300;
            dgv.Top = 30;
            dgv.Left = 10;
            this.Controls.Add(dgv);

            int y = 350;

            txtUgyfel = CreateTextBox("Ügyfél", 10, y);
            txtRendszam = CreateTextBox("Rendszám", 150, y);
            txtMarka = CreateTextBox("Márka", 290, y);
            txtModell = CreateTextBox("Modell", 430, y);
            txtNapiDij = CreateTextBox("Napi díj", 570, y);

            dtMettol = new DateTimePicker() { Left = 710, Top = y, Width = 150 };
            dtMeddig = new DateTimePicker() { Left = 870, Top = y, Width = 150 };

            this.Controls.Add(dtMettol);
            this.Controls.Add(dtMeddig);

            Button btnHozzaad = new Button()
            {
                Text = "Hozzáadás",
                Left = 10,
                Top = y + 40,
                Width = 150
            };
            btnHozzaad.Click += Hozzaadas;
            this.Controls.Add(btnHozzaad);

            txtSzuro = new TextBox() { Left = 200, Top = y + 40, Width = 200 };
            this.Controls.Add(txtSzuro);

            Button btnSzures = new Button()
            {
                Text = "Szűrés",
                Left = 420,
                Top = y + 40
            };
            btnSzures.Click += Szures;
            this.Controls.Add(btnSzures);

            lblStats = new Label()
            {
                Left = 10,
                Top = y + 100,
                Width = 1000,
                Height = 100
            };
            this.Controls.Add(lblStats);

            StatisztikaFrissites();
        }

        TextBox CreateTextBox(string placeholder, int x, int y)
        {
            TextBox t = new TextBox() { Left = x, Top = y, Width = 130 };
            t.Text = placeholder;
            this.Controls.Add(t);
            return t;
        }

        void Betoltes()
        {
            if (!File.Exists(fajlNev)) return;

            var sorok = File.ReadAllLines(fajlNev).Skip(1);

            foreach (var sor in sorok)
            {
                var a = sor.Split(';').Select(x => x.Trim('"')).ToArray();

                kolcsonzesek.Add(new Auto(
                    int.Parse(a[0]), // KolcsonzesSzama
                    a[1],            // Ugyfel
                    a[2],            // Rendszam
                    a[3],            // Automarka
                    a[4],            // Automodell
                    decimal.Parse(a[5]), // NapiDij
                    DateTime.Parse(a[6]), // Mettol
                    DateTime.Parse(a[7])  // Meddig
                ));
            }
        }

        void Frissites()
        {
            dgv.DataSource = null;
            dgv.DataSource = kolcsonzesek;
            StatisztikaFrissites();
        }

        void Hozzaadas(object sender, EventArgs e)
        {
            Auto uj = new Auto(
                kolcsonzesek.Max(x => x.KolcsonzesSzama) + 1, // KolcsonzesSzama
                txtUgyfel.Text,                               // Ugyfel
                txtRendszam.Text,                             // Rendszam
                txtMarka.Text,                                // Automarka
                txtModell.Text,                               // Automodell
                decimal.Parse(txtNapiDij.Text),              // NapiDij
                dtMettol.Value,                              // Mettol
                dtMeddig.Value                               // Meddig
            );

            kolcsonzesek.Add(uj);

            File.AppendAllText(fajlNev,
                $"\n\"{uj.KolcsonzesSzama}\";\"{uj.Ugyfel}\";\"{uj.Rendszam}\";\"{uj.Automarka}\";\"{uj.Automodell}\";\"{uj.NapiDij}\";\"{uj.Mettol:yyyy-MM-dd}\";\"{uj.Meddig:yyyy-MM-dd}\"");

            Frissites();
        }

        void Szures(object sender, EventArgs e)
        {
            dgv.DataSource = kolcsonzesek
                .Where(x => x.Ugyfel.ToLower().Contains(txtSzuro.Text.ToLower()))
                .ToList();
        }

        void Legdragabb(object sender, EventArgs e)
        {
            var max = kolcsonzesek.OrderByDescending(x => x.TeljesDij()).First();
            MessageBox.Show($"{max.Ugyfel} - {max.Automarka} {max.Automodell} - {max.TeljesDij()} Ft");
        }

        void LegnepszerubbMarka(object sender, EventArgs e)
        {
            var marka = kolcsonzesek
                .GroupBy(x => x.Automarka)
                .OrderByDescending(g => g.Count())
                .First();

            MessageBox.Show($"{marka.Key} ({marka.Count()} db)");
        }

        void StatisztikaFrissites()
        {
            if (kolcsonzesek.Count == 0) return;

            double atlag = kolcsonzesek.Average(x => (x.Meddig - x.Mettol).Days);
            decimal osszes = kolcsonzesek.Sum(x => x.TeljesDij());
            int dec2025 = kolcsonzesek.Count(x => x.Mettol.Year == 2025 && x.Mettol.Month == 12);

            lblStats.Text =
                $"Átlagos időtartam: {atlag:F2} nap | " +
                $"Összesített díj: {osszes} Ft | " +
                $"2025. december: {dec2025} db";
        }
    }
}