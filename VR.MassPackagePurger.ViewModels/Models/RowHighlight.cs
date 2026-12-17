namespace VR.MassPackagePurger.ViewModels.Models
{
    /// <summary>
    /// The color a row's name gets (BCU list colors); the brushes come from the theme palette.
    /// </summary>
    public enum RowHighlight
    {
        None,
        MissingUninstaller,
        Unregistered,
        CertificateVerified,
        CertificateUnverified,
        Special,
    }
}