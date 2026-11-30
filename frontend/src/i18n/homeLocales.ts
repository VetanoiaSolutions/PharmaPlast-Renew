import type en from './en'

/**
 * Interface text for the 8 European languages, scoped to the Home page: header (menu, language switcher),
 * every Home section, the category menu, product cards and the footer. Keys missing here fall back to English
 * (i18next fallbackLng), so other pages keep working in English until they are translated.
 *
 * Plurals follow CLDR rules: ru / pl / cs use _one / _few / _many / _other.
 */
// Sections of the English dictionary; values are plain strings so languages can add their own plural keys (_few, _many).
type Dict = { [Section in keyof typeof en]?: Record<string, string> }

const fr: Dict = {
  nav: { home: 'Accueil', products: 'Produits', about: 'À propos', contact: 'Contact', blog: 'Blog', events: 'Événements', careers: 'Carrières', quote: 'Liste de devis', allProducts: 'Tous les produits', browseCategories: 'Parcourir les catégories', menu: 'Menu', close: 'Fermer' },
  lang: { label: 'Langue' },
  common: { loading: 'Chargement…', retry: 'Réessayer', error: 'Une erreur est survenue. Veuillez réessayer.', viewAll: 'Tout voir' },
  home: {
    eyebrow: '40 ans au service de la santé',
    title: 'Le soin moderne des plaies, conçu avec attention',
    subtitle: 'Soins des plaies, bandages, sparadraps médicaux, soins des pieds et champs opératoires pour les hôpitaux, pharmacies et distributeurs du monde entier.',
    browse: 'Voir les produits', requestQuote: 'Demander un devis',
    categoriesTitle: 'Catégories de produits', categoriesText: 'Trouvez le bon produit pour chaque étape du soin.',
    newTitle: 'Nouveaux produits',
    ctaTitle: 'Vous cherchez un prix distributeur ou une marque propre ?',
    ctaText: 'Ajoutez des produits à votre liste de devis et notre équipe commerciale vous répondra.',
    ctaButton: 'Contacter le service commercial',
    valueHistoryText: 'La santé est notre histoire, notre présent et notre avenir.',
  },
  catalog: { results_one: '{{count}} produit', results_other: '{{count}} produits', isNew: 'Nouveau' },
  quote: { items_one: '{{count}} produit', items_other: '{{count}} produits' },
  site: {
    inside: 'Au cœur de Pharmaplast', insideText: 'Nos lignes de production, entrepôts et laboratoires.',
    bestSellers: 'Meilleures ventes', catalogues: 'Téléchargez nos catalogues complets', cataloguesText: 'Informations produits complètes pour les hôpitaux et la distribution.',
    numbers: 'Pharmaplast en chiffres', events: 'Événements', readMore: 'En savoir plus',
    prevSlide: 'Diapositive précédente', nextSlide: 'Diapositive suivante', goToSlide: 'Aller à la diapositive {{n}}', pause: 'Pause', play: 'Lecture',
  },
  footer: { copyright: 'Copyright © 2022-Pharmaplast, conçu et développé par VETANOIA SOLUTIONS', rights: 'Tous droits réservés.', explore: 'Explorer', reach: 'Nous contacter' },
}

