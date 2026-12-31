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
    /// Interaction logic for DateTimeComboControl.xaml
    /// </summary>
    public partial class DateTimeComboControl : UserControl
    {
        private bool _invalidRangeShown;

        public DateTimeComboControl()
        {
            InitializeComponent();
        }

        private void TimeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // Set start time
            if (StartHourCombo?.SelectedItem is ComboBoxItem startHour &&
                StartMinuteCombo?.SelectedItem is ComboBoxItem startMinute && StartTimeBox != null)
            {
                StartTimeBox.Text = $"{startHour.Content}:{startMinute.Content}";
            }

            // Set end time
            if (EndHourCombo?.SelectedItem is ComboBoxItem endHour &&
                EndMinuteCombo?.SelectedItem is ComboBoxItem endMinute && EndTimeBox != null)
            {
                EndTimeBox.Text = $"{endHour.Content}:{endMinute.Content}";
            }

            UpdateRange();
        }

        private void DatePicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateRange();
        }

        private void StartTimeBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateRange();
        }

        private void UpdateRange()
        {
            if (StartDatePicker == null || EndDatePicker == null ||
                StartTimeBox == null || EndTimeBox == null || RangeText == null)
                return;

            // Display and validate the complete date and time range
            if (!StartDatePicker.SelectedDate.HasValue || !EndDatePicker.SelectedDate.HasValue ||
                !TimeSpan.TryParse(StartTimeBox.Text, out TimeSpan startTime) ||
                !TimeSpan.TryParse(EndTimeBox.Text, out TimeSpan endTime))
            {
                RangeText.Text = string.Empty;
                _invalidRangeShown = false;
                return;
            }

            DateTime start = StartDatePicker.SelectedDate.Value.Date + startTime;
            DateTime end = EndDatePicker.SelectedDate.Value.Date + endTime;

            if (end < start)
            {
                RangeText.Text = string.Empty;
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
