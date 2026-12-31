using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TimeSetting_251204.Controls
{
    /// <summary>
    /// Interaction logic for DateTimeSliderControl.xaml
    /// </summary>
    public partial class DateTimeSliderControl : UserControl
    {
        private bool _invalidRangeShown;

        public DateTimeSliderControl()
        {
            InitializeComponent();
            UpdateRange();
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            UpdateRange();
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateRange();
        }

        private void UpdateRange()
        {
            if (StartHourSlider == null || StartMinuteSlider == null ||
                EndHourSlider == null || EndMinuteSlider == null ||
                StartTimeBox == null || EndTimeBox == null ||
                StartDatePicker == null || EndDatePicker == null)
                return;

            // Set start and end time
            int startHour = (int)StartHourSlider.Value;
            int startMinute = (int)StartMinuteSlider.Value;
            int endHour = (int)EndHourSlider.Value;
            int endMinute = (int)EndMinuteSlider.Value;
            StartTimeBox.Text = $"{startHour:D2}:{startMinute:D2}";
            EndTimeBox.Text = $"{endHour:D2}:{endMinute:D2}";

            // Validate the complete date and time range
            if (!StartDatePicker.SelectedDate.HasValue || !EndDatePicker.SelectedDate.HasValue)
            {
                _invalidRangeShown = false;
                return;
            }

            DateTime start = StartDatePicker.SelectedDate.Value.Date.AddHours(startHour).AddMinutes(startMinute);
            DateTime end = EndDatePicker.SelectedDate.Value.Date.AddHours(endHour).AddMinutes(endMinute);

            if (end < start)
            {
                if (!_invalidRangeShown)
                {
                    _invalidRangeShown = true;
                    MessageBox.Show("The end date and time must not be earlier than the start date and time.",
                                    "Invalid time range", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                return;
            }

            _invalidRangeShown = false;
            RangeText.Text = $"Date and time range: {start:dd.MM.yyyy HH:mm} to {end:dd.MM.yyyy HH:mm}";
        }
    }
}
