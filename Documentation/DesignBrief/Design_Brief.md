# Mass Package Purger — Дизайн-бриф / технічне завдання на новий UI

- Для: UX/UI-дизайнера (макети у Figma)
- Версія застосунку: 0.2.0 (грудень 2026)
- Реалізація дизайну: WPF + WPF-UI, після погодження макетів
- Мова документа: українська; мова інтерфейсу: англійська та українська

## Зміст

- 1. Що це за програма і хто нею користується
  - 1.1. Навіщо переробка
  - 1.2. Хто користувач
  - 1.3. Головні сценарії
- 2. Екрани і вікна в поточній версії
  - 2.1. Головне вікно — загальний вигляд
  - 2.2. Ліва панель фільтрів
  - 2.3. Список програм: стани
  - 2.4. Пошук, колонки, фільтри колонок
  - 2.5. Деталі програми
  - 2.6. Меню
  - 2.7. Розширена фільтрація (списки видалення .bcul)
  - 2.8. Майстер видалення
  - 2.9. Вікно Properties
  - 2.10. Налаштування (Ctrl+P)
  - 2.11. Менеджер автозапуску
  - 2.12. Малі вікна і діалоги
  - 2.13. Майстер першого запуску
  - 2.14. Українська локалізація
  - 2.15. Гарячі клавіші
- 3. Ті самі екрани в оригінальному BCU 6.3
  - 3.1. Головне вікно
  - 3.2. Меню і контекстне меню
  - 3.3. Properties
  - 3.4. Налаштування
  - 3.5. Розширена фільтрація
  - 3.6. Процес видалення
  - 3.7. Менеджер автозапуску
- 4. Сценарії крок за кроком
  - 4.1. Масове видалення (звичайне або тихе)
  - 4.2. Ручне видалення (зламаний деінсталятор)
  - 4.3. Пошук покинутих папок
  - 4.4. Видалення «за вікном»
  - 4.5. Деталі і властивості
  - 4.6. Списки видалення (.bcul)
  - 4.7. Експорт
- 5. Дані, які показує UI
  - 5.1. Обсяги
  - 5.2. Колонки списку
  - 5.3. Інші дані
- 6. Обмеження для дизайнера
  - 6.1. Поточна палітра (для довідки)
- 7. Відомі проблеми UI та побажання
  - 7.1. Помічено під час зйомки
  - 7.2. З документації проєкту
  - 7.3. Заплановано (потрібні макети)
- 8. Що чекаємо від дизайнера
- 9. Додаток: перелік скрінів

## 1. Що це за програма і хто нею користується

**Mass Package Purger** (далі MPP) — настільна програма для Windows 10/11, яка знаходить усі встановлені програми і видаляє їх пачками: десятки програм за один захід, тихо (без вікон інсталяторів) де це можливо, а потім знаходить і прибирає «залишки» — файли, папки та записи реєстру, які інсталятори забули.

MPP — це переробка відкритої програми **Bulk Crap Uninstaller** (BCU, автор Marcin Szeniak, ліцензія Apache-2.0). Ядро BCU (пошук програм, запуск деінсталяторів, пошук залишків) взято як є. Нове — весь інтерфейс: замість старого WinForms зроблено WPF з бібліотекою WPF-UI (Fluent-стиль Windows 11), світлою і темною темою, українською мовою.

### 1.1. Навіщо переробка

- UI оригінального BCU застарілий (WinForms 2010-х) і незручний: дрібний шрифт, сірі системні контроли, ліва панель-«простирадло» з фільтрами, без тем.
- Він ще й глючний: чекбокси в списку інколи не перемикаються («No uninstallers selected»), вікно завжди відкривається не так, як його закрили, дати встановлення бувають у майбутньому.
- Хочемо сучасний, читабельний, «лінивий» інтерфейс: мінімум кліків до результату, усе важливе видно одразу.

### 1.2. Хто користувач

- Основний користувач — сам автор (досвідчений користувач ПК, геймер, моддер). Близько **670 записів** у списку на його ПК: звичайні програми, ігри Steam, Store-застосунки, MSI-пакети, оновлення Windows, «покинуті» папки.
- Має проблеми із зором: контраст і розмір тексту критично важливі.
- Не любить зайвих кліків і діалогів: хоче, щоб типові задачі робилися за 1–3 дії.
- У перспективі — будь-хто, хто ставить і видаляє багато програм (геймери, тестувальники, адміністратори).

### 1.3. Головні сценарії

| Сценарій | Що робить користувач |
| --- | --- |
| Скан | Програма при старті сама сканує систему (~5 с), оновлення Windows доїжджають пізніше у фоні. F5 — пересканувати. |
| Пошук | Пише в рядок пошуку (Ctrl+F) назву, видавця або шлях; список фільтрується миттєво. |
| Фільтри | Джерела (Installer, MSI, Steam, Store, …), розмір, дата встановлення, «показати також» (системні компоненти, оновлення, захищені), швидкі фільтри, фільтр за значеннями колонки, розширена фільтрація (списки .bcul). |
| Вибір багатьох | Ставить галочки (або виділяє рядки), «Вибрати всі показані», «Інвертувати». Внизу з’являється панель дій з кількістю і розміром. |
| Масове видалення | Uninstall (Del) — звичайне, з вікнами деінсталяторів; Uninstall quietly (Shift+Del) — тихе. Відкривається майстер: підтвердження → (закрити програми, що заважають) → прогрес → пошук залишків → огляд залишків → підсумок. |
| Залишки | Після видалення — список знайдених файлів/папок/ключів реєстру з упевненістю (Very sure / Sure / Unsure / Unlikely). Певні вже позначені; файли йдуть у Кошик, реєстр експортується в .reg. |
| Деталі | Клік/подвійний клік по програмі — бічна панель деталей; Alt+Enter — вікно Properties з усіма даними. |
| Експорт | Дані вибраних програм у XML/CSV/JSON, .bat-скрипт видалення, PowerShell-скрипт для Store-застосунків, списки .bcul. |
| Інструменти | Менеджер автозапуску, пошук покинутих папок, видалення «за вікном/ярликом/файлом», з папки, точка відновлення, системні утиліти. |
| Налаштування | Ctrl+P — вікно налаштувань (7 вкладок); при першому запуску — короткий майстер (мова, тема, акцент, що показувати, вигляд списку). |
| Про програму | Help → About: зараз простий message box з текстом і ліцензіями. |

## 2. Екрани і вікна в поточній версії

Нижче — усі екрани як вони виглядають зараз (версія 0.2.0, темна тема, вікно 1440×900, акцент — системний синій). Скріни зроблено на реальному ПК користувача. Це **не еталон дизайну**, а опис того, що є і що має залишитися функціонально. Колірна палітра зараз своя «графітова» (суцільні поверхні з тонкими рамками), не Mica.

### 2.1. Головне вікно — загальний вигляд

![Рис. 1](screens/01_main_dark.png)

*Рис. 1. Головне вікно, темна тема, стан за замовчуванням (247 з 671 програм показано).*

