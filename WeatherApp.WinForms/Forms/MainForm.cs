using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using WeatherApp.WinForms.Models.ViewModels;
using WeatherApp.WinForms.Presenters;
using WeatherApp.WinForms.Services;
using WeatherApp.WinForms.Views;

namespace WeatherApp.WinForms.Forms
{
    public class MainForm : Form, IWeatherView
    {
        private WeatherPresenter _presenter;
        private Panel _contentPanel;
        private Label _statusLabel;
        private Label _updateTimeLabel;
        private Button _refreshButton;

        public MainForm()
        {
            InitializeComponent();
            InitializePresenter();
        }

        private void InitializePresenter()
        {
            var apiClient = new WeatherApiClient();
            _presenter = new WeatherPresenter(this, apiClient);
            _presenter.LoadWeatherAsync().ContinueWith(t =>
            {
                if (t.IsFaulted)
                {
                    ShowError($"Ошибка инициализации: {t.Exception?.Message}");
                }
            }, TaskScheduler.FromCurrentSynchronizationContext());
        }

        private void InitializeComponent()
        {
            Text = "Погодное приложение - Москва";
            Size = new Size(900, 800);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.FromArgb(32, 32, 32);
            Font = new Font("Segoe UI", 10);

            _statusLabel = new Label
            {
                Text = "Готово",
                ForeColor = Color.White,
                Dock = DockStyle.Bottom,
                Height = 30,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 0, 0),
                BackColor = Color.FromArgb(45, 45, 45)
            };

            _updateTimeLabel = new Label
            {
                Text = "",
                ForeColor = Color.Gray,
                Dock = DockStyle.Bottom,
                Height = 25,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 10, 0),
                BackColor = Color.FromArgb(45, 45, 45)
            };

            _refreshButton = new Button
            {
                Text = "Обновить",
                Size = new Size(100, 30),
                Location = new Point(Width - 120, 10),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            _refreshButton.Click += async (s, e) => await _presenter.LoadWeatherAsync();

            _contentPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Padding = new Padding(20)
            };