const pl: Dict = {
  nav: { home: 'Strona główna', products: 'Produkty', about: 'O nas', contact: 'Kontakt', blog: 'Blog', events: 'Wydarzenia', careers: 'Kariera', quote: 'Lista zapytań', allProducts: 'Wszystkie produkty', browseCategories: 'Przeglądaj kategorie', menu: 'Menu', close: 'Zamknij' },
  lang: { label: 'Język' },
  common: { loading: 'Ładowanie…', retry: 'Spróbuj ponownie', error: 'Coś poszło nie tak. Spróbuj ponownie.', viewAll: 'Zobacz wszystkie' },
  home: {
    eyebrow: '40 lat w służbie zdrowia',
    title: 'Nowoczesne leczenie ran, tworzone z troską',
    subtitle: 'Opatrunki, bandaże, plastry medyczne, produkty do pielęgnacji stóp i obłożenia chirurgiczne dla szpitali, aptek i dystrybutorów na całym świecie.',
    browse: 'Przeglądaj produkty', requestQuote: 'Zapytaj o ofertę',
    categoriesTitle: 'Kategorie produktów', categoriesText: 'Znajdź odpowiedni produkt na każdym etapie leczenia.',
    newTitle: 'Nowe produkty',
    ctaTitle: 'Szukasz ceny dla dystrybutora lub marki własnej?',
    ctaText: 'Dodaj produkty do listy zapytań, a nasz dział sprzedaży skontaktuje się z Tobą.',
    ctaButton: 'Skontaktuj się z działem sprzedaży',
    valueHistoryText: 'Zdrowie to nasza historia, teraźniejszość i przyszłość.',
  },
  catalog: { results_one: '{{count}} produkt', results_few: '{{count}} produkty', results_many: '{{count}} produktów', results_other: '{{count}} produktu', isNew: 'Nowość' },
  quote: { items_one: '{{count}} produkt', items_few: '{{count}} produkty', items_many: '{{count}} produktów', items_other: '{{count}} produktu' },
  site: {
    inside: 'Wnętrze Pharmaplast', insideText: 'Nasze linie produkcyjne, magazyny i laboratoria.',
    bestSellers: 'Najczęściej wybierane produkty', catalogues: 'Pobierz nasze pełne katalogi', cataloguesText: 'Pełne informacje o produktach dla szpitali i handlu detalicznego.',
    numbers: 'Pharmaplast w liczbach', events: 'Wydarzenia', readMore: 'Czytaj więcej',
    prevSlide: 'Poprzedni slajd', nextSlide: 'Następny slajd', goToSlide: 'Przejdź do slajdu {{n}}', pause: 'Wstrzymaj', play: 'Odtwórz',
  },
  footer: { copyright: 'Copyright © 2022-Pharmaplast, projekt i realizacja: VETANOIA SOLUTIONS', rights: 'Wszelkie prawa zastrzeżone.', explore: 'Odkryj', reach: 'Kontakt' },
}

const it: Dict = {
  nav: { home: 'Home', products: 'Prodotti', about: 'Chi siamo', contact: 'Contatti', blog: 'Blog', events: 'Eventi', careers: 'Lavora con noi', quote: 'Lista preventivo', allProducts: 'Tutti i prodotti', browseCategories: 'Sfoglia le categorie', menu: 'Menu', close: 'Chiudi' },
  lang: { label: 'Lingua' },
  common: { loading: 'Caricamento…', retry: 'Riprova', error: 'Si è verificato un errore. Riprova.', viewAll: 'Vedi tutti' },
  home: {
    eyebrow: '40 anni al servizio della salute',
    title: 'La moderna cura delle ferite, realizzata con attenzione',
    subtitle: 'Medicazioni, bende, cerotti medicali, cura del piede e teli chirurgici per ospedali, farmacie e distributori in tutto il mondo.',
    browse: 'Scopri i prodotti', requestQuote: 'Richiedi un preventivo',
    categoriesTitle: 'Categorie di prodotti', categoriesText: 'Trova il prodotto giusto per ogni fase della cura.',
    newTitle: 'Nuovi prodotti',
    ctaTitle: 'Cerchi un prezzo per distributori o un marchio privato?',
    ctaText: 'Aggiungi i prodotti alla tua lista preventivo e il nostro team commerciale ti risponderà.',
    ctaButton: 'Contatta il commerciale',
    valueHistoryText: 'La salute è la nostra storia, il nostro presente e il nostro futuro.',
  },
  catalog: { results_one: '{{count}} prodotto', results_other: '{{count}} prodotti', isNew: 'Novità' },
  quote: { items_one: '{{count}} prodotto', items_other: '{{count}} prodotti' },
  site: {
    inside: 'Dentro Pharmaplast', insideText: 'Le nostre linee di produzione, i magazzini e i laboratori.',
    bestSellers: 'I più venduti', catalogues: 'Scarica i nostri cataloghi completi', cataloguesText: 'Informazioni complete sui prodotti per ospedali e vendita al dettaglio.',
    numbers: 'Pharmaplast in cifre', events: 'Eventi', readMore: 'Scopri di più',
    prevSlide: 'Slide precedente', nextSlide: 'Slide successiva', goToSlide: 'Vai alla slide {{n}}', pause: 'Pausa', play: 'Riproduci',
  },
  footer: { copyright: 'Copyright © 2022-Pharmaplast, progettato e sviluppato da VETANOIA SOLUTIONS', rights: 'Tutti i diritti riservati.', explore: 'Esplora', reach: 'Contattaci' },
}

