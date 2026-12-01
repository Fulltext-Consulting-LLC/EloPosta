using System;
using System.Windows;
using ELOPosta.config;
using ELOPosta.db;

namespace ELOPosta.postazo
{
    /// <summary>
    /// Default production implementation of <see cref="IPostazoFactory"/>,
    /// containing the version-to-implementation mapping previously inlined
    /// in MainWindow's constructor.
    /// </summary>
    public class PostazoFactory : IPostazoFactory
    {
        private static readonly log4net.ILog log =
            log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

        public IPostazo Create(PostaConfig pconfig, out Visibility postakonyvVisible)
        {
            IPostazo postazo = null;
            postakonyvVisible = Visibility.Collapsed;

            switch (pconfig.PostazoVersionText)
            {
                case "WinPA73":
                case "WinPA8":
                case "WinPA71":
                    try
                    {
                        postazo = new EloWinpaFb();
                        postakonyvVisible = Visibility.Visible;
                    }
                    catch (Exception ex)
                    {
                        log.Warn("Cannot create EloWinpaFb", ex);
                        postazo = null;
                    }
                    break;
                case "WinPaSQL":
                    try
                    {
                        postazo = new EloWinpaSql();
                        postakonyvVisible = Visibility.Visible;
                    }
                    catch (Exception ex)
                    {
                        log.Warn("Cannot create EloWinpaSql", ex);
                        postazo = null;
                    }
                    break;
                case "Excel":
                    postazo = new EloExcel();
                    postakonyvVisible = Visibility.Visible;
                    break;
                case "MPEFELJv6":
                case "MPEFELJv8":
                    postazo = new MpEfeljv8();
                    postakonyvVisible = Visibility.Collapsed;
                    break;
                case "MPEFELJv85":
                    postazo = new MpEfeljv85();
                    postakonyvVisible = Visibility.Collapsed;
                    break;
                default:
                    log.Error("Invalid >Postazo< database type in configuration");
                    break;
            }

            return postazo;
        }
    }
}