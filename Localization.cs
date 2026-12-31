namespace SurfaceBacklightPit;
internal static class Localization
{
    public static readonly string[] Codes = ["de", "en", "fr", "es", "hi"];
    public static readonly string[] Names = ["Deutsch", "English", "Français", "Español", "हिन्दी"];
    public static string Normalize(string? code) => Codes.Contains(code) ? code! : "en";
    private static readonly Dictionary<string, string[]> Text = new()
    {
        ["Use Windows energy saver"] = ["Utiliser l’économiseur d’énergie Windows", "Usar el ahorro de energía de Windows", "Windows ऊर्जा बचत मोड का उपयोग करें"],
        ["Energy saver duration"] = ["Durée en économie d’énergie", "Duración en ahorro de energía", "ऊर्जा बचत में अवधि"],
        ["Windows energy saver"] = ["Économiseur d’énergie Windows", "Ahorro de energía de Windows", "Windows ऊर्जा बचत मोड"],
        ["Low battery"] = ["Batterie faible", "Batería baja", "कम बैटरी"],
        ["Active profile: "] = ["Profil actif : ", "Perfil activo: ", "सक्रिय प्रोफ़ाइल: "],
        ["Control off · profile when enabled: "] = ["Gestion désactivée · profil à l’activation : ", "Control desactivado · perfil al activar: ", "नियंत्रण बंद · चालू करने पर प्रोफ़ाइल: "],
        ["Windows energy saver: "] = ["Économiseur d’énergie Windows : ", "Ahorro de energía de Windows: ", "Windows ऊर्जा बचत मोड: "],
        ["not used"] = ["non utilisé", "no utilizado", "उपयोग नहीं"],
        ["active"] = ["actif", "activo", "सक्रिय"],
        ["inactive"] = ["inactif", "inactivo", "निष्क्रिय"],
        ["status unknown · battery threshold still applies"] = ["état inconnu · le seuil de batterie reste applicable", "estado desconocido · se mantiene el umbral de batería", "स्थिति अज्ञात · बैटरी सीमा अभी भी लागू है"],
        ["Enable backlight control"] = ["Activer la gestion du rétroéclairage", "Activar el control de retroiluminación", "बैकलाइट नियंत्रण चालू करें"],
        ["Plugged in"] = ["Sur secteur", "Con corriente", "बिजली से जुड़ा"],
        ["On battery"] = ["Sur batterie", "Con batería", "बैटरी पर"],
        ["Low battery profile"] = ["Profil batterie faible", "Perfil de batería baja", "कम बैटरी प्रोफ़ाइल"],
        ["Battery at or below"] = ["Batterie à ou sous", "Batería igual o inferior a", "बैटरी इस स्तर पर या कम"],
        ["Appearance (app restart)"] = ["Apparence (redémarrage app)", "Apariencia (reiniciar app)", "दिखावट (ऐप पुनः शुरू करने पर)"],
        ["System default"] = ["Paramètre système", "Predeterminado del sistema", "सिस्टम डिफ़ॉल्ट"],
        ["Light"] = ["Clair", "Claro", "हल्का"],
        ["Dark"] = ["Sombre", "Oscuro", "गहरा"],
        ["Low battery duration"] = ["Durée sur batterie faible", "Duración con batería baja", "कम बैटरी पर अवधि"],
        ["Language"] = ["Langue", "Idioma", "भाषा"],
        ["Start with Windows (tray)"] = ["Démarrer avec Windows (zone de notification)", "Iniciar con Windows (área de notificación)", "Windows के साथ शुरू करें (ट्रे)"],
        ["Pause when display is off"] = ["Suspendre lorsque l’écran est éteint", "Pausar con la pantalla apagada", "स्क्रीन बंद होने पर रोकें"],
        ["Mouse and touch also activate the light"] = ["La souris et le tactile activent aussi la lumière", "El ratón y el toque también activan la luz", "माउस और टच से भी लाइट चालू करें"],
        ["Times are approximate. Low battery profile applies only on battery. The light test ends after 60 s or via the button."] = ["Durées approximatives. Le profil de batterie faible s’applique uniquement sur batterie. Le test s’arrête après 60 s ou via le bouton.", "Tiempos aproximados. El perfil de batería baja solo se aplica con batería. La prueba termina tras 60 s o con el botón.", "समय अनुमानित हैं। कम बैटरी प्रोफ़ाइल केवल बैटरी पर लागू है। लाइट परीक्षण 60 सेकंड में या बटन से समाप्त होगा।"],

        ["Cover diagnosis"] = ["Diagnostic du clavier", "Diagnóstico de la cubierta", "कवर निदान"],
        ["Cover diagnosis (read-only)"] = ["Diagnostic du clavier (lecture seule)", "Diagnóstico de la cubierta (solo lectura)", "कवर निदान (केवल पढ़ने के लिए)"],
        ["Copy the report to clipboard?"] = ["Copier le rapport dans le presse-papiers ?", "¿Copiar el informe al portapapeles?", "रिपोर्ट क्लिपबोर्ड पर कॉपी करें?"],
        ["Experimental cover: The HID descriptor matches, but the hardware is unverified. Save your work. Do you want to send one light command? If possible, wait until the keyboard light is off and use an external mouse."] = ["Clavier expérimental : le descripteur HID correspond, mais le matériel n’est pas vérifié. Enregistrez votre travail. Envoyer une seule commande d’éclairage ? Si possible, attendez que le rétroéclairage s’éteigne et utilisez une souris externe.", "Cubierta experimental: el descriptor HID coincide, pero el hardware no se ha verificado. Guarda tu trabajo. ¿Enviar un solo comando de luz? Si es posible, espera a que se apague la luz del teclado y usa un ratón externo.", "प्रायोगिक कवर: HID डिस्क्रिप्टर मेल खाता है, लेकिन हार्डवेयर सत्यापित नहीं है। अपना काम सहेजें। क्या एक लाइट कमांड भेजें? संभव हो तो लाइट बंद होने की प्रतीक्षा करें और बाहरी माउस इस्तेमाल करें।"],
        ["Did the light turn on because of the test, and is the cover working normally? Only Yes allows experimental control for this session. You can then enable control manually."] = ["La lumière s’est-elle allumée lors du test et le clavier fonctionne-t-il normalement ? Seul Oui autorise la commande expérimentale pour cette session. Vous pouvez ensuite l’activer manuellement.", "¿Se encendió la luz por la prueba y funciona correctamente la cubierta? Solo Sí permite el control experimental en esta sesión. Después puedes activarlo manualmente.", "क्या परीक्षण से लाइट जली और कवर सामान्य रूप से काम कर रहा है? केवल हाँ इस सत्र के लिए प्रायोगिक नियंत्रण की अनुमति देता है। फिर आप नियंत्रण मैन्युअल रूप से चालू कर सकते हैं।"],
        ["Experimental cover · "] = ["Clavier expérimental · ", "Cubierta experimental · ", "प्रायोगिक कवर · "],
        ["Experimental cover approved · "] = ["Clavier expérimental autorisé · ", "Cubierta experimental autorizada · ", "प्रायोगिक कवर स्वीकृत · "],
        ["Experimental test ended · not approved"] = ["Test expérimental terminé · non autorisé", "Prueba experimental terminada · no autorizada", "प्रायोगिक परीक्षण समाप्त · स्वीकृत नहीं"],
        ["Find device"] = ["Rechercher le périphérique", "Buscar dispositivo", "डिवाइस खोजें"],
        ["Hide"] = ["Masquer", "Ocultar", "छिपाएँ"],
        ["Open"] = ["Ouvrir", "Abrir", "खोलें"],
        ["Exit"] = ["Quitter", "Salir", "बंद करें"],
        ["Windows default"] = ["Paramètre Windows", "Predeterminado de Windows", "Windows डिफ़ॉल्ट"],
        ["Always on"] = ["Toujours allumé", "Siempre encendida", "हमेशा चालू"],
        ["Ready · find device manually"] = ["Prêt · lancer la recherche manuellement", "Listo · buscar dispositivo manualmente", "तैयार · डिवाइस मैन्युअल रूप से खोजें"],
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
        [" · Low battery profile"] = [" · Profil batterie faible", " · Perfil de batería baja", " · कम बैटरी प्रोफ़ाइल"],
        ["Keyboard activity unavailable"] = ["Activité clavier indisponible", "Actividad del teclado no disponible", "कीबोर्ड गतिविधि उपलब्ध नहीं"],
        ["SurfaceBacklightPit is already running."] = ["SurfaceBacklightPit est déjà ouvert.", "SurfaceBacklightPit ya está en ejecución.", "SurfaceBacklightPit पहले से चल रहा है।"],
    };
    public static string T(string lang, string de, string en)
    {
        if (lang == "de") return de;
        int i = Array.IndexOf(Codes, lang) - 2;
        return i >= 0 && Text.TryGetValue(en, out var values) ? values[i] : en;
    }
}