            Controls.Add(_contentPanel);
            Controls.Add(_refreshButton);
            Controls.Add(_updateTimeLabel);
            Controls.Add(_statusLabel);
        }

        #region IWeatherView Implementation

        public void ShowLoading()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(ShowLoading));
                return;
            }

            _contentPanel.Controls.Clear();
            _contentPanel.Controls.Add(new Label
            {
                Text = "Загрузка данных...",
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 14),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Fill
            });
            _statusLabel.Text = "Загрузка...";
        }

        public void ShowWeather(WeatherViewModel data)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ShowWeather(data)));
                return;
            }

            _contentPanel.Controls.Clear();
            var layout = CreateWeatherLayout(data);
            _contentPanel.Controls.Add(layout);
            _statusLabel.Text = "Данные загружены";
        }

        public void ShowError(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ShowError(message)));
                return;
            }

            _contentPanel.Controls.Clear();
            var errorPanel = CreateErrorPanel(message);
            _contentPanel.Controls.Add(errorPanel);
            _statusLabel.Text = "Ошибка";
        }

        public void ShowLastUpdateTime(DateTime time)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ShowLastUpdateTime(time)));
                return;
            }

            _updateTimeLabel.Text = $"Обновлено: {time:HH:mm:ss}";
        }

        #endregion

        private TableLayoutPanel CreateWeatherLayout(WeatherViewModel vm)
        {
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 5,
                Padding = new Padding(10),
                BackColor = Color.FromArgb(32, 32, 32),
            };
            
            layout.Controls.Add(CreateHeaderPanel(vm), 0, 0);
            layout.Controls.Add(CreateCurrentWeatherPanel(vm), 0, 1);
            layout.Controls.Add(CreateSectionLabel("Почасовой прогноз"), 0, 2);
            layout.Controls.Add(CreateHourlyPanel(vm.HourlyForecast), 0, 3);
            layout.Controls.Add(CreateSectionLabel("Прогноз на 3 дня"), 0, 4);
            layout.Controls.Add(CreateDailyPanel(vm.DailyForecast), 0, 5);

            return layout;
        }

        private Panel CreateDatePanel(WeatherViewModel vm)
        {
            return new Panel
            {
                Height = 70,
                Dock = DockStyle.Top,
                Controls = { 
                    new Label
                    {
                        Text = vm.RetrievedAt.ToShortDateString(),
                        Font = new Font("Segoe UI", 24, FontStyle.Bold),
                        ForeColor = Color.White,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Dock = DockStyle.Top
                    }
                }
            };
        }
        
        private Panel CreateHeaderPanel(WeatherViewModel vm)
        {
            return new Panel
            {
                Height = 70,
                Dock = DockStyle.Fill,
                Controls = { 
                    new Label
                    {
                        Text = vm.LocationDisplay,
                        Font = new Font("Segoe UI", 24, FontStyle.Bold),
                        ForeColor = Color.White,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Dock = DockStyle.Fill
                    }
                }
            };
        }

        private Panel CreateCurrentWeatherPanel(WeatherViewModel vm)
        {
            var card = new Panel
            {
                Width = 200,
                Height = 160,
                BackColor = Color.FromArgb(60, 60, 60),
                Margin = new Padding(5),
                Dock = DockStyle.Top,
                Controls =
                {
                    new Label
                    {
                        Text = vm.TemperatureDisplay,
                        ForeColor = Color.White,
                        TextAlign = ContentAlignment.MiddleCenter,
                        Dock = DockStyle.Top,
                        Height = 30,
                        Font = new Font("Segoe UI", 10, FontStyle.Bold)
                    },
                    new PictureBox
                    {
                        SizeMode = PictureBoxSizeMode.Zoom,
                        ImageLocation = vm.ConditionIconUrl,
                        Dock = DockStyle.Top,
                        Height = 40
                    },
                    new Label
                    {
                        Text = vm.WindDisplay, 
                        ForeColor = Color.LightGray, 
                        TextAlign = ContentAlignment.MiddleCenter,
                        Dock = DockStyle.Bottom,
                        Height = 30,
                        Font = new Font("Segoe UI", 10, FontStyle.Bold)
                    },
                    new Label
                    {
                        Text =  vm.HumidityDisplay, 
                        ForeColor = Color.LightGray, 
                        TextAlign = ContentAlignment.MiddleCenter,
                        Dock = DockStyle.Bottom,
                        Height = 30,
                        Font = new Font("Segoe UI", 10, FontStyle.Bold)
                    },
                    new Label
                    {
                        Text =  Text = $"Ощущается как: {vm.FeelsLikeDisplay}", 
                        ForeColor = Color.LightGray, 
                        TextAlign = ContentAlignment.MiddleCenter,
                        Dock = DockStyle.Bottom,
                        Height = 30,
                        Font = new Font("Segoe UI", 10, FontStyle.Bold)
                    }
                }
            };

            return card;
        }
        
        private Label CreateSectionLabel(string text)
        {
            return new Label
            {
                Text = text,
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = Color.White,
                Dock = DockStyle.Top,
                Height = 40,
                Padding = new Padding(0, 10, 0, 0)
            };
        }
        
        private FlowLayoutPanel CreateHourlyPanel(List<HourlyViewModel> hours)
        {
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Height = 150,
                WrapContents = false,
                BackColor = Color.FromArgb(45, 45, 45),
                Padding = new Padding(10)
            };

            foreach (var hour in hours ?? new List<HourlyViewModel>())
            {
                panel.Controls.Add(CreateHourCard(hour));
            }

            return panel;
        }

        private Panel CreateHourCard(HourlyViewModel hour)
        {
            var card = new Panel
            {
                Width = 100,
                Height = 120,
                BackColor = Color.FromArgb(60, 60, 60),
                Margin = new Padding(5)
            };

            var timeLabel = new Label
            {
                Text = hour.TimeDisplay,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            var tempLabel = new Label
            {
                Text = hour.TemperatureDisplay,
                ForeColor = Color.LightBlue,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 12)
            };

            var icon = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                ImageLocation = hour.ConditionIconUrl,
                Dock = DockStyle.Top,
                Height = 40
            };

            card.Controls.Add(tempLabel);
            card.Controls.Add(icon);
            card.Controls.Add(timeLabel);

            return card;
        }

        private FlowLayoutPanel CreateDailyPanel(List<DailyViewModel> days)
        {
            var panel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                Height = 100,
                BackColor = Color.FromArgb(45, 45, 45),
                Padding = new Padding(20)
            };

            foreach (var day in days ?? new List<DailyViewModel>())
            {
                panel.Controls.Add(CreateDayCard(day));
            }

            return panel;
        }

        private Panel CreateDayCard(DailyViewModel day)
        {
            var card = new Panel
            {
                Width = 150,
                Height = 110,
                BackColor = Color.FromArgb(60, 60, 60),
                Margin = new Padding(5)
            };

            var dateLabel = new Label
            {
                Text = day.DateDisplay,
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };

            var icon = new PictureBox
            {
                SizeMode = PictureBoxSizeMode.Zoom,
                ImageLocation = day.ConditionIconUrl,
                Dock = DockStyle.Top,
                Height = 50
            };

            var tempLabel = new Label
            {
                Text = day.TemperatureRangeDisplay,
                ForeColor = Color.LightGray,
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 30,
                Font = new Font("Segoe UI", 10)
            };
            
            card.Controls.Add(tempLabel);
            card.Controls.Add(icon);
            card.Controls.Add(dateLabel);

            return card;
        }

        private Panel CreateErrorPanel(string message)
        {
            var panel = new Panel { Dock = DockStyle.Fill };
            var label = new Label
            {
                Text = message,
                ForeColor = Color.Red,
                Font = new Font("Segoe UI", 12),
                TextAlign = ContentAlignment.MiddleCenter,
                Dock = DockStyle.Top,
                Height = 50
            };
            var button = new Button
            {
                Text = "Повторить",
                Size = new Size(150, 40),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            button.Click += async (s, e) => await _presenter.LoadWeatherAsync();

            var buttonPanel = new FlowLayoutPanel { Dock = DockStyle.Fill };
            buttonPanel.Controls.Add(button);

            panel.Controls.Add(buttonPanel);
            panel.Controls.Add(label);

            return panel;
        }
    }
}