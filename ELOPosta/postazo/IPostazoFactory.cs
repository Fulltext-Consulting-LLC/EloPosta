using System;
using ELOPosta.config;

namespace ELOPosta.postazo
{
    /// <summary>
    /// Creates the appropriate <see cref="IPostazo"/> implementation based on
    /// the configured Postazo version. Extracted from MainWindow so the
    /// selection logic can be tested and swapped independently of the UI.
    /// </summary>
    public interface IPostazoFactory
    {
        /// <summary>
        /// Resolves the configured <see cref="IPostazo"/> implementation,
        /// along with a flag telling whether the "postakönyv" view should be
        /// visible for it.
        /// </summary>
        /// <param name="pconfig">active configuration</param>
        /// <param name="postakonyvVisible">
        /// resolved visibility hint for the caller's postakönyv panel
        /// </param>
        /// <returns>the IPostazo implementation to use, or null if none could be created</returns>
        IPostazo Create(PostaConfig pconfig, out System.Windows.Visibility postakonyvVisible);
    }
}