using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace AutosProject
{
	public partial class MainWindow : Window
	{
		DispatcherTimer timer;
		Random rnd = new Random();
		bool raceRunning = false;

		public MainWindow()
		{
			InitializeComponent();
			timer = new DispatcherTimer();
			timer.Interval = TimeSpan.FromMilliseconds(40);
			timer.Tick += Timer_Tick;
		}

		private void start_Click(object sender, RoutedEventArgs e)
		{
			if (raceRunning) return;

			MessageBox.Show("3... 2... 1... START!");

			// Autók vissza a startvonalra
			Canvas.SetLeft(HiltiPassat, 20);
			Canvas.SetLeft(VhidSuperb, 20);
			Canvas.SetLeft(Audia2, 20);

			raceRunning = true;
			timer.Start();
		}

		private void Timer_Tick(object sender, EventArgs e)
		{
			// autók mozgatása
			MoveCar(HiltiPassat);
			MoveCar(VhidSuperb);
			MoveCar(Audia2);

			// célvonal pozíció
			double finish = RaceCanvas.ActualWidth - 130; // Button szélesség miatt -130

			CheckWinner(HiltiPassat, finish);
			CheckWinner(VhidSuperb, finish);
			CheckWinner(Audia2, finish);
		}

		private void MoveCar(Button car)
		{
			double current = Canvas.GetLeft(car);
			double speed = rnd.Next(3, 12); // véletlen sebesség

			Canvas.SetLeft(car, current + speed);
		}

		private void CheckWinner(Button car, double finish)
		{
			if (Canvas.GetLeft(car) >= finish && raceRunning)
			{
				timer.Stop();
				raceRunning = false;
				MessageBox.Show($"{car.Content} megnyerte a versenyt!");
			}
		}

		private void HiltiPassat_Click(object sender, RoutedEventArgs e)
		{
			MessageBox.Show("Hilti Passat – 260 lóerő, bitang erős!");
		}
	}
}