const de: Dict = {
  nav: { home: 'Startseite', products: 'Produkte', about: 'Über uns', contact: 'Kontakt', blog: 'Blog', events: 'Veranstaltungen', careers: 'Karriere', quote: 'Angebotsliste', allProducts: 'Alle Produkte', browseCategories: 'Kategorien durchsuchen', menu: 'Menü', close: 'Schließen' },
  lang: { label: 'Sprache' },
  common: { loading: 'Wird geladen…', retry: 'Erneut versuchen', error: 'Etwas ist schiefgelaufen. Bitte versuchen Sie es erneut.', viewAll: 'Alle anzeigen' },
  home: {
    eyebrow: '40 Jahre im Dienst der Gesundheit',
    title: 'Moderne Wundversorgung, mit Sorgfalt hergestellt',
    subtitle: 'Wundversorgung, Binden, medizinische Pflaster, Fußpflege und OP-Abdeckungen für Krankenhäuser, Apotheken und Händler weltweit.',
    browse: 'Produkte ansehen', requestQuote: 'Angebot anfordern',
    categoriesTitle: 'Produktkategorien', categoriesText: 'Finden Sie das passende Produkt für jede Phase der Versorgung.',
    newTitle: 'Neue Produkte',
    ctaTitle: 'Sie suchen Händlerpreise oder eine Eigenmarke?',
    ctaText: 'Legen Sie Produkte auf Ihre Angebotsliste – unser Vertriebsteam meldet sich bei Ihnen.',
    ctaButton: 'Vertrieb kontaktieren',
    valueHistoryText: 'Gesundheit ist unsere Geschichte, Gegenwart und Zukunft.',
  },
  catalog: { results_one: '{{count}} Produkt', results_other: '{{count}} Produkte', isNew: 'Neu' },
  quote: { items_one: '{{count}} Produkt', items_other: '{{count}} Produkte' },
  site: {
    inside: 'Einblick in Pharmaplast', insideText: 'Unsere Produktionslinien, Lager und Labore.',
    bestSellers: 'Meistverkaufte Produkte', catalogues: 'Unsere Gesamtkataloge herunterladen', cataloguesText: 'Vollständige Produktinformationen für Krankenhäuser und den Handel.',
    numbers: 'Pharmaplast in Zahlen', events: 'Veranstaltungen', readMore: 'Mehr erfahren',
    prevSlide: 'Vorherige Folie', nextSlide: 'Nächste Folie', goToSlide: 'Zu Folie {{n}}', pause: 'Pause', play: 'Abspielen',
  },
  footer: { copyright: 'Copyright © 2022-Pharmaplast, gestaltet und entwickelt von VETANOIA SOLUTIONS', rights: 'Alle Rechte vorbehalten.', explore: 'Entdecken', reach: 'Kontakt' },
}

const pt: Dict = {
  nav: { home: 'Início', products: 'Produtos', about: 'Sobre nós', contact: 'Contacto', blog: 'Blogue', events: 'Eventos', careers: 'Carreiras', quote: 'Lista de orçamento', allProducts: 'Todos os produtos', browseCategories: 'Explorar categorias', menu: 'Menu', close: 'Fechar' },
  lang: { label: 'Idioma' },
  common: { loading: 'A carregar…', retry: 'Tentar novamente', error: 'Ocorreu um erro. Tente novamente.', viewAll: 'Ver todos' },
  home: {
    eyebrow: '40 anos ao serviço da saúde',
    title: 'Tratamento moderno de feridas, feito com cuidado',
    subtitle: 'Tratamento de feridas, ligaduras, adesivos médicos, cuidados com os pés e campos cirúrgicos para hospitais, farmácias e distribuidores em todo o mundo.',
    browse: 'Ver produtos', requestQuote: 'Pedir orçamento',
    categoriesTitle: 'Categorias de produtos', categoriesText: 'Encontre o produto certo para cada fase do tratamento.',
    newTitle: 'Novos produtos',
    ctaTitle: 'Procura um preço de distribuidor ou marca própria?',
    ctaText: 'Adicione produtos à sua lista de orçamento e a nossa equipa comercial entrará em contacto.',
    ctaButton: 'Contactar o departamento comercial',
    valueHistoryText: 'A saúde é a nossa história, o nosso presente e o nosso futuro.',
  },
  catalog: { results_one: '{{count}} produto', results_other: '{{count}} produtos', isNew: 'Novo' },
  quote: { items_one: '{{count}} produto', items_other: '{{count}} produtos' },
  site: {
    inside: 'Por dentro da Pharmaplast', insideText: 'As nossas linhas de produção, armazéns e laboratórios.',
    bestSellers: 'Produtos mais vendidos', catalogues: 'Descarregue os nossos catálogos completos', cataloguesText: 'Informação completa dos produtos para hospitais e retalho.',
    numbers: 'A Pharmaplast em números', events: 'Eventos', readMore: 'Saber mais',
    prevSlide: 'Diapositivo anterior', nextSlide: 'Diapositivo seguinte', goToSlide: 'Ir para o diapositivo {{n}}', pause: 'Pausa', play: 'Reproduzir',
  },
  footer: { copyright: 'Copyright © 2022-Pharmaplast, concebido e desenvolvido por VETANOIA SOLUTIONS', rights: 'Todos os direitos reservados.', explore: 'Explorar', reach: 'Contacte-nos' },
}

