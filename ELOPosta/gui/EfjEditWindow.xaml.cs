using System.Collections.ObjectModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Data.Entity;
using ELOPosta.db.own;
using System.ComponentModel;

namespace ELOPosta.gui
{
    /// <summary>
    /// Interaction logic for EfjEditWindow.xaml
    /// </summary>
    public partial class EfjEditWindow : Window, INotifyPropertyChanged
    {
        private string _statusMsg;
        public string StatusMsg
        {
            get
            {
                return _statusMsg;
            }
            set
            {
                _statusMsg = value;
                OnPropertyChanged("StatusMsg");
            }
        }

        private db.EloPostaContext _context = null;
        public db.own.Envelope EnvelopeSelected { get; set; }
        private EfjList EfjList { get; set; }
        private EfjEdit EfjEdit { get; set; }

        public EfjEditWindow()
        {
            InitializeComponent();
            DataContext = this;
        }

        private void EfjWindow_Loaded(object sender, RoutedEventArgs e)
        {
            using (new WaitCursor())
            {
                _context = new db.EloPostaContext();
                EfjList = ((EfjList)(this.FindName("EfjList0")));
                EfjEdit = ((EfjEdit)(this.FindName("EfjEdit0")));
                EfjList.EfjListGrid.SelectionChanged += Envelope_Selected;
                EfjList.DbContext = _context;
            }
        }

        private void EfjWindow_Closing(object sender, CancelEventArgs e)
        {
            if (_context != null)
            {
                _context.Dispose();
            }
        }

        private void Envelope_Selected(object sender, RoutedEventArgs e)
        {
            if (sender == EfjList.EfjListGrid && EfjList.EfjListGrid.SelectedItem is db.own.Envelope)
            {
                EnvelopeSelected = EfjList.EfjListGrid.SelectedItem as db.own.Envelope;
                if (EnvelopeSelected == null) return;
                EfjEdit.DocumentGrid.ItemsSource = new ObservableCollection<db.own.Document>(EnvelopeSelected.Documents);
            }
        }

        private void EfjSaveCommand_Executed(object sender, System.Windows.Input.ExecutedRoutedEventArgs e)
        {
            using (new WaitCursor())
            {
                //foreach (var doc in _context.Documents.Local.ToList())
                //{
                //    if (doc.Envelope == null)
                //    {
                //        _context.Documents.Remove(doc);
                //    }
                //}

                try
                {
                    _context.SaveChanges();
                    _context.ChangeTracker.DetectChanges();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hiba a mentés közben", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                // Refresh the grids so the database generated values show up.
                this.EfjList.EfjListGrid.Items.Refresh();
                //this.EfjEdit.DocumentGrid.Items.Refresh();
            }
        }

        private void EfjSaveCommand_CanExecute(object sender, System.Windows.Input.CanExecuteRoutedEventArgs e)
        {
            if (_context != null)
            {
                Application.Current.Dispatcher.Invoke(new Action(() =>
                {
                    StatusMsg = "Connecting to database...";
                }));
                try
                {
                    using (new WaitCursor())
                    {
                        e.CanExecute = _context.ChangeTracker.HasChanges();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error during DB connection test\nApplication exits!", MessageBoxButton.OK, MessageBoxImage.Error);
                    Application.Current.Shutdown();
                }
                StatusMsg = "";
            }
            else
            {
                e.CanExecute = false;
            }
        }
        /// <summary>
        /// standard event handling pattern
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;
        private void OnPropertyChanged(String info)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(info));
            }
        }
    }
}
