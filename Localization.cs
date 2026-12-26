namespace SurfaceLightPit;
internal static class Localization
{
    public static readonly string[] Codes = ["de", "en", "fr", "es", "hi"];
    public static readonly string[] Names = ["Deutsch", "English", "Français", "Español", "हिन्दी"];
    public static string Normalize(string? code) => Codes.Contains(code) ? code! : "en";
    private static readonly Dictionary<string, string[]> Text = new()
    {
        ["Enable backlight control"] = ["Activer la gestion du rétroéclairage", "Activar el control de retroiluminación", "बैकलाइट नियंत्रण चालू करें"],
        ["Plugged in"] = ["Sur secteur", "Con corriente", "बिजली से जुड़ा"],
        ["On battery"] = ["Sur batterie", "Con batería", "बैटरी पर"],
        ["Energy saver"] = ["Économiseur d’énergie", "Ahorro de energía", "ऊर्जा बचत मोड"],
        ["Language"] = ["Langue", "Idioma", "भाषा"],
        ["Start with Windows (tray)"] = ["Démarrer avec Windows (zone de notification)", "Iniciar con Windows (área de notificación)", "Windows के साथ शुरू करें (ट्रे)"],
        ["Pause when display is off"] = ["Suspendre lorsque l’écran est éteint", "Pausar con la pantalla apagada", "स्क्रीन बंद होने पर रोकें"],
        ["Mouse and touch also activate the light"] = ["La souris et le tactile activent aussi la lumière", "El ratón y el toque también activan la luz", "माउस और टच से भी लाइट चालू करें"],
        ["Times are approximate. Energy saver overrides other profiles. Control off restores Windows default. The light test ends after 60 s or via the button."] = ["Durées approximatives. L’économiseur d’énergie est prioritaire. Sans gestion, réglage Windows par défaut. Le test s’arrête après 60 s ou via le bouton.", "Tiempos aproximados. El ahorro de energía tiene prioridad. Sin control se usa el valor de Windows. La prueba termina tras 60 s o con el botón.", "समय अनुमानित हैं। ऊर्जा बचत मोड को प्राथमिकता है। नियंत्रण बंद होने पर Windows का डिफ़ॉल्ट लागू होगा। लाइट परीक्षण 60 सेकंड में या बटन से समाप्त होगा।"],
        ["Find device"] = ["Rechercher le périphérique", "Buscar dispositivo", "डिवाइस खोजें"],
        ["Hide"] = ["Masquer", "Ocultar", "छिपाएँ"],
        ["Open"] = ["Ouvrir", "Abrir", "खोलें"],
        ["Exit"] = ["Quitter", "Salir", "बंद करें"],
        ["Windows default"] = ["Paramètre Windows", "Predeterminado de Windows", "Windows डिफ़ॉल्ट"],
        ["Always on"] = ["Toujours allumé", "Siempre encendida", "हमेशा चालू"],
        ["Ready – checking Type Cover"] = ["Prêt – vérification du Type Cover", "Listo – comprobando Type Cover", "तैयार – Type Cover की जाँच"],
        ["Pause"] = ["Suspendre", "Pausar", "रोकें"],
        ["Enable"] = ["Activer", "Activar", "चालू करें"],
        ["Type Cover detected · light command OK"] = ["Type Cover détecté · commande OK", "Type Cover detectado · comando OK", "Type Cover मिला · लाइट कमांड सफल"],
        ["Compatible Type Cover detected (045E:09C0)"] = ["Type Cover compatible détecté (045E:09C0)", "Type Cover compatible detectado (045E:09C0)", "संगत Type Cover मिला (045E:09C0)"],
        ["No light command: "] = ["Aucune commande : ", "Sin comando de luz: ", "लाइट कमांड नहीं भेजा: "],
        [" · try running as administrator"] = [" · essayer en tant qu’administrateur", " · probar como administrador", " · व्यवस्थापक के रूप में आज़माएँ"],
        ["Stop light test"] = ["Arrêter le test", "Detener prueba", "लाइट परीक्षण रोकें"],
        ["Start light test"] = ["Démarrer le test", "Iniciar prueba", "लाइट परीक्षण शुरू करें"],
        ["Light test ended · normal operation"] = ["Test terminé · fonctionnement normal", "Prueba finalizada · modo normal", "परीक्षण समाप्त · सामान्य मोड"],
        ["Power: unknown (battery profile)"] = ["Alimentation : inconnue (profil batterie)", "Alimentación: desconocida (perfil batería)", "पावर: अज्ञात (बैटरी प्रोफ़ाइल)"],
        ["Power: plugged in"] = ["Alimentation : secteur", "Alimentación: corriente", "पावर: बिजली से जुड़ा"],
        ["Power: battery"] = ["Alimentation : batterie", "Alimentación: batería", "पावर: बैटरी"],
        [" · Energy saver"] = [" · Économiseur d’énergie", " · Ahorro de energía", " · ऊर्जा बचत मोड"],
        ["Keyboard activity unavailable"] = ["Activité clavier indisponible", "Actividad del teclado no disponible", "कीबोर्ड गतिविधि उपलब्ध नहीं"],
        ["SurfaceLightPit is already running."] = ["SurfaceLightPit est déjà ouvert.", "SurfaceLightPit ya está en ejecución.", "SurfaceLightPit पहले से चल रहा है।"],
    };
    public static string T(string lang, string de, string en)
    {
        if (lang == "de") return de;
        int i = Array.IndexOf(Codes, lang) - 2;
        return i >= 0 && Text.TryGetValue(en, out var values) ? values[i] : en;
    }
}
