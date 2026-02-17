using Infragistics.Windows.DataPresenter;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace XamDataGridHeatMap
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        int _rows = 25;
        int _columns = 25;

        public MainWindow()
        {
            InitializeComponent();

            var testData = new ObservableCollection<TestData>();

            for (var i = 0; i < _rows; i++)
            {
                testData.Add(new TestData { Id = "Row" + i });
            }

            this.DataContext = testData;
        }

        Random random = new Random();
        private void xamDataGrid1_InitializeRecord(object sender, Infragistics.Windows.DataPresenter.Events.InitializeRecordEventArgs e)
        {
            if (e.Record is DataRecord)
            {
                var dr = (DataRecord)e.Record;

                for (var i = 0; i < _columns; i++)
                {

                    if (e.Record.Index < 5 && i < 5)
                    {
                        dr.Cells["col" + i].Value = random.Next(0, 4);
                    }
                    else if (e.Record.Index < 10 && i < 10)
                    {
                        dr.Cells["col" + i].Value = random.Next(2, 6);
                    }
                    else if (e.Record.Index < 15 && i < 15)
                    {
                        dr.Cells["col" + i].Value = random.Next(4, 8);
                    }
                    else if (e.Record.Index < 20 && i < 20)
                    {
                        dr.Cells["col" + i].Value = random.Next(6, 10);
                    }
                    else if (e.Record.Index < 25 && i < 25)
                    {
                        dr.Cells["col" + i].Value = random.Next(8, 12);
                    }
                }
            }
        }

        private void xamDataGrid1_FieldLayoutInitialized(object sender, Infragistics.Windows.DataPresenter.Events.FieldLayoutInitializedEventArgs e)
        {
            for (var i = 0; i < _columns; i++)
            {
                var fld = new Field();
                fld.Name = "col" + i;
                fld.Width = new FieldLength(30);
                fld.BindingType = BindingType.Unbound;
                fld.Label = i;

                e.FieldLayout.Fields.Add(fld);
            }
        }

        private void xamDataGrid1_CellActivating(object sender, Infragistics.Windows.DataPresenter.Events.CellActivatingEventArgs e)
        {
            e.Cancel = true;
        }
    }

    public class TestData
    {
        public string? Id { get; set; }
    }

    public class ColorConverter : IValueConverter
    {
        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {

            if (value == null) return null;
            int number;

            if (int.TryParse(value.ToString(), out number))
            {
                if (number < 2)
                {
                    return new BrushConverter().ConvertFrom("#64F9C1");
                }
                else if (number < 5)
                {
                    return new BrushConverter().ConvertFrom("#60EEFF");
                }
                else if (number < 8)
                {
                    return new BrushConverter().ConvertFrom("#5D99FF");
                }
                else if (number < 10)
                {
                    return new BrushConverter().ConvertFrom("#A16EFF");
                }

                return new BrushConverter().ConvertFrom("#FF69A3");
            }

            return Brushes.White;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new InvalidOperationException();
        }
    }
}