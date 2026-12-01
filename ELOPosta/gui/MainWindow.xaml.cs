using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Collections;
using System.ComponentModel;
using System.Data;
using System.Xml.Linq;
using System.Xml.XPath;
using ELOPosta.config;
using ELOPosta.elo;
using System.Security;
using System.Windows.Controls.Primitives;
using System.Threading.Tasks;
using ELOPosta.postazo;

namespace ELOPosta.gui
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public delegate bool controlFoundItemType(String itemId,String item2Id);

    public partial class MainWindow : Window, INotifyPropertyChanged
    {
        private PostaConfig pconfig;
        /// <summary>
        /// tesztek miatt publikus
        /// </summary>
        public ELOHelper elo;
        private DataTable messagesOut;
        private CollectionViewSource EnvelopeViewSource;
        private DockPanel envelopeHead;
        /// <summary>
        /// tesztek miatt publikus
        /// </summary>
        public IPostazo postazo;
        private const String envelopeField = "Envelope";
        private const String GREENED = "Greened";
        // Create a logger for use in this class
        private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        // NOTE that using System.Reflection.MethodBase.GetCurrentMethod().DeclaringType
        // is equivalent to typeof(LoggingExample) but is more portable
        // i.e. you can copy the code directly into another class without
        // needing to edit the code.
        private static Boolean warningTrackno;
        private RowColorConverter rowColorConverter;
        private string _statusMessage = null;
        private double _progressMax;
        private double _progressValue;
        public static Version VersionText { get; set; }
        /// <summary>
        /// Statusbar Nmessage
        /// </summary>
        public string StatusMessage {
            get
            {
                return _statusMessage;
            }
            set
            {
                Application.Current.Dispatcher.Invoke(new Action(() =>
                {
                    _statusMessage = value;
                    this.OnPropertyChanged("StatusMessage");
                }));
            }
        }
        /// <summary>
        /// Statusbar.progressbar max value
        /// </summary>
        public double ProgressMax
        {
            get
            {
                return _progressMax;
            }
            set
            {
                Application.Current.Dispatcher.Invoke(new Action(() =>
                {
                    _progressMax = value;
                    this.OnPropertyChanged("ProgressMax");
                }));
            }
        }
        /// <summary>
        /// statusbar.progressbar actual value
        /// </summary>
        public double ProgressValue
        {
            get
            {
                return _progressValue;
            }
            set
            {
                Application.Current.Dispatcher.Invoke(new Action(() =>
                {
                    _progressValue = value;
                    this.OnPropertyChanged("ProgressValue");
                }));
            }
        }

        /// <summary>
        /// post_contract_number
        /// </summary>
        public string post_contract_number
        {
            get
            {
                return validated_post_contract_number;
            }
        }
        /// <summary>
        /// post_contract_number
        /// </summary>
        public Visibility efejlVisible
        {
            get
            {
                if (validated_post_contract_number == null)
                {
                    return Visibility.Collapsed;
                }
                return Visibility.Visible;
            }
        }
        private string validated_post_contract_number = "Bevizsgálás alatt";

        private Visibility postakonyvVisible { get; set; }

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

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);
            if(Application.Current != null)
            {
                ProgressMax = 100F;
                ProgressValue = 0F;
                VersionText = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
                StatusMessage = $"EloPosta {VersionText.Major}.{VersionText.Minor}";
            }
        }

        /// <summary>
        /// Ensures the ELO connection is logged out and released when the
        /// window closes, instead of relying on ELOHelper's finalizer.
        /// </summary>
        protected override void OnClosed(EventArgs e)
        {
            elo?.Dispose();
            base.OnClosed(e);
        }

        /// <summary>
        /// konstruktor
        /// Config felolvasása
        /// A megfelelő interfész osztályok (Winpa, Elo, Excel) példányosítása
        /// ELO logon
        /// </summary>
        public MainWindow() : this(new ELOHelper(), new PostazoFactory())
        {
        }

        /// <summary>
        /// Testable constructor: accepts pre-built/mocked dependencies instead
        /// of constructing concrete ELOHelper/IPostazo implementations
        /// internally. The parameterless constructor above is the one WPF's
        /// designer and production startup path use; this one is intended for
        /// unit tests and advanced callers that want to inject fakes.
        /// </summary>
        /// <param name="elo">ELO connection helper to use (already constructed, not yet logged in)</param>
        /// <param name="postazoFactory">factory resolving the IPostazo implementation from config</param>
        public MainWindow(ELOHelper elo, IPostazoFactory postazoFactory)
        {
            this.elo = elo ?? throw new ArgumentNullException(nameof(elo));
            if (postazoFactory == null) throw new ArgumentNullException(nameof(postazoFactory));

            try
            {
                DataContext = this;
                processCmdLine();
                pconfig = PostaConfig.getPostaConfig(this);
                rowColorConverter = new RowColorConverter();
                warningTrackno = false;

                postazo = postazoFactory.Create(pconfig, out Visibility resolvedVisibility);
                postakonyvVisible = resolvedVisibility;

                if (!elo.login(pconfig))
                {
                    log.Error("Can't log in to ELO");
                    MessageBox.Show("Az ELO csatlakozás sikertelen");
                    throw new SecurityException("Server not available!\nExiting");
                }
                else
                {
                    log.Debug("MainWindow");
                    InitializeComponent();
                    EnvelopeViewSource = (CollectionViewSource)FindResource("EnvelopeViewSource");
                    setButtons();
                }
            }
            catch (Exception ex)
            {
                log.Error("Init error", ex);
                MessageBox.Show(ex.Message, "A program indítása sikertelen", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Gombok láthatóságának beállítása Config alapján
        /// </summary>
        private void setButtons()
        {
            if (pconfig.hasControlfield)
            {
                XElement controlField = pconfig.ControlField;
                if (controlField != null && !String.IsNullOrWhiteSpace(controlField.Attribute("text").Value))
                {
                    button5.Visibility = Visibility.Visible;
                    btnexport.IsEnabled = elo.chkGreens();
                }
                else
                {
                    button5.Visibility = Visibility.Hidden;
                    btnexport.IsEnabled = true;
                }
            }
        }
        
        /// <summary>
        /// Parancssor felolvasása
        /// Jelszó titkosításhoz
        /// </summary>
        private void processCmdLine() {
            for(int i = 0; i<Environment.GetCommandLineArgs().Length; i++)
            {
                if(Environment.GetCommandLineArgs()[i] == "encrypt")
                {
                    String epwd = PwdHandler.encrypt(Environment.GetCommandLineArgs()[++i]);
                    MessageBox.Show("Encrypted password: " + epwd);
                    System.Windows.Clipboard.SetText(epwd);
                    this.Close();
                }
            }
        }

        /// <summary>
        /// GUI DataGrid inicializása
        /// oszlopok létrehozása Config alapján
        /// </summary>
        private void initGridColumns()
        {
            ELOdataGrid.BeginInit();
            foreach (PostaConfigField pcf in pconfig.fields)
            {
                switch (pcf.Visible)
                {
                    case "Detail":
                        ELOdataGrid.Columns.Add(new DataGridTextColumn
                        {
                            Header = String.IsNullOrEmpty(pcf.VisibleName) ? pcf.ELOName : pcf.VisibleName,
                            Binding = new Binding(string.Format("[{0}]", pcf.ELOName))
                        });
                        break;
                    case "False":
                        ELOdataGrid.Columns.Add(new DataGridTextColumn
                        {
                            Header = String.IsNullOrEmpty(pcf.VisibleName) ? pcf.ELOName : pcf.VisibleName,
                            Binding = new Binding(string.Format("[{0}]", pcf.ELOName)),
                            Visibility = Visibility.Hidden
                        });
                        break;
                    case "Group":
                    case "True":
                        ELOdataGrid.Columns.Add(new DataGridTextColumn
                        {
                            Header = String.IsNullOrEmpty(pcf.VisibleName) ? pcf.ELOName : pcf.VisibleName,
                            Binding = new Binding(string.Format("[{0}]", pcf.ELOName)),
                            Visibility = Visibility.Hidden
                        });
                        CollectionViewSource cvGrid = (CollectionViewSource)FindResource("EnvelopeViewSource");
                        if (cvGrid != null && pcf.Visible == "Group")
                        {
                            cvGrid.GroupDescriptions.Add(new PropertyGroupDescription(pcf.ELOName));
                        }
                        break;
                }
            }
            ELOdataGrid.EndInit();
        }

        /// <summary>
        /// Gyűjt gomb
        /// ELO keresés -> belső tábla ->DataGridView
        /// AutoJoin, a Küldeménkezelők leveleihez
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public async void button1_Click(object sender, RoutedEventArgs e)
        {
            //ELOHelper keresés
            StatusMessage = "ELO lekérdezés ...";
            ProgressMax = 0F;
            ProgressValue = 0F;
            using (new WaitCursor())
            {
                try
                {
                    button1.IsEnabled = false;
                    StatusMessage = "ELO lekérdezés";
                    if (await elo.getOutboxMessages(this))
                    {
                        messagesOut = elo.myTable;
                        StatusMessage = "Eredmények feldolgozása";
                        CollectionViewSource provider = (CollectionViewSource)FindResource("EnvelopeViewSource");
                        provider.Source = messagesOut.DefaultView;
                        await Task.Run(() =>
                        {
                            this.Dispatcher.Invoke(() =>
                            {
                                autoJoin();
                                btnexport.IsEnabled = elo.chkGreens();
                                StatusMessage = "";
                            });
                            
                        });
                    }
                }
                catch (Exception exc)
                {
                    StatusMessage = exc.Message;
                }
            }
        }

        /// <summary>
        /// DataRowView -> DataRow
        /// </summary>
        /// <param name="from"></param>
        /// <returns></returns>
        private IList<DataRow> SelectionList2DataRowList(IList from)
        {
            IList<DataRow> ret = new List<DataRow>();
            foreach (DataRowView elem in from)
            {
                try
                {
                    if (elem.Row.GetType() == typeof(DataRow))
                    {
                        ret.Add(elem.Row);
                    }
                }
                catch
                {
                    log.Warn("MainWindow.SelectionList2DataRow failed");
                }
            }
            return ret;
        }

        /// <summary>
        /// Join gomb
        /// Iratok közös borítékba
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, RoutedEventArgs e)
        {
            JoinAction();
            e.Handled=true;
        }

        /// <summary>
        /// Postázás gomb
        /// Végigmegy a belső táblán és a két interfész oldal segítségével áttölti az adatokat, 
        /// majd "processing" állapotba helyezi az ELO doksikat
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void btnexport_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                StatusMessage = "Postakönyv készül";
                ProgressMax = elo.myTable.Rows.Count;
                ProgressValue = 0;
                Mouse.OverrideCursor = Cursors.Wait;
                //log.Info("Export table setup");
                //DataTable envelopesOut = new DataTable();
                ////foreach (DataColumn c in (EnvelopeViewSource.Source as DataTable).Columns)
                //foreach (DataColumn c in (elo.myTable).Columns)
                //{
                //    envelopesOut.Columns.Add(new DataColumn(c.ColumnName, c.DataType));
                //}
                //log.Info("Export table fill");
                String lastValue = null;
                String logID = "";
                string trackno = "";
                Int64 newID = -1;
                //foreach (DataRow sor in (EnvelopeViewSource.Source as DataTable).Select("", envelopeField))
                foreach (DataRow sor in (elo.myTable).Select("", envelopeField))
                {
                    ProgressValue++;
                    if (lastValue == null || !(ColumnEqual(lastValue, (String)sor[envelopeField])))
                    {
                        lastValue = (String)sor[envelopeField];
                        try
                        {
                            await Task.Run(() =>
                            {
                                //issue #1266 2013.10.23
                                XElement envelopeAggregateField = pconfig.getPConfig().Element("Postazo").Element("Fields").Elements().First(x => x.Attribute("onSendingJoinMultiEnvelope") != null);
                                string envelopeAggregateFieldName = envelopeAggregateField.Attribute("ELOName").Value;
                                string onSendingJoinMultiEnvelope = envelopeAggregateField.Attribute("onSendingJoinMultiEnvelope").Value;
                                log.Debug("Processing letters of envelope #" + lastValue);
                                DataRow[] envelopeLetters = elo.getLettersOfEnvelope(UInt32.Parse(lastValue));
                                log.Debug("Letters in envelope: " + envelopeLetters.Length);
                                string envelopeAggregate = null;
                                if (envelopeLetters.Length > 1)
                                {
                                    foreach (DataRow es in envelopeLetters)
                                    {
                                        if (envelopeAggregate == null)
                                        {
                                            envelopeAggregate = "";
                                        }
                                        else
                                        {
                                            envelopeAggregate += onSendingJoinMultiEnvelope;
                                        }
                                        envelopeAggregate += "" + es.Field<string>(envelopeAggregateFieldName);
                                    }
                                }
                                newID = postazo.addRecord(sor, envelopeAggregate);

                                //issue #1266 /

                                String IDField = pconfig.fields.First(x => x.eloUniqueKey).ELOName;
                                try
                                {
                                    logID = sor.Field<string>(IDField);
                                }
                                catch (Exception)
                                {
                                    log.Error("ID field not found");
                                }
                                log.Debug("Pushing record " + logID);
                                if (elo.setStatusSending(logID, newID, null))
                                {
                                    elo.DeleteRow(sor);
                                }
                            });
                        }
                        catch (Exception ex)
                        {
                            log.Warn("Sikertelen Postázó addRecord művelet: " + ex);
                        }
                    }
                    else if (ColumnEqual(lastValue, (String)sor[envelopeField]))
                    //boríték további levelei
                    {
                        try
                        {
                            String IDField = pconfig.fields.First(x => x.eloUniqueKey).ELOName;
                            //pconfig.getPConfig().Element("Postazo").Element("Fields").Elements().First<XElement>(ELOHelper.FindWinPaIDItem).Attribute("ELOName").Value;
                            logID = sor.Field<string>(IDField);
                        }
                        catch (Exception)
                        {
                            log.Error("ID field not found");
                        }
                        try
                        {
                            log.Debug("Setting status " + logID);
                            if (elo.setStatusSending(logID, newID, trackno))
                            {
                                elo.DeleteRow(sor);
                            }

                        }
                        catch (Exception ex)
                        {
                            log.Warn("Sikertelen Postázó addRecord2 művelet: " + ex);
                        }
                    }
                }
                if (postazo != null)
                {
                    StatusMessage = "Mentés..";
                    postazo.saveandclose();
                    StatusMessage = "Ready";
                }
                log.Info("Export done");
                //ELOdataGrid.Items.Refresh();
            }
            catch (EfjAttributeException ee)
            {
                log.Info("Export failed", ee);
            }
            catch (Exception ex)
            {
                StatusMessage = "Hiba a mentés közben";
                log.Error("Export failed", ex);
            }
            finally
            {
                autoJoin();
                ELOdataGrid.Items.Refresh();
                Mouse.OverrideCursor = null;
            }
        }

        /// <summary>
        /// DELEGATE
        /// oszlopok sorrendjéhez
        /// </summary>
        /// <param name="A"></param>
        /// <param name="B"></param>
        /// <returns></returns>
        private bool ColumnEqual(object A, object B)
        {

            // Compares two values to see if they are equal. Also compares DBNULL.Value.
            // Note: If your DataTable contains object fields, then you must extend this
            // function to handle them in a meaningful way if you intend to group on them.

            if (A == DBNull.Value && B == DBNull.Value) //  both are DBNull.Value
                return true;
            if (A == DBNull.Value || B == DBNull.Value) //  only one is DBNull.Value
                return false;
            return (A.Equals(B));  // value type standard comparison
        }

        /// <summary>
        /// Join művelet
        /// Irat közös borítékba helyezése
        /// </summary>
        private void JoinAction()
        {
                    elo.joinGroup(SelectionList2DataRowList(ELOdataGrid.SelectedItems), true);
                    CollectionViewSource Source = (CollectionViewSource)FindResource("EnvelopeViewSource");
                    Source.View.Refresh();
                    ELOdataGrid.Items.Refresh();
        }

        /// <summary>
        /// Sor törlése művelet
        /// Irat törlése a belső táblából
        /// </summary>
        private void DeleteRowsAction()
        {
            elo.DeleteRows(SelectionList2DataRowList(ELOdataGrid.SelectedItems));
            //CollectionViewSource Source = (CollectionViewSource)FindResource("EnvelopeViewSource");
            //Source.View.Refresh();
            //ELOdataGrid.Items.Refresh();
        }

        //private void DeleteNotGreenedRowsAction(object sender, RoutedEventArgs e)
        //{
        //    e.Handled = true;
        //    ELOdataGrid.Items.Refresh();
        //}

        /// <summary>
        /// Split gomb
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click(object sender, RoutedEventArgs e)
        {
            SplitAction();
            e.Handled = true;
        }

        /// <summary>
        /// A Split művelet
        /// Irat kivétele borítékból
        /// </summary>
        private void SplitAction()
        {
                    elo.splitGroup(SelectionList2DataRowList(ELOdataGrid.SelectedItems));
                    CollectionViewSource Source = (CollectionViewSource)FindResource("EnvelopeViewSource");
                    Source.View.Refresh();
                    ELOdataGrid.Items.Refresh();
        }

        /// <summary>
        /// Oszlopok inicializásása
        /// SelectionMode := Extended
        /// SelectionUnit := FullRow
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Grid_Loaded(object sender, RoutedEventArgs e)
        {
            initGridColumns();
            ELOdataGrid.SelectionMode = DataGridSelectionMode.Extended;
            ELOdataGrid.SelectionUnit = DataGridSelectionUnit.FullRow;
            ELOdataGrid.EnableRowVirtualization = true;
            ELOdataGrid.CellEditEnding += new EventHandler<DataGridCellEditEndingEventArgs>(ELOdataGrid_CellEditEnding);
        }

        private void ELOdataGrid_CellEditEnding(object sender, DataGridCellEditEndingEventArgs e)
        {
            try
            {
                e.Row.ApplyTemplate();
            }
            catch (Exception)
            {
            }
            
        }

        /// <summary>
        /// Grouping Stílus beállítása
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DockPanel_Loaded(object sender, RoutedEventArgs e)
        {
            envelopeHead = (DockPanel)sender;
            Style gs = (Style)FindResource("EnvelopeGroupingStyle");
            if (gs != null && envelopeHead != null)
            {
                foreach (PostaConfigField pcf in pconfig.fields)
                {
                    if (pcf.Visible == "True" || pcf.Visible == "Group")
                    {
                        TextBox tb = new TextBox();
                        DependencyProperty textProp = TextBox.TextProperty;
                        if (!BindingOperations.IsDataBound(tb, textProp))
                        {
                            Binding b = new Binding("Items[0]."+pcf.ELOName);
                            BindingOperations.SetBinding(tb, textProp, b);
                        }
                        envelopeHead.Children.Add(tb);
                    }
                }
            }
        }

        /// <summary>
        /// Megynomott gomb alapján
        /// Join
        /// Split
        /// Delete
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ELOdataGrid_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.OemPlus)
            {
                using (new WaitCursor())
                    JoinAction();
                setButtons();
                e.Handled = true;
            }
            if (e.Key == Key.OemMinus)
            {
                using (new WaitCursor())
                    SplitAction();
                setButtons();
                e.Handled = true;
            }
            if (e.Key == Key.Delete)
            {
                using (new WaitCursor())
                {
                    DeleteRowsAction();
                }
                setButtons();
                e.Handled = true;
            }
            //            ELOdataGrid.Items.Refresh();
        }

        /// <summary>
        /// postázva gomb
        /// select where status=2; set ELO data; set status =3
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button4_Click(object sender, RoutedEventArgs e)
        {
            DataTable envelopesSent = new DataTable();
            try
            {
                int done = 0;
                int nrows = 0;
                envelopesSent = postazo.sent();
                foreach (DataRow sor in envelopesSent.Rows)
                {
                    nrows++;
                    String sentobjid = postazo.getObjId(sor);
                    if (sentobjid != null && elo.setStatusSent(sentobjid,sor))
                    {
                        done++;
                        postazo.sentConfirmed(sor.Field<int>("id"));
                        ELOPosta.db.LogDb.getLogDb().logEvent(ELOPosta.db.LogDb.LogdbEventType.SentEnvelope, sor);
                    }
                }
                MessageBox.Show(String.Format("A postázási adatok visszaírásra kerültek az ELO-ba. ({0}/{1})", nrows, done), "ELOPosta");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, ex.Source);
                //throw;
            }
        }

        /// <summary>
        /// Ellenőrzés gomb
        /// Dialog a képernyőre
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button5_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (pconfig.hasControlfield)
                {
                    string eloField = pconfig.ControlField.Attribute("text").Value;
                    if (String.IsNullOrWhiteSpace(eloField)) 
                        return;
                    string tracknoField = pconfig.getPConfig().XPathEvaluate("string(/Postazo/ControlField/@TRACKNO)") as string;
                    ControlForm r = new ControlForm(this.controlFoundItem, eloField, tracknoField);
                    r.Show(null); // ShowDialog();
                    btnexport.IsEnabled = elo.chkGreens();
                }
            }
            catch (Exception ex)
            {
                log.Error("Greens button", ex);
                return;
            }
        }

        /// <summary>
        /// CALLBACK
        /// Az Ellenőrzés funkció által kikeresett sor és mögöttes logika
        /// Ha nem zöldíthető akkor TRACKNO is kell
        /// </summary>
        /// <param name="itemId"></param>
        /// <param name="trackno"></param>
        /// <returns></returns>
        public Boolean controlFoundItem(String itemId, String trackno)
        {
            //MessageBox.Show("ItemID: " + itemId + " trackno: " + trackno);
            log.Info("Starting controlFoundItem");
            Boolean ret = false;
            try
            {
                String cfgControlFieldText;
                String cfgControlFieldExcludeName;
                String cfgControlFieldTrackNoUpdatesServiceFrom;
                String cfgControlFieldTrackNoUpdatesServiceTo;
                String cfgControlFieldTrackNoUpdatesServiceFieldName;
                //String cfgTrackNoField;
                List<String> cfgControlFieldExcludeValues;
                try
                {
                    cfgControlFieldText = pconfig.getPConfig().Element("Postazo").Element("ControlField").Attribute("text").Value;
                    //cfgTrackNoField = pconfig.getPConfig().Element("Postazo").Element("ControlField").Attribute("TRACKNO").Value;
                    cfgControlFieldExcludeName = pconfig.getPConfig().Element("Postazo").Element("ControlField").Attribute("EXCLUDEFIELDNAME").Value;
                    cfgControlFieldExcludeValues = pconfig.getPConfig().Element("Postazo").Element("ControlField").Attribute("EXCLUDEVALUES").Value.Split(',').ToList<String>();
                    cfgControlFieldTrackNoUpdatesServiceFrom = pconfig.getPConfig().Element("Postazo").Element("ControlField").Attribute("TrackNoUpdatesServiceFrom").Value;
                    cfgControlFieldTrackNoUpdatesServiceTo = pconfig.getPConfig().Element("Postazo").Element("ControlField").Attribute("TrackNoUpdatesServiceTo").Value;
                    cfgControlFieldTrackNoUpdatesServiceFieldName = pconfig.getPConfig().Element("Postazo").Element("ControlField").Attribute("TrackNoUpdatesServiceFieldName").Value;
                    log.Debug("looking for " + itemId);
                    foreach (System.Data.DataRowView sItem in ELOdataGrid.Items.SourceCollection)
                    {
                        if (sItem.Row.Field<String>(cfgControlFieldText).Equals(itemId))
                        {
                            ELOdataGrid.UpdateLayout();
                            ELOdataGrid.ScrollIntoView(sItem);
                            ELOdataGrid.SelectedItem = sItem;
                            ELOdataGrid.UpdateLayout();
                            /* switching focus ruined the control-dialog focus
                            DataGridRow row = ELOdataGrid.ItemContainerGenerator.ContainerFromItem(sItem) as DataGridRow;
                            if (row != null)
                            {
                                DataGridCell c = GetCell(ELOdataGrid, row, 1);
                                if (c != null)
                                {
                                    c.Focus();
                                }
                            }
                            */
                            log.Debug("found " + itemId);
                            ret = true;
                            //MessageBox.Show(sItem.Row.Field<String>(cfgControlFieldText));
                        }
                    }
                }
                catch(Exception e)
                {
                    MessageBox.Show(e.Message + e.StackTrace);
                    return ret;
                }
                if (trackno.Equals(""))
                {
                    if (warningTrackno)
                    {
                        String msg = "Az előző borítékhoz Ragszám szükséges!\r\nOlvassa be újra az ELŐZŐ levél VONALKÓDJÁT és a hozzá tartozó RAGSZÁM-ot!";
                        try
                        {
                            msg = pconfig.getPConfig().Element("Postazo").Element("ControlField").Attribute("TrackNoRequiredMsg").Value.Replace("\\n", "\n").Replace("\\r", "\r");
                        }
                        catch (Exception)
                        {
                        }
                        MessageBox.Show(msg);
                        warningTrackno = false;
                    }
                    log.Debug("Zöldíthető?");
                    if (elo.isGreenable(
                        cfgControlFieldText,
                        itemId,
                        cfgControlFieldExcludeName,
                        cfgControlFieldExcludeValues))
                    {
                        log.Debug("..igen");
                        ret = elo.greene(pconfig.getPConfig().Element("Postazo").Element("ControlField").Attribute("text").Value, itemId);
                        log.Debug("Zöldítve");
                    }
                    else
                    {
                        log.Debug("..nem");
                        if (ret)
                        {
                            warningTrackno = true;
                        }
                    }
                }
                else
                {
                    warningTrackno = false;
                    log.Debug("Trackno set..");
                    ret = elo.setFieldRowId(pconfig.getPConfig().Element("Postazo").Element("ControlField").Attribute("text").Value, itemId, pconfig.getPConfig().Element("Postazo").Element("ControlField").Attribute("TRACKNO").Value, trackno);
                    log.Debug("Trackno set..Done");
                    log.Debug("Setting Service if needed");
                    if (elo.getFieldRowId(cfgControlFieldText, itemId, cfgControlFieldTrackNoUpdatesServiceFieldName).Equals(cfgControlFieldTrackNoUpdatesServiceFrom))
                    {
                        elo.setFieldRowId(cfgControlFieldText, itemId, cfgControlFieldTrackNoUpdatesServiceFieldName, cfgControlFieldTrackNoUpdatesServiceTo);
                        log.Debug("Service set");
                    }
                    log.Debug("Setting Service done");
                    if (ret && !elo.isGreenable(
                        cfgControlFieldText,
                        itemId,
                        cfgControlFieldExcludeName,
                        cfgControlFieldExcludeValues))
                    {
                        log.Debug("Zöldít..");
                        ret = elo.greene(pconfig.getPConfig().Element("Postazo").Element("ControlField").Attribute("text").Value, itemId);
                        log.Debug("Zöldítve");
                    }
                }
                btnexport.IsEnabled = elo.chkGreens();
                log.Debug("isEnabled done");
                return ret;
            }
            catch (Exception ex)
            {
                log.Error(ex.Message + ex.Source + ex.StackTrace);
                return ret;
            }
        }

        /// <summary>
        /// DataGrid sorok beolvasása közben a szín beállítása a GREENED mező alapján
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ELOdataGrid_LoadingRow(object sender, DataGridRowEventArgs e)
        {
            Binding b = new Binding("Greened")
            {
                Mode = BindingMode.OneWay,
                Converter = rowColorConverter,
                ValidatesOnExceptions = true
            };
            e.Row.SetBinding(DataGridRow.BackgroundProperty, b);
        }

        /// <summary>
        /// User interfész felőli oldala a levelek összevonásának közös Borítékba
        /// </summary>
        private void autoJoin()
        {
            for (int i = 0; i < elo.myTable.Rows.Count-1; i++)
            {
                try
                {
                    List<DataRow> l = new List<DataRow>();
                    l.Add(elo.myTable.Rows[i]);
                    l.Add(elo.myTable.Rows[i + 1]);
                    elo.joinGroupAuto(l, false);
                }
                catch (Exception e)
                {
                    log.Warn(e.Message);
                }
            }
            CollectionViewSource Source = (CollectionViewSource)FindResource("EnvelopeViewSource");
            Source.View.Refresh();
            ELOdataGrid.Items.Refresh();
        }

        private void Window_Closing(object sender, CancelEventArgs e)
        {
            if (postazo != null)
            {
                postazo.done();
            }
            if (elo != null)
            {
                elo.logout();
            }
        }

        /// <summary>
        /// from MSDN
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static T FindVisualChild<T>(DependencyObject obj) where T : DependencyObject
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(obj); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(obj, i);
                if (child != null && child is T)
                    return (T)child;
                else
                {
                    T childOfChild = FindVisualChild<T>(child);
                    if (childOfChild != null)
                        return childOfChild;
                }
            }
            return null;
        }

        /// <summary>
        /// from MSDN
        /// </summary>
        /// <param name="dataGrid"></param>
        /// <param name="rowContainer"></param>
        /// <param name="column"></param>
        /// <returns></returns>
        public static DataGridCell GetCell(DataGrid dataGrid, DataGridRow rowContainer, int column)
        {
            if (rowContainer != null)
            {
                DataGridCellsPresenter presenter = FindVisualChild<DataGridCellsPresenter>(rowContainer);
                if (presenter == null)
                {
                    /* if the row has been virtualized away, call its ApplyTemplate() method
                     * to build its visual tree in order for the DataGridCellsPresenter
                     * and the DataGridCells to be created */
                    rowContainer.ApplyTemplate();
                    presenter = FindVisualChild<DataGridCellsPresenter>(rowContainer);
                }
                if (presenter != null)
                {
                    DataGridCell cell = presenter.ItemContainerGenerator.ContainerFromIndex(column) as DataGridCell;
                    if (cell == null)
                    {
                        /* bring the column into view
                         * in case it has been virtualized away */
                        dataGrid.ScrollIntoView(rowContainer, dataGrid.Columns[column]);
                        cell = presenter.ItemContainerGenerator.ContainerFromIndex(column) as DataGridCell;
                    }
                    return cell;
                }
            }
            return null;
        }

        private void btnefelj_Click(object sender, RoutedEventArgs e)
        {
            var efjWin = new EfjEditWindow();
            efjWin.ShowDialog();
        }

        private void InstallDbClick(object sender, RoutedEventArgs e)
        {
            var dbi = new db.DbInit();
            dbi.Install();
        }
        //private void ELODatagrid_SourceUpdated(object sender, DataTransferEventArgs e)
        //{
        //    MessageBox.Show("hello");
        //} // autoJoin
    }

    ////TODO: újraírni a config xml szerint (lásd controlFoundItem)
    //[ValueConversion(typeof(DataGridRow), typeof(Brush))]
    //public class IsGreenableBorderBrush : IValueConverter
    //{
    //    public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    //    {
    //        MessageBox.Show("isGreenableBorderBrush");
    //        return new SolidColorBrush(Colors.Red);
    //        DataRow dr = (DataRow)value;
    //        if (dr.Field<String>("TRACKNO").Length == 0)
    //        {
    //            if (dr.Field<String>("EXPTYPE").IndexOf("Ajánlott") > 0)
    //            {
    //                return new SolidColorBrush(Colors.Red);
    //            }
    //            else if (dr.Field<String>("EXPTYPE").IndexOf("Tértivevény") > 0)
    //            {
    //                return new SolidColorBrush(Colors.Red);
    //            }
    //            else
    //            {
    //                return new SolidColorBrush(Colors.Black);
    //            }
    //        }
    //        else
    //        {
    //            return new SolidColorBrush(Colors.Black);
    //        }
    //    }

    //    public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
    //    {
    //        return null;
    //    }
    //}

    ///<Summary>
    /// RowColorConverter
    ///</Summary>
    public class RowColorConverter : IValueConverter
    {
        ///<Summary>
        /// empty constructor
        ///</Summary>
        public RowColorConverter() {}

        ///<Summary>
        /// main
        ///</Summary>
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value == null || value.GetType() != typeof(String))
            {
                return new SolidColorBrush(Colors.LightGray);
            }
            else
            {
                switch (value as String)
                {
                    case "true":
                        return new SolidColorBrush(Colors.Green);
                    case "false":
                        return new SolidColorBrush(Colors.White);
                    default:
                        return new SolidColorBrush(Colors.LightGray);
                }
            }
        }
        ///<Summary>
        /// ConvertBack not implemented
        ///</Summary>
        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// thanx stackoverflow
    /// </summary>
    public class WaitCursor : IDisposable
    {
        private Cursor _previousCursor;
        /// <summary>
        /// usage: 
        ///     using (new WaitCursor())
        ///     {
        ///         ...;
        ///     }
        /// </summary>
        public WaitCursor()
        {
            _previousCursor = Mouse.OverrideCursor;
            Mouse.OverrideCursor = Cursors.Wait;
        }

        #region IDisposable Members
        /// <summary>
        /// standard IDisposable to reset the cursor
        /// </summary>
        public void Dispose()
        {
            Mouse.OverrideCursor = _previousCursor;
        }
        #endregion
    }
}