![Рис. 2](screens/01_main_light.png)

*Рис. 2. Те саме вікно у світлій темі.*

Структура згори вниз:

1. **Заголовок вікна** (кастомний title bar WPF-UI): іконка (світла/темна залежно від теми), назва з версією, кнопки вікна. Якщо відкрито список .bcul — у назві «[Unsaved list]» або ім’я файлу.
2. **Рядок меню**: File, View, Quick filters, Selection, Basic operations, Advanced operations, Tools, Help (як у BCU). Basic/Advanced operations неактивні, поки нічого не вибрано.
3. **Шапка зі статистикою** (зліва): «247 / 671 apps shown», «1,74 TB disk space», «0 · 0 B selected» (акцентним кольором). Поруч — індикатор фонової роботи («Loading Windows updates…», «Checking signatures…»). За шапкою — м’яке акцентне світіння.
4. **Тулбар** (справа): Rescan (F5), Target uninstall, Uninstall, Uninstall quietly, Modify, Properties, | Settings, About. Зараз при ширині 1440 px показано лише іконки з підказками.
5. **Ліва панель фільтрів** (230–260 px, змінна ширина, сплітер): див. наступний розділ.
6. **Рядок пошуку над списком**: поле з підказкою «Search by name, publisher or folder», бейдж «Ctrl F», кнопка опцій пошуку, далі кнопки «Check every app shown», «Uncheck all», «Invert checks», «Choose columns».
7. **Список програм** (DataGrid): чекбокс, іконка, колонки; групування; сортування кліком по заголовку; у кожного заголовка — кнопка фільтра за значеннями.
8. **Treemap** під списком (вмикається у View): прямокутники пропорційні розміру програм; висота змінюється перетягуванням верхнього краю.
9. **Панель деталей** (виїжджає справа поверх списку або закріплена; див. нижче).
10. **Плаваюча панель дій** внизу списку, коли щось позначено.

### 2.2. Ліва панель фільтрів

![Рис. 3](screens/02_main_filter_pane_bottom.png)

*Рис. 3. Нижня частина панелі фільтрів (прокручено): Also show, List view, Highlight, Advanced filtering.*

| Блок | Елементи | Що робить |
| --- | --- | --- |
| SOURCES | Чекбокси джерел з кольоровою крапкою і лічильником: Installer 88, MSI 395, Steam 39, Store 93, Windows update 15, Orphaned folder 32, Other 9. Кнопки в заголовку: All, None, Invert, Reset. | Показати/сховати програми з джерела. Ctrl/Shift+клік вибирає кілька джерел, клік по чекбоксу тоді діє на всі вибрані. |
| SIZE | Чипи: Any size, Over 100 MB, Over 1 GB, Over 10 GB, Unknown size. Поля From / To з одиницями (MB/GB) і подвійний повзунок. | Фільтр за розміром; у поле можна ввести «150 MB», «1,5 GB»; повзунок іде за полями. |
| INSTALLED | Чипи: Any time, Last 7 days, Last 30 days, Last year, Older than a year, Unknown date. Поля дат From / To з календарем. | Фільтр за датою встановлення. |
| ALSO SHOW | System components, Updates (з індикатором завантаження), Protected apps, Tweaks, Missing uninstaller; Hide Microsoft apps. | Показ прихованих за замовчуванням категорій. Ті самі перемикачі є в Settings → Interface. |
| LIST VIEW | Check boxes, Groups. | Вибір чекбоксами або виділенням рядків; групування за колонкою сортування. |
| HIGHLIGHT | Signed uninstallers (зелена/синя крапки), Missing uninstallers (сіра), Special uninstallers (помаранчева/фіолетова), Color-blind colors. | Підсвічування імен у списку кольором (легенда BCU). Кольори для дальтоніків — палітра Okabe–Ito. |
| Кнопка | Advanced filtering… | Перетворює поточні фільтри на редактор списку .bcul (див. «Розширена фільтрація»). |

### 2.3. Список програм: стани

![Рис. 4](screens/04_main_checked_action_bar.png)

*Рис. 4. Позначено 3 програми: рядки з акцентною смугою зліва і тонованим фоном; у шапці «3 · 60,48 GB selected»; знизу — плаваюча панель дій.*

Плаваюча панель дій: «3 selected · 60,48 GB», перемикач **Quiet when possible**, кнопки **Clear** і **Uninstall** (акцентна). Зараз вона перекриває treemap.

![Рис. 5](screens/08_main_no_groups_highlights.png)

*Рис. 5. Групування вимкнено, підсвічування імен увімкнено: зелений — підписаний і перевірений деінсталятор, синій — підписаний без перевірки, помаранчевий — незареєстрована програма (лише на диску), фіолетовий — Store/Steam/компоненти/оновлення, сірий — деінсталятор відсутній.*

![Рис. 6](screens/05_main_search_results.png)

*Рис. 6. Пошук «steam»: список фільтрується під час набору, у полі з’являється кнопка очищення (Esc).*

![Рис. 7](screens/06_main_search_no_results.png)

*Рис. 7. Порожній результат: лише порожня таблиця, без повідомлення і без підказки, як скинути фільтри (потрібен дизайн порожнього стану).*

![Рис. 8](screens/07_main_quickfilter_chip.png)

*Рис. 8. Швидкий фільтр «Only web browsers»: біля пошуку з’являється чип з хрестиком.*

![Рис. 9](screens/05b_main_loading.png)

*Рис. 9. Сканування (F5): кільце прогресу і текстові повідомлення ядра по центру списку; у шапці — фонове завантаження оновлень Windows.*

![Рис. 10](screens/05c_main_loading_background_work.png)

*Рис. 10. Сканування, інший етап. Treemap під час скану показує старі дані.*

Стан **помилки** окремого екрана не має: помилки показуються діалогом «Something went wrong» / «Mass Package Purger — error» (той самий шаблон, що й PromptWindow нижче). Стан **«багато елементів»** — звичайний (671 запис, список віртуалізований). Стан **згрупований** — за замовчуванням увімкнений: заголовки груп за першою літерою/видавцем/розміром тощо (групує за колонкою сортування) з лічильником.

### 2.4. Пошук, колонки, фільтри колонок

![Рис. 11](screens/20_search_options_popup.png)

*Рис. 11. Опції пошуку: Match (Contains, Any of the words, Equals, Starts with, Ends with, Regular expression), Search in (Name/publisher/folder, All properties, Install folder, Uninstall commands, Registry key), Invert results, Reset.*

![Рис. 12](screens/21_column_chooser_popup.png)

*Рис. 12. Вибір колонок: 26 колонок даних з чекбоксами (Name не вимикається). Те саме меню — правим кліком по заголовку.*

![Рис. 13](screens/22_column_filter_popup.png)

*Рис. 13. Фільтр за значеннями колонки (кнопка-воронка в заголовку): пошук значень, All / None / Show all, список значень з лічильниками.*

### 2.5. Деталі програми

![Рис. 14](screens/03_details_slideover.png)