const ru: Dict = {
  nav: { home: 'Главная', products: 'Продукция', about: 'О компании', contact: 'Контакты', blog: 'Блог', events: 'События', careers: 'Карьера', quote: 'Запрос цен', allProducts: 'Вся продукция', browseCategories: 'Категории товаров', menu: 'Меню', close: 'Закрыть' },
  lang: { label: 'Язык' },
  common: { loading: 'Загрузка…', retry: 'Повторить', error: 'Что-то пошло не так. Попробуйте ещё раз.', viewAll: 'Смотреть все' },
  home: {
    eyebrow: '40 лет на службе здравоохранения',
    title: 'Современное лечение ран, созданное с заботой',
    subtitle: 'Средства для лечения ран, бинты, медицинские пластыри, товары для ухода за ногами и хирургические простыни для больниц, аптек и дистрибьюторов по всему миру.',
    browse: 'Смотреть продукцию', requestQuote: 'Запросить цену',
    categoriesTitle: 'Категории продукции', categoriesText: 'Подберите подходящий продукт для каждого этапа лечения.',
    newTitle: 'Новинки',
    ctaTitle: 'Нужна цена для дистрибьютора или собственная торговая марка?',
    ctaText: 'Добавьте товары в запрос цен, и наш отдел продаж свяжется с вами.',
    ctaButton: 'Связаться с отделом продаж',
    valueHistoryText: 'Здравоохранение — наше прошлое, настоящее и будущее.',
  },
  catalog: { results_one: '{{count}} товар', results_few: '{{count}} товара', results_many: '{{count}} товаров', results_other: '{{count}} товара', isNew: 'Новинка' },
  quote: { items_one: '{{count}} товар', items_few: '{{count}} товара', items_many: '{{count}} товаров', items_other: '{{count}} товара' },
  site: {
    inside: 'Pharmaplast изнутри', insideText: 'Наши производственные линии, склады и лаборатории.',
    bestSellers: 'Хиты продаж', catalogues: 'Скачайте полные каталоги', cataloguesText: 'Полная информация о продукции для больниц и розничной торговли.',
    numbers: 'Pharmaplast в цифрах', events: 'События', readMore: 'Подробнее',
    prevSlide: 'Предыдущий слайд', nextSlide: 'Следующий слайд', goToSlide: 'Перейти к слайду {{n}}', pause: 'Пауза', play: 'Воспроизвести',
  },
  footer: { copyright: 'Copyright © 2022-Pharmaplast, дизайн и разработка: VETANOIA SOLUTIONS', rights: 'Все права защищены.', explore: 'Разделы', reach: 'Свяжитесь с нами' },
}

