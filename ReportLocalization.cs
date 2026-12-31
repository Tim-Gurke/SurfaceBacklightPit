using System.Globalization;

namespace SurfaceBacklightPit;

// Report text is independent of the HID validation and write path.
internal static class ReportLocalization
{
    private static readonly Dictionary<string, string[]> Text = new()
    {
        ["Type Cover diagnosis (read-only)"] = ["Type-Cover-Diagnose (nur lesend)", "Diagnostic du Type Cover (lecture seule)", "Diagnóstico de Type Cover (solo lectura)", "Type Cover निदान (केवल पढ़ने के लिए)"],
        ["open failed ({0})"] = ["Öffnen fehlgeschlagen ({0})", "Échec de l’ouverture ({0})", "Error al abrir ({0})", "खोलना विफल ({0})"],
        ["verified model"] = ["Bestätigtes Modell", "Modèle vérifié", "Modelo verificado", "सत्यापित मॉडल"],
        ["descriptor accepted"] = ["HID-Deskriptor akzeptiert", "Descripteur HID accepté", "Descriptor HID aceptado", "HID डिस्क्रिप्टर स्वीकार किया गया"],
        ["verified ID, other collection (not used)"] = ["Bestätigte ID, andere Collection (nicht verwendet)", "ID vérifié, autre collection (non utilisée)", "ID verificado, otra colección (no utilizada)", "सत्यापित ID, अन्य कलेक्शन (उपयोग नहीं किया गया)"],
        ["No known classic Type Cover HID collection found."] = ["Keine bekannte HID-Collection eines klassischen Type Cover gefunden.", "Aucune collection HID connue d’un Type Cover classique trouvée.", "No se encontró ninguna colección HID conocida de un Type Cover clásico.", "किसी ज्ञात क्लासिक Type Cover का HID कलेक्शन नहीं मिला।"],
        ["Multiple matching experimental collections; no write allowed."] = ["Mehrere passende experimentelle Collections; kein Schreibzugriff erlaubt.", "Plusieurs collections expérimentales correspondantes ; écriture interdite.", "Varias colecciones experimentales coinciden; no se permite escribir.", "एक से अधिक मेल खाते प्रायोगिक कलेक्शन; लिखने की अनुमति नहीं है।"],
        ["One experimental descriptor match; not hardware-verified."] = ["Ein experimenteller Deskriptor stimmt überein; Hardware nicht praktisch bestätigt.", "Un descripteur expérimental correspond ; matériel non vérifié en pratique.", "Coincide un descriptor experimental; hardware sin verificar en la práctica.", "एक प्रायोगिक डिस्क्रिप्टर मेल खाता है; हार्डवेयर का व्यावहारिक सत्यापन नहीं हुआ है।"],
        ["No experimental collection approved."] = ["Keine experimentelle Collection freigegeben.", "Aucune collection expérimentale autorisée.", "Ninguna colección experimental autorizada.", "कोई प्रायोगिक कलेक्शन स्वीकृत नहीं है।"],
        ["No feature reports were sent. No serial numbers or device paths included."] = ["Es wurden keine Feature Reports gesendet. Keine Seriennummern oder Gerätepfade enthalten.", "Aucun rapport HID Feature n’a été envoyé. Aucun numéro de série ni chemin de périphérique inclus.", "No se enviaron informes HID Feature. No se incluyen números de serie ni rutas de dispositivos.", "कोई HID Feature रिपोर्ट नहीं भेजी गई। कोई सीरियल नंबर या डिवाइस पथ शामिल नहीं है।"],
        ["Enumeration failed: {0}"] = ["Gerätesuche fehlgeschlagen: {0}", "Échec de l’énumération : {0}", "Error al enumerar dispositivos: {0}", "डिवाइस सूचीकरण विफल: {0}"],
        ["Invalid interface size"] = ["Ungültige Schnittstellengröße", "Taille d’interface non valide", "Tamaño de interfaz no válido", "अमान्य इंटरफ़ेस आकार"],
        ["Interface detail failed: {0}"] = ["Schnittstellendetails nicht abrufbar: {0}", "Échec de lecture des détails de l’interface : {0}", "Error al leer los detalles de interfaz: {0}", "इंटरफ़ेस विवरण पढ़ना विफल: {0}"],
        ["HidD_GetPreparsedData failed"] = ["HidD_GetPreparsedData fehlgeschlagen", "Échec de HidD_GetPreparsedData", "Error de HidD_GetPreparsedData", "HidD_GetPreparsedData विफल"],
        ["HID {0:X4}:{1:X4}, feature bytes={2}, values={3}"] = ["HID {0:X4}:{1:X4}, Feature-Bytes={2}, Werte={3}", "HID {0:X4}:{1:X4}, octets Feature={2}, valeurs={3}", "HID {0:X4}:{1:X4}, bytes Feature={2}, valores={3}", "HID {0:X4}:{1:X4}, Feature बाइट={2}, मान={3}"],
        ["descriptor mismatch"] = ["HID-Deskriptor stimmt nicht überein", "Descripteur HID non concordant", "El descriptor HID no coincide", "HID डिस्क्रिप्टर मेल नहीं खाता"],
        ["value caps 0x{0:X8}"] = ["Werteigenschaften 0x{0:X8}", "Propriétés des valeurs 0x{0:X8}", "Propiedades de valores 0x{0:X8}", "मान गुण 0x{0:X8}"],
        ["report 24 fields={0}, matches={1}"] = ["Report 24: Felder={0}, Übereinstimmungen={1}", "Rapport 24 : champs={0}, correspondances={1}", "Informe 24: campos={0}, coincidencias={1}", "रिपोर्ट 24: फ़ील्ड={0}, मिलान={1}"],
        ["feature buttons present"] = ["Feature-Tasten vorhanden", "Boutons Feature présents", "Hay botones Feature", "Feature बटन मौजूद हैं"],
        ["report init 0x{0:X8}"] = ["Report-Initialisierung 0x{0:X8}", "Initialisation du rapport 0x{0:X8}", "Inicialización del informe 0x{0:X8}", "रिपोर्ट आरंभीकरण 0x{0:X8}"],
        ["report encoding mismatch (0x{0:X8})"] = ["Report-Codierung stimmt nicht überein (0x{0:X8})", "Encodage du rapport non concordant (0x{0:X8})", "La codificación del informe no coincide (0x{0:X8})", "रिपोर्ट एन्कोडिंग मेल नहीं खाती (0x{0:X8})"],
        ["exact report match (not hardware-tested)"] = ["Report stimmt exakt überein (nicht an der Hardware getestet)", "Concordance exacte du rapport (non testé sur le matériel)", "Coincidencia exacta del informe (sin prueba en hardware)", "रिपोर्ट का सटीक मिलान (हार्डवेयर पर परीक्षण नहीं हुआ)"],
        ["no COL"] = ["keine COL", "sans COL", "sin COL", "COL नहीं"],
        ["bytes="] = ["Bytes=", "octets=", "bytes=", "बाइट="],
        ["values="] = ["Werte=", "valeurs=", "valores=", "मान="],
        ["range="] = ["Bereich=", "plage=", "rango=", "परास="],
    };

    internal static IReadOnlyCollection<string> Keys => Text.Keys;

    internal static string Format(string lang, string key, params object[] args)
    {
        int i = lang switch { "de" => 0, "fr" => 1, "es" => 2, "hi" => 3, _ => -1 };
        string format = i >= 0 && Text.TryGetValue(key, out var variants) ? variants[i] : key;
        return args.Length == 0 ? format : string.Format(CultureInfo.InvariantCulture, format, args);
    }

    // Only the three human-readable labels in the old verified model's
    // raw descriptor message are translated; HID API names and codes stay intact.
    internal static string LegacyDetail(string lang, string detail)
    {
        foreach (var key in new[] { "bytes=", "values=", "range=" })
            detail = detail.Replace(key, Format(lang, key), StringComparison.Ordinal);
        return detail;
    }
}