*Рис. 14. Панель деталей у режимі Slide-over (за замовчуванням): виїжджає поверх правої частини списку, закривається Esc або кліком поза нею.*

![Рис. 15](screens/03b_details_docked.png)

*Рис. 15. Режим Docked: панель стоїть поруч зі списком і йде за виділеним рядком. Видно проблеми: нижні кнопки обрізані, текст підпису обрізаний.*

Вміст панелі: іконка, назва, видавець; пігулки (джерело, версія, розрядність); картки «Size» і «Installed»; секції **UNINSTALL** (ким видаляється, чи може тихо, розгортання «Commands»), **LOCATIONS** (папка встановлення, ключ реєстру — кнопки «Відкрити» і «Копіювати»), **AUTOSTART** (якщо є: записи з вимкненням), **SIGNATURE**, «My note» з «Edit note»; можливі попередження (деінсталятор відсутній, захищена, покинута папка, системний компонент, оновлення, твік). Внизу кнопки **Uninstall**, **Properties**, **Search Google**. Третій режим — Off: деталі лише у вікні Properties.

![Рис. 16](screens/03_details_slideover_light.png)

*Рис. 16. Панель деталей у світлій темі.*

### 2.6. Меню

![Рис. 17](screens/10_menu_file.png)

*Рис. 17. File: Reload apps (F5); Open uninstall list… (Ctrl+O), Save list (Ctrl+S), Save list as…, Advanced filtering (list from current filters), Close list; Export data of selected apps…, Export to a batch uninstall script…, Create PowerShell remove script for Store apps…; Exit (Alt+F4).*

![Рис. 18](screens/11_menu_view.png)

*Рис. 18. View: Filters (панель), Show treemap, App details (Slide-over / Docked / Off), Search (Ctrl+F), Auto-resize columns.*

![Рис. 19](screens/12_menu_quickfilters.png)

*Рис. 19. Quick filters: Default filters, Only basic applications, Only system components, Everything; Only started automatically, Only web browsers; View only ▸ Tweaks, Unregistered, Updates, Missing uninstaller, Windows features, Store apps.*

![Рис. 20](screens/13_menu_selection.png)

*Рис. 20. Selection: Check every app shown, Uncheck all (Ctrl+Shift+A), Invert checks (Ctrl+I).*

![Рис. 21](screens/14_menu_basic_ops.png)

*Рис. 21. Basic operations: Uninstall (Del), Uninstall quietly (Shift+Del), Modify; Copy to clipboard ▸, Open in Explorer ▸, Open web page, Search online ▸ (Google, AlternativeTo, Slant, FossHub, SourceForge, GitHub, FileHippo), Run ▸; Show details, Properties (Alt+Enter), My note…*

![Рис. 22](screens/15_menu_advanced_ops.png)

*Рис. 22. Advanced operations: Uninstall manually (Ctrl+Shift+Del), Uninstall using MsiExec ▸ (/I, /X, /X /qb), Rename…, Disable autostart; Delete registry entry…, Back up registry entry… (Ctrl+B), Open in Regedit (Ctrl+R); Take ownership ▸.*

![Рис. 23](screens/16_menu_tools.png)

*Рис. 23. Tools: Startup manager; Find orphaned folders…, Uninstall by window, shortcut or file…, Uninstall from directory…; Create a restore point, Open System Recovery; Disk Cleanup, Microsoft troubleshooters, Install .NET Framework 3.5, Programs and Features; Settings (Ctrl+P).*

![Рис. 24](screens/17_menu_help.png)

*Рис. 24. Help: Open help (F1, HTML-довідка у браузері), Setup wizard…, Open logs folder, Reset all settings, Uninstall Mass Package Purger; About.*

![Рис. 25](screens/18_context_menu.png)

*Рис. 25. Контекстне меню рядка = Basic + Advanced operations (+ Include/Exclude in list, коли відкрито список .bcul).*

![Рис. 26](screens/19_context_copy_submenu.png)

*Рис. 26. Підменю Copy to clipboard: Full information (Ctrl+C), Program name, Product code (GUID), Full registry path, Uninstall command, Advanced… (копіювання за шаблоном).*

### 2.7. Розширена фільтрація (списки видалення .bcul)

![Рис. 27](screens/09_main_advanced_filtering_list.png)

*Рис. 27. Редактор списку замінює панель фільтрів: заголовок UNINSTALL LIST, ім’я файлу/«Unsaved list», кнопки Open/Save/Save as/More, пояснення, картки фільтрів (Include/Exclude, умови: властивість, порівняння, значення, Invert; + Condition), + Add filter.*

Логіка: програма показується, якщо її бере хоча б один Include-фільтр і не бере жоден Exclude; фільтр спрацьовує, коли виконано всі його умови. Файли сумісні з BCU. Проблема: панель шириною 230 px дуже тісна для такого редактора, значення умов виглядають «сирими» (наприклад «Is unregistered / Equals / !»).

### 2.8. Майстер видалення

Одне вікно (900×640) з кроками. Відкривається кнопкою Uninstall / Uninstall quietly / Del / Shift+Del. Скріни зроблено в режимі **Simulation** (нічого не видаляється), тому вгорі видно відповідне повідомлення.

![Рис. 28](screens/30_wizard_confirm.png)

*Рис. 28. Крок 1 «Ready to uninstall»: список програм (ручка для перетягування, чекбокс, іконка, назва, джерело і розмір, перемикач Quiet для кожної), знизу «3 to remove · 60,48 GB», перемикачі Quiet when possible, Several at once (і Restore point, якщо налаштовано Ask), кнопки Cancel / Uninstall.*

![Рис. 29](screens/31_wizard_confirm_order_menu.png)

*Рис. 29. Порядок видалення: перетягування за ручку або правий клік → Move to top / up / down / bottom.*

![Рис. 30](screens/30_wizard_confirm_light.png)

*Рис. 30. Крок 1 у світлій темі.*

Інші кроки (не зняті на скріни, бо для цього треба реально запустити видалення; див. аналоги BCU нижче та опис):

