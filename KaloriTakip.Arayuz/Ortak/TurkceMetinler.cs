using DevExpress.XtraEditors.Controls;

namespace KaloriTakip.Arayuz.Ortak;

/// <summary>DevExpress bileşenlerinin İngilizce düğme yazılarını Türkçeleştirir.</summary>
public class TurkceMetinler : Localizer
{
    public override string GetLocalizedString(StringId id) => id switch
    {
        StringId.XtraMessageBoxOkButtonText => "Tamam",
        StringId.XtraMessageBoxYesButtonText => "Evet",
        StringId.XtraMessageBoxNoButtonText => "Hayır",
        StringId.XtraMessageBoxCancelButtonText => "İptal",
        StringId.DateEditToday => "Bugün",
        StringId.DateEditClear => "Temizle",
        _ => base.GetLocalizedString(id)
    };
}