const cs: Dict = {
  nav: { home: 'Úvod', products: 'Produkty', about: 'O nás', contact: 'Kontakt', blog: 'Blog', events: 'Události', careers: 'Kariéra', quote: 'Poptávkový seznam', allProducts: 'Všechny produkty', browseCategories: 'Procházet kategorie', menu: 'Nabídka', close: 'Zavřít' },
  lang: { label: 'Jazyk' },
  common: { loading: 'Načítání…', retry: 'Zkusit znovu', error: 'Něco se pokazilo. Zkuste to prosím znovu.', viewAll: 'Zobrazit vše' },
  home: {
    eyebrow: '40 let ve službách zdraví',
    title: 'Moderní péče o rány, vytvořená s péčí',
    subtitle: 'Péče o rány, obvazy, zdravotnické náplasti, péče o nohy a chirurgické roušky pro nemocnice, lékárny a distributory po celém světě.',
    browse: 'Prohlédnout produkty', requestQuote: 'Vyžádat nabídku',
    categoriesTitle: 'Kategorie produktů', categoriesText: 'Najděte vhodný produkt pro každou fázi péče.',
    newTitle: 'Nové produkty',
    ctaTitle: 'Hledáte cenu pro distributory nebo privátní značku?',
    ctaText: 'Přidejte produkty do poptávkového seznamu a náš obchodní tým se vám ozve.',
    ctaButton: 'Kontaktovat obchodní oddělení',
    valueHistoryText: 'Zdraví je naše historie, přítomnost i budoucnost.',
  },
  catalog: { results_one: '{{count}} produkt', results_few: '{{count}} produkty', results_many: '{{count}} produktu', results_other: '{{count}} produktů', isNew: 'Novinka' },
  quote: { items_one: '{{count}} produkt', items_few: '{{count}} produkty', items_many: '{{count}} produktu', items_other: '{{count}} produktů' },
  site: {
    inside: 'Uvnitř Pharmaplast', insideText: 'Naše výrobní linky, sklady a laboratoře.',
    bestSellers: 'Nejprodávanější produkty', catalogues: 'Stáhněte si naše kompletní katalogy', cataloguesText: 'Úplné informace o produktech pro nemocnice a maloobchod.',
    numbers: 'Pharmaplast v číslech', events: 'Události', readMore: 'Více informací',
    prevSlide: 'Předchozí snímek', nextSlide: 'Další snímek', goToSlide: 'Přejít na snímek {{n}}', pause: 'Pozastavit', play: 'Přehrát',
  },
  footer: { copyright: 'Copyright © 2022-Pharmaplast, design a vývoj: VETANOIA SOLUTIONS', rights: 'Všechna práva vyhrazena.', explore: 'Procházet', reach: 'Kontaktujte nás' },
}

const es: Dict = {
  nav: { home: 'Inicio', products: 'Productos', about: 'Nosotros', contact: 'Contacto', blog: 'Blog', events: 'Eventos', careers: 'Empleo', quote: 'Lista de presupuesto', allProducts: 'Todos los productos', browseCategories: 'Explorar categorías', menu: 'Menú', close: 'Cerrar' },
  lang: { label: 'Idioma' },
  common: { loading: 'Cargando…', retry: 'Reintentar', error: 'Algo salió mal. Inténtelo de nuevo.', viewAll: 'Ver todo' },
  home: {
    eyebrow: '40 años al servicio de la salud',
    title: 'Cuidado moderno de heridas, hecho con esmero',
    subtitle: 'Cuidado de heridas, vendas, esparadrapos médicos, cuidado del pie y paños quirúrgicos para hospitales, farmacias y distribuidores de todo el mundo.',
    browse: 'Ver productos', requestQuote: 'Solicitar presupuesto',
    categoriesTitle: 'Categorías de productos', categoriesText: 'Encuentre el producto adecuado para cada etapa del cuidado.',
    newTitle: 'Productos nuevos',
    ctaTitle: '¿Busca un precio de distribuidor o marca blanca?',
    ctaText: 'Añada productos a su lista de presupuesto y nuestro equipo comercial se pondrá en contacto con usted.',
    ctaButton: 'Contactar con ventas',
    valueHistoryText: 'La salud es nuestra historia, nuestro presente y nuestro futuro.',
  },
  catalog: { results_one: '{{count}} producto', results_other: '{{count}} productos', isNew: 'Nuevo' },
  quote: { items_one: '{{count}} producto', items_other: '{{count}} productos' },
  site: {
    inside: 'Dentro de Pharmaplast', insideText: 'Nuestras líneas de producción, almacenes y laboratorios.',
    bestSellers: 'Productos más vendidos', catalogues: 'Descargue nuestros catálogos completos', cataloguesText: 'Información completa de productos para hospitales y venta minorista.',
    numbers: 'Pharmaplast en cifras', events: 'Eventos', readMore: 'Más información',
    prevSlide: 'Diapositiva anterior', nextSlide: 'Diapositiva siguiente', goToSlide: 'Ir a la diapositiva {{n}}', pause: 'Pausa', play: 'Reproducir',
  },
  footer: { copyright: 'Copyright © 2022-Pharmaplast, diseñado y desarrollado por VETANOIA SOLUTIONS', rights: 'Todos los derechos reservados.', explore: 'Explorar', reach: 'Contáctenos' },
}

export const homeLocales = { fr, pl, it, de, pt, ru, cs, es }