| Крок | Вміст |
| --- | --- |
| 1 — додаткові блоки | Попередження «Protected apps are skipped»; «Not everything can run quietly» зі списком програм без тихого режиму і кнопкою «Leave them out»; блок «You might also want to remove» — пов’язані програми з кнопкою Add. |
| 1b — Close running programs | Список процесів, що тримають файли: кнопка Close на кожному, End all, Continue anyway, Back; текст «Waiting for the programs to close…»; майстер іде далі сам, коли їх закрито. |
| 2 — Uninstalling… | Список програм з номером (#), статусом-пігулкою (Waiting, Uninstalling…, Done, Failed, Skipped, Protected, Already gone, Paused) і режимом (quiet / with its window). Кнопки Skip current, Stop after current; чекбокс «Put the PC to sleep when done» (30-секундний відлік з «Don’t sleep»). Правий клік по рядку: Skip, Terminate (з підтвердженням), Run uninstaller again, Uninstall manually, Open install folder, Properties. Тексти статусу: створення точки відновлення, запуск команд користувача. |
| 3 — пошук залишків | Кільце прогресу «Looking for leftovers…». Перед ним може бути питання «Look for leftovers?» (якщо в налаштуваннях Ask). |
| 4 — Leftovers found | Список, згрупований за програмою: чекбокс, іконка типу (файл/папка/реєстр/ярлик…), шлях, під ним «категорія · причини», праворуч пігулка упевненості (Very sure / Sure / Unsure / Unlikely) кольором. Кнопки All / None / Export, перемикач Show unlikely matches, підказка «Double-click an item to open it», кнопки Keep all / «Remove N items». Правий клік: Open location, Copy, Export. |
| 5 — Removing leftovers… | Прогрес; може бути питання «Export registry entries first?». |
| 6 — підсумок | «N of M uninstalled», скільки залишків видалено (файли в Кошику, реєстр експортовано), що не вдалося; кнопки Open backup folder, Close. |

Той самий майстер використовується для «Uninstall manually» (Manual uninstall: лише пошук і видалення залишків), «Find orphaned folders» і «Clean up Program Files».

### 2.9. Вікно Properties

![Рис. 31](screens/40_properties_1_overview.png)

*Рис. 31. Properties → Overview: таблиця «Name / Value» з усіма властивостями запису; знизу Copy tab, Save to file…, Close.*

![Рис. 32](screens/40_properties_2_uninstaller_file.png)

*Рис. 32. Вкладка Uninstaller file: властивості файлу деінсталятора.*

![Рис. 33](screens/40_properties_3_registry.png)

*Рис. 33. Вкладка Registry: значення з ключа реєстру.*

![Рис. 34](screens/40_properties_4_certificate_empty.png)

*Рис. 34. Вкладка Certificate у порожньому стані («No signature found…»).*

![Рис. 35](screens/40_properties_5_autostart.png)

*Рис. 35. Вкладка Autostart.*

![Рис. 36](screens/40_properties_1_overview_light.png)

*Рис. 36. Properties у світлій темі.*

### 2.10. Налаштування (Ctrl+P)

Вікно 880×680 (на скрінах розтягнуто по висоті), навігація зліва, справа — групи карток «заголовок + опис + перемикач/чипи». Знизу Reset to defaults, Cancel, Save. Мова застосовується після перезапуску.

![Рис. 37](screens/50_settings_1_appearance.png)

*Рис. 37. Appearance: Theme (Like Windows / Dark / Light), Accent colour (Teal, Violet, Coral, Blue, Amber, Windows accent), Language (English / Українська).*

![Рис. 38](screens/50_settings_1_appearance_light.png)

*Рис. 38. Appearance після вибору Light — тема переглядається одразу.*

![Рис. 39](screens/50_settings_2_interface.png)

*Рис. 39. Interface: App details (Slide-over / Docked / Off), Double-click on an app (Show details, Open properties, Check / uncheck, Uninstall, Open install folder, Do nothing), Load default list at start; List view (6 перемикачів); What the list shows (9 перемикачів, ті самі, що в панелі фільтрів).*

![Рис. 40](screens/50_settings_3_scanning.png)

*Рис. 40. Scanning: WHERE TO LOOK FOR APPS — джерела (реєстр, Store, Steam, Windows features, updates, Chocolatey, Scoop, Oculus, вбудовані твіки, папки без деінсталятора).*

![Рис. 41](screens/50_settings_3_scanning_b.png)

*Рис. 41. Scanning, низ: PROGRAM FOLDERS — автопошук папок, знімні диски, «Add program folder».*

![Рис. 42](screens/50_settings_4_uninstalling.png)

*Рис. 42. Uninstalling: QUIET MODE (7 перемикачів), SEVERAL AT ONCE (паралельно, максимум — NumberBox, один з вікном за раз, розумний порядок).*

![Рис. 43](screens/50_settings_4_uninstalling_b.png)

*Рис. 43. Uninstalling, низ: SAFETY — точка відновлення (Ask / Always / Never), не давати ПК заснути, блокувати вимкнення, дозволити захищені, симуляція.*

![Рис. 44](screens/50_settings_5_leftovers.png)

*Рис. 44. Leftovers: шукати залишки після видалення (Always / Ask / Never), з якої упевненості позначати автоматично, показувати малоймовірні, експорт реєстру перед видаленням, папка резервних копій.*

![Рис. 45](screens/50_settings_6_protected_folders.png)

*Рис. 45. Protected folders: вбудовані захищені папки (Vortex, Mod Organizer 2, Ludusavi, сама програма, системні папки Windows) з перемикачами; шляхи користувача на скріні замасковано.*

![Рис. 46](screens/50_settings_6_protected_folders_b.png)

*Рис. 46. Protected folders, низ: YOUR FOLDERS — «Add protected folder». Довгий список без пошуку і групування.*

![Рис. 47](screens/50_settings_7_commands.png)

*Рис. 47. Commands: виконувати свої команди до першого і після останнього деінсталятора (багаторядкові поля).*

### 2.11. Менеджер автозапуску

![Рис. 48](screens/60_startup_manager.png)

*Рис. 48. Startup manager: чипи типу (All, Startup, Scheduled task, Service, Browser helper), пошук; таблиця On (перемикач), Name з іконкою, Publisher, Type, Location, Command (моноширинний); знизу Rescan, Export…, лічильник «70 entries, 47 enabled», Close. Вимкнені записи — приглушені.*

![Рис. 49](screens/61_startup_manager_context_menu.png)

*Рис. 49. Правий клік: Open file location, Open where it is defined, Run command, Copy details (Ctrl+C), Create backup…, Move to registry, Run for all users, Enabled, Delete (Del).*

### 2.12. Малі вікна і діалоги

![Рис. 50](screens/70_orphaned_folders_scope.png)

*Рис. 50. Find orphaned folders: вибір місць пошуку (Program Files, ProgramData, AppData Roaming/Local/LocalLow, Game saves, Steam libraries) з поясненнями; Search / Cancel. Результат відкривається в майстрі на кроці огляду залишків.*

![Рис. 51](screens/71_target_uninstall.png)

*Рис. 51. Uninstall by window, shortcut or file: «приціл», який перетягують на вікно програми; Pick a file or shortcut…, Pick a folder…, зона drop.*

![Рис. 52](screens/72_advanced_copy.png)

*Рис. 52. Advanced copy: шаблон з {Property}, вставка властивості зі списку, Unescape, попередній перегляд, Copy / Cancel.*

![Рис. 53](screens/86_prompt_my_note.png)

*Рис. 53. Типове вікно-запит (PromptWindow): заголовок, текст, поле вводу, OK / Cancel. Так само виглядають Rename, підтвердження видалення ключа реєстру, Search online, помилки.*

![Рис. 54](screens/85_about.png)

*Рис. 54. About: зараз — стандартний message box з текстом про форк BCU і ліцензіями. Має стати нормальним вікном (див. розділ 7).*

Не зняті окремо: системні діалоги вибору файлу/папки (Open/Save list, Export, Uninstall from directory), HTML-довідка (F1, відкривається в браузері).

### 2.13. Майстер першого запуску

![Рис. 55](screens/80_setup_wizard_step1.png)

*Рис. 55. Setup, крок 1/3: мова, тема, акцент (зміни видно одразу).*

![Рис. 56](screens/80_setup_wizard_step2.png)

*Рис. 56. Крок 2/3: що показує список (приховані категорії) + дозвіл на видалення захищених.*

![Рис. 57](screens/80_setup_wizard_step3.png)

*Рис. 57. Крок 3/3: вигляд списку; Finish запускає скан. Skip залишає налаштування за замовчуванням.*

### 2.14. Українська локалізація

![Рис. 58](screens/01_main_dark_uk.png)

*Рис. 58. Головне вікно українською: тексти довші (меню, підписи, «без обмежень» у полі розміру вже обрізано), одиниці MB/GB не перекладені.*

### 2.15. Гарячі клавіші

| Клавіші | Дія |
| --- | --- |
| Ctrl+F, F3 | Фокус у пошук |
| Esc | Очистити пошук / закрити панель деталей |
| F5 | Пересканувати |
| F1 | Довідка |
| Del | Видалити позначені (або виділену) |
| Shift+Del | Видалити тихо |
| Ctrl+Shift+Del | Видалити вручну (лише залишки) |
| Alt+Enter | Properties |
| Ctrl+C | Копіювати повну інформацію |
| Ctrl+B | Резервна копія ключа реєстру |
| Ctrl+R | Відкрити в Regedit |
| Ctrl+Shift+A | Зняти всі позначки |
| Ctrl+I | Інвертувати позначки |
| Ctrl+P | Налаштування |
| Ctrl+O / Ctrl+S | Відкрити / зберегти список .bcul |
| Alt+F4 | Вихід |

## 3. Ті самі екрани в оригінальному BCU 6.3

Скріни зі встановленого BCU 6.3 на тому ж ПК, плюс офіційні зображення з сайту bcuninstaller.com і з посібника BCU (BCU_manual.html, що йде з програмою; репозиторій github.com/Klocman/Bulk-Crap-Uninstaller). Видалення в BCU не запускалося, тому вікна прогресу і залишків — з офіційних матеріалів.

### 3.1. Головне вікно

![Рис. 59](screens/bcu/01_bcu_main.png)

*Рис. 59. BCU 6.3: ліва панель (Search з методом порівняння і цільовою властивістю, Filtering, List view settings), тулбар з текстом, список з групами, treemap, статус-бар.*

![Рис. 60](screens/bcu/web_main_window.png)

*Рис. 60. Офіційний скрін головного вікна. Джерело: https://www.bcuninstaller.com/assets/1.png*

| Що | BCU | MPP зараз |
| --- | --- | --- |
| Пошук | У лівій панелі, з комбобоксами методу і властивості | Над списком, як у браузері; метод і область — у спливаючому меню |
| Фільтри | Набір чекбоксів | Джерела з лічильниками, розмір і дата (чипи + діапазони), швидкі фільтри з чипом, фільтри колонок |
| Статистика | Статус-бар унизу | Великі цифри в шапці (показано / місце / вибрано) |
| Деталі | Лише вікно Properties | Бічна панель (виїжджає або закріплена) + Properties |
| Вибір | Чекбокси (з багом, коли галочки не ставляться) | Чекбокси на view-model, акцентна смуга, плаваюча панель дій |
| Теми | Світла (системна) | Темна / світла / як у Windows + 6 акцентів |
| Прибрано | Rate…, статистика, перевірка оновлень, кеші, перемикачі тулбару/легенди | Свідомо: кеші показують застарілі дані; рейтинги — мертвий сервіс |

### 3.2. Меню і контекстне меню

![Рис. 61](screens/bcu/03_bcu_menu_basic_ops.png)

*Рис. 61. BCU: Basic operations.*

![Рис. 62](screens/bcu/02_bcu_context_menu.png)

*Рис. 62. BCU: контекстне меню рядка. MPP зберіг ті самі пункти й гарячі клавіші, прибрав Rate…, додав Show details і My note.*

![Рис. 63](screens/bcu/04_bcu_menu_view.png)

*Рис. 63. BCU: меню View.*

### 3.3. Properties

![Рис. 64](screens/bcu/05_bcu_properties.png)

*Рис. 64. BCU: вікно властивостей з вкладками. MPP: ті самі вкладки, таблиця на всю ширину, Copy tab / Save to file.*

### 3.4. Налаштування

BCU: маленьке вікно з 7 вкладками (General, Interface, Uninstallation, Detection, External tools, Folders, Miscellaneous), лише чекбокси. MPP: Appearance, Interface, Scanning, Uninstalling, Leftovers, Protected folders, Commands; кожна опція має опис. Перенесено все корисне, нове — теми, захищені папки (наприклад, Vortex), вибір режиму деталей.

![Рис. 65](screens/bcu/06_bcu_settings_1_General.png)

*Рис. 65. BCU Settings → General.*

![Рис. 66](screens/bcu/06_bcu_settings_3_Uninstallation.png)

*Рис. 66. BCU Settings → Uninstallation.*

![Рис. 67](screens/bcu/06_bcu_settings_4_Detection.png)

*Рис. 67. BCU Settings → Detection.*

### 3.5. Розширена фільтрація

![Рис. 68](screens/bcu/web_advanced_filtering.png)

*Рис. 68. BCU: вікно розширеної фільтрації. Джерело: https://www.bcuninstaller.com/assets/3.png*

У BCU це окреме вікно-редактор; у MPP — редактор у лівій панелі (тісно, див. проблеми).

### 3.6. Процес видалення

![Рис. 69](screens/bcu/manual_process_kill.png)

*Рис. 69. BCU: вікно «закрийте програми, що заважають» (з посібника BCU). У MPP — крок 1b майстра.*

![Рис. 70](screens/bcu/manual_uninstall_progress.png)

*Рис. 70. BCU: окреме вікно прогресу Uninstall progress з групами Uninstalling / Waiting / Completed (з посібника BCU). У MPP — крок 2 того самого майстра.*

![Рис. 71](screens/bcu/web_leftover_removal.png)

*Рис. 71. BCU: вікно видалення залишків з рівнем упевненості. Джерело: https://www.bcuninstaller.com/assets/4.png. У MPP — крок 4 майстра, з пігулками упевненості і причинами.*

![Рис. 72](screens/bcu/manual_leftover_removal.png)

*Рис. 72. BCU: вікно залишків (з посібника BCU).*

Різниця потоку: BCU відкриває кілька окремих вікон (майстер підтвердження з кількома сторінками → вікно прогресу → вікно залишків). MPP веде все в одному вікні-майстрі, підтвердження — один екран з перемикачами замість кількох сторінок.

### 3.7. Менеджер автозапуску

![Рис. 73](screens/bcu/web_startup_manager.png)

*Рис. 73. BCU: Startup manager. Джерело: https://www.bcuninstaller.com/assets/2.png. MPP: ті самі функції, перемикач On у рядку, чипи типів, пошук.*

## 4. Сценарії крок за кроком

### 4.1. Масове видалення (звичайне або тихе)

1. Головне вікно: пошук / фільтри → позначити програми чекбоксами (або виділити рядки, якщо чекбокси вимкнено).
2. Плаваюча панель дій: перемикач Quiet when possible → Uninstall (або Del / Shift+Del, або тулбар).
3. Майстер, крок 1: перевірити список, змінити порядок, вимкнути окремі, Quiet для кожної; за потреби «Leave them out» для тих, що не вміють тихо; Add пов’язані програми. Uninstall.
4. Крок 1b (якщо треба): закрити програми, які тримають файли.
5. Крок 2: стежити за прогресом; Skip / Terminate / Run again для завислих; опціонально «Put the PC to sleep when done».
6. Крок 3–4: пошук і огляд залишків; певні вже позначені; Remove N items або Keep all.
7. Крок 6: підсумок, Open backup folder, Close. Список у головному вікні оновлюється.

Екрани: головне вікно (01, 04), майстер (30, 31), далі кроки з таблиці вище; аналоги BCU — manual_process_kill, manual_uninstall_progress, web_leftover_removal.

### 4.2. Ручне видалення (зламаний деінсталятор)

1. Вибрати програму → Advanced operations → Uninstall manually (Ctrl+Shift+Del).
2. Майстер одразу шукає залишки (Manual uninstall: …).
3. Огляд залишків → Remove → підсумок.

### 4.3. Пошук покинутих папок

1. Tools → Find orphaned folders…
2. Вибрати місця (70_orphaned_folders_scope) → Search.
3. Огляд у майстрі (крок 4), порожні папки позначені, решта — на розсуд користувача; збереження ігор ніколи не позначаються автоматично.

### 4.4. Видалення «за вікном»

1. Тулбар Target uninstall або Tools → Uninstall by window, shortcut or file…
2. Перетягнути приціл на вікно програми, або вибрати файл/ярлик/папку, або кинути їх у вікно.
3. Знайдені програми йдуть у майстер видалення.

### 4.5. Деталі і властивості

1. Клік по рядку → подвійний клік (за замовчуванням Show details) → бічна панель.
2. Звідти: відкрити папку/реєстр, скопіювати шлях, нотатка, Uninstall, Properties.
3. Alt+Enter → вікно Properties з вкладками.

### 4.6. Списки видалення (.bcul)

1. File → Advanced filtering (з поточних фільтрів) або Open uninstall list (Ctrl+O).
2. Редагувати фільтри в лівій панелі; правий клік по програмах → Include / Exclude in list.
3. Save / Save as / Save as default list; Close list → назад до звичайних фільтрів.

### 4.7. Експорт

1. Позначити програми → File → Export data… (XML/CSV/JSON), або batch-скрипт, або PowerShell для Store.
2. Системний діалог збереження.

## 5. Дані, які показує UI

### 5.1. Обсяги

- На ПК користувача: **671 запис**, за замовчуванням показано ~247 (системні компоненти, оновлення, захищені, твіки приховані).
- Джерела: Installer 88, MSI 395, Steam 39, Store 93, Windows update 15, Orphaned folder 32, Other 9.
- Сумарний розмір показаного: ~1,7 TB; окремі ігри — до 200+ GB, дрібні записи — кілька KB.
- Список має **27 колонок** (чекбокс/іконка + 26 колонок даних); за замовчуванням видно 6 колонок даних, **20 приховано**. Користувач може вмикати будь-які, змінювати ширину і порядок; усе запам’ятовується.
- Довгі значення: GUID-назви, шляхи реєстру (100+ символів), команди деінсталяції з аргументами, версії типу 100.19.18806.0.

### 5.2. Колонки списку

| Колонка | За замовч. | Значення |
| --- | --- | --- |
| (чекбокс + іконка) | так | Позначка для масових дій; іконка програми або плитка з першою літерою в кольорі джерела. |
| Name | так | Назва програми (DisplayName). Може бути GUID. Колір — підсвічування (легенда). |
| Publisher | так | Видавець. |
| Version | так | Версія. |
| Installed | так | Дата й час встановлення; якщо інсталятор дав неможливу дату — береться з дат файлів (позначка в підказці). |
| Size | так | Розмір на диску + смужка відносного розміру (квадратний корінь). |
| Source | так | Джерело з кольоровою крапкою: Installer, MSI, Store, Steam, Windows feature, Windows update, Orphaned folder, Other. |
| Install folder | — | Папка встановлення. |
| Uninstall command | — | Команда звичайного видалення. |
| Registry key | — | Повний шлях ключа реєстру. |
| Quiet uninstall command | — | Команда тихого видалення (своя або згенерована ядром). |
| Installer | — | Тип деінсталятора (MSI, NSIS, Inno Setup, Steam, Store…). |
| Bits | — | 32 / 64-біт. |
| Autostart | — | Чи має записи автозапуску («2 of 3» тощо). |
| Certificate | — | Підпис: «✓ Видавець» або «(not verified)». |
| Uninstaller | — | Стан файлу деінсталятора: OK / Missing. |
| System component | — | Прихований Windows системний компонент. |
| Protected | — | Позначено як невидаляльне (NoRemove). |
| Product code | — | GUID MSI-продукту. |
| Website | — | Сайт програми. |
| Install source | — | Звідки встановлено. |
| Uninstaller folder | — | Папка деінсталятора. |
| Modify command | — | Команда «змінити/відновити». |
| Comment | — | Коментар з реєстру. |
| Display icon | — | Шлях до іконки. |
| Install date source | — | Звідки дата: Installer / File times. |
| My note | — | Власна нотатка користувача. |

### 5.3. Інші дані

- Залишки: шлях, тип (файл, папка, ключ/значення реєстру, ярлик, автозапуск, завдання, правило брандмауера…), категорія, причини, упевненість (4 рівні з кольорами), група = програма.
- Автозапуск: ~70 записів (стан, назва, видавець, тип, розташування, команда).
- Стани видалення: Waiting, Uninstalling…, Done, Failed, Skipped, Protected, Already gone, Paused.
- Групи: за літерою назви, видавцем, версією, датою (місяць), розміром (Under 10 MB … 10 GB and more), джерелом тощо — за колонкою сортування.

## 6. Обмеження для дизайнера

| Тема | Вимога |
| --- | --- |
| Платформа | WPF (.NET 10) + WPF-UI (lepo.co): Fluent / Windows 11 вигляд, кастомний title bar (FluentWindow). Іконки — Fluent System Icons (SymbolIcon у WPF-UI); нові іконки — SVG. Можна пропонувати Mica/Acrylic або лишити суцільну палітру — вирішимо разом (зараз суцільна «графітова», бо Mica погано читається поверх шпалер). |
| Теми | Обов’язково світла і темна (+ «як у Windows»). Акцентний колір змінний: 5 власних пресетів + системний акцент; дизайн має працювати з будь-яким акцентом. |
| Читабельність | Користувач має проблеми із зором: контраст тексту не нижче WCAG AA (4.5:1 для основного, 3:1 для великого/неактивного), основний текст не менше 13–14 px, без блідо-сірого на білому, чіткі стани фокусу. Кольорові позначки не мають бути єдиним носієм змісту (є режим для дальтоніків). |
| «Лінивий» UX | Мінімум кліків і діалогів; типові дії за 1–3 кліки; підтвердження лише там, де щось видаляється; розумні значення за замовчуванням. |
| Токени | Усе має лягати на стилі/брашів у ResourceDictionary: кольори, розміри, відступи, радіуси, типографіка, тіні. У Figma потрібна сторінка палітри/токенів (light + dark) з назвами, які ми перенесемо 1:1 у XAML. Жодних «одноразових» кольорів. |
| Список | DataGrid з ~700 рядків, 27 колонок, групування; має лишатися віртуалізованим: рядки однакової висоти (зараз ~42 px), без складних вкладених елементів у кожній клітинці, без анімацій на кожен рядок. Горизонтальна прокрутка лишається (широка смуга 18 px зі стрілками — бо тілт-колесо миші не доходить до вікна з правами адміністратора). |
| Розміри вікна | Головне вікно змінює розмір; мінімум зараз 900×560 (можна запропонувати інший розумний мінімум). Типові робочі розміри: 1280×820 … на весь екран 1920×1080. Панелі (фільтри, деталі) мають ширину зі сплітером і можуть ховатися. Діалоги — фіксованого розміру, але з прокруткою. |
| Локалізація | Зараз англійська й українська, далі — усі мови BCU (~20: німецька, французька, польська, арабська справа-наліво тощо). Закладати +30–40 % довжини тексту, перенесення рядків, без тексту в картинках. |
| Іконка | Вже є (див. нижче): темна плашка з синьою рамкою, програми падають у відкритий кошик, іскри й помаранчеві крихти; є світлий і темний варіант (SVG у tools/IconGen/Svg, малий варіант для ≤ 64 px). |
| Права | Програма завжди запускається з правами адміністратора (UAC при старті). |
| Паритет з BCU | Усі функції BCU мають лишитися доступними (меню, гарячі клавіші, контекстні меню). Компонування можна змінювати. |

![Рис. 74](screens/icon/AppIcon.png)

*Рис. 74. Поточна іконка (темний варіант). Також є screens/icon/AppIcon.Light.png і SVG-джерела.*

### 6.1. Поточна палітра (для довідки)

| Токен | Dark | Light | Де |
| --- | --- | --- | --- |
| AppBackgroundBrush | #0F1115 | #F3F4F7 | Фон вікна |
| SurfaceBrush | #16191F | #FFFFFF | Картки, панелі |
| SurfaceRaisedBrush | #1D2129 | #F6F7F9 | Підняті поверхні |
| SurfaceBorderBrush | #262B35 | #E2E5EB | Тонкі рамки, роздільники |
| RowHoverBrush | #1D2129 | #F1F3F6 | Наведення на рядок |
| RowSelectedBrush | #242A34 | #E7EAF0 | Виділений рядок |
| CheckedRowBrush | акцент 13 % | акцент 13 % | Позначений рядок |
| DangerBrush / SuccessBrush | #F25F5C / #3BB273 | те саме | Помилки / успіх |
| Highlight*Brush | зелений, синій, фіолетовий, помаранчевий, сірий | темніші варіанти | Підсвічування імен; окремий набір Okabe–Ito |
| Акценти | Teal #14B8A6, Violet #8B5CF6, Coral #F26D5B, Blue #3B82F6, Amber #F59E0B, системний |  | Акцентний колір |

Стилі в App.xaml: PaneCard, PaneHeader, StatValue / StatLabel / StatDivider, FlatButton, FlatToggle, AccentButton, FilterRow, RowCheck, ChipList / ChipRadio, ThumbOnlySlider, SearchFrame, FlatColumnHeader, CellText / CellTextSecondary, DetailLabel / DetailValue, Pill, скролбари. Нові компоненти у Figma бажано називати так само або дати таблицю відповідності.

## 7. Відомі проблеми UI та побажання

### 7.1. Помічено під час зйомки

| # | Проблема | Скрін |
| --- | --- | --- |
| 1 | Меню Basic operations у рядку меню відкривається порожнім після використання контекстного меню рядка (ті самі пункти спільні для обох меню). | 90_bug_basic_ops_menu_empty |
| 2 | Після перемикання деталей Docked → Slide-over колонки лишаються стиснутими (обрізані назви, порожнє місце праворуч), доки не натиснути Auto-resize columns. | 91_bug_columns_squashed_after_docked |
| 3 | Закріплена панель деталей: нижні кнопки обрізані, текст підпису обрізаний; немає прокрутки до кнопок. | 03b_details_docked |
| 4 | Порожній результат пошуку/фільтрів — порожня таблиця без повідомлення і без кнопки «скинути фільтри». | 06_main_search_no_results |
| 5 | Плаваюча панель дій перекриває treemap. | 04_main_checked_action_bar |
| 6 | Тулбар лише з іконками — неочевидно без підказок; дублює меню. | 01_main_dark |
| 7 | Панель фільтрів довга, потребує прокрутки; видно дві смуги прокрутки; редактор списку .bcul у 230 px дуже тісний, значення умов «сирі». | 02, 09 |
| 8 | Світла тема: другорядний текст (видавець, версія, дата) і підписи статистики занадто бліді; treemap пастельний — важко читати. | 01_main_light |
| 9 | Українська: «без обмежень» обрізано в полі розміру, «Оновлення Windows» обрізано в панелі, MB/GB не перекладені. | 01_main_dark_uk |
| 10 | Під час скану treemap показує старі дані; повідомлення прогресу — сирі тексти ядра. | 05b, 05c |
| 11 | Ті самі дії в трьох місцях (меню, тулбар, контекстне меню, плюс панель деталей) — перевантаження; варто продумати ієрархію, зберігши всі функції й гарячі клавіші. | 10–19 |
| 12 | Налаштування: довгі сторінки перемикачів, дрібний опис; список захищених папок без пошуку/групування. | 50_* |
| 13 | About — системний message box. | 85_about |

### 7.2. З документації проєкту

- Користувач хоче «багатший» вигляд, ніж «косплей Windows 11»: власні акценти, картки статистики, кольорові бейджі джерел, смужки розміру, панель дій, легкі анімації — без трюків.
- Ліва панель фільтрів у BCU була незручна — хочеться більше фільтрів, але зручніше.
- Перший запуск має пропонувати мову, акцент і тему (зроблено майстром; можна покращити).
- Вікно має відкриватися так, як його закрили (розмір, розгорнутість, монітор) — вже працює, дизайн не повинен це ламати.
- Майбутні функції, під які варто закласти місце: категорії залишків (Програма / Налаштування / Збереження ігор / Кеш / Реєстр / Ярлики / Автозапуск / Завдання), «ніколи не пропонувати це», історія видалень з відновленням, фільтр «не використовувалось N днів», пресети фільтрів.

### 7.3. Заплановано (потрібні макети)

- **Вікно About**: нормальна верстка з контролами (не message box): іконка, назва, версія, автор, подяка BCU з посиланням, і **ліцензії всіх бібліотек**, що використовуються (BCU — Apache-2.0, WPF-UI — MIT, CommunityToolkit.Mvvm — MIT, Microsoft.Extensions.DependencyInjection — MIT, ObjectListView — GPL-3.0, es.exe — MIT, Microsoft troubleshooters) — список, що росте разом із залежностями.
- **Сповіщення про оновлення**: програма бачить новий реліз на GitHub і пропонує оновитися на місці зі збереженням налаштувань (ненав’язливий банер/чип + діалог з changelog і прогресом).
- **Інсталятори** і релізи на GitHub — пізніше (вигляд інсталятора — опційно).
- Усі мови BCU (див. обмеження).

## 8. Що чекаємо від дизайнера

1. **Figma-фрейми для кожного екрана і стану** з розділу 2: головне вікно (за замовчуванням, позначено багато, порожній результат, сканування/прогрес, згрупований і без груп, швидкий фільтр, редактор списку), панель деталей (обидва режими), меню й контекстні меню, спливаючі вікна (опції пошуку, колонки, фільтр колонки), майстер видалення — **усі кроки** (1, 1b, 2, 3, 4, 5, 6, включно з таймером сну і помилками), Properties, Settings (усі вкладки), Startup manager, малі вікна (Orphaned, Target, Advanced copy, Prompt), майстер першого запуску, About (новий), сповіщення про оновлення.
2. **Світла і темна тема** для ключових екранів (як мінімум головне вікно, деталі, майстер, налаштування); решта — хоча б в одній темі, якщо токени однозначні.
3. **Сторінка компонентів і токенів**: кольори (light/dark, стани hover/pressed/disabled/focus), типографіка, відступи, радіуси, тіні, кнопки, чипи, перемикачі, чекбокси, поля, пігулки статусів/упевненості, рядок списку, заголовок колонки, картки, меню, скролбари.
4. **Специфікації**: сітка і відступи (кратні 4), розміри шрифтів і висота рядків, мінімальні розміри вікон і поведінка при зміні розміру (що ховається/згортається першим).
5. **Іконки у SVG** (усі нові або змінені), бажано 16/20/24 px.
6. Короткі нотатки до неочевидних взаємодій (перетягування, сплітери, анімації).

Питання й уточнення — до автора напряму. Після погодження макетів Claude перенесе їх у XAML (ResourceDictionary + стилі), потім звіримо скріни з Figma.

## 9. Додаток: перелік скрінів

Усі файли лежать у папці screens/ поруч із цим документом (screens/bcu/ — оригінальний BCU, screens/icon/ — іконка).

- `screens/01_main_dark.png`
- `screens/01_main_dark_uk.png`
- `screens/01_main_light.png`
- `screens/02_main_filter_pane_bottom.png`
- `screens/03_details_slideover.png`
- `screens/03_details_slideover_light.png`
- `screens/03b_details_docked.png`
- `screens/04_main_checked_action_bar.png`
- `screens/04_main_checked_action_bar_light.png`
- `screens/05_main_search_results.png`
- `screens/05b_main_loading.png`
- `screens/05c_main_loading_background_work.png`
- `screens/06_main_search_no_results.png`
- `screens/07_main_quickfilter_chip.png`
- `screens/08_main_no_groups_highlights.png`
- `screens/09_main_advanced_filtering_list.png`
- `screens/10_menu_file.png`
- `screens/11_menu_view.png`
- `screens/12_menu_quickfilters.png`
- `screens/13_menu_selection.png`
- `screens/14_menu_basic_ops.png`
- `screens/15_menu_advanced_ops.png`
- `screens/16_menu_tools.png`
- `screens/17_menu_help.png`
- `screens/18_context_menu.png`
- `screens/18_context_menu_light.png`
- `screens/19_context_copy_submenu.png`
- `screens/20_search_options_popup.png`
- `screens/21_column_chooser_popup.png`
- `screens/22_column_filter_popup.png`
- `screens/30_wizard_confirm.png`
- `screens/30_wizard_confirm_light.png`
- `screens/31_wizard_confirm_order_menu.png`
- `screens/40_properties_1_overview.png`
- `screens/40_properties_1_overview_light.png`
- `screens/40_properties_2_uninstaller_file.png`
- `screens/40_properties_3_registry.png`
- `screens/40_properties_4_certificate_empty.png`
- `screens/40_properties_5_autostart.png`
- `screens/50_settings_1_appearance.png`
- `screens/50_settings_1_appearance_light.png`
- `screens/50_settings_2_interface.png`
- `screens/50_settings_2_interface_b.png`
- `screens/50_settings_3_scanning.png`
- `screens/50_settings_3_scanning_b.png`
- `screens/50_settings_4_uninstalling.png`
- `screens/50_settings_4_uninstalling_b.png`
- `screens/50_settings_5_leftovers.png`
- `screens/50_settings_6_protected_folders.png`
- `screens/50_settings_6_protected_folders_b.png`
- `screens/50_settings_7_commands.png`
- `screens/60_startup_manager.png`
- `screens/61_startup_manager_context_menu.png`
- `screens/70_orphaned_folders_scope.png`
- `screens/71_target_uninstall.png`
- `screens/72_advanced_copy.png`
- `screens/80_setup_wizard_step1.png`
- `screens/80_setup_wizard_step2.png`
- `screens/80_setup_wizard_step3.png`
- `screens/85_about.png`
- `screens/86_prompt_my_note.png`
- `screens/90_bug_basic_ops_menu_empty.png`
- `screens/91_bug_columns_squashed_after_docked.png`
- `screens/bcu/01_bcu_main.png`
- `screens/bcu/02_bcu_context_menu.png`
- `screens/bcu/03_bcu_menu_basic_ops.png`
- `screens/bcu/04_bcu_menu_view.png`
- `screens/bcu/05_bcu_properties.png`
- `screens/bcu/06_bcu_settings_1_General.png`
- `screens/bcu/06_bcu_settings_2_Interface.png`
- `screens/bcu/06_bcu_settings_3_Uninstallation.png`
- `screens/bcu/06_bcu_settings_4_Detection.png`
- `screens/bcu/06_bcu_settings_5_Externaltools.png`
- `screens/bcu/06_bcu_settings_6_Folders.png`
- `screens/bcu/06_bcu_settings_7_Miscellaneous.png`
- `screens/bcu/manual_advanced_filtering.png`
- `screens/bcu/manual_leftover_removal.png`
- `screens/bcu/manual_main_window.png`
- `screens/bcu/manual_process_kill.png`
- `screens/bcu/manual_uninstall_progress.png`
- `screens/bcu/web_advanced_filtering.png`
- `screens/bcu/web_leftover_removal.png`
- `screens/bcu/web_main_window.png`
- `screens/bcu/web_startup_manager.png`
- `screens/icon/AppIcon.Dark.png`
- `screens/icon/AppIcon.Light.png`
- `screens/icon/AppIcon.png`
