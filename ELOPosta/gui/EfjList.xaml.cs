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
using System.Data.Entity;
using ELOPosta.db.own;

namespace ELOPosta.gui
{
    /// <summary>
    /// Interaction logic for EfjList.xaml
    /// </summary>
    public partial class EfjList : UserControl, IDisposable
    {
        private db.EloPostaContext _dbContext;
        private bool _dbContextOwner = false;
        private CollectionViewSource EfjEnvelopeListViewSource = null;

        public db.EloPostaContext DbContext {
            get => _dbContext;
            set
            {
                if (_dbContextOwner)
                {
                    _dbContext.Dispose();
                }
                _dbContextOwner = false;
                _dbContext = value;
                using (new WaitCursor())
                {
                    reBind();
                }
            }
        }

        private void reBind()
        {
            _dbContext.Envelopes.Load();
            _dbContext.Documents.Load();
            EfjEnvelopeListViewSource.Source = DbContext.Envelopes.Local;
        }

        private void EfjList_Loaded(object sender, RoutedEventArgs e)
        {
            if(EfjEnvelopeListViewSource.Source == null)
            {
                using (new WaitCursor())
                {
                    reBind();
                }
            }
        }

        public void Dispose()
        {
            if (_dbContext != null && _dbContextOwner)
            {
                _dbContext.Dispose();
            }
        }

        public EfjList()
        {
            InitializeComponent();
            _dbContext = new db.EloPostaContext();
            _dbContextOwner = true;
            EfjEnvelopeListViewSource =
                ((System.Windows.Data.CollectionViewSource)(this.FindResource("EfjEnvelopeListViewSource")));
        }

        private void DeleteCommand_CanExecute(object sender, CanExecuteRoutedEventArgs e)
        {
            e.CanExecute = true;
        }

        private void DeleteCommand_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            e.Handled = true;
        }
    }
}
