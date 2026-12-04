NOVA LAUNCHER — ПОЛНЫЙ КОНТЕКСТНЫЙ ПРОМТ ДЛЯ ПЕРЕДАЧИ ДРУГОМУ ИИ
Версия контекста: 2026-12-04  
Проект: NOVA Launcher  
Текущая версия в разработке: 0.2.0 (NOVA Launch Center, полностью собственный интерфейс NOVA)
Стек: C# / .NET 10 / Windows Forms / Windows x64 EXE  
Язык общения с пользователем: русский
> Инструкция следующему ИИ: продолжай именно этот проект, не начинай его с нуля. NOVA обязана иметь собственный интерфейс, собственную логику и графику. Не копируй Voidstrap, его код, изображения, ресурсы, компоновку или оболочку. Перед изменениями изучи все файлы ниже. После каждого ответа обновляй этот контекст: история, GitHub/Actions статус и полное актуальное содержимое файлов. Не называй EXE готовым без подтверждённой Windows-сборки и проверенного артефакта.
---
1. ЦЕЛЬ И ОБЩАЯ ИДЕЯ
Пользователь хочет создать собственный Roblox launcher/bootstrapper под названием NOVA Launcher, по набору возможностей и общему направлению похожий на Voidstrap. Долгосрочно пользователь хочет красивый самостоятельный Windows EXE с загрузочным экраном, настройками оформления (шрифт, курсор, темы), безопасными настройками FPS, оптимизацией, запуском Roblox, управлением параметрами запуска и другими удобными функциями. Важны приятный современный интерфейс, собственный бренд NOVA и реальный распространяемый EXE.
Первоначально пользователь попросил начать с первого прототипа именно исходным кодом, не ZIP. Выбрана связка C# + .NET + `.cs`, с дальнейшей компиляцией в `.exe`. Существующий прототип сделан на .NET 10 Windows Forms.
2. ПОЛНАЯ ХРОНОЛОГИЯ ПРОЕКТНОЙ ЧАСТИ ЧАТА
Ниже — полная история сообщений, относящихся к созданию NOVA, доступная в текущем чате. Это не включает скрытые системные инструкции или внутренние рассуждения ассистента.
Сообщение пользователя №1 — начальная постановка задачи
Пользователь написал (с сохранением исходной формулировки и опечаток):
> «давай сделаем свой аунер для роблокс, там можно будет выбрать шрифт курсор,анлок фпс оптимизация,и тд короче функции примерноо какк в voidstrap делать будем exe расивый лоадер ерез /net компияцию и .cs давай 1 проотип именно код не зип»
Смысл запроса: разработать собственный Roblox launcher, в котором будут настройки шрифта, курсора, FPS unlock/настройки FPS, оптимизация и другие функции уровня Voidstrap; в перспективе нужен красивый EXE и загрузчик; технологии — .NET и C#; сначала нужен первый прототип кодом, а не ZIP.
Ответ ассистента №1 — направление прототипа
Ассистент предложил начать с C#/.NET Windows Forms. До разработки проверил актуальные ограничения Roblox: локальные Fast Flags ограничены официальным allowlist, поэтому нельзя строить функциональность на устаревших неофициальных FPS-флагах. Было заявлено, что FPS будет отражён как настройка-подсказка к официальному меню Roblox; оформление шрифтом и курсором пока действует на само окно NOVA, а не на игровой клиент.
Первый прототип получил имя NOVA Launcher, версию 0.1.0 и файлы:
`Program.cs` — приложение и пользовательский интерфейс;
`NovaRobloxLauncher.csproj` — проект .NET;
позднее добавлены `BuildNOVA.bat`, `README.md`, `.gitignore`, `.github/workflows/build-windows.yml` и этот контекстный файл.
Были заявлены следующие функции прототипа: тёмный интерфейс NOVA, запуск Roblox через URI, выбор шрифта интерфейса лаунчера, выбор курсора интерфейса лаунчера, настройка-подсказка FPS, безопасная очистка старых Roblox log-файлов и сохранение настроек в JSON.
Ассистент дал команды `dotnet restore` и `dotnet publish` в первоначальном объяснении сборки. Пользователь позднее отдельно попросил не делать отдельный restore — см. следующее сообщение. Важно: в текущей версии `BuildNOVA.bat` отдельной команды `dotnet restore` нет.
В первом ответе ассистент честно отметил, что не подтверждал реальную компиляцию Windows EXE в этой среде.
Сообщение пользователя №2 — требования к процессу, GitHub и EXE
Пользователь написал:
> «и не надо ресторе делать,и самаЯ обязательная чатьс после каждоого сообщение пиши контекстный промт за весь чат ну сучай лимита,дам другой ии она наччнет РОВНО с этого моомента в промт должно входить коды файлов и тд,и если ты можешь создай репозицию на итхабе,так ече будет сама будешь exe делать»
Обязательные пожелания из этого сообщения:
Не просить пользователя отдельно выполнять `dotnet restore` и не включать отдельный restore-шаг в локальный сценарий сборки.
После каждого ответа ассистента обязательно предоставлять контекстный промт по всей проектной части чата, чтобы другой ИИ мог продолжить ровно с текущего состояния.
В контекстный промт должны входить история диалога, все решения и полный код файлов, а не только краткое описание.
Пользователь хочет, чтобы ассистент сам получал собранный EXE, по возможности через GitHub Actions/Windows build.
Пользователь попросил создать GitHub repository, если это возможно.
Ответ ассистента №2 — build-скрипт, workflow и GitHub-ограничение
Ассистент сообщил, что убрал отдельный `dotnet restore` из инструкции и подготовил:
`BuildNOVA.bat` — один вызов `dotnet publish` для локальной сборки в Windows;
`.github/workflows/build-windows.yml` — автоматическая сборка self-contained single-file Windows x64 EXE на `windows-latest` при push в `main` или вручную, если workflow dispatch доступен;
`README.md`;
`.gitignore`;
`NOVA_CONTEXT_PROMPT.md` с историей и полным содержимым исходников.
Ассистент объяснил, что среда разработки сама работает на Linux, и без Windows/.NET toolchain не может локально собрать WinForms EXE. Было сказано, что GitHub-подключение доступно, но инструмента создания нового репозитория не обнаружено; пользователь был приглашён создать пустой репозиторий и прислать ссылку.
Сообщение пользователя №3 — запрос на все файлы и подтверждение GitHub
Пользователь написал:
> «дай скачат ьвсе файлы,и ты подкллчилась к гитхаб? и в контекст промт деай громным ой итхаб и ВСЯ история ата вся и ккаждый код»
Текущая задача: предоставить прямые ссылки для скачивания каждого файла проекта, прозрачно сообщить реальный статус GitHub-подключения, увеличить контекстный файл и включить в него историю и полный код всех файлов.
Ответ ассистента №3 — что сделано в этом обновлении
Проверены реальные файлы в `/mnt/data/nova_roblox_launcher/`.
Подтверждено наличие всех семи файлов проекта, включая workflow и прежний контекст.
Проверено GitHub-подключение через инструменты: успешно получен логин авторизованного GitHub-пользователя `abu600x-create` и список доступных ему репозиториев. Значит, GitHub connector действительно подключён и авторизован.
В доступном наборе GitHub-инструментов нет действия создания нового репозитория (`create_repository` отсутствует). Поэтому новый репозиторий ещё НЕ создан.
Никакие файлы в существующие репозитории пользователя не загружались и не менялись.
Ни один EXE пока не собран.
Обновлён этот файл `NOVA_CONTEXT_PROMPT.md`: добавлены полная проектная хронология, подтверждённый GitHub-статус и все точные исходники/конфигурации ниже.
Сообщение пользователя №4 — просит самостоятельно создать GitHub и полный ZIP
Пользователь написал:
> «ВСНЕ СООЗДАЙ ГИТХАБ,И СДЕЛАЙ ТАМ И ДАЙ ССЫЛУ НА ВЕСЬ ИЗП»
Пользователь хотел, чтобы ассистент сам создал новый GitHub-репозиторий, загрузил туда весь проект и дал ссылку на единый ZIP. При первой проверке `abu600x-create/NOVA-Launcher` ещё не существовал (GitHub API вернул 404), а доступный набор GitHub-действий не содержал метода `create_repository`. Ассистент честно сообщил об ограничении и предложил пользователю создать пустой репозиторий.
Сообщение пользователя №5 — сообщает, что репозиторий создан (неправильная раскладка)
Пользователь написал:
> «DCT CJJPLFK HTGJ `NOVA-Launcher` NTGTHM CLTRKFQ»
При переключении клавиатуры это читается как: «ВСЕ СОЗДАЛ РЕПО `NOVA-Launcher` ТЕПЕРЬ СДЕЛАЙ». Ассистент повторно проверил GitHub, обнаружил public repo `abu600x-create/NOVA-Launcher`, подтвердил права записи и загрузил туда проект.
Сообщение пользователя №6 — просит загрузить все файлы, собрать EXE и дать ссылку
Пользователь подтвердил создание репозитория и ожидает, что ассистент самостоятельно завершит загрузку файлов, сборку EXE через GitHub Actions и подготовит полный ZIP.
Ответ ассистента №6 — загрузка, исправление компиляции и успешная сборка
Ассистент загрузил в `main` исходники и конфигурацию: `Program.cs`, `NovaRobloxLauncher.csproj`, `BuildNOVA.bat`, `.github/workflows/build-windows.yml`, `README.md`, `.gitignore`, `NOVA_CONTEXT_PROMPT.md`. Первый полный запуск Actions обнаружил ошибки компиляции. По логам исправлены `CS1628` (out-параметр `status` захватывался lambda) и четыре `WFO1000` (WinForms serialization warnings для runtime properties `GradientPanel`). Исправления находятся в `Program.cs`, commit `918c993d0598b104ab96ff31f1df78e8f4daf791`.
После исправления GitHub Actions runs 3, 4, 5 и 6 завершились `success`. Самый свежий artifact run 6 скачан и проверен как Windows PE32+ GUI x86-64. Контекстный файл в GitHub обновлён commit `6c47bcc0524cb26ca4ee0c7631aff3d13d371f7b`; run 6 успешно собрал именно этот commit.
Ответ ассистента №7 — финальный комплект
Созданы и проверены:
`/mnt/data/NOVA-Launcher.exe` — настоящий Windows x64 EXE из успешного GitHub Actions run 5;
`/mnt/data/NOVA-Launcher-Complete.zip` — полный пакет с исходниками, workflow, README, полным контекстом и EXE внутри;
`/mnt/data/nova_roblox_launcher/NOVA_CONTEXT_PROMPT.md` — актуальная версия контекста с историей, статусом GitHub/Actions и полным содержимым исходников.
ZIP проверен через `ZipFile.testzip()` (ошибок нет). EXE header проверен командой `file`: `PE32+ executable for MS Windows 6.00 (GUI), x86-64`. Важно: EXE собран на GitHub Windows runner и структурно проверен; интерактивный runtime-тест на Windows desktop в этой среде не выполнялся.
3. ПОДТВЕРЖДЁННЫЙ СТАТУС GITHUB
GitHub connector подключён и авторизован под аккаунтом `abu600x-create`.
Репозиторий: https://github.com/abu600x-create/NOVA-Launcher  
Полное имя: `abu600x-create/NOVA-Launcher`  
Visibility: public  
Default branch: `main`  
Repository ID: `1483477140`
Файлы в `main`:
`README.md` — commit `3759eca5c58df45e25619e7ba2c662f3d3776769`;
`NovaRobloxLauncher.csproj` — commit `b8c522fa5f994a87dc09be4b38432b2f0c6e844b`;
`.gitignore` — commit `726d6b47522deee37ad971ae88365c1d43cf91a1`;
`BuildNOVA.bat` — commit `867880a9d3cbcc70b3cfdbec5305dfb7287cd494`;
`.github/workflows/build-windows.yml` — commit `a152368443d5fa959c0162a0a1fe2269c90d7017`;
`Program.cs` — первоначальный commit `ffaf7ecb34c1e779345449c0ae870fa159b6db`, затем исправления сборки commit `918c993d0598b104ab96ff31f1df78e8f4daf791`;
`NOVA_CONTEXT_PROMPT.md` — commit `5b04898c7035feb99593ca03432f01b6ba5d8ff1` (история + полные source snapshots).
GitHub Actions:
Run 1 `47335018064` — failure на промежуточном коммите до загрузки полного набора исходников.
Run 2 `47335152472` — failure из-за CS1628 и WinForms analyzer WFO1000. Причины исправлены ниже.
Run 3 `47335379354` — SUCCESS, commit `918c993d0598b104ab96ff31f1df78e8f4daf791`.
Artifact run 3: ID `15842030367`, name `NOVA-Launcher-win-x64`, download URL внутри GitHub Actions. Размер ZIP `51,667,916` bytes; GitHub digest `sha256:6a0636d88be08cc6c40556a4c0f0b7e53f76c108cb87f47b04f1732c08db2edf`.
Run 4 `47335551801` — SUCCESS, commit `5b04898c7035feb99593ca03432f01b6ba5d8ff1`.
Run 5 `47335845344` — SUCCESS, commit `19bd150921e9ba3a0e9796f6213eb3dc63649f41`; подтверждённая сборка исходного кода, используемая для EXE в комплекте.
Artifact run 5: ID `15842071048`, name `NOVA-Launcher-win-x64`, ZIP размером `51,667,914` bytes, digest `sha256:4a8c8fb75cb7f9ea2bc5a98e3efcf008d16c3fac4afbf2c1307f1a25a42ed83e`.
GitHub context prompt обновлён commit `6c47bcc0524cb26ca4ee0c7631aff3d13d371f7b`; run 6 `47336276280` завершился `SUCCESS`. Код приложения в этом commit не менялся.
Artifact run 5 был скачан и проверен. Затем после успешного run 6 `47336276280` скачан artifact ID `15841807772`, name `NOVA-Launcher-win-x64`, ZIP размером `51,667,916` bytes, digest `sha256:ea3244104351e98935180965b6b7c15418b57cca37e7a17292f2cf2b2479aead`. Внутри `NOVA Launcher.exe` — PE32+ Windows GUI executable, x86-64, размер `51,667,768` bytes, SHA-256 `10fb288b123afb5d5762eecc1802e29976a6e123dd7c621469f198eed78796b3`. Локальный проверенный путь: `/mnt/data/NOVA-Launcher.exe`.
Текущий точный GitHub-статус: connector connected/authenticated; repo exists/public; все исходные файлы и context prompt загружены; runs 3, 4, 5 и 6 завершились success; artifact run 6 скачан и проверен; commit `6c47bcc0524cb26ca4ee0c7631aff3d13d371f7b` содержит актуализированный GitHub context prompt.
Не просить и не принимать GitHub Personal Access Token, пароль или иные credentials.
4. ТОЧНЫЕ ТРЕБОВАНИЯ ПОЛЬЗОВАТЕЛЯ К ДАЛЬНЕЙШЕЙ РАБОТЕ
Общаться на русском языке.
Продолжать NOVA Launcher, не начинать новый проект.
Изначально пользователь просил сначала именно код, не ZIP; позднее явно попросил дать ссылки на все файлы и ZIP-архив всего проекта. В текущих ответах, когда пользователь просит полный комплект, дать ZIP и отдельно контекстный файл/репозиторий.
Не добавлять отдельный `dotnet restore` шаг. Локальная сборка запускается через `BuildNOVA.bat`, в котором выполняется один `dotnet publish`. Важно говорить точно: на чистом проекте SDK может автоматически выполнить восстановление assets/dependencies внутри `dotnet publish`; это не отдельный ручной restore. Не пытаться отключить это через `--no-restore` для первой сборки, если assets отсутствуют.
После каждого своего ответа обязательно прикладывать обновлённый большой файл `NOVA_CONTEXT_PROMPT.md` со всей проектной историей, текущими решениями, GitHub-статусом и полным актуальным содержимым всех файлов проекта. В финальном ответе отдельно дать ссылку на файл контекста и прямые ссылки на каждый исходник.
Пользователь ожидает, что ассистент самостоятельно организует реальную сборку EXE. Для этого использовать GitHub Actions на Windows runner, когда исходники будут в новом репозитории; проверить workflow result и скачать именно реальный artifact. Не заявлять, что EXE собран, пока его существование не проверено.
Не менять другие GitHub repositories пользователя. Репозиторий `abu600x-create/NOVA-Launcher` уже создан пользователем; текущий проект загружен именно туда.
Сохранять структуру директорий на GitHub, проверять коммиты и workflow после каждого push.
Сохранять текущий дизайн/код, не переписывать всё без необходимости. Предлагать постепенные версии и объяснять изменения.
5. ТЕКУЩАЯ СТРУКТУРА ПРОЕКТА
```text
NOVA-Launcher/
├── Program.cs
├── NovaRobloxLauncher.csproj
├── BuildNOVA.bat
├── README.md
├── .gitignore
├── NOVA_CONTEXT_PROMPT.md
└── .github/
    └── workflows/
        └── build-windows.yml
```
В локальном полном пакете дополнительно находится `publish/NOVA Launcher.exe`, полученный из успешного GitHub Actions artifact. Папка `publish/` исключена из Git через `.gitignore` и не загружается в репозиторий как бинарный файл.
6. ЧТО УЖЕ РЕАЛИЗОВАНО В ПРОТОТИПЕ 0.1.0
Точный код находится ниже. Вкратце:
Тёмное окно Windows Forms с названием NOVA Launcher.
Верхняя панель бренда NOVA и боковая навигация.
Страницы Home, Appearance и Optimization.
Настройки шрифта и курсора для элементов самого лаунчера.
Запуск `roblox://` с fallback на сайт Roblox.
Настройка-подсказка Maximum Frame Rate, не являющаяся настоящим FPS unlocker.
Опциональная очистка только файлов логов Roblox старше 14 дней в `%LocalAppData%\Roblox\logs`.
Сохранение пользовательских настроек JSON в `%AppData%\NovaRobloxLauncher\settings.json`.
Снижение визуальных эффектов самого лаунчера.
Пользовательский визуальный стиль с тёмными карточками, фиолетовым акцентом и округлёнными элементами.
7. ОГРАНИЧЕНИЯ И БЕЗОПАСНЫЕ ТЕХНИЧЕСКИЕ РЕШЕНИЯ
Roblox ограничил локальные Fast Flags официальным allowlist. Не возвращать старые неподдерживаемые FFlag-трюки как FPS unlocker. Использовать официальную пользовательскую настройку Maximum Frame Rate и проверять актуальные правила Roblox перед изменениями.
Текущий `FpsHint` — предпочтение/подсказка в NOVA, а не функция изменения FPS игры. Нельзя обещать прирост FPS от этого параметра.
Выбор шрифта и курсора влияет только на NOVA UI, не на окно игрового клиента. Чтобы курсор применялся в Roblox, требуется отдельное исследование официально допустимых способов; не обещать это сейчас.
Не внедрять DLL, не патчить Roblox-клиент, не менять память процесса, не обходить античит или иные защиты.
Не удалять неизвестные системные или игровые файлы при оптимизации.
Текущая очистка должна оставаться ограниченной логами Roblox старше 14 дней.
Не запускать команды от имени администратора без технической необходимости.
8. СБОРКА И EXE
Локальная сборка Windows
Требуется установленный .NET 10 SDK. Запустить `BuildNOVA.bat`. Он выполняет одну команду `dotnet publish` и выводит single-file self-contained x64 executable в `publish\NOVA Launcher.exe`. Отдельного ручного `dotnet restore` в BAT нет; SDK может выполнить implicit restore внутри publish при первом запуске на чистой папке.
Подтверждённая GitHub Actions сборка
Run 3 (`47335379354`) завершился SUCCESS на commit `918c993d0598b104ab96ff31f1df78e8f4daf791`; artifact ID `15842030367` был скачан и проверен.
Run 4 (`47335551801`) завершился SUCCESS на commit `5b04898c7035feb99593ca03432f01b6ba5d8ff1`, включая контекстный файл. Его artifact ID `15840768096`, name `NOVA-Launcher-win-x64`, ZIP размером `51,667,921` bytes, digest `sha256:252e36924c201a9a65588a09de11ea98effe1b3756d0b59a37a32e29ad9063dd`.
Artifact run 4 скачан и распакован. Внутри `NOVA Launcher.exe`: PE32+ Windows GUI x86-64, размер `51,667,768` bytes, SHA-256 `95bae8fffed63bcf6e57940ff34ad840bbd3314a06832cb9b8faab2889d01d20`. Проверенный локальный файл: `/mnt/data/NOVA-Launcher.exe`.
Прямая ссылка на run 4: https://github.com/abu600x-create/NOVA-Launcher/actions/runs/47335551801
Проверка последующих изменений
После актуализации `NOVA_CONTEXT_PROMPT.md` в GitHub был создан commit `19bd150921e9ba3a0e9796f6213eb3dc63649f41`; он запустил run 5 `47335845344`. Run 5 завершился `success`; artifact скачан и проверен. Его статус можно проверить отдельно.
9. СТАТУС ТЕКУЩЕЙ СРЕДЫ И НЕВЫПОЛНЕННЫЕ ШАГИ
Локальная рабочая папка: `/mnt/data/nova_roblox_launcher/`.
Файлы: `Program.cs`, `NovaRobloxLauncher.csproj`, `BuildNOVA.bat`, `README.md`, `.gitignore`, `.github/workflows/build-windows.yml`, `NOVA_CONTEXT_PROMPT.md`.
Публичный GitHub-репозиторий: https://github.com/abu600x-create/NOVA-Launcher.
Все основные исходники и handoff-контекст загружены в `main`.
`Program.cs` исправлен в commit `918c993d0598b104ab96ff31f1df78e8f4daf791`.
Run 3 и Run 4 завершились SUCCESS.
Artifact run 4 скачан; файл EXE проверен как PE32+ Windows x64.
`NOVA-Launcher.exe` находится по `/mnt/data/NOVA-Launcher.exe`.
Полный ZIP исходников + EXE будет сформирован как `/mnt/data/NOVA-Launcher-Complete.zip`.
GitHub Actions run 5 ID `47335845344` и run 6 ID `47336276280` завершились success. Run 6 построил commit `6c47bcc0524cb26ca4ee0c7631aff3d13d371f7b`; artifact ID `15841807772` downloaded.
Последний EXE run6 проверен как PE32+ Windows GUI x86-64; SHA-256 `10fb288b123afb5d5762eecc1802e29976a6e123dd7c621469f198eed78796b3`. Размер `51,667,768` bytes.
Полный пакет `/mnt/data/NOVA-Launcher-Complete.zip` содержит исходники, workflow, README, `.gitignore`, полный context prompt и `publish/NOVA Launcher.exe`; ZIP integrity test passed. Размер `46,068,715` bytes, SHA-256 `14651ad18d5ab797bd6f27169da2734feb8824dc7f0ca6774574718163e63089`.
GitHub context prompt обновлён до commit `6c47bcc0524cb26ca4ee0c7631aff3d13d371f7b`; run 6 `47336276280` завершился success; artifact ID `15841807772` скачан и проверен.
Локальная среда Linux без .NET SDK; EXE был собран на `windows-latest` runner GitHub Actions, а не локально.
10. ЧТО ДЕЛАТЬ ДАЛЬШЕ
Следующие действия — только продолжение проекта NOVA 0.2.0 по запросу пользователя: загрузочный экран, темы/шрифты, импорт курсоров, проверка версии Roblox, безопасные настройки производительности и установщик.
После любого нового изменения обновить GitHub, локальный context prompt, полный ZIP и описать точный статус сборки.
Пользователю можно выдать полный комплект: repo link, полный ZIP и настоящий собранный EXE — run 6 успешно завершён и artifact проверен.
11. ПОЛНЫЙ АКТУАЛЬНЫЙ КОД И СОДЕРЖИМОЕ ФАЙЛОВ
Следующие секции — исходники в полном виде на текущий момент. Не пропускай части кода. При любом изменении синхронно обновляй эти секции.
FILE: `Program.cs`
````text
using System;
using System.Diagnostics;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm(AppSettings.Load()));
    }
}

internal sealed class AppSettings
{
    public string FontFamily { get; set; } = "Segoe UI";
    public string CursorStyle { get; set; } = "Стандартный";
    public int FpsHint { get; set; } = 144;
    public bool ReduceLauncherEffects { get; set; }
    public bool CleanOldLogs { get; set; }

    private static string SettingsDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "NovaRobloxLauncher");

    private static string SettingsPath => Path.Combine(SettingsDirectory, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
                return new AppSettings();

            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsPath))
                   ?? new AppSettings();
        }
        catch
        {
            return new AppSettings();
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(SettingsDirectory);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(this,
                new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось сохранить настройки.\n{ex.Message}",
                "NOVA Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

internal sealed class MainForm : Form
{
    private static readonly Color BackgroundColor = Color.FromArgb(13, 16, 25);
    private static readonly Color SurfaceColor = Color.FromArgb(21, 26, 39);
    private static readonly Color SurfaceLightColor = Color.FromArgb(29, 36, 53);
    private static readonly Color AccentColor = Color.FromArgb(117, 92, 255);
    private static readonly Color MainTextColor = Color.FromArgb(240, 242, 250);
    private static readonly Color MutedTextColor = Color.FromArgb(150, 160, 181);

    private readonly AppSettings _settings;
    private readonly Panel _pageHost = new() { Dock = DockStyle.Fill, BackColor = BackgroundColor };
    private readonly Button _homeNav;
    private readonly Button _appearanceNav;
    private readonly Button _performanceNav;
    private readonly Label _statusLabel;

    public MainForm(AppSettings settings)
    {
        _settings = settings;

        Text = "NOVA Launcher";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(980, 650);
        Size = new Size(1120, 740);
        BackColor = BackgroundColor;
        ForeColor = MainTextColor;
        Font = new Font("Segoe UI", 9.5f);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = BackgroundColor,
            ColumnCount = 2,
            RowCount = 2,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 224));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var topBar = BuildTopBar();
        var sidebar = BuildSidebar(out _homeNav, out _appearanceNav, out _performanceNav, out _statusLabel);

        layout.Controls.Add(topBar, 0, 0);
        layout.SetColumnSpan(topBar, 2);
        layout.Controls.Add(sidebar, 0, 1);
        layout.Controls.Add(_pageHost, 1, 1);
        Controls.Add(layout);

        _homeNav.Click += (_, _) => ShowDashboard();
        _appearanceNav.Click += (_, _) => ShowAppearance();
        _performanceNav.Click += (_, _) => ShowPerformance();

        ApplyAppearance();
        ShowDashboard();

        Shown += (_, _) =>
        {
            if (_settings.CleanOldLogs)
                CleanOldRobloxLogs(showResult: false);
        };

        FormClosing += (_, _) => _settings.Save();
    }

    private Panel BuildTopBar()
    {
        var bar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(17, 21, 33),
            Padding = new Padding(24, 0, 24, 0)
        };

        var logo = new Panel
        {
            Size = new Size(38, 38),
            Location = new Point(24, 17),
            BackColor = AccentColor
        };
        logo.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new LinearGradientBrush(logo.ClientRectangle,
                Color.FromArgb(143, 111, 255), Color.FromArgb(74, 115, 255), 35f);
            using var path = RoundedRect(new Rectangle(0, 0, logo.Width - 1, logo.Height - 1), 11);
            e.Graphics.FillPath(brush, path);
            using var font = new Font("Segoe UI", 16, FontStyle.Bold);
            TextRenderer.DrawText(e.Graphics, "N", font, logo.ClientRectangle,
                Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };

        var brand = MakeLabel("NOVA", 15, FontStyle.Bold, MainTextColor);
        brand.Location = new Point(73, 14);
        brand.AutoSize = true;
        var subtitle = MakeLabel("ROBLOX LAUNCHER  /  PROTOTYPE", 8.5f, FontStyle.Bold, MutedTextColor);
        subtitle.Location = new Point(74, 39);
        subtitle.AutoSize = true;

        var build = MakeLabel("BUILD 0.1.0", 8.5f, FontStyle.Bold, MutedTextColor);
        build.AutoSize = true;
        build.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        build.Location = new Point(Width - 150, 28);
        bar.Resize += (_, _) => build.Location = new Point(bar.Width - 140, 28);

        bar.Controls.Add(logo);
        bar.Controls.Add(brand);
        bar.Controls.Add(subtitle);
        bar.Controls.Add(build);
        return bar;
    }

    private Panel BuildSidebar(out Button home, out Button appearance, out Button performance, out Label status)
    {
        var sidebar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(17, 21, 33),
            Padding = new Padding(16, 24, 16, 18)
        };

        var section = MakeLabel("WORKSPACE", 8.5f, FontStyle.Bold, MutedTextColor);
        section.Location = new Point(18, 18);
        section.AutoSize = true;

        home = MakeNavButton("⌂     Главная", true);
        appearance = MakeNavButton("◈     Внешний вид", false);
        performance = MakeNavButton("⚡     Оптимизация", false);

        home.Location = new Point(12, 52);
        appearance.Location = new Point(12, 106);
        performance.Location = new Point(12, 160);

        var divider = new Panel
        {
            BackColor = Color.FromArgb(39, 46, 64),
            Height = 1,
            Location = new Point(16, 230),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        var statusLabel = MakeLabel("●  READY", 8.5f, FontStyle.Bold, Color.FromArgb(104, 214, 165));
        status = statusLabel;
        statusLabel.AutoSize = true;
        statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        statusLabel.Location = new Point(20, sidebar.Height - 43);
        sidebar.Resize += (_, _) => statusLabel.Location = new Point(20, sidebar.Height - 43);

        var version = MakeLabel("NOVA  •  EARLY BUILD", 8, FontStyle.Regular, MutedTextColor);
        version.AutoSize = true;
        version.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        version.Location = new Point(20, sidebar.Height - 23);
        sidebar.Resize += (_, _) => version.Location = new Point(20, sidebar.Height - 23);

        sidebar.Controls.Add(section);
        sidebar.Controls.Add(home);
        sidebar.Controls.Add(appearance);
        sidebar.Controls.Add(performance);
        sidebar.Controls.Add(divider);
        sidebar.Controls.Add(status);
        sidebar.Controls.Add(version);
        return sidebar;
    }

    private static Button MakeNavButton(string text, bool selected)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(180, 44),
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(13, 0, 0, 0),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = selected ? Color.FromArgb(44, 44, 75) : Color.Transparent,
            ForeColor = selected ? Color.White : MutedTextColor,
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 41, 60);
        return button;
    }

    private void SetActiveNavigation(Button active)
    {
        foreach (var button in new[] { _homeNav, _appearanceNav, _performanceNav })
        {
            bool selected = button == active;
            button.BackColor = selected ? Color.FromArgb(44, 44, 75) : Color.Transparent;
            button.ForeColor = selected ? Color.White : MutedTextColor;
        }
    }

    private void ShowDashboard()
    {
        SetActiveNavigation(_homeNav);
        _pageHost.Controls.Clear();

        var page = NewScrollablePage();
        page.Controls.Add(MakePageTitle("Добро пожаловать в NOVA", "Твой Roblox — твои настройки. Это первый прототип лаунчера."));

        var hero = new GradientPanel
        {
            Location = new Point(28, 104),
            Size = new Size(790, 218),
            Radius = 22,
            ReducedEffects = _settings.ReduceLauncherEffects,
            ColorA = Color.FromArgb(54, 46, 112),
            ColorB = Color.FromArgb(34, 75, 135),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        var heroTag = MakeLabel("YOUR GAME. YOUR RULES.", 8.5f, FontStyle.Bold, Color.FromArgb(203, 198, 255));
        heroTag.Location = new Point(28, 28);
        heroTag.AutoSize = true;
        var heroTitle = MakeLabel("Готов к игре?", 25, FontStyle.Bold, Color.White);
        heroTitle.Location = new Point(26, 62);
        heroTitle.AutoSize = true;
        var heroSub = MakeLabel("Запусти Roblox в один клик — без лишних модификаций клиента.", 9.5f, FontStyle.Regular, Color.FromArgb(224, 228, 255));
        heroSub.Location = new Point(29, 111);
        heroSub.AutoSize = true;
        var play = MakeAccentButton("ЗАПУСТИТЬ ROBLOX", 180, 44);
        play.Location = new Point(28, 150);
        play.Click += (_, _) => LaunchRoblox();
        hero.Controls.Add(heroTag);
        hero.Controls.Add(heroTitle);
        hero.Controls.Add(heroSub);
        hero.Controls.Add(play);
        page.Controls.Add(hero);

        var cardsTop = 344;
        var cardWidth = 250;
        var appearanceCard = BuildInfoCard("01  /  PERSONALIZE", "Внешний вид", "Выбери шрифт и курсор интерфейса лаунчера.", "Настроить", ShowAppearance);
        appearanceCard.Location = new Point(28, cardsTop);
        appearanceCard.Size = new Size(cardWidth, 142);
        page.Controls.Add(appearanceCard);

        var performanceCard = BuildInfoCard("02  /  PERFORMANCE", "Оптимизация", "Очистка старых логов и подсказка по FPS.", "Открыть", ShowPerformance);
        performanceCard.Location = new Point(292, cardsTop);
        performanceCard.Size = new Size(cardWidth, 142);
        page.Controls.Add(performanceCard);

        var safeCard = BuildInfoCard("03  /  SAFE BY DESIGN", "Безопасная основа", "Не внедряем DLL и не обходим защиту Roblox.", "Подробнее", ShowPerformance);
        safeCard.Location = new Point(556, cardsTop);
        safeCard.Size = new Size(cardWidth, 142);
        page.Controls.Add(safeCard);

        var foot = MakeLabel("NOVA не меняет игровые файлы. Настройки оформления применяются только к самому лаунчеру.", 8.5f, FontStyle.Regular, MutedTextColor);
        foot.Location = new Point(30, 510);
        foot.AutoSize = true;
        page.Controls.Add(foot);

        _pageHost.Controls.Add(page);
        ApplyAppearance();
    }

    private void ShowAppearance()
    {
        SetActiveNavigation(_appearanceNav);
        _pageHost.Controls.Clear();
        var page = NewScrollablePage();
        page.Controls.Add(MakePageTitle("Внешний вид", "Персонализируй интерфейс NOVA под себя."));

        var card = MakeCard(28, 104, 790, 300);
        card.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        card.Controls.Add(MakeLabel("ТИПОГРАФИКА", 8.5f, FontStyle.Bold, MutedTextColor, new Point(24, 22)));
        card.Controls.Add(MakeLabel("Шрифт интерфейса", 11, FontStyle.Bold, MainTextColor, new Point(24, 58)));
        card.Controls.Add(MakeLabel("Меняет текст и элементы внутри лаунчера.", 8.5f, FontStyle.Regular, MutedTextColor, new Point(24, 84)));

        var fontCombo = MakeCombo(new[] { "Segoe UI", "Arial", "Calibri", "Consolas", "Georgia", "Trebuchet MS" });
        fontCombo.Location = new Point(470, 57);
        fontCombo.Width = 270;
        fontCombo.SelectedItem = _settings.FontFamily;
        if (fontCombo.SelectedIndex < 0) fontCombo.SelectedIndex = 0;
        fontCombo.SelectedIndexChanged += (_, _) =>
        {
            _settings.FontFamily = Convert.ToString(fontCombo.SelectedItem) ?? "Segoe UI";
            ApplyAppearance();
            _settings.Save();
        };
        card.Controls.Add(fontCombo);

        card.Controls.Add(MakeLine(24, 126, 740));
        card.Controls.Add(MakeLabel("КУРСОР", 8.5f, FontStyle.Bold, MutedTextColor, new Point(24, 151)));
        card.Controls.Add(MakeLabel("Стиль курсора", 11, FontStyle.Bold, MainTextColor, new Point(24, 187)));
        card.Controls.Add(MakeLabel("Курсор применяется только в окне NOVA.", 8.5f, FontStyle.Regular, MutedTextColor, new Point(24, 213)));

        var cursorCombo = MakeCombo(new[] { "Стандартный", "Рука", "Прицел" });
        cursorCombo.Location = new Point(470, 186);
        cursorCombo.Width = 270;
        cursorCombo.SelectedItem = _settings.CursorStyle;
        if (cursorCombo.SelectedIndex < 0) cursorCombo.SelectedIndex = 0;
        cursorCombo.SelectedIndexChanged += (_, _) =>
        {
            _settings.CursorStyle = Convert.ToString(cursorCombo.SelectedItem) ?? "Стандартный";
            ApplyAppearance();
            _settings.Save();
        };
        card.Controls.Add(cursorCombo);

        var preview = MakeCard(28, 426, 790, 100);
        preview.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        preview.BackColor = Color.FromArgb(25, 32, 49);
        preview.Controls.Add(MakeLabel("ПРЕДПРОСМОТР", 8, FontStyle.Bold, MutedTextColor, new Point(20, 16)));
        preview.Controls.Add(MakeLabel("NOVA Launcher  •  Всё выглядит так, как нравится тебе.", 12, FontStyle.Bold, MainTextColor, new Point(20, 44)));
        page.Controls.Add(card);
        page.Controls.Add(preview);
        _pageHost.Controls.Add(page);
        ApplyAppearance();
    }

    private void ShowPerformance()
    {
        SetActiveNavigation(_performanceNav);
        _pageHost.Controls.Clear();
        var page = NewScrollablePage();
        page.Controls.Add(MakePageTitle("Оптимизация", "Полезные настройки без вмешательства во внутренности Roblox."));

        var fpsCard = MakeCard(28, 104, 790, 170);
        fpsCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        fpsCard.Controls.Add(MakeLabel("FPS / FRAME RATE", 8.5f, FontStyle.Bold, MutedTextColor, new Point(24, 20)));
        fpsCard.Controls.Add(MakeLabel("Желаемый лимит кадров", 11, FontStyle.Bold, MainTextColor, new Point(24, 57)));
        fpsCard.Controls.Add(MakeLabel("Это памятка для штатной настройки Roblox, а не внешний unlocker.", 8.5f, FontStyle.Regular, MutedTextColor, new Point(24, 83)));

        var fpsCombo = MakeCombo(new[] { "60 FPS", "120 FPS", "144 FPS", "240 FPS" });
        fpsCombo.Location = new Point(590, 55);
        fpsCombo.Width = 150;
        fpsCombo.SelectedItem = $"{_settings.FpsHint} FPS";
        if (fpsCombo.SelectedIndex < 0) fpsCombo.SelectedIndex = 2;
        fpsCombo.SelectedIndexChanged += (_, _) =>
        {
            var value = Convert.ToString(fpsCombo.SelectedItem) ?? "144 FPS";
            _settings.FpsHint = int.TryParse(value.Split(' ')[0], out int fps) ? fps : 144;
            _settings.Save();
        };
        fpsCard.Controls.Add(fpsCombo);

        var fpsNote = MakeLabel("В игре открой Esc → Settings → Maximum Frame Rate и выбери такое же значение. Доступные пункты зависят от версии клиента.", 8.5f, FontStyle.Regular, Color.FromArgb(195, 205, 225));
        fpsNote.Location = new Point(24, 119);
        fpsNote.Size = new Size(710, 36);
        fpsCard.Controls.Add(fpsNote);

        var cleanupCard = MakeCard(28, 294, 790, 194);
        cleanupCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cleanupCard.Controls.Add(MakeLabel("CLEANUP", 8.5f, FontStyle.Bold, MutedTextColor, new Point(24, 20)));
        cleanupCard.Controls.Add(MakeLabel("Обслуживание", 11, FontStyle.Bold, MainTextColor, new Point(24, 54)));
        cleanupCard.Controls.Add(MakeLabel("Удаляет только файлы логов Roblox старше 14 дней. Игровые файлы и аккаунт не затрагиваются.", 8.5f, FontStyle.Regular, MutedTextColor, new Point(24, 80)));

        var cleanButton = MakeSecondaryButton("ОЧИСТИТЬ СТАРЫЕ ЛОГИ", 210, 40);
        cleanButton.Location = new Point(24, 126);
        cleanButton.Click += (_, _) => CleanOldRobloxLogs(showResult: true);
        cleanupCard.Controls.Add(cleanButton);

        var optionsCard = MakeCard(28, 508, 790, 136);
        optionsCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        optionsCard.Controls.Add(MakeLabel("АВТОМАТИЗАЦИЯ", 8.5f, FontStyle.Bold, MutedTextColor, new Point(24, 16)));

        var cleanToggle = new CheckBox
        {
            Text = "Автоматически удалять логи старше 14 дней при запуске NOVA",
            Checked = _settings.CleanOldLogs,
            AutoSize = true,
            Location = new Point(24, 54),
            ForeColor = MainTextColor,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 9.5f),
            Cursor = Cursors.Hand
        };
        cleanToggle.CheckedChanged += (_, _) =>
        {
            _settings.CleanOldLogs = cleanToggle.Checked;
            _settings.Save();
        };

        var reduceToggle = new CheckBox
        {
            Text = "Убрать градиентный фон на главном экране NOVA",
            Checked = _settings.ReduceLauncherEffects,
            AutoSize = true,
            Location = new Point(24, 85),
            ForeColor = MainTextColor,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 9.5f),
            Cursor = Cursors.Hand
        };
        reduceToggle.CheckedChanged += (_, _) =>
        {
            _settings.ReduceLauncherEffects = reduceToggle.Checked;
            _settings.Save();
            _statusLabel.Text = reduceToggle.Checked ? "●  LOW EFFECTS" : "●  READY";
        };

        optionsCard.Controls.Add(cleanToggle);
        optionsCard.Controls.Add(reduceToggle);

        var disclaimer = MakeLabel("Важно: очистка логов и эффекты интерфейса не повышают FPS внутри игры сами по себе. Мы не патчим Roblox, не внедряем DLL и не меняем память процесса.", 8.5f, FontStyle.Regular, MutedTextColor);
        disclaimer.Location = new Point(30, 660);
        disclaimer.Size = new Size(770, 42);

        page.Controls.Add(fpsCard);
        page.Controls.Add(cleanupCard);
        page.Controls.Add(optionsCard);
        page.Controls.Add(disclaimer);
        _pageHost.Controls.Add(page);
        ApplyAppearance();
    }

    private void LaunchRoblox()
    {
        try
        {
            Process.Start(new ProcessStartInfo("roblox://") { UseShellExecute = true });
            _statusLabel.Text = "●  LAUNCH REQUESTED";
        }
        catch
        {
            try
            {
                Process.Start(new ProcessStartInfo("https://www.roblox.com/home") { UseShellExecute = true });
                _statusLabel.Text = "●  OPENED WEBSITE";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось открыть Roblox.\n{ex.Message}", "NOVA Launcher",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                _statusLabel.Text = "●  LAUNCH ERROR";
            }
        }
    }

    private void CleanOldRobloxLogs(bool showResult)
    {
        string logsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Roblox", "logs");

        if (!Directory.Exists(logsPath))
        {
            if (showResult)
                MessageBox.Show("Папка логов Roblox не найдена. Возможно, Roblox ещё не запускался.",
                    "NOVA Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int deleted = 0;
        DateTime limit = DateTime.UtcNow.AddDays(-14);
        try
        {
            foreach (string file in Directory.EnumerateFiles(logsPath, "*", SearchOption.TopDirectoryOnly))
            {
                try
                {
                    if (File.GetLastWriteTimeUtc(file) < limit)
                    {
                        File.Delete(file);
                        deleted++;
                    }
                }
                catch
                {
                    // A locked log is skipped; the cleanup continues.
                }
            }

            if (showResult)
                MessageBox.Show($"Готово. Удалено старых файлов логов: {deleted}.", "NOVA Launcher",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            if (showResult)
                MessageBox.Show($"Не удалось завершить очистку.\n{ex.Message}", "NOVA Launcher",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ApplyAppearance()
    {
        string family = FontFamilyExists(_settings.FontFamily) ? _settings.FontFamily : "Segoe UI";
        ApplyFontToTree(this, family);

        Cursor cursor = _settings.CursorStyle switch
        {
            "Рука" => Cursors.Hand,
            "Прицел" => Cursors.Cross,
            _ => Cursors.Arrow
        };
        ApplyCursorToTree(this, cursor);
    }

    private static bool FontFamilyExists(string family)
    {
        try
        {
            using var font = new Font(family, 10);
            return string.Equals(font.Name, family, StringComparison.OrdinalIgnoreCase);
        }
        catch { return false; }
    }

    private static void ApplyFontToTree(Control root, string family)
    {
        foreach (Control child in root.Controls)
        {
            try
            {
                child.Font = new Font(family, child.Font.Size, child.Font.Style, GraphicsUnit.Point);
            }
            catch { }
            ApplyFontToTree(child, family);
        }
    }

    private static void ApplyCursorToTree(Control root, Cursor cursor)
    {
        root.Cursor = cursor;
        foreach (Control child in root.Controls)
            ApplyCursorToTree(child, cursor);
    }

    private static Panel NewScrollablePage() => new()
    {
        Dock = DockStyle.Fill,
        BackColor = BackgroundColor,
        AutoScroll = true,
        Padding = new Padding(0),
    };

    private static Panel MakePageTitle(string title, string subtitle)
    {
        var panel = new Panel { Location = new Point(28, 22), Size = new Size(790, 64), BackColor = Color.Transparent };
        var heading = MakeLabel(title, 21, FontStyle.Bold, MainTextColor);
        heading.Location = new Point(0, 0);
        heading.AutoSize = true;
        var sub = MakeLabel(subtitle, 8.8f, FontStyle.Regular, MutedTextColor);
        sub.Location = new Point(2, 39);
        sub.AutoSize = true;
        panel.Controls.Add(heading);
        panel.Controls.Add(sub);
        return panel;
    }

    private static Panel BuildInfoCard(string tag, string title, string description, string buttonText, Action action)
    {
        var card = MakeCard(0, 0, 250, 142);
        card.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        card.Controls.Add(MakeLabel(tag, 7.5f, FontStyle.Bold, MutedTextColor, new Point(17, 14)));
        card.Controls.Add(MakeLabel(title, 12, FontStyle.Bold, MainTextColor, new Point(17, 40)));
        var desc = MakeLabel(description, 8.2f, FontStyle.Regular, MutedTextColor);
        desc.Location = new Point(17, 67);
        desc.Size = new Size(215, 34);
        card.Controls.Add(desc);
        var button = MakeTextButton(buttonText + "  →", 9, 17);
        button.Location = new Point(13, 105);
        button.Click += (_, _) => action();
        card.Controls.Add(button);
        return card;
    }

    private static Panel MakeCard(int x, int y, int width, int height) => new()
    {
        Location = new Point(x, y),
        Size = new Size(width, height),
        BackColor = SurfaceColor,
        Padding = new Padding(0)
    };

    private static Label MakeLabel(string text, float size, FontStyle style, Color color, Point? location = null)
    {
        var label = new Label
        {
            Text = text,
            AutoSize = true,
            ForeColor = color,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", size, style),
            UseMnemonic = false
        };
        if (location.HasValue) label.Location = location.Value;
        return label;
    }

    private static ComboBox MakeCombo(string[] values)
    {
        var combo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            BackColor = SurfaceLightColor,
            ForeColor = MainTextColor,
            Font = new Font("Segoe UI", 9.5f),
            IntegralHeight = false,
            Height = 34,
            Cursor = Cursors.Hand
        };
        combo.Items.AddRange(values);
        return combo;
    }

    private static Button MakeAccentButton(string text, int width, int height)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(width, height),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(244, 243, 255),
            ForeColor = Color.FromArgb(55, 48, 105),
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.White;
        return button;
    }

    private static Button MakeSecondaryButton(string text, int width, int height)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(width, height),
            FlatStyle = FlatStyle.Flat,
            BackColor = SurfaceLightColor,
            ForeColor = MainTextColor,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderColor = Color.FromArgb(57, 68, 91);
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 51, 72);
        return button;
    }

    private static Button MakeTextButton(string text, float fontSize, int width)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(width + 34, 28),
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(176, 160, 255),
            Font = new Font("Segoe UI", fontSize, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Padding = new Padding(3, 0, 0, 0)
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = SurfaceLightColor;
        return button;
    }

    private static Panel MakeLine(int x, int y, int width) => new()
    {
        Location = new Point(x, y),
        Size = new Size(width, 1),
        BackColor = Color.FromArgb(43, 51, 70)
    };

    private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        int diameter = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}

internal sealed class GradientPanel : Panel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 18;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ColorA { get; set; } = Color.FromArgb(54, 46, 112);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ColorB { get; set; } = Color.FromArgb(34, 75, 135);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ReducedEffects { get; set; }

    public GradientPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
        if (ReducedEffects)
        {
            using var solid = new SolidBrush(Color.FromArgb(39, 48, 77));
            e.Graphics.FillPath(solid, path);
        }
        else
        {
            using var brush = new LinearGradientBrush(ClientRectangle, ColorA, ColorB, 25f);
            e.Graphics.FillPath(brush, path);
        }
    }

    private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        int diameter = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
````
FILE: `NovaRobloxLauncher.csproj`
````text
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <EnableWindowsTargeting>true</EnableWindowsTargeting>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <AssemblyName>NOVA Launcher</AssemblyName>
    <RootNamespace>NovaRobloxLauncher</RootNamespace>
  </PropertyGroup>
</Project>
````
FILE: `BuildNOVA.bat`
````text
@echo off
setlocal
cd /d "%~dp0"

echo ========================================
echo        NOVA Launcher - Windows build
echo ========================================
echo.

dotnet publish ".\NovaRobloxLauncher.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o ".\publish"
if errorlevel 1 (
    echo.
    echo Build failed. Install the .NET 10 SDK and try again.
    pause
    exit /b 1
)

echo.
echo Build complete: %~dp0publish\NOVA Launcher.exe
pause
````
FILE: `.github/workflows/build-windows.yml`
````text
name: Build NOVA Launcher (Windows)

on:
  push:
    branches: [ main ]
  workflow_dispatch:

permissions:
  contents: read

jobs:
  publish:
    runs-on: windows-latest
    steps:
      - name: Checkout source
        uses: actions/checkout@v4

      - name: Install .NET 10 SDK
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: 10.0.x

      - name: Publish single-file Windows executable
        shell: pwsh
        run: >-
          dotnet publish ./NovaRobloxLauncher.csproj
          --configuration Release
          --runtime win-x64
          --self-contained true
          -p:PublishSingleFile=true
          -p:IncludeNativeLibrariesForSelfExtract=true
          -p:EnableCompressionInSingleFile=true
          --output ./artifacts

      - name: Upload executable
        uses: actions/upload-artifact@v4
        with:
          name: NOVA-Launcher-win-x64
          path: ./artifacts/NOVA Launcher.exe
          if-no-files-found: error
          compression-level: 0
````
FILE: `README.md`
````text
# NOVA Launcher

Early Windows Forms prototype of a Roblox launcher, built with C# and .NET 10.

## Current prototype

- Dark NOVA desktop UI with Home, Appearance, and Optimization pages.
- Launcher font selection and launcher cursor selection.
- Roblox launch via the `roblox://` protocol, with website fallback.
- FPS preference note that points users to Roblox's own Maximum Frame Rate setting.
- Optional cleanup of Roblox log files older than 14 days.
- Local JSON settings stored under `%AppData%\NovaRobloxLauncher\settings.json`.

The prototype does not patch Roblox, inject DLLs, modify game memory, or bypass Roblox protections. The current FPS selector is a reminder/preference only; it does not unlock or force an FPS limit. Launcher font/cursor settings affect NOVA itself, not the Roblox game window.

## Build on Windows

Install the .NET 10 SDK, then double-click `BuildNOVA.bat`.

The script invokes one `dotnet publish` command. There is no separate `dotnet restore` step. On a clean project, the .NET SDK may perform its normal implicit dependency/framework restore as part of `dotnet publish`.

Output:

```text
publish\NOVA Launcher.exe
```

## Build with GitHub Actions

The workflow at `.github/workflows/build-windows.yml` builds a self-contained, single-file Windows x64 executable on pushes to `main` and on manual workflow dispatch. The executable is uploaded as the `NOVA-Launcher-win-x64` workflow artifact.

## Project files

- `Program.cs` — application source.
- `NovaRobloxLauncher.csproj` — .NET project configuration.
- `BuildNOVA.bat` — local Windows build helper.
- `.github/workflows/build-windows.yml` — automated Windows build.
````
FILE: `.gitignore`
````text
**/bin/
**/obj/
/publish/
/artifacts/
.vs/
*.user
*.suo
````
12. ПОДРОБНЫЙ ЖУРНАЛ ПРЕДЫДУЩИХ ОТВЕТОВ АССИСТЕНТА
Этот раздел дополнительно сохраняет содержание предыдущих ответов, чтобы следующий ИИ видел не только пересказ требований, но и то, что уже обещалось/сообщалось пользователю. Актуальный статус выше имеет приоритет над любым прежним обещанием или предположением.
Ответ ассистента после первого запроса — сообщение о прототипе
Сначала ассистент сообщил:
> Сделаем первый рабочий прототип на C#/.NET: красивое окно лаунчера, настройки оформления, безопасные переключатели оптимизации и запуск Roblox. Сначала проверю актуальные ограничения Roblox на клиентские настройки, чтобы не закладывать в основу обходы защиты или функции, которые уже не работают.
Затем сообщил о Roblox Fast Flags:
> Проверка показала важный момент: Roblox уже имеет собственный лимит FPS в настройках, а с 29 сентября 2025 года локальные Fast Flags ограничены официальным allowlist. Поэтому в прототипе FPS будет настраиваться через подсказку к штатному меню игры, без устаревшего «unlocker»-флага; шрифт и курсор пока меняют сам лаунчер.
Были указаны ссылки на материалы Roblox:
https://devforum.roblox.com/t/introducing-the-maximum-framerate-setting/2995965/
https://devforum.roblox.com/t/allowlist-for-local-client-configuration-via-fast-flags/3966569
Итоговый ответ того этапа (смысл и состав файлов сохранены; ссылки на файлы ниже остаются актуальными):
> Готово! Сделал первый исходный прототип нашего лаунчера под названием NOVA Launcher. Это C# + .NET, Windows Forms, без ZIP-архива.
>
> Созданы `Program.cs` и `NovaRobloxLauncher.csproj`. Был перечислен функционал: тёмный интерфейс NOVA, кнопка запуска Roblox, выбор шрифта, выбор курсора, базовая настройка-подсказка FPS, очистка старых логов, сохранение настроек. Собрать EXE предлагалось командой `dotnet publish` после установки .NET SDK.
>
> Было отдельно оговорено, что FPS в прототипе пока сохраняется как предпочтение и подсказывает штатную настройку Roblox; старый FPS Unlocker через Fast Flags не добавлялся. Ассистент также отметил, что не смог выполнить компиляцию в Linux-среде без .NET SDK.
>
> Следующими задачами назывались загрузочный экран, проверка версии Roblox, менеджер курсоров, темы оформления, расширенная оптимизация и установщик NOVA.
Ответ ассистента после второго запроса — GitHub workflow и политика restore
Ассистент сначала ответил:
> Принял: `restore` убираем из инструкции, а после каждого моего ответа буду добавлять отдельный контекстный промт для передачи другому ИИ — с актуальным состоянием проекта и полным содержимым файлов. Сейчас проверю исходники и доступ к GitHub, затем попробую собрать EXE здесь; если среда не позволит собрать Windows-приложение, дам точную причину, а не буду делать вид, что файл готов.
Затем уточнил:
> Проверка среды показала: GitHub connector может обращаться к доступным репозиториям, но в перечне доступных действий нет создания нового репозитория. Текущая Linux-среда не имеет установленного .NET SDK/Windows build toolchain, поэтому локально получить настоящий WinForms EXE не удалось. Добавлены `BuildNOVA.bat`, `.github/workflows/build-windows.yml`, `README.md`, `.gitignore` и расширенный контекстный файл. Workflow предназначен для Windows runner GitHub Actions и должен публиковать EXE как artifact после push в `main`.
Затем был выдан список файлов и инструкция ручного создания пустого GitHub repository. Важное уточнение для продолжения: workflow-файл действительно существует локально, но до загрузки в репозиторий он не запускался и никакого EXE artifact пока не создавал.
Текущий ответ ассистента после третьего запроса — скачивание всех файлов и GitHub-статус
Ассистент проверил локальную файловую систему и увидел:
```text
.github/workflows/build-windows.yml
.gitignore
BuildNOVA.bat
NOVA_CONTEXT_PROMPT.md
NovaRobloxLauncher.csproj
Program.cs
README.md
```
Затем проверил GitHub connector. Инструмент вернул текущий GitHub login `abu600x-create` и доступные репозитории. Это подтвердило, что GitHub connector реально подключён и авторизован. Сами репозитории пользователя не перечислять в ответах без необходимости; никакой из них не менялся.
Был повторно проверен список доступных GitHub tools: `create_repository` среди действий отсутствует. Поэтому новый репозиторий нельзя создать непосредственно через доступный connector в этом сеансе. Нужно попросить пользователя создать пустой репозиторий и прислать ссылку.
Контекстный файл был расширен: добавлены подробная история сообщений, требования пользователя, точный GitHub-статус и полный код всех файлов проекта. В начале этого файла есть основные сведения и ограничения; ниже, начиная с `### FILE: Program.cs`, содержится полный код.
---
13. ПРАВИЛО ПОДДЕРЖАНИЯ ЭТОГО ФАЙЛА
При каждом последующем изменении:
Добавляй в этот журнал новый запрос пользователя и краткий/точный результат ответа ассистента.
Обновляй GitHub-статус: repository URL, branch, commit SHA, workflow run, artifact URL — только если они действительно получены и проверены.
Не удаляй старую историю; добавляй новые записи по порядку.
Переписывай секции полного содержимого файлов так, чтобы код совпадал с реальными файлами в рабочем каталоге и на GitHub.
Добавляй каждый новый файл в список, дерево проекта и отдельную секцию `### FILE: ...` с полным содержимым.
Не добавляй пароли, PAT, access tokens или иные credentials в контекстный файл.
В конце каждого ответа обязательно давай ссылку на обновлённый `NOVA_CONTEXT_PROMPT.md`.
14. ПРЕДЫДУЩИЕ ФИНАЛЬНЫЕ ОТВЕТЫ АССИСТЕНТА — БЛИЗКО К ДОСЛОВНОЙ ЗАПИСИ
Ниже дополнительно записаны два ранних финальных ответа, которые пользователь видел до текущего обновления. Ссылки sandbox из этих сообщений относятся к локальным файлам этого рабочего сеанса; для новых сеансов ориентируйся на фактическую рабочую папку и обновлённые ссылки.
Финальный ответ ассистента №1
Готово! 🔥 Сделал первый исходный прототип нашего лаунчера под названием NOVA Launcher. Это C# + .NET, Windows Forms, без ZIP-архива.
Созданы:
`Program.cs` — весь код приложения и интерфейса.
`NovaRobloxLauncher.csproj` — настройки компиляции .NET 10.
Перечисленные функции:
Тёмный интерфейс NOVA — есть.
Кнопка запуска Roblox — есть.
Выбор шрифта — есть.
Выбор курсора — есть.
Настройка FPS — базовая.
Очистка старых логов — есть.
Сохранение настроек — есть.
Пользовательские игровые курсоры — позже.
Собственный установщик EXE — позже.
Инструкция сборки, показанная тогда:
```powershell
dotnet restore

dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```
Выходной путь:
```text
bin\Release\net10.0-windows\win-x64\publish\NOVA Launcher.exe
```
Была дана оговорка, что в этом прототипе FPS только сохраняется как предпочтение и подсказывает штатную настройку Roblox, а старый FPS Unlocker через Fast Flags не добавлялся. Ассистент указал, что не смог выполнить компиляцию в текущей среде без установленного .NET SDK; эту оговорку сохранять и далее.
Финальный ответ ассистента №2
Принял. Теперь работаем над NOVA как над настоящим проектом, а не просто набором примеров кода. 🚀
Подготовка EXE: был добавлен `BuildNOVA.bat`, который на Windows запускает `dotnet publish`; также добавлен Windows GitHub Actions workflow, который может собрать EXE на Windows runner и выдать его как artifact.
Было разъяснено, что отдельной команды `dotnet restore` в инструкции нет. `dotnet publish` на чистом проекте всё равно может внутренне автоматически восстановить зависимости; это поведение SDK, отдельный ручной шаг restore не нужен.
Сборка в текущей среде: среда работает на Linux, .NET SDK и Windows compiler отсутствуют. Настоящий `.exe` не был получен. Были подготовлены workflow и локальный build script, но workflow не запускался, так как к репозиторию он ещё не загружен.
GitHub: GitHub-подключение в этой среде существует, но на тот момент был обнаружен лимит доступных действий — создать новый репозиторий напрямую нельзя. Пользователю предложено создать пустой репозиторий с названием `NOVA-Launcher` и прислать ссылку.
Проектные файлы, перечисленные в том ответе:
`Program.cs`
`NovaRobloxLauncher.csproj`
`BuildNOVA.bat`
`README.md`
`.github/workflows/build-windows.yml`
`NOVA_CONTEXT_PROMPT.md`
Требование handoff: для другого ИИ был подготовлен отдельный `NOVA_CONTEXT_PROMPT.md`; с этого момента каждый следующий ответ должен сопровождаться обновлённым контекстом.

15. ПРЕДЫДУЩИЙ ЭТАП — ПОЛЬЗОВАТЕЛЬ СОЗДАЛ РЕПОЗИТОРИЙ ПОСЛЕ ПРЕЖНЕГО ОТКАЗА API (ИСТОРИЧЕСКАЯ ЗАПИСЬ)
Новое сообщение пользователя
Пользователь написал (с сохранением формулировки):
> «ВСНЕ СООЗДАЙ ГИТХАБ,И СДЕЛАЙ ТАМ И ДАЙ ССЫЛУ НА ВЕСЬ ИЗП»
Смысл: пользователь настаивает, чтобы ассистент сам создал GitHub-репозиторий, загрузил туда весь проект и выдал ссылку на полный ZIP-архив.
Проверка GitHub в этом обновлении
Повторно проверен доступный набор GitHub-инструментов. GitHub connector по-прежнему подключён и авторизован под `abu600x-create`, однако в списке доступных действий нет операции `create_repository` или другого инструмента для создания нового репозитория. Доступны чтение репозиториев и запись файлов/объектов только в уже существующий репозиторий.
Вызов `get_repo` для `abu600x-create/NOVA-Launcher` вернул HTTP 404 `Not Found`, то есть репозиторий с таким именем на момент проверки не найден или недоступен. Вызов `list_repositories` до этого показывал репозитории аккаунта, среди которых NOVA-Launcher не было.
Поэтому нельзя честно заявить, что новый репозиторий создан или что код загружен. Не пытаться писать файлы в несуществующий репозиторий: Contents API не создаёт сам репозиторий. Не создавать проект в одном из существующих репозиториев пользователя без отдельного явного указания, потому что это может повредить/засорить другие проекты.
Текущий точный GitHub-статус:
Connector: CONNECTED / AUTHENTICATED.
GitHub login: `abu600x-create`.
`abu600x-create/NOVA-Launcher`: проверен через `get_repo`, ответ 404.
Репозиторий NOVA: NOT CREATED.
Файлы NOVA на GitHub: NOT PUSHED.
Workflow: не запускался.
EXE artifact: не существует/не получен.
Причина блокировки создания repo: отсутствует подходящее действие создания репозитория в доступном GitHub connector API.
Действие с ZIP в этом обновлении
Пользователь явно попросил ссылку на полный ZIP. Нужно создать `NOVA-Launcher-Complete.zip` из текущей папки проекта, сохранив структуру проекта и включив:
`Program.cs`;
`NovaRobloxLauncher.csproj`;
`BuildNOVA.bat`;
`README.md`;
`.gitignore`;
`.github/workflows/build-windows.yml`;
`NOVA_CONTEXT_PROMPT.md` с полной историей чата, статусом GitHub и полным содержимым исходников.
ZIP должен содержать папку верхнего уровня `NOVA-Launcher/`. ZIP — это исходники и документация, не собранный бинарный EXE. Не обещать, что в ZIP находится готовый EXE.
Требование к следующему ответу и дальнейшему продолжению
Дать пользователю одну прямую sandbox-ссылку на полный архив ZIP и прямую ссылку на большой `NOVA_CONTEXT_PROMPT.md`. Ясно и без увиливаний сказать, что GitHub connector подключён, но автоматически создать repository в этом сеансе нельзя из-за отсутствия такого инструмента; репозиторий `abu600x-create/NOVA-Launcher` проверен и не найден. Не утверждать обратного.
Пользователь по-прежнему требует после каждого ответа прикладывать обновлённый контекстный промт с историей и каждым полным исходным файлом. Следующий ИИ должен продолжать именно NOVA, не начинать заново, и при появлении ссылки на созданный пользователем repository загрузить туда все исходники через доступный GitHub connector.

16. ТЕКУЩАЯ СЕССИЯ — ЗАГРУЗКА В ПОЛЬЗОВАТЕЛЬСКИЙ РЕПОЗИТОРИЙ И ПРОВЕРКА СБОРКИ
Новое сообщение пользователя
Пользователь написал в русской раскладке английской клавиатуры:
> «DCT CJJPLFK HTGJ `NOVA-Launcher` NTGTHM CLTRKFQ»
Расшифровка: «ВСЕ СОЗДАЛ РЕПО `NOVA-Launcher` ТЕПЕРЬ СДЕЛАЙ» — пользователь сообщил, что создал пустой GitHub repository, и попросил продолжить загрузку проекта.
Проверка репозитория
Вызов GitHub `get_repo` для `abu600x-create/NOVA-Launcher` успешно вернул:
Repository ID `1483477140`;
Public repository;
Default branch `main`;
Admin/maintain/push permissions доступны подключённому аккаунту.
Загруженные файлы и коммиты
Последовательно загружены следующие файлы:
Путь	Commit SHA
`README.md`	`3759eca5c58df45e25619e7ba2c662f3d3776769`
`NovaRobloxLauncher.csproj`	`b8c522fa5f994a87dc09be4b38432b2f0c6e844b`
`.gitignore`	`726d6b47522deee37ad971ae88365c1d43cf91a1`
`BuildNOVA.bat`	`867880a9d3cbcc70b3cfdbec5305dfb7287cd494`
`.github/workflows/build-windows.yml`	`a152368443d5fa959c0162a0a1fe2269c90d7017`
`Program.cs`	`ffaf7ecb34c1e779345449c0ae870fa159b6db`
Проверены через GitHub file fetch: первые строки `Program.cs`, workflow и полный `README.md`. Ссылки:
https://github.com/abu600x-create/NOVA-Launcher
https://github.com/abu600x-create/NOVA-Launcher/blob/main/Program.cs
https://github.com/abu600x-create/NOVA-Launcher/blob/main/NovaRobloxLauncher.csproj
https://github.com/abu600x-create/NOVA-Launcher/blob/main/BuildNOVA.bat
https://github.com/abu600x-create/NOVA-Launcher/blob/main/.github/workflows/build-windows.yml
https://github.com/abu600x-create/NOVA-Launcher/blob/main/README.md
GitHub Actions состояние
GitHub API `GET /repos/abu600x-create/NOVA-Launcher/actions/runs` вернул 2 запуска workflow:
Run `47335018064`, run number 1, commit `a152368...`, event `push`, conclusion `failure`. Он стартовал на промежуточном состоянии, когда основные исходники ещё не все были в репозитории. Не считать этот сбой доказательством ошибки в приложении.
Run `47335152472`, run number 2, run number 2, commit `ffaf7ecb34c1e779345449c0ae870fa159b6db`, event `push`, status `in_progress` на последней проверке.
Прямая ссылка на run №2: https://github.com/abu600x-create/NOVA-Launcher/actions/runs/47335152472
Обязательно проверить последний статус run №2. Если неуспешен — прочитать jobs/steps/logs и исправить. Если успешен — получить artifact `NOVA-Launcher-win-x64`, скачать и проверить, что внутри находится `NOVA Launcher.exe`. Пока run не подтверждён как success и artifact не скачан, нельзя заявлять, что EXE готов.
Сообщение ассистента в текущей сессии
Ассистент подтвердил, что пользовательский репозиторий найден, и сообщил о загрузке исходных файлов, README, настроек проекта, скрипта сборки и workflow; затем начал проверку Actions. Никаких других репозиториев пользователя не менял.
Текущие требования handoff
Продолжать работу в `abu600x-create/NOVA-Launcher`.
После каждого ответа пользователю добавлять обновлённый `NOVA_CONTEXT_PROMPT.md` со всей проектной историей и полным содержимым каждого актуального файла.
Пользователь теперь просит «весь ZIP» наряду с исходниками, поэтому когда отдаётся полный комплект — формировать `NOVA-Launcher-Complete.zip`.
Не запускать отдельный `dotnet restore`.
Сначала завершить и проверить Windows сборку, затем выдавать EXE.

17. СБОРКА EXE И ТЕКУЩЕЕ ОБНОВЛЕНИЕ (2026-12-04)
Причины неудачного run 2 и исправления
Из GitHub job logs получены точные ошибки:
`Program.cs(216,37): CS1628` — out-параметр `status` использовался внутри lambda `sidebar.Resize`.
`Program.cs(744-747): WFO1000` — публичные свойства `Radius`, `ColorA`, `ColorB`, `ReducedEffects` в WinForms custom control не декларировали designer serialization.
Исправлено в Program.cs:
добавлен `using System.ComponentModel;`;
`status` получает значение из локальной переменной `statusLabel`; обработчик lambda использует `statusLabel`, а не out-параметр;
на `Radius`, `ColorA`, `ColorB`, `ReducedEffects` добавлен `[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]`.
Коммит исправлений: `918c993d0598b104ab96ff31f1df78e8f4daf791`.
Успешная сборка
GitHub Actions run 3:
URL: https://github.com/abu600x-create/NOVA-Launcher/actions/runs/47335379354
ID: `47335379354`
conclusion: `success`
artifact: `NOVA-Launcher-win-x64`, ID `15842030367`.
Artifact скачан через GitHub Actions download tool. Содержимое ZIP проверено: только один файл `NOVA Launcher.exe`, 51,667,768 bytes. `file` определил формат как `PE32+ executable for MS Windows 6.00 (GUI), x86-64`. SHA-256 EXE: `6182e73ac6422dab353d82e328ad41e35a91ca187495b8e669a8a1bc169b773c`.
Артефакт этого run соответствует исходному коду из commit `918c993...`. После этого был добавлен handoff-файл в repo commit `5b04898...`; он не менял приложение, но вызвал run 4 `47335551801`. Проверить его перед завершением текущей сессии.

18. ПОСЛЕДНЯЯ ПРОВЕРКА СОБРАННОГО EXE И ПОЛНОГО ПАКЕТА
Пользователь подтвердил создание репозитория `abu600x-create/NOVA-Launcher`; ассистент загрузил все исходники и контекст. Сборка успешно завершилась в GitHub Actions run 4: https://github.com/abu600x-create/NOVA-Launcher/actions/runs/47335551801 . Artifact `NOVA-Launcher-win-x64` ID `15840768096` был скачан. В ZIP находится `NOVA Launcher.exe`; проверка `file` показала `PE32+ executable for MS Windows 6.00 (GUI), x86-64`. Размер 51,667,768 bytes. SHA-256: `95bae8fffed63bcf6e57940ff34ad840bbd3314a06832cb9b8faab2889d01d20`.
Локальный проверенный бинарный файл находится в `/mnt/data/NOVA-Launcher.exe` и также скопирован в `/mnt/data/nova_roblox_launcher/publish/NOVA Launcher.exe` для включения в полный архив.
Run 5 `47335845344` был запущен commit-ом `19bd150921e9ba3a0e9796f6213eb3dc63649f41`, который обновляет контекстный файл после завершения run 4; на последней проверке статус `queued`. Приложение уже собрано успешно в run 4.

19. ПОСЛЕДНЯЯ СБОРКА — GITHUB ACTIONS RUN 5 (ФИНАЛЬНЫЙ БИНАРНИК ЭТОГО ЭТАПА)
GitHub Actions run 5: https://github.com/abu600x-create/NOVA-Launcher/actions/runs/47335845344 . Статус `completed`, conclusion `success`, head commit `19bd150921e9ba3a0e9796f6213eb3dc63649f41`.
Artifact `NOVA-Launcher-win-x64`, ID `15842071048`, ZIP размером 51,667,914 bytes, digest `sha256:4a8c8fb75cb7f9ea2bc5a98e3efcf008d16c3fac4afbf2c1307f1a25a42ed83e`. Artifact скачан и распакован. Внутри `NOVA Launcher.exe`, размер 51,667,766 bytes; тип PE32+ executable for MS Windows 6.00 (GUI), x86-64. SHA-256 EXE: `a7c532c2dd0d6f4e756daf9cfed61a41a476c691aa2e60bb763885ce6a515f75`.
Этот run относится к текущему commit репозитория и является самым свежим подтверждённым Windows build на момент 2026-12-04. Локальный файл `/mnt/data/NOVA-Launcher.exe` и копия в `nova_roblox_launcher/publish/NOVA Launcher.exe` соответствуют этому бинарнику.

15. СВЕЖЕЕ СОСТОЯНИЕ НА МОМЕНТ ТЕКУЩЕЙ ПЕРЕДАЧИ (2026-12-04)
GitHub repo: `https://github.com/abu600x-create/NOVA-Launcher` (public).
Последний подтверждённый EXE: run 10 `47337764343`, success. Artifact ID `15842685398` скачан. Бинарник находится локально в `/mnt/data/NOVA-Launcher.exe`; формат PE32+ x86-64, размер 51,667,770 bytes, SHA-256 `5638546752286a07631115db64044ee2b3907326bea5b7a3cc0d2c6567ca7be8`.
Полный архив находится в `/mnt/data/NOVA-Launcher-Complete.zip`; содержит папку `NOVA-Launcher/`, все source/config files, `.github/workflows/build-windows.yml`, этот handoff-файл и `publish/NOVA Launcher.exe`. Zip integrity test passed. Размер 46,068,715 bytes; SHA-256 `14651ad18d5ab797bd6f27169da2734feb8824dc7f0ca6774574718163e63089`.
Локальная актуальная копия handoff: `/mnt/data/nova_roblox_launcher/NOVA_CONTEXT_PROMPT.md`. Все исходные блоки этого документа включают содержимое каждого файла проекта.
Последнее изменение GitHub context prompt — commit `1d222c482002556eb8b3c9d0afedbc0b22a223d5`; handoff обновлён полной историей и текущим кодом CreateGitHubRepo.bat. Последний BAT commit — `523a66ed9a92a623a050d59df3eef7988e4b9bac`; run 10 ID `47337764343` завершился success. C# source не менялся.
Последний run10 завершился success, artifact скачан и проверен; EXE в текущем пакете реален и проверен.

Последнее подтверждение сборки — run 6
GitHub Actions run `47336276280` (commit `6c47bcc0524cb26ca4ee0c7631aff3d13d371f7b`) завершился `success`. Artifact ID `15841807772`, name `NOVA-Launcher-win-x64`, ZIP size `51,667,916` bytes, SHA-256 digest `ea3244104351e98935180965b6b7c15418b57cca37e7a17292f2cf2b2479aead`. Artifact проверен: внутри единственный файл `NOVA Launcher.exe`, size `51,667,768` bytes, `PE32+` GUI x86-64, SHA-256 `10fb288b123afb5d5762eecc1802e29976a6e123dd7c621469f198eed78796b3`.
Текущий handoff содержит полную историю сообщений пользователя включая просьбу «ВСЕ СОЗДАЛ РЕПО ... ТЕПЕРЬ СДЕЛАЙ», историю создания GitHub, исправление compile errors, все исходники ниже, ссылку на репозиторий и текущий факт run 6 success.
---
15. НОВОЕ ТРЕБОВАНИЕ ПОЛЬЗОВАТЕЛЯ — BAT ДЛЯ GITHUB
Пользователь попросил: «дай мне батник котоырй создадит репо гитхаб и ты оттуда сдеаешь».
Смысл: дать готовый Windows .bat, который пользователь запускает в папке проекта. BAT проверяет Git и GitHub CLI, открывает безопасную браузерную авторизацию `gh auth login --web` при необходимости, показывает username, спрашивает название репозитория и public/private, отображает список файлов перед публикацией, затем создаёт репозиторий или подключается к уже существующему и отправляет commit/push. Никаких PAT/паролей в BAT нет; принудительного push нет; список файлов нужно проверить на секреты до подтверждения.
ВАЖНО: для текущего проекта NOVA репозиторий уже существует и доступен: https://github.com/abu600x-create/NOVA-Launcher. Пользователь уже создал его сам, а GitHub connector имеет доступ к нему. Этот BAT — универсальный инструмент для создания/публикации репозитория из выбранной папки в будущем. При выборе имени NOVA-Launcher он обнаружит существующий repo и попробует push, а не создаст дубликат.
Файл добавлен в текущий NOVA GitHub repo как `CreateGitHubRepo.bat` (commit `87e5a52d7e1b035609fc4be1011d333c3dd23192`). Файл доступен отдельно в /mnt/data/CreateGitHubRepo.bat.
После добавления BAT в repo workflow `.github/workflows/build-windows.yml` обновлён так, чтобы push только `NOVA_CONTEXT_PROMPT.md` не запускал лишнюю Windows-сборку. Это сделано через `paths-ignore` для `NOVA_CONTEXT_PROMPT.md`.
15.1 Полный исходный код CreateGitHubRepo.bat
АКТУАЛЬНЫЙ ИСПРАВЛЕННЫЙ КОД после сообщения пользователя об отсутствии GitHub CLI. Эта версия является источником истины.
```bat
@echo off
setlocal EnableExtensions
cd /d "%~dp0"

cls
echo ================================================
echo       GITHUB REPOSITORY CREATOR
echo ================================================
echo.
echo Folder: %CD%
echo This script creates a GitHub repository or pushes this folder
echo to an existing repository, after showing you the files first.
echo.

where git >nul 2>&1
if errorlevel 1 (
    echo ERROR: Git for Windows is not installed.
    echo Install it from: https://git-scm.com/download/win
    echo Then reopen this window and run this BAT again.
    pause
    exit /b 1
)

where gh >nul 2>&1
if errorlevel 1 (
    echo GitHub CLI is not installed. Trying to install it automatically...
    echo.
    where winget >nul 2>&1
    if errorlevel 1 (
        echo ERROR: Windows Package Manager ^(winget^) is not available.
        echo Install GitHub CLI manually from:
        echo https://cli.github.com/
        echo Then reopen this window and run this BAT again.
        pause
        exit /b 1
    )

    winget install --id GitHub.cli --exact --source winget --accept-package-agreements --accept-source-agreements
    if errorlevel 1 (
        echo.
        echo WARNING: Automatic installation did not complete successfully.
        echo You can install GitHub CLI manually from:
        echo https://cli.github.com/
        pause
        exit /b 1
    )

    rem Refresh PATH for this BAT process; winget usually updates only new terminals.
    if exist "%ProgramFiles%\GitHub CLI\gh.exe" set "PATH=%ProgramFiles%\GitHub CLI;%PATH%"
    if exist "%LOCALAPPDATA%\Programs\GitHub CLI\gh.exe" set "PATH=%LOCALAPPDATA%\Programs\GitHub CLI;%PATH%"
)

where gh >nul 2>&1
if errorlevel 1 (
    echo.
    echo GitHub CLI was installed, but this window cannot find gh.exe yet.
    echo Close this window, open a new one, and run this BAT again.
    echo If it still fails, install manually from https://cli.github.com/
    pause
    exit /b 1
)

gh auth status >nul 2>&1
if errorlevel 1 (
    echo GitHub CLI is not signed in. Starting secure browser login...
    gh auth login --hostname github.com --git-protocol https --web
    if errorlevel 1 (
        echo ERROR: GitHub browser login did not complete.
        pause
        exit /b 1
    )
)

gh auth setup-git >nul 2>&1
if errorlevel 1 (
    echo WARNING: Could not configure Git credential helper automatically.
    echo Git push may ask you to authenticate.
)

set "GH_USER="
set "GH_ID="
for /f "delims=" %%A in ('gh api user --jq .login 2^>nul') do set "GH_USER=%%A"
for /f "delims=" %%A in ('gh api user --jq .id 2^>nul') do set "GH_ID=%%A"
if not defined GH_USER (
    echo ERROR: Could not read the signed-in GitHub username.
    pause
    exit /b 1
)

echo.
echo Signed in to GitHub as: %GH_USER%
echo.
set "REPO_NAME=NOVA-Launcher"
set /p "REPO_NAME=Repository name [NOVA-Launcher]: "
if not defined REPO_NAME set "REPO_NAME=NOVA-Launcher"
if not "%REPO_NAME:\=%"=="%REPO_NAME%" goto InvalidRepoName
if not "%REPO_NAME:/=%"=="%REPO_NAME%" goto InvalidRepoName

set "VISIBILITY_FLAG=--public"
set /p "VISIBILITY=Visibility (public/private) [public]: "
if /I "%VISIBILITY%"=="private" set "VISIBILITY_FLAG=--private"
if /I not "%VISIBILITY%"=="" if /I not "%VISIBILITY%"=="public" if /I not "%VISIBILITY%"=="private" goto InvalidVisibility

set "DESCRIPTION=NOVA project repository"
set /p "DESCRIPTION=Repository description [NOVA project repository]: "
if not defined DESCRIPTION set "DESCRIPTION=NOVA project repository"

set "FULL_REPO=%GH_USER%/%REPO_NAME%"
set "TARGET_URL=https://github.com/%FULL_REPO%.git"
echo.
echo Target repository: https://github.com/%FULL_REPO%
echo Local folder:      %CD%
echo.

if not exist ".git" (
    git init
    if errorlevel 1 (
        echo ERROR: Could not initialise Git in this folder.
        pause
        exit /b 1
    )
)

git branch -M main
if errorlevel 1 (
    echo ERROR: Could not set the local branch to main.
    pause
    exit /b 1
)

for /f "delims=" %%A in ('git config user.name 2^>nul') do set "GIT_AUTHOR=%%A"
if not defined GIT_AUTHOR git config user.name "%GH_USER%"
for /f "delims=" %%A in ('git config user.email 2^>nul') do set "GIT_EMAIL=%%A"
if not defined GIT_EMAIL git config user.email "%GH_ID%+%GH_USER%@users.noreply.github.com"

echo Staging files in this folder...
git add -A
if errorlevel 1 (
    echo ERROR: git add failed.
    pause
    exit /b 1
)

echo.
echo Files staged for upload:
git status --short
echo.
echo IMPORTANT: Make sure the list does not contain passwords, API tokens,
echo private keys, .env files, or other confidential information.
set "CONFIRM_FILES="
set /p "CONFIRM_FILES=Publish these files to GitHub? Type Y to continue: "
if /I not "%CONFIRM_FILES%"=="Y" (
    echo Cancelled. Nothing was pushed to GitHub. Staged files remain local.
    pause
    exit /b 0
)

git diff --cached --quiet
if errorlevel 1 (
    git commit -m "Publish project files"
    if errorlevel 1 (
        echo ERROR: Git commit failed.
        pause
        exit /b 1
    )
) else (
    git rev-parse --verify HEAD >nul 2>&1
    if errorlevel 1 (
        echo ERROR: There are no files to commit. Add project files and try again.
        pause
        exit /b 1
    )
)

gh repo view "%FULL_REPO%" --json name --jq .name >nul 2>&1
if errorlevel 1 (
    echo Creating GitHub repository...
    gh repo create "%REPO_NAME%" %VISIBILITY_FLAG% --description "%DESCRIPTION%"
    if errorlevel 1 (
        echo ERROR: GitHub repository creation failed.
        echo Check the GitHub CLI message above. No force-push was attempted.
        pause
        exit /b 1
    )
) else (
    echo Repository already exists. It will be used.
)

git remote get-url origin >nul 2>&1
if errorlevel 1 (
    git remote add origin "%TARGET_URL%"
) else (
    git remote get-url origin | findstr /I /X /C:"%TARGET_URL%" >nul
    if errorlevel 1 (
        echo.
        echo An origin remote is already configured:
        git remote get-url origin
        echo Target origin: %TARGET_URL%
        choice /C YN /N /M "Replace origin with the target repository? (Y/N): "
        if errorlevel 2 (
            echo Cancelled. The existing remote was not changed.
            pause
            exit /b 0
        )
        git remote set-url origin "%TARGET_URL%"
    )
)
if errorlevel 1 (
    echo ERROR: Could not configure the origin remote.
    pause
    exit /b 1
)

echo.
echo Pushing main branch to GitHub...
git push -u origin main
if errorlevel 1 (
    echo ERROR: Push failed. The remote may contain unrelated commits.
    echo This script intentionally does not force-push or overwrite remote history.
    pause
    exit /b 1
)

echo.
echo ================================================
echo SUCCESS! Repository is ready:
echo https://github.com/%FULL_REPO%
echo ================================================
echo.
echo Send this repository URL in ChatGPT. The assistant can inspect it if it is
echo public or the connected GitHub account has permission to access it.
echo.
pause
exit /b 0

:InvalidRepoName
echo ERROR: Use only a repository name, without slashes or folder paths.
pause
exit /b 1

:InvalidVisibility
echo ERROR: Visibility must be public or private.
pause
exit /b 1
```
15.2 Актуальный GitHub статус после этого изменения
Repo: https://github.com/abu600x-create/NOVA-Launcher (public).
`CreateGitHubRepo.bat` обновлён, чтобы автоматически устанавливать GitHub CLI через winget, если `gh` отсутствует.
Latest BAT commit: `523a66ed9a92a623a050d59df3eef7988e4b9bac`.
Latest handoff/context commit before this BAT update: `ec624e221c021c6dead28eb65bf0154c64ca48e1`; context push is ignored by workflow.
Run 9: ID `47337657969`, commit `52eee90874fa94fdaeda8fc605f1d708ccb14cb4` (earlier BAT version), status pending verification at the moment this local handoff was refreshed.
Run 10: ID `47337764343`, commit `523a66ed9a92a623a050d59df3eef7988e4b9bac` (current BAT with auto-install), status `in_progress` at the moment this local handoff was refreshed.
Last confirmed executable before the latest BAT-only change: run 8, ID `47337038449`, success; artifact ID `15840274238`, verified PE32+ Windows x64. App source `Program.cs` was not changed by BAT edits.
Do not claim run 10 success until verified.
15.5 ФИНАЛЬНЫЙ СТАТУС ПОСЛЕ ЗАГРУЗКИ BAT И WORKFLOW
Последняя повторная проверка от 2026-12-04:
Run 7, ID 47337007327, commit 87e5a52d7e1b035609fc4be1011d333c3dd23192 (добавление CreateGitHubRepo.bat), завершился success.
Run 8, ID 47337038449, commit 644d9df7f55ea9e01e4ca17543a18457899f3a1d (обновление workflow paths-ignore), завершился success.
Artifact run 8: ID 15840274238, name NOVA-Launcher-win-x64, size 51,667,912 bytes, GitHub digest sha256:502154b4ddeef4ce3e32d53127dd25e256e5bee08cb37ce8335e810b1b4ef3aa.
Artifact скачан и проверен: NOVA Launcher.exe является PE32+ executable for MS Windows 6.00 (GUI), x86-64, размер 51,667,764 bytes, SHA-256 1a30f1b1e31533a043d8321d331817318009b2b2c1a4d7276e6d7e627330dade.
Изменения BAT/workflow успешно проходят сборку.
NOVA_CONTEXT_PROMPT.md настроен как paths-ignore для push workflow, поэтому обновление контекста само по себе не запускает ещё одну сборку.
15.6 ПОЛНЫЙ АКТУАЛЬНЫЙ КОД WORKFLOW
```yaml
name: Build NOVA Launcher (Windows)

on:
  push:
    branches: [ main ]
    paths-ignore:
      - 'NOVA_CONTEXT_PROMPT.md'
  workflow_dispatch:

permissions:
  contents: read

jobs:
  publish:
    runs-on: windows-latest
    steps:
      - name: Checkout source
        uses: actions/checkout@v4

      - name: Install .NET 10 SDK
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: 10.0.x

      - name: Publish single-file Windows executable
        shell: pwsh
        run: >-
          dotnet publish ./NovaRobloxLauncher.csproj
          --configuration Release
          --runtime win-x64
          --self-contained true
          -p:PublishSingleFile=true
          -p:IncludeNativeLibrariesForSelfExtract=true
          -p:EnableCompressionInSingleFile=true
          --output ./artifacts

      - name: Upload executable
        uses: actions/upload-artifact@v4
        with:
          name: NOVA-Launcher-win-x64
          path: ./artifacts/NOVA Launcher.exe
          if-no-files-found: error
          compression-level: 0
```

15.8 ПОСЛЕДНЯЯ ОШИБКА ПОЛЬЗОВАТЕЛЯ И ИСПРАВЛЕНИЕ BAT
Пользователь прислал дословный вывод предыдущего BAT: `ERROR: GitHub CLI is not installed. Install it with: winget install --id GitHub.cli -e`. Причина: на его ПК не установлена команда `gh` (GitHub CLI).
Новая версия `CreateGitHubRepo.bat` теперь автоматически проверяет `winget` и запускает установку `winget install --id GitHub.cli --exact --source winget --accept-package-agreements --accept-source-agreements`, затем временно добавляет стандартные каталоги GitHub CLI в PATH текущего процесса и проверяет `where gh`. После этого запускается browser-based `gh auth login --web`. При недоступном winget или невозможности найти CLI показывается инструкция/ссылка https://cli.github.com/.
Исправления Batch: подтверждение изменения origin выполняется через `choice /C YN`, чтобы пользовательский выбор обрабатывался корректно внутри скобочных блоков. При создании нового репозитория сначала запускается `gh repo create`, затем настраивается origin и делается обычный `git push`; никакого force-push. Перед публикацией показывается `git status --short` и запрашивается явное подтверждение Y.
Исправленный BAT загружен в GitHub commit `523a66ed9a92a623a050d59df3eef7988e4b9bac`. Локальный файл `/mnt/data/CreateGitHubRepo.bat`; в проекте — `CreateGitHubRepo.bat`. Важно: скрипт нельзя проверить на компьютере пользователя из этой среды; пользователь должен скачать новую версию и запустить. Если winget/установка блокируется Windows, установить GitHub CLI вручную с https://cli.github.com/ и повторить запуск.

15.9 АКТУАЛЬНОЕ ИСПРАВЛЕНИЕ BAT И BUILD STATUS (2026-12-04)
Пользователь получил ошибку `GitHub CLI is not installed`. Файл `CreateGitHubRepo.bat` обновлён: если `gh` отсутствует, BAT пробует установить GitHub CLI через winget, обновляет PATH для типичных каталогов, повторно проверяет `where gh`, а затем запускает browser login через `gh auth login --web`. При отсутствии winget/ошибке установки даёт ссылку https://cli.github.com/. Проверка staged-файлов и явное подтверждение Y сохранены; force-push не выполняется. Внутренние подтверждения смены origin сделаны через `choice /C YN`.
Последний BAT commit: `523a66ed9a92a623a050d59df3eef7988e4b9bac`. GitHub Actions run 10 (`47337764343`) — success. Artifact ID `15842685398`, size `51,667,918` bytes, digest `sha256:30674e7193f5c4de5de94f8b8af444f2a95f07f71281b2d5196a939a2e6951f3`. Внутри `NOVA Launcher.exe`, PE32+ x86-64, 51,667,770 bytes, SHA-256 `5638546752286a07631115db64044ee2b3907326bea5b7a3cc0d2c6567ca7be8`.
Исправленный скрипт ещё не запускался на ПК пользователя; предложить скачать и запустить именно новый файл. Полная актуальная версия скрипта приведена в разделе 15.1 выше и сохранена в корне GitHub repo.

15.12 ПРОВЕРКА ПОСЛЕ СООБЩЕНИЯ «ЩАС ПРОВЕРЬ»
GitHub repo был проверен повторно:
`abu600x-create/NOVA-Launcher` существует, public, default branch `main`; GitHub connector по-прежнему имеет admin/push permission.
В корне присутствуют: `.github/`, `.gitignore`, `BuildNOVA.bat`, `CreateGitHubRepo.bat`, `NOVA_CONTEXT_PROMPT.md`, `NovaRobloxLauncher.csproj`, `Program.cs`, `README.md`.
Последний коммит на момент проверки: `b03f01401665eb218a50a3f095c1b500d43c70fa`, дата `2026-12-04T12:53:14Z`, сообщение `Clarify existing repository and unrelated history safety note`.
Предыдущие коммиты после BAT исправления — `17ac31c` (инструкция Enter для default repo name), `1d222c4` (зафиксирован успешный run 10), `ec624e2` (контекст с новой версией BAT), `523a66e` (исправленная BAT).
Последний известный GitHub Actions run 10, ID `47337764343`, commit `523a66ed9a92a623a050d59df3eef7988e4b9bac`, `completed/success`. Artifact ID `15842685398`, скачан и проверен ранее.
Run 9, ID `47337657969`, также `completed/success`.
После commit `523a66e` новых коммитов от BAT-пользователя не видно: latest commit остаётся `b03f014` с сообщением нашего контекстного апдейта. Следовательно, на GitHub не появилось подтверждения, что локальный BAT завершил push. Это не позволяет узнать, что сейчас происходит на экране/компьютере пользователя.
Репозиторий не сломан и не изменён внешним push; его текущие файлы на месте.
Важная интерпретация: если BAT запущен в распакованной ZIP-копии текущего NOVA проекта, его локальная git history не связана с удалённой историей. Не советовать нажимать `Y` и не force-push. Лучше нажать Ctrl+C и работать над текущим NOVA через уже подключённый GitHub connector. BAT предназначен прежде всего для новой отдельной папки/нового проекта с новым именем repo. Если пользователь всё же подтвердит, что это новый проект и получит ошибку — попросить полный текст ошибки.
---
15.13 ПОСЛЕДНЯЯ ПРОВЕРКА И ЗАПРОС ПОЛЬЗОВАТЕЛЯ «ВСЁ ДЕЛАЙ И ДАЙ ZIP»
Пользователь после предыдущей проверки написал: «все деай тода и дай ссылку на зип». Ассистент понимает это как просьбу закончить подготовку текущего NOVA проекта, собрать свежий полный архив с актуальными файлами, контекстом и проверенным EXE, а не создавать новый репозиторий: `abu600x-create/NOVA-Launcher` уже существует и подключён.
Повторная проверка GitHub в текущем ходе:
Repo `abu600x-create/NOVA-Launcher`, public, default branch `main`, admin/push permission подтверждены.
В root существуют `.github/`, `.gitignore`, `BuildNOVA.bat`, `CreateGitHubRepo.bat`, `NOVA_CONTEXT_PROMPT.md`, `NovaRobloxLauncher.csproj`, `Program.cs`, `README.md`.
Последний коммит на момент проверки: `ae1ac7c4f6e872c5be5e46be33e2cc825a60f14e`, commit message `Record latest GitHub status check after user ran repository helper`. Позднее был добавлен этот context note в commit `b8f0c557259428e77c4baf0ffe80d8e047c890af`.
GitHub Actions run 10 ID `47337764343` — `completed/success`, commit `523a66ed9a92a623a050d59df3eef7988e4b9bac`. Run 9 и run 8 также завершились success.
Artifact run 10 ID `15842685398`, size `51,667,918` bytes, digest `sha256:30674e7193f5c4de5de94f8b8af444f2a95f07f71281b2d5196a939a2e6951f3`. `NOVA Launcher.exe` size `51,667,770` bytes, PE32+ Windows GUI x86-64, SHA256 `5638546752286a07631115db64044ee2b3907326bea5b7a3cc0d2c6567ca7be8`.
Последняя подтверждённая загрузка файлов от пользователя через BAT не появилась: GitHub commits после BAT commit `523a66e` — только изменения/обновления контекстного файла от ассистента. Значит, ассистент не видит результата локального BAT на ПК пользователя.
Свежий локальный полный ZIP должен содержать `.cs`, `.csproj`, `CreateGitHubRepo.bat` (обновлённый, с auto-install `gh`), `BuildNOVA.bat`, workflow, README, gitignore, полный handoff prompt и проверенный `publish/NOVA Launcher.exe`.
Важно: если пользователь запускал CreateGitHubRepo.bat внутри распакованной ZIP-копии текущего NOVA, BAT не должен форсировать push в существующий repo: у локальной ZIP-копии нет его `.git` истории. Для текущего NOVA не запускать creator BAT; ассистент уже может изменять GitHub через коннектор. Если BAT используют для нового независимого проекта, выбирать новое имя репозитория.
Последнее действие ассистента: проверить GitHub файлы/коммиты/Actions, подготовить свежий `NOVA-Launcher-Complete.zip`, обновить локальный handoff prompt и дать пользователю ссылку на ZIP. EXE готовый — его допустимо включить в архив, так как run 10 success и artifact был скачан и проверен.
15.14 ФИНАЛЬНЫЙ ПОЛНЫЙ ZIP-ПАКЕТ
В текущем ходе создан локальный архив `/mnt/data/NOVA-Launcher-Complete.zip` (доступен пользователю как sandbox file link). Архив включает 9 актуальных файлов/компонентов:
`Program.cs`
`NovaRobloxLauncher.csproj`
`BuildNOVA.bat`
`CreateGitHubRepo.bat`
`README.md`
`.gitignore`
`.github/workflows/build-windows.yml`
`NOVA_CONTEXT_PROMPT.md` с полной историей и всеми кодами
`publish/NOVA Launcher.exe` — настоящий Windows x64 single-file executable.
В архиве структура начинается с каталога `NOVA-Launcher/`. Проверка ZIP прошла: все обязательные файлы присутствуют, `ZipFile.testzip()` не выявил повреждения данных. EXE SHA256: `5638546752286a07631115db64044ee2b3907326bea5b7a3cc0d2c6567ca7be8`, размер 51,667,770 bytes; он совпадает с артефактом GitHub Actions run 10, conclusion success.
Скрипт `CreateGitHubRepo.bat` в архиве имеет 7,227 characters и совпадает с полным BAT-кодом в разделе 15.1 этого контекста. Он пытается установить GitHub CLI через winget, если gh отсутствует. Для уже существующего NOVA repo этот creator BAT повторно запускать не надо; GitHub подключён и ассистент может напрямую обновлять репозиторий.
Последний подтверждённый кодовый build: GitHub Actions run 10 (`47337764343`) — success. Последующий коммит `b8f0c557259428e77c4baf0ffe80d8e047c890af` меняет только контекстный файл; workflow игнорирует `NOVA_CONTEXT_PROMPT.md` при автоматическом push trigger, поэтому новый EXE не пересобирался и это не требуется, поскольку `Program.cs`/проект не менялись. После добавления настоящего раздела 15.14 в GitHub handoff создан context-only commit `c6fba088732d51ceb7c82326e0e9dbf165c99359`.

16. НОВЫЙ САМОСТОЯТЕЛЬНЫЙ NOVA BETA GATE — ОБНОВЛЕНИЕ 2026-12-04
16.1. Запрос пользователя и обязательные требования
Пользователь дал прямую обратную связь: «все очень криво», «ты просто используешь файлы Voidstrap, нужно делать наши и нашу механику», затем попросил сделать очень красивое меню при входе с обязательным вводом пароля `BETA`. Это решение считается актуальным приоритетом проекта: NOVA должна иметь собственные исходники, интерфейс, графику и механику; нельзя копировать бинарники, изображения, ресурсы, исходный код или готовую оболочку Voidstrap.
В текущем репозитории до этой доработки не было обнаружено файлов/ресурсов Voidstrap. Ранее сделанный главный экран NOVA всё равно воспринимался пользователем как слишком шаблонный. Поэтому добавлен самостоятельный стартовый экран входа — все его визуальные элементы рисуются собственными WinForms/GDI+ классами прямо в `BetaGateForm.cs`, без внешних изображений и чужих библиотек пользовательского интерфейса.
16.2. Что изменено
Создан новый файл `BetaGateForm.cs` — собственное окно входа NOVA: тёмный градиентный фон, точечная текстура, подсветка, авторский монограмный знак NOVA, двухколоночная композиция, карточка входа, градиентная кнопка, чипы, footer и индикатор PRIVATE BETA.
В поле ввода по умолчанию включено скрытие символов; кнопка SHOW/HIDE временно показывает/прячет ввод.
Правильный ключ — точная строка `BETA` (верхний регистр; case-sensitive). SHA-256 ключа хранится как константа `639181FD63CBAD6E274ECD205B79F5C3E7C11971CAC617EE8BDDCAC6E79B20E7`; сравнение хэшей делается через `CryptographicOperations.FixedTimeEquals`.
Неверный ключ показывает красную ошибку, очищает поле и возвращает фокус в него. ENTER подтверждает вход.
В `Program.cs` до показа `MainForm` вызывается `BetaGateForm.ShowDialog()`. Если окно закрыто крестиком/ESC или результат не `DialogResult.OK`, приложение завершается; главное окно открывается только после успешного ввода.
Минимальный размер окна входа установлен 960×600, чтобы карточка не обрезалась. Размер окна по умолчанию 1000×640. Надпись в левой панели исправлена на «Твоё игровое пространство. Твоя NOVA.»
Обновлён `README.md`: указано, что проект самостоятельный и не использует файлы/исходники Voidstrap; документирован beta-gate и его ограничение.
16.3. Важное ограничение безопасности
Это локальный beta-gate, а не серверная авторизация или защищённая система лицензий. Хэш жёстко встроен в клиентский EXE; технически его можно извлечь/обойти при анализе бинарника. Он подходит для временного закрытия интерфейса от случайного запуска в тестовой сборке, но не для защиты секретов, аккаунтов или платной лицензии. Для реального контроля доступа в будущем нужно проверять ключ через сервер NOVA и не помещать секреты в клиент.
16.4. GitHub commits и Windows build
Repository: `https://github.com/abu600x-create/NOVA-Launcher` (branch `main`). В этом ходе сделаны коммиты:
`8cba652ecbf899580f99768a857d93061499f4ef` — `Program.cs` добавлен startup gate.
`61e468a4c186de86ec074567e26dd360aa722084` — добавлен новый `BetaGateForm.cs`.
`480781d0d0bf4b6f27c7ad52161eaf8138f514d3` — исправлена русская формулировка заголовка.
`80bf36b0843a5ece1e292b0c48a6c3c47b0ca395` — обновлён README.
`dc092ad7442c03921ded3ff8f78f2adc3b557c1f` — минимальный размер окна входа 960×600.
GitHub Actions run #15, ID `47340607208`, head commit `dc092ad7442c03921ded3ff8f78f2adc3b557c1f`, завершён успешно (`completed/success`), все workflow steps, включая publish и upload, success. URL: `https://github.com/abu600x-create/NOVA-Launcher/actions/runs/47340607208`.
Артефакт Windows x64: Artifact ID `15843347884`, имя `NOVA-Launcher-win-x64`, размер ZIP `51,672,638` bytes, digest `sha256:cd73bde1fd4ae794ab0cf67203390f7a57999d731718bbeff4a7b0c202021456`. В артефакте EXE `NOVA Launcher.exe`, размер `51,672,490` bytes, SHA-256 `cb3edc67d5cf8528cdbc14b0f205ae7d31f1a8e625ad4dea094723a6aff354a1`. Проверено локально: файл распознаётся как `PE32+ executable for MS Windows 6.00 (GUI), x86-64, 9 sections`. Это подтверждает сборку Windows EXE, но не заменяет запуск/проверку UI на настоящем Windows ПК пользователя.
Промежуточный run #11 (commit, где Program.cs уже ссылался на BetaGateForm, но сам новый файл ещё не был добавлен) упал на CS0246. Это был промежуточный порядок коммитов; после создания класса последующий run #15 успешен. Не надо трактовать этот промежуточный failure как дефект текущей сборки.
16.5. Точные актуальные локальные файлы и контрольные суммы
`Program.cs`: SHA-256 `7ec3308816b29c4272d7db5ccf4174796f60951b282df503018f2519014fb6af`, размер 32455 bytes.
`BetaGateForm.cs`: SHA-256 `252521fe02b79532dbcd89b0ff31ee33db7631afe050a9a8aa4681bff4652683`, размер 18579 bytes.
`README.md`: SHA-256 `360b662b0faede234ffee152277ffb358f44dd22cd43f7cee3b9ad183cab66f6`, размер 2243 bytes.
`NovaRobloxLauncher.csproj`: SHA-256 `32564f4b6e1719253acf3e80ad90ba91c3ceab6b846bfd7da608f0b1a14b1254`.
`publish/NOVA Launcher.exe`: SHA-256 `cb3edc67d5cf8528cdbc14b0f205ae7d31f1a8e625ad4dea094723a6aff354a1`, размер 51672490 bytes.
GitHub blob SHA (после загрузки в текущем ходе): `Program.cs` = `50a1dc358ebc15efb662ae0eed032da8cb5d7746`; `BetaGateForm.cs` = `47f5bda80ef4d5b43e1372377533a824cd3fdb60`; `README.md` = `d651c102e57153d0f3ef884c1a69587241ee590d`. Локальные файлы синхронизированы с этими GitHub-версиями.
16.6. Полный код последнего Program.cs
Следующий блок — точный полный файл `Program.cs` из локального пакета, включая новую проверку beta-gate и прежнюю собственную логику главного окна.
```csharp
using System;
using System.Diagnostics;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var betaGate = new BetaGateForm();
        if (betaGate.ShowDialog() != DialogResult.OK)
            return;
        Application.Run(new MainForm(AppSettings.Load()));
    }
}

internal sealed class AppSettings
{
    public string FontFamily { get; set; } = "Segoe UI";
    public string CursorStyle { get; set; } = "Стандартный";
    public int FpsHint { get; set; } = 144;
    public bool ReduceLauncherEffects { get; set; }
    public bool CleanOldLogs { get; set; }

    private static string SettingsDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "NovaRobloxLauncher");

    private static string SettingsPath => Path.Combine(SettingsDirectory, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
                return new AppSettings();

            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsPath))
                   ?? new AppSettings();
        }
        catch
        {
            return new AppSettings();
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(SettingsDirectory);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(this,
                new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось сохранить настройки.\n{ex.Message}",
                "NOVA Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}

internal sealed class MainForm : Form
{
    private static readonly Color BackgroundColor = Color.FromArgb(13, 16, 25);
    private static readonly Color SurfaceColor = Color.FromArgb(21, 26, 39);
    private static readonly Color SurfaceLightColor = Color.FromArgb(29, 36, 53);
    private static readonly Color AccentColor = Color.FromArgb(117, 92, 255);
    private static readonly Color MainTextColor = Color.FromArgb(240, 242, 250);
    private static readonly Color MutedTextColor = Color.FromArgb(150, 160, 181);

    private readonly AppSettings _settings;
    private readonly Panel _pageHost = new() { Dock = DockStyle.Fill, BackColor = BackgroundColor };
    private readonly Button _homeNav;
    private readonly Button _appearanceNav;
    private readonly Button _performanceNav;
    private readonly Label _statusLabel;

    public MainForm(AppSettings settings)
    {
        _settings = settings;

        Text = "NOVA Launcher";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(980, 650);
        Size = new Size(1120, 740);
        BackColor = BackgroundColor;
        ForeColor = MainTextColor;
        Font = new Font("Segoe UI", 9.5f);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = BackgroundColor,
            ColumnCount = 2,
            RowCount = 2,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 224));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 72));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var topBar = BuildTopBar();
        var sidebar = BuildSidebar(out _homeNav, out _appearanceNav, out _performanceNav, out _statusLabel);

        layout.Controls.Add(topBar, 0, 0);
        layout.SetColumnSpan(topBar, 2);
        layout.Controls.Add(sidebar, 0, 1);
        layout.Controls.Add(_pageHost, 1, 1);
        Controls.Add(layout);

        _homeNav.Click += (_, _) => ShowDashboard();
        _appearanceNav.Click += (_, _) => ShowAppearance();
        _performanceNav.Click += (_, _) => ShowPerformance();

        ApplyAppearance();
        ShowDashboard();

        Shown += (_, _) =>
        {
            if (_settings.CleanOldLogs)
                CleanOldRobloxLogs(showResult: false);
        };

        FormClosing += (_, _) => _settings.Save();
    }

    private Panel BuildTopBar()
    {
        var bar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(17, 21, 33),
            Padding = new Padding(24, 0, 24, 0)
        };

        var logo = new Panel
        {
            Size = new Size(38, 38),
            Location = new Point(24, 17),
            BackColor = AccentColor
        };
        logo.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var brush = new LinearGradientBrush(logo.ClientRectangle,
                Color.FromArgb(143, 111, 255), Color.FromArgb(74, 115, 255), 35f);
            using var path = RoundedRect(new Rectangle(0, 0, logo.Width - 1, logo.Height - 1), 11);
            e.Graphics.FillPath(brush, path);
            using var font = new Font("Segoe UI", 16, FontStyle.Bold);
            TextRenderer.DrawText(e.Graphics, "N", font, logo.ClientRectangle,
                Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };

        var brand = MakeLabel("NOVA", 15, FontStyle.Bold, MainTextColor);
        brand.Location = new Point(73, 14);
        brand.AutoSize = true;
        var subtitle = MakeLabel("ROBLOX LAUNCHER  /  PROTOTYPE", 8.5f, FontStyle.Bold, MutedTextColor);
        subtitle.Location = new Point(74, 39);
        subtitle.AutoSize = true;

        var build = MakeLabel("BUILD 0.1.0", 8.5f, FontStyle.Bold, MutedTextColor);
        build.AutoSize = true;
        build.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        build.Location = new Point(Width - 150, 28);
        bar.Resize += (_, _) => build.Location = new Point(bar.Width - 140, 28);

        bar.Controls.Add(logo);
        bar.Controls.Add(brand);
        bar.Controls.Add(subtitle);
        bar.Controls.Add(build);
        return bar;
    }

    private Panel BuildSidebar(out Button home, out Button appearance, out Button performance, out Label status)
    {
        var sidebar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(17, 21, 33),
            Padding = new Padding(16, 24, 16, 18)
        };

        var section = MakeLabel("WORKSPACE", 8.5f, FontStyle.Bold, MutedTextColor);
        section.Location = new Point(18, 18);
        section.AutoSize = true;

        home = MakeNavButton("⌂     Главная", true);
        appearance = MakeNavButton("◈     Внешний вид", false);
        performance = MakeNavButton("⚡     Оптимизация", false);

        home.Location = new Point(12, 52);
        appearance.Location = new Point(12, 106);
        performance.Location = new Point(12, 160);

        var divider = new Panel
        {
            BackColor = Color.FromArgb(39, 46, 64),
            Height = 1,
            Location = new Point(16, 230),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };

        var statusLabel = MakeLabel("●  READY", 8.5f, FontStyle.Bold, Color.FromArgb(104, 214, 165));
        status = statusLabel;
        statusLabel.AutoSize = true;
        statusLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        statusLabel.Location = new Point(20, sidebar.Height - 43);
        sidebar.Resize += (_, _) => statusLabel.Location = new Point(20, sidebar.Height - 43);

        var version = MakeLabel("NOVA  •  EARLY BUILD", 8, FontStyle.Regular, MutedTextColor);
        version.AutoSize = true;
        version.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        version.Location = new Point(20, sidebar.Height - 23);
        sidebar.Resize += (_, _) => version.Location = new Point(20, sidebar.Height - 23);

        sidebar.Controls.Add(section);
        sidebar.Controls.Add(home);
        sidebar.Controls.Add(appearance);
        sidebar.Controls.Add(performance);
        sidebar.Controls.Add(divider);
        sidebar.Controls.Add(status);
        sidebar.Controls.Add(version);
        return sidebar;
    }

    private static Button MakeNavButton(string text, bool selected)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(180, 44),
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(13, 0, 0, 0),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = selected ? Color.FromArgb(44, 44, 75) : Color.Transparent,
            ForeColor = selected ? Color.White : MutedTextColor,
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(34, 41, 60);
        return button;
    }

    private void SetActiveNavigation(Button active)
    {
        foreach (var button in new[] { _homeNav, _appearanceNav, _performanceNav })
        {
            bool selected = button == active;
            button.BackColor = selected ? Color.FromArgb(44, 44, 75) : Color.Transparent;
            button.ForeColor = selected ? Color.White : MutedTextColor;
        }
    }

    private void ShowDashboard()
    {
        SetActiveNavigation(_homeNav);
        _pageHost.Controls.Clear();

        var page = NewScrollablePage();
        page.Controls.Add(MakePageTitle("Добро пожаловать в NOVA", "Твой Roblox — твои настройки. Это первый прототип лаунчера."));

        var hero = new GradientPanel
        {
            Location = new Point(28, 104),
            Size = new Size(790, 218),
            Radius = 22,
            ReducedEffects = _settings.ReduceLauncherEffects,
            ColorA = Color.FromArgb(54, 46, 112),
            ColorB = Color.FromArgb(34, 75, 135),
            Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
        };
        var heroTag = MakeLabel("YOUR GAME. YOUR RULES.", 8.5f, FontStyle.Bold, Color.FromArgb(203, 198, 255));
        heroTag.Location = new Point(28, 28);
        heroTag.AutoSize = true;
        var heroTitle = MakeLabel("Готов к игре?", 25, FontStyle.Bold, Color.White);
        heroTitle.Location = new Point(26, 62);
        heroTitle.AutoSize = true;
        var heroSub = MakeLabel("Запусти Roblox в один клик — без лишних модификаций клиента.", 9.5f, FontStyle.Regular, Color.FromArgb(224, 228, 255));
        heroSub.Location = new Point(29, 111);
        heroSub.AutoSize = true;
        var play = MakeAccentButton("ЗАПУСТИТЬ ROBLOX", 180, 44);
        play.Location = new Point(28, 150);
        play.Click += (_, _) => LaunchRoblox();
        hero.Controls.Add(heroTag);
        hero.Controls.Add(heroTitle);
        hero.Controls.Add(heroSub);
        hero.Controls.Add(play);
        page.Controls.Add(hero);

        var cardsTop = 344;
        var cardWidth = 250;
        var appearanceCard = BuildInfoCard("01  /  PERSONALIZE", "Внешний вид", "Выбери шрифт и курсор интерфейса лаунчера.", "Настроить", ShowAppearance);
        appearanceCard.Location = new Point(28, cardsTop);
        appearanceCard.Size = new Size(cardWidth, 142);
        page.Controls.Add(appearanceCard);

        var performanceCard = BuildInfoCard("02  /  PERFORMANCE", "Оптимизация", "Очистка старых логов и подсказка по FPS.", "Открыть", ShowPerformance);
        performanceCard.Location = new Point(292, cardsTop);
        performanceCard.Size = new Size(cardWidth, 142);
        page.Controls.Add(performanceCard);

        var safeCard = BuildInfoCard("03  /  SAFE BY DESIGN", "Безопасная основа", "Не внедряем DLL и не обходим защиту Roblox.", "Подробнее", ShowPerformance);
        safeCard.Location = new Point(556, cardsTop);
        safeCard.Size = new Size(cardWidth, 142);
        page.Controls.Add(safeCard);

        var foot = MakeLabel("NOVA не меняет игровые файлы. Настройки оформления применяются только к самому лаунчеру.", 8.5f, FontStyle.Regular, MutedTextColor);
        foot.Location = new Point(30, 510);
        foot.AutoSize = true;
        page.Controls.Add(foot);

        _pageHost.Controls.Add(page);
        ApplyAppearance();
    }

    private void ShowAppearance()
    {
        SetActiveNavigation(_appearanceNav);
        _pageHost.Controls.Clear();
        var page = NewScrollablePage();
        page.Controls.Add(MakePageTitle("Внешний вид", "Персонализируй интерфейс NOVA под себя."));

        var card = MakeCard(28, 104, 790, 300);
        card.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        card.Controls.Add(MakeLabel("ТИПОГРАФИКА", 8.5f, FontStyle.Bold, MutedTextColor, new Point(24, 22)));
        card.Controls.Add(MakeLabel("Шрифт интерфейса", 11, FontStyle.Bold, MainTextColor, new Point(24, 58)));
        card.Controls.Add(MakeLabel("Меняет текст и элементы внутри лаунчера.", 8.5f, FontStyle.Regular, MutedTextColor, new Point(24, 84)));

        var fontCombo = MakeCombo(new[] { "Segoe UI", "Arial", "Calibri", "Consolas", "Georgia", "Trebuchet MS" });
        fontCombo.Location = new Point(470, 57);
        fontCombo.Width = 270;
        fontCombo.SelectedItem = _settings.FontFamily;
        if (fontCombo.SelectedIndex < 0) fontCombo.SelectedIndex = 0;
        fontCombo.SelectedIndexChanged += (_, _) =>
        {
            _settings.FontFamily = Convert.ToString(fontCombo.SelectedItem) ?? "Segoe UI";
            ApplyAppearance();
            _settings.Save();
        };
        card.Controls.Add(fontCombo);

        card.Controls.Add(MakeLine(24, 126, 740));
        card.Controls.Add(MakeLabel("КУРСОР", 8.5f, FontStyle.Bold, MutedTextColor, new Point(24, 151)));
        card.Controls.Add(MakeLabel("Стиль курсора", 11, FontStyle.Bold, MainTextColor, new Point(24, 187)));
        card.Controls.Add(MakeLabel("Курсор применяется только в окне NOVA.", 8.5f, FontStyle.Regular, MutedTextColor, new Point(24, 213)));

        var cursorCombo = MakeCombo(new[] { "Стандартный", "Рука", "Прицел" });
        cursorCombo.Location = new Point(470, 186);
        cursorCombo.Width = 270;
        cursorCombo.SelectedItem = _settings.CursorStyle;
        if (cursorCombo.SelectedIndex < 0) cursorCombo.SelectedIndex = 0;
        cursorCombo.SelectedIndexChanged += (_, _) =>
        {
            _settings.CursorStyle = Convert.ToString(cursorCombo.SelectedItem) ?? "Стандартный";
            ApplyAppearance();
            _settings.Save();
        };
        card.Controls.Add(cursorCombo);

        var preview = MakeCard(28, 426, 790, 100);
        preview.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        preview.BackColor = Color.FromArgb(25, 32, 49);
        preview.Controls.Add(MakeLabel("ПРЕДПРОСМОТР", 8, FontStyle.Bold, MutedTextColor, new Point(20, 16)));
        preview.Controls.Add(MakeLabel("NOVA Launcher  •  Всё выглядит так, как нравится тебе.", 12, FontStyle.Bold, MainTextColor, new Point(20, 44)));
        page.Controls.Add(card);
        page.Controls.Add(preview);
        _pageHost.Controls.Add(page);
        ApplyAppearance();
    }

    private void ShowPerformance()
    {
        SetActiveNavigation(_performanceNav);
        _pageHost.Controls.Clear();
        var page = NewScrollablePage();
        page.Controls.Add(MakePageTitle("Оптимизация", "Полезные настройки без вмешательства во внутренности Roblox."));

        var fpsCard = MakeCard(28, 104, 790, 170);
        fpsCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        fpsCard.Controls.Add(MakeLabel("FPS / FRAME RATE", 8.5f, FontStyle.Bold, MutedTextColor, new Point(24, 20)));
        fpsCard.Controls.Add(MakeLabel("Желаемый лимит кадров", 11, FontStyle.Bold, MainTextColor, new Point(24, 57)));
        fpsCard.Controls.Add(MakeLabel("Это памятка для штатной настройки Roblox, а не внешний unlocker.", 8.5f, FontStyle.Regular, MutedTextColor, new Point(24, 83)));

        var fpsCombo = MakeCombo(new[] { "60 FPS", "120 FPS", "144 FPS", "240 FPS" });
        fpsCombo.Location = new Point(590, 55);
        fpsCombo.Width = 150;
        fpsCombo.SelectedItem = $"{_settings.FpsHint} FPS";
        if (fpsCombo.SelectedIndex < 0) fpsCombo.SelectedIndex = 2;
        fpsCombo.SelectedIndexChanged += (_, _) =>
        {
            var value = Convert.ToString(fpsCombo.SelectedItem) ?? "144 FPS";
            _settings.FpsHint = int.TryParse(value.Split(' ')[0], out int fps) ? fps : 144;
            _settings.Save();
        };
        fpsCard.Controls.Add(fpsCombo);

        var fpsNote = MakeLabel("В игре открой Esc → Settings → Maximum Frame Rate и выбери такое же значение. Доступные пункты зависят от версии клиента.", 8.5f, FontStyle.Regular, Color.FromArgb(195, 205, 225));
        fpsNote.Location = new Point(24, 119);
        fpsNote.Size = new Size(710, 36);
        fpsCard.Controls.Add(fpsNote);

        var cleanupCard = MakeCard(28, 294, 790, 194);
        cleanupCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        cleanupCard.Controls.Add(MakeLabel("CLEANUP", 8.5f, FontStyle.Bold, MutedTextColor, new Point(24, 20)));
        cleanupCard.Controls.Add(MakeLabel("Обслуживание", 11, FontStyle.Bold, MainTextColor, new Point(24, 54)));
        cleanupCard.Controls.Add(MakeLabel("Удаляет только файлы логов Roblox старше 14 дней. Игровые файлы и аккаунт не затрагиваются.", 8.5f, FontStyle.Regular, MutedTextColor, new Point(24, 80)));

        var cleanButton = MakeSecondaryButton("ОЧИСТИТЬ СТАРЫЕ ЛОГИ", 210, 40);
        cleanButton.Location = new Point(24, 126);
        cleanButton.Click += (_, _) => CleanOldRobloxLogs(showResult: true);
        cleanupCard.Controls.Add(cleanButton);

        var optionsCard = MakeCard(28, 508, 790, 136);
        optionsCard.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        optionsCard.Controls.Add(MakeLabel("АВТОМАТИЗАЦИЯ", 8.5f, FontStyle.Bold, MutedTextColor, new Point(24, 16)));

        var cleanToggle = new CheckBox
        {
            Text = "Автоматически удалять логи старше 14 дней при запуске NOVA",
            Checked = _settings.CleanOldLogs,
            AutoSize = true,
            Location = new Point(24, 54),
            ForeColor = MainTextColor,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 9.5f),
            Cursor = Cursors.Hand
        };
        cleanToggle.CheckedChanged += (_, _) =>
        {
            _settings.CleanOldLogs = cleanToggle.Checked;
            _settings.Save();
        };

        var reduceToggle = new CheckBox
        {
            Text = "Убрать градиентный фон на главном экране NOVA",
            Checked = _settings.ReduceLauncherEffects,
            AutoSize = true,
            Location = new Point(24, 85),
            ForeColor = MainTextColor,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 9.5f),
            Cursor = Cursors.Hand
        };
        reduceToggle.CheckedChanged += (_, _) =>
        {
            _settings.ReduceLauncherEffects = reduceToggle.Checked;
            _settings.Save();
            _statusLabel.Text = reduceToggle.Checked ? "●  LOW EFFECTS" : "●  READY";
        };

        optionsCard.Controls.Add(cleanToggle);
        optionsCard.Controls.Add(reduceToggle);

        var disclaimer = MakeLabel("Важно: очистка логов и эффекты интерфейса не повышают FPS внутри игры сами по себе. Мы не патчим Roblox, не внедряем DLL и не меняем память процесса.", 8.5f, FontStyle.Regular, MutedTextColor);
        disclaimer.Location = new Point(30, 660);
        disclaimer.Size = new Size(770, 42);

        page.Controls.Add(fpsCard);
        page.Controls.Add(cleanupCard);
        page.Controls.Add(optionsCard);
        page.Controls.Add(disclaimer);
        _pageHost.Controls.Add(page);
        ApplyAppearance();
    }

    private void LaunchRoblox()
    {
        try
        {
            Process.Start(new ProcessStartInfo("roblox://") { UseShellExecute = true });
            _statusLabel.Text = "●  LAUNCH REQUESTED";
        }
        catch
        {
            try
            {
                Process.Start(new ProcessStartInfo("https://www.roblox.com/home") { UseShellExecute = true });
                _statusLabel.Text = "●  OPENED WEBSITE";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не удалось открыть Roblox.\n{ex.Message}", "NOVA Launcher",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                _statusLabel.Text = "●  LAUNCH ERROR";
            }
        }
    }

    private void CleanOldRobloxLogs(bool showResult)
    {
        string logsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Roblox", "logs");

        if (!Directory.Exists(logsPath))
        {
            if (showResult)
                MessageBox.Show("Папка логов Roblox не найдена. Возможно, Roblox ещё не запускался.",
                    "NOVA Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int deleted = 0;
        DateTime limit = DateTime.UtcNow.AddDays(-14);
        try
        {
            foreach (string file in Directory.EnumerateFiles(logsPath, "*", SearchOption.TopDirectoryOnly))
            {
                try
                {
                    if (File.GetLastWriteTimeUtc(file) < limit)
                    {
                        File.Delete(file);
                        deleted++;
                    }
                }
                catch
                {
                    // A locked log is skipped; the cleanup continues.
                }
            }

            if (showResult)
                MessageBox.Show($"Готово. Удалено старых файлов логов: {deleted}.", "NOVA Launcher",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            if (showResult)
                MessageBox.Show($"Не удалось завершить очистку.\n{ex.Message}", "NOVA Launcher",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ApplyAppearance()
    {
        string family = FontFamilyExists(_settings.FontFamily) ? _settings.FontFamily : "Segoe UI";
        ApplyFontToTree(this, family);

        Cursor cursor = _settings.CursorStyle switch
        {
            "Рука" => Cursors.Hand,
            "Прицел" => Cursors.Cross,
            _ => Cursors.Arrow
        };
        ApplyCursorToTree(this, cursor);
    }

    private static bool FontFamilyExists(string family)
    {
        try
        {
            using var font = new Font(family, 10);
            return string.Equals(font.Name, family, StringComparison.OrdinalIgnoreCase);
        }
        catch { return false; }
    }

    private static void ApplyFontToTree(Control root, string family)
    {
        foreach (Control child in root.Controls)
        {
            try
            {
                child.Font = new Font(family, child.Font.Size, child.Font.Style, GraphicsUnit.Point);
            }
            catch { }
            ApplyFontToTree(child, family);
        }
    }

    private static void ApplyCursorToTree(Control root, Cursor cursor)
    {
        root.Cursor = cursor;
        foreach (Control child in root.Controls)
            ApplyCursorToTree(child, cursor);
    }

    private static Panel NewScrollablePage() => new()
    {
        Dock = DockStyle.Fill,
        BackColor = BackgroundColor,
        AutoScroll = true,
        Padding = new Padding(0),
    };

    private static Panel MakePageTitle(string title, string subtitle)
    {
        var panel = new Panel { Location = new Point(28, 22), Size = new Size(790, 64), BackColor = Color.Transparent };
        var heading = MakeLabel(title, 21, FontStyle.Bold, MainTextColor);
        heading.Location = new Point(0, 0);
        heading.AutoSize = true;
        var sub = MakeLabel(subtitle, 8.8f, FontStyle.Regular, MutedTextColor);
        sub.Location = new Point(2, 39);
        sub.AutoSize = true;
        panel.Controls.Add(heading);
        panel.Controls.Add(sub);
        return panel;
    }

    private static Panel BuildInfoCard(string tag, string title, string description, string buttonText, Action action)
    {
        var card = MakeCard(0, 0, 250, 142);
        card.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        card.Controls.Add(MakeLabel(tag, 7.5f, FontStyle.Bold, MutedTextColor, new Point(17, 14)));
        card.Controls.Add(MakeLabel(title, 12, FontStyle.Bold, MainTextColor, new Point(17, 40)));
        var desc = MakeLabel(description, 8.2f, FontStyle.Regular, MutedTextColor);
        desc.Location = new Point(17, 67);
        desc.Size = new Size(215, 34);
        card.Controls.Add(desc);
        var button = MakeTextButton(buttonText + "  →", 9, 17);
        button.Location = new Point(13, 105);
        button.Click += (_, _) => action();
        card.Controls.Add(button);
        return card;
    }

    private static Panel MakeCard(int x, int y, int width, int height) => new()
    {
        Location = new Point(x, y),
        Size = new Size(width, height),
        BackColor = SurfaceColor,
        Padding = new Padding(0)
    };

    private static Label MakeLabel(string text, float size, FontStyle style, Color color, Point? location = null)
    {
        var label = new Label
        {
            Text = text,
            AutoSize = true,
            ForeColor = color,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", size, style),
            UseMnemonic = false
        };
        if (location.HasValue) label.Location = location.Value;
        return label;
    }

    private static ComboBox MakeCombo(string[] values)
    {
        var combo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            BackColor = SurfaceLightColor,
            ForeColor = MainTextColor,
            Font = new Font("Segoe UI", 9.5f),
            IntegralHeight = false,
            Height = 34,
            Cursor = Cursors.Hand
        };
        combo.Items.AddRange(values);
        return combo;
    }

    private static Button MakeAccentButton(string text, int width, int height)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(width, height),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(244, 243, 255),
            ForeColor = Color.FromArgb(55, 48, 105),
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.White;
        return button;
    }

    private static Button MakeSecondaryButton(string text, int width, int height)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(width, height),
            FlatStyle = FlatStyle.Flat,
            BackColor = SurfaceLightColor,
            ForeColor = MainTextColor,
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        button.FlatAppearance.BorderColor = Color.FromArgb(57, 68, 91);
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(42, 51, 72);
        return button;
    }

    private static Button MakeTextButton(string text, float fontSize, int width)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(width + 34, 28),
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(176, 160, 255),
            Font = new Font("Segoe UI", fontSize, FontStyle.Bold),
            Cursor = Cursors.Hand,
            Padding = new Padding(3, 0, 0, 0)
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = SurfaceLightColor;
        return button;
    }

    private static Panel MakeLine(int x, int y, int width) => new()
    {
        Location = new Point(x, y),
        Size = new Size(width, 1),
        BackColor = Color.FromArgb(43, 51, 70)
    };

    private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        int diameter = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}

internal sealed class GradientPanel : Panel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 18;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ColorA { get; set; } = Color.FromArgb(54, 46, 112);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ColorB { get; set; } = Color.FromArgb(34, 75, 135);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ReducedEffects { get; set; }

    public GradientPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = RoundedRect(new Rectangle(0, 0, Width - 1, Height - 1), Radius);
        if (ReducedEffects)
        {
            using var solid = new SolidBrush(Color.FromArgb(39, 48, 77));
            e.Graphics.FillPath(solid, path);
        }
        else
        {
            using var brush = new LinearGradientBrush(ClientRectangle, ColorA, ColorB, 25f);
            e.Graphics.FillPath(brush, path);
        }
    }

    private static GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        int diameter = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
```
16.7. Полный код нового BetaGateForm.cs
Следующий блок — точный полный файл `BetaGateForm.cs`. Не сокращать и не заменять внешними ассетами при дальнейшем редактировании.
```csharp
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

/// <summary>
/// Original NOVA beta access screen. All visuals are drawn by this project;
/// no external launcher assets or third-party UI source is used.
/// </summary>
internal sealed class BetaGateForm : Form
{
    // This is a local beta gate, not server-side authentication.
    // A real production access system must validate keys on a server.
    private const string BetaKeySha256 = "639181FD63CBAD6E274ECD205B79F5C3E7C11971CAC617EE8BDDCAC6E79B20E7";

    private readonly TextBox _keyBox = new();
    private readonly Label _feedback = new();
    private GateButton _continueButton = null!;
    private Button _revealButton = null!;

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern nint SendMessage(nint hWnd, int msg, nint wParam, nint lParam);

    public BetaGateForm()
    {
        Text = "NOVA / Beta Access";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1000, 640);
        MinimumSize = new Size(960, 600);
        BackColor = Color.FromArgb(8, 11, 19);
        ForeColor = Color.FromArgb(241, 244, 255);
        Font = new Font("Segoe UI", 9.5f);
        KeyPreview = true;
        DoubleBuffered = true;

        var canvas = new GateCanvas { Dock = DockStyle.Fill };
        canvas.MouseDown += DragWindow;
        Controls.Add(canvas);

        var header = BuildHeader();
        var main = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(46, 22, 46, 30),
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty
        };
        main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
        main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        canvas.Controls.Add(main);
        canvas.Controls.Add(header);

        main.Controls.Add(BuildWelcomePanel(), 0, 0);
        main.Controls.Add(BuildAccessCardHost(), 1, 0);

        AcceptButton = _continueButton;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private Panel BuildHeader()
    {
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 72,
            BackColor = Color.Transparent
        };
        header.MouseDown += DragWindow;

        var mark = new NovaMark { Location = new Point(42, 18), Size = new Size(36, 36) };
        var wordmark = MakeLabel("NOVA", 13, FontStyle.Bold, Color.FromArgb(245, 247, 255));
        wordmark.Location = new Point(89, 15);
        wordmark.AutoSize = true;

        var subtitle = MakeLabel("ROBLOX TOOLKIT", 7.5f, FontStyle.Bold, Color.FromArgb(129, 144, 171));
        subtitle.Location = new Point(90, 38);
        subtitle.AutoSize = true;

        var environment = MakeLabel("●  PRIVATE BETA", 8, FontStyle.Bold, Color.FromArgb(91, 220, 170));
        environment.AutoSize = true;
        environment.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        environment.Location = new Point(Width - 196, 27);
        header.Resize += (_, _) => environment.Location = new Point(header.Width - 200, 27);

        var close = new Button
        {
            Text = "×",
            Size = new Size(38, 34),
            Location = new Point(header.Width - 54, 18),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(159, 171, 194),
            Font = new Font("Segoe UI", 17),
            Cursor = Cursors.Hand,
            TabStop = false
        };
        close.FlatAppearance.BorderSize = 0;
        close.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 34, 52);
        close.Click += (_, _) => Close();

        header.Controls.Add(mark);
        header.Controls.Add(wordmark);
        header.Controls.Add(subtitle);
        header.Controls.Add(environment);
        header.Controls.Add(close);
        return header;
    }

    private static Panel BuildWelcomePanel()
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

        var eyebrow = MakeLabel("A NEW WAY TO START", 8.5f, FontStyle.Bold, Color.FromArgb(184, 169, 255));
        eyebrow.Location = new Point(4, 68);
        eyebrow.AutoSize = true;

        var title = MakeLabel("Твоё игровое\nпространство.\nТвоя NOVA.", 32, FontStyle.Bold, Color.FromArgb(246, 247, 255));
        title.Location = new Point(0, 108);
        title.Size = new Size(420, 150);

        var description = MakeLabel(
            "Мы создаём собственный инструмент для Roblox —\nс отдельным интерфейсом, настройками и логикой.\nБез чужих оболочек и непонятных модификаций.",
            9.5f,
            FontStyle.Regular,
            Color.FromArgb(151, 165, 190));
        description.Location = new Point(3, 278);
        description.Size = new Size(410, 70);

        var chipOne = MakeChip("✦   ORIGINAL NOVA UI", 2, 382, 158);
        var chipTwo = MakeChip("⚡   QUICK ACCESS", 170, 382, 146);
        var chipThree = MakeChip("◈   SAFE TOOLING", 2, 428, 146);

        var projectLine = MakeLabel("BUILT FROM ZERO  /  NOVA PROJECT", 7.5f, FontStyle.Bold, Color.FromArgb(91, 108, 139));
        projectLine.Location = new Point(4, 510);
        projectLine.AutoSize = true;

        panel.Controls.Add(eyebrow);
        panel.Controls.Add(title);
        panel.Controls.Add(description);
        panel.Controls.Add(chipOne);
        panel.Controls.Add(chipTwo);
        panel.Controls.Add(chipThree);
        panel.Controls.Add(projectLine);
        return panel;
    }

    private Panel BuildAccessCardHost()
    {
        var host = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        var card = new GateCard
        {
            Size = new Size(414, 452),
            Anchor = AnchorStyles.None,
            Location = new Point(0, 0)
        };
        host.Controls.Add(card);

        void CenterCard()
        {
            card.Location = new Point(
                Math.Max(0, (host.ClientSize.Width - card.Width) / 2),
                Math.Max(0, (host.ClientSize.Height - card.Height) / 2));
        }
        host.Resize += (_, _) => CenterCard();
        Shown += (_, _) => CenterCard();

        var badge = MakeLabel("✦   BETA ACCESS", 8.5f, FontStyle.Bold, Color.FromArgb(193, 180, 255));
        badge.Location = new Point(34, 32);
        badge.AutoSize = true;

        var heading = MakeLabel("Добро пожаловать", 22, FontStyle.Bold, Color.FromArgb(244, 246, 255));
        heading.Location = new Point(32, 79);
        heading.AutoSize = true;

        var explanation = MakeLabel("Введи beta-ключ, чтобы продолжить.\nДоступ открыт участникам тестирования.", 9, FontStyle.Regular, Color.FromArgb(145, 159, 184));
        explanation.Location = new Point(35, 122);
        explanation.Size = new Size(340, 42);

        var keyCaption = MakeLabel("ACCESS KEY", 8, FontStyle.Bold, Color.FromArgb(174, 188, 213));
        keyCaption.Location = new Point(35, 190);
        keyCaption.AutoSize = true;

        var input = new GateCard
        {
            Location = new Point(32, 216),
            Size = new Size(350, 58),
            Radius = 12,
            FillColor = Color.FromArgb(11, 17, 29),
            BorderColor = Color.FromArgb(48, 62, 89)
        };

        _keyBox.BorderStyle = BorderStyle.None;
        _keyBox.BackColor = Color.FromArgb(11, 17, 29);
        _keyBox.ForeColor = Color.FromArgb(244, 246, 255);
        _keyBox.Font = new Font("Segoe UI", 12, FontStyle.Regular);
        _keyBox.UseSystemPasswordChar = true;
        _keyBox.Location = new Point(16, 18);
        _keyBox.Width = 244;
        _keyBox.TabIndex = 0;
        _keyBox.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ValidateKey();
            }
        };

        _revealButton = new Button
        {
            Text = "SHOW",
            Size = new Size(66, 30),
            Location = new Point(270, 13),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(11, 17, 29),
            ForeColor = Color.FromArgb(136, 151, 178),
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TabStop = false
        };
        _revealButton.FlatAppearance.BorderSize = 0;
        _revealButton.Click += (_, _) =>
        {
            _keyBox.UseSystemPasswordChar = !_keyBox.UseSystemPasswordChar;
            _revealButton.Text = _keyBox.UseSystemPasswordChar ? "SHOW" : "HIDE";
            _keyBox.Focus();
        };

        input.Controls.Add(_keyBox);
        input.Controls.Add(_revealButton);

        _continueButton = new GateButton("CONTINUE TO NOVA")
        {
            Location = new Point(32, 299),
            Size = new Size(350, 54),
            TabIndex = 1
        };
        _continueButton.Click += (_, _) => ValidateKey();

        _feedback.Text = "Требуется ключ раннего доступа.";
        _feedback.Location = new Point(35, 367);
        _feedback.Size = new Size(342, 25);
        _feedback.AutoSize = false;
        _feedback.Font = new Font("Segoe UI", 8.5f);
        _feedback.ForeColor = Color.FromArgb(145, 159, 184);
        _feedback.BackColor = Color.Transparent;

        var line = new Panel { Location = new Point(34, 407), Size = new Size(346, 1), BackColor = Color.FromArgb(42, 55, 78) };
        var footerLeft = MakeLabel("NOVA LABS", 7.5f, FontStyle.Bold, Color.FromArgb(115, 131, 158));
        footerLeft.Location = new Point(35, 424);
        footerLeft.AutoSize = true;
        var footerRight = MakeLabel("BUILD 0.2.0  /  BETA", 7.5f, FontStyle.Bold, Color.FromArgb(115, 131, 158));
        footerRight.Location = new Point(244, 424);
        footerRight.AutoSize = true;

        card.Controls.Add(badge);
        card.Controls.Add(heading);
        card.Controls.Add(explanation);
        card.Controls.Add(keyCaption);
        card.Controls.Add(input);
        card.Controls.Add(_continueButton);
        card.Controls.Add(_feedback);
        card.Controls.Add(line);
        card.Controls.Add(footerLeft);
        card.Controls.Add(footerRight);
        AcceptButton = _continueButton;

        host.Resize += (_, _) => CenterCard();
        return host;
    }

    private void ValidateKey()
    {
        byte[] entered = SHA256.HashData(Encoding.UTF8.GetBytes(_keyBox.Text));
        byte[] expected = Convert.FromHexString(BetaKeySha256);
        if (CryptographicOperations.FixedTimeEquals(entered, expected))
        {
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        _feedback.Text = "Ключ не подошёл. Проверь ввод и попробуй снова.";
        _feedback.ForeColor = Color.FromArgb(255, 112, 132);
        _keyBox.Clear();
        _keyBox.Focus();
    }

    private void DragWindow(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        ReleaseCapture();
        SendMessage(Handle, 0xA1, (nint)2, nint.Zero);
    }

    private static Label MakeLabel(string text, float size, FontStyle style, Color color)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            ForeColor = color,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", size, style),
            UseMnemonic = false
        };
    }

    private static Label MakeChip(string text, int x, int y, int width)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, 31),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(190, 201, 224),
            BackColor = Color.FromArgb(24, 32, 51),
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold)
        };
    }
}

internal sealed class GateCanvas : Panel
{
    public GateCanvas() { DoubleBuffered = true; ResizeRedraw = true; }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var background = new LinearGradientBrush(ClientRectangle,
            Color.FromArgb(8, 12, 22), Color.FromArgb(13, 16, 31), 25f))
            g.FillRectangle(background, ClientRectangle);

        using (var glow = new SolidBrush(Color.FromArgb(30, 116, 87, 220)))
            g.FillEllipse(glow, Width - 520, -260, 650, 650);
        using (var glow = new SolidBrush(Color.FromArgb(18, 54, 115, 220)))
            g.FillEllipse(glow, -320, Height - 270, 600, 600);

        using var dot = new SolidBrush(Color.FromArgb(24, 152, 167, 202));
        for (int x = 20; x < Width; x += 38)
            for (int y = 88; y < Height; y += 38)
                g.FillEllipse(dot, x, y, 1.5f, 1.5f);

        using var border = new Pen(Color.FromArgb(44, 104, 119, 152), 1);
        g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
    }
}

internal sealed class GateCard : Panel
{
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 18;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color FillColor { get; set; } = Color.FromArgb(18, 25, 41);

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color BorderColor { get; set; } = Color.FromArgb(45, 59, 83);

    public GateCard() { DoubleBuffered = true; ResizeRedraw = true; }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = MakePath();
        using var brush = new SolidBrush(FillColor);
        e.Graphics.FillPath(brush, path);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = MakePath();
        using var pen = new Pen(BorderColor, 1);
        e.Graphics.DrawPath(pen, path);
    }

    private GraphicsPath MakePath()
    {
        var bounds = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
        int d = Math.Min(Radius * 2, Math.Min(bounds.Width, bounds.Height));
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

internal sealed class NovaMark : Panel
{
    public NovaMark() { DoubleBuffered = true; ResizeRedraw = true; }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = new GraphicsPath();
        int d = Math.Min(20, Math.Min(Width, Height));
        path.AddArc(0, 0, d, d, 180, 90);
        path.AddArc(Width - d, 0, d, d, 270, 90);
        path.AddArc(Width - d, Height - d, d, d, 0, 90);
        path.AddArc(0, Height - d, d, d, 90, 90);
        path.CloseFigure();
        using var brush = new LinearGradientBrush(ClientRectangle,
            Color.FromArgb(156, 124, 255), Color.FromArgb(83, 133, 255), 35f);
        e.Graphics.FillPath(brush, path);
        using var pen = new Pen(Color.FromArgb(220, 241, 239, 255), 2.5f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };
        float left = Width * 0.28f;
        float right = Width * 0.72f;
        e.Graphics.DrawLine(pen, left, Height * 0.72f, left, Height * 0.28f);
        e.Graphics.DrawLine(pen, left, Height * 0.28f, right, Height * 0.72f);
        e.Graphics.DrawLine(pen, right, Height * 0.72f, right, Height * 0.28f);
    }
}

internal sealed class GateButton : Button
{
    private bool _hovered;

    public GateButton(string text)
    {
        Text = text;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Color.Transparent;
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        Cursor = Cursors.Hand;
        UseVisualStyleBackColor = false;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        MouseEnter += (_, _) => { _hovered = true; Invalidate(); };
        MouseLeave += (_, _) => { _hovered = false; Invalidate(); };
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = new GraphicsPath();
        int d = Math.Min(24, Math.Min(bounds.Width, bounds.Height));
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        Color first = _hovered ? Color.FromArgb(177, 148, 255) : Color.FromArgb(151, 120, 255);
        Color second = _hovered ? Color.FromArgb(111, 156, 255) : Color.FromArgb(86, 132, 246);
        using var brush = new LinearGradientBrush(bounds, first, second, 0f);
        e.Graphics.FillPath(brush, path);
        TextRenderer.DrawText(e.Graphics, Text, Font, bounds, ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}
```
16.8. Полный README текущей версии
```markdown
# NOVA Launcher

NOVA Launcher — самостоятельный Windows-проект на C# / .NET 10 WinForms. Интерфейс, логика и графические компоненты принадлежат этому проекту; сторонние файлы, ресурсы и исходный код Voidstrap не используются.

## Beta access

При каждом запуске сначала появляется собственный экран входа NOVA. Для открытия лаунчера введите beta-ключ:

```text
BETA
```
Экран входа скрывает вводимый ключ, позволяет временно показать его и выводит понятное сообщение при неверном значении. Проверка выполняется локально внутри приложения. Это лёгкий beta-gate, а не защищённая серверная авторизация: не используйте его как систему лицензирования или защиты секретных данных.
Текущие функции
запуск Roblox через штатный `roblox://` URI;
выбор шрифта и курсора только для окна NOVA;
сохранение настроек пользователя в `%AppData%\NovaRobloxLauncher\settings.json`;
памятка по выбору лимита FPS в меню Roblox;
очистка только файлов логов Roblox старше 14 дней;
собственный визуальный экран beta-доступа и собственные WinForms-компоненты.
NOVA не внедряет DLL, не меняет память процесса, не патчит клиент Roblox и не обходит защиту. Пункт FPS — только ориентир для штатного меню игры, не FPS unlocker.
Сборка
На Windows с .NET 10 SDK запустите:
```bat
BuildNOVA.bat
```
Или используйте GitHub Actions: Actions → Build NOVA Launcher (Windows). Артефакт сборки — `NOVA-Launcher-win-x64`.
```

## 16.9. Текущий csproj

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <EnableWindowsTargeting>true</EnableWindowsTargeting>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <AssemblyName>NOVA Launcher</AssemblyName>
    <RootNamespace>NovaRobloxLauncher</RootNamespace>
  </PropertyGroup>
</Project>
```
16.10. Что осталось сделать / не утверждать
Не утверждать, что всё главное окно уже полностью передизайнено: эта итерация реализовала собственный экран входа, а прежний `MainForm` после успешного входа пока остаётся прежней версией NOVA. Следующее крупное улучшение — самостоятельный редизайн главной панели/механик NOVA по отдельному плану, не копируя Voidstrap.
Не утверждать, что приложение уже запускалось на ПК пользователя. Из этой среды подтверждён только Windows build/artifact, PE формат и SHA-256.
Не называть BETA локальный ключ полноценной защитой. Он известен пользователю и вшит в бинарник.
Сохранять safe scope: никаких DLL injection, client patching, Roblox memory writes, anti-cheat bypass или обещаний arbitrary Fast Flags / FPS unlocking.
Для следующего релиза, меняющего `.cs`/`.csproj`, обновить GitHub через connector и дождаться успешного Windows run; скачать новый artifact, проверить EXE, обновить `publish/NOVA Launcher.exe`, полный ZIP и этот handoff prompt.
16.11. Комментарий пользователю и паролю
При запуске введи ровно `BETA` (заглавными буквами). Закрой окно, если не хочешь входить. Если пароль введён неверно, появится ошибка, поле очистится. Главная панель откроется только после правильного ключа.
16.12. ФИНАЛЬНЫЙ ПАКЕТ ПОСЛЕ ДОБАВЛЕНИЯ BETA GATE
Полный локальный пакет создан и проверен: `/mnt/data/NOVA-Launcher-Complete.zip`. Внутри 10 файлов под каталогом `NOVA-Launcher/`: `Program.cs`, `BetaGateForm.cs`, `.csproj`, `BuildNOVA.bat`, `CreateGitHubRepo.bat`, `README.md`, `.gitignore`, `.github/workflows/build-windows.yml`, `NOVA_CONTEXT_PROMPT.md`, `publish/NOVA Launcher.exe`. Архив включает полный handoff prompt с историей проекта и полным текущим кодом `Program.cs` + `BetaGateForm.cs`.
Контрольные суммы текущего набора:
ZIP размером 46,107,425 bytes, SHA-256: `6c8c60171d06a7a27f5871ad86f6f7ff0a352147af0a91147a07f505c36b8cc6`.
EXE размером 51672490 bytes, SHA-256: `cb3edc67d5cf8528cdbc14b0f205ae7d31f1a8e625ad4dea094723a6aff354a1`.
Handoff context: 189139 bytes после включения всей истории и нового раздела 16.
Проверки: `ZipFile.testzip()` вернул `None`; все 10 ожидаемых элементов присутствуют; `BetaGateForm.cs` включён; EXE внутри ZIP совпадает с `/mnt/data/NOVA-Launcher.exe` по SHA-256. EXE имеет сигнатуру `MZ` и ранее был идентифицирован как PE32+ Windows GUI x86-64.
Последний source build остаётся GitHub Actions run #15 (`47340607208`) — success. Последнее обновление контекста в GitHub: commit `8d06f46b15b1adb5882cd7f2a057f6226e99be76` (`Record NOVA original beta gate and full current sources`).
17. ПЕРЕДАЧА КОНТЕКСТА И ПРОВЕРКА СОСТОЯНИЯ — 2026-12-04

Что произошло в текущем чате
Пользователь загрузил полный handoff-файл «Вставленный текст(2).txt» (3046 строк, 189683 bytes). Файл прочитан полностью, включая конец с beta-gate, полными исходниками и ZIP/EXE status. Отдельной новой функции или изменения кода в этом сообщении не запрошено. Проект не пересоздавался, C#-код не менялся.

Независимая проверка GitHub
Репозиторий abu600x-create/NOVA-Launcher найден через GitHub connector:
- Repository ID: 1483477140
- Visibility: public
- Default branch: main
- У подключённого аккаунта есть права admin/maintain/push.
- Репозиторий: https://github.com/abu600x-create/NOVA-Launcher

Текущие blob SHA файлов, прочитанных непосредственно из main:
- Program.cs: 50a1dc358ebc15efb662ae0eed032da8cb5d7746
- BetaGateForm.cs: 47f5bda80ef4d5b43e1372377533a824cd3fdb60
- NovaRobloxLauncher.csproj: b16854320e183c4f10194d5ab69cfee18024fafd
- BuildNOVA.bat: bf0b067cdb41bb399ab0527bc154868e837ef9c5
- CreateGitHubRepo.bat: ac0efcee848ce863a25557acfa4b57f78e11265a
- README.md: d651c102e57153d0f3ef884c1a69587241ee590d
- .gitignore: 030bbe3d6098f6ded123916955bc4cc17d309818
- .github/workflows/build-windows.yml: d5e26c45e67bd6f668df98936fcbf8fdc2a0580a

Blob SHA Program.cs, BetaGateForm.cs и README.md совпадают со значениями, указанными в предыдущем разделе 16.5 handoff-файла. Это подтверждает, что зафиксированные beta-gate исходники соответствуют текущему GitHub main.

Последняя подтверждённая Windows-сборка
- GitHub Actions run #15: 47340607208
- Head commit: dc092ad7442c03921ded3ff8f78f2adc3b557c1f
- Conclusion: success
- URL: https://github.com/abu600x-create/NOVA-Launcher/actions/runs/47340607208
- Artifact ID: 15843347884
- Artifact: NOVA-Launcher-win-x64
- Размер artifact ZIP: 51672638 bytes
- SHA-256 digest artifact ZIP: cd73bde1fd4ae794ab0cf67203390f7a57999d731718bbeff4a7b0c202021456
- EXE из artifact, согласно проверке предыдущего этапа: NOVA Launcher.exe, 51672490 bytes, SHA-256 cb3edc67d5cf8528cdbc14b0f205ae7d31f1a8e625ad4dea094723a6aff354a1, PE32+ Windows GUI x86-64.
- Artifact на момент текущей проверки не expired.
- Это подтверждает Windows build и существование artifact, но не полноценный интерактивный runtime-тест на Windows ПК пользователя.

Текущие решения и ограничения
- Последняя функциональная версия остаётся прототипом с собственным экраном beta-входа. Введённый локально ключ: BETA (case-sensitive).
- Beta gate — только локальный gate, не полноценная серверная авторизация/система лицензирования.
- После успешного входа открывается прежняя главная панель; её полноценный самостоятельный редизайн остаётся следующей большой задачей.
- NOVA должна иметь собственные UI, графику и механику; не копировать код, ресурсы, изображения или оболочку Voidstrap.
- Не внедрять DLL, не патчить Roblox, не изменять память процесса, не обходить античит. FPS пункт — только памятка для штатной настройки Roblox.
- Очистка остаётся ограниченной старыми Roblox log-файлами старше 14 дней.
- Отдельный ручной dotnet restore не добавлять. Сборку запускать через BuildNOVA.bat или GitHub Actions.
- В workflow есть paths-ignore для NOVA_CONTEXT_PROMPT.md; context-only commit не требует новой Windows-сборки.
- GitHub handoff prompt обновлён в этом чате: commit 6762f0b3c934cee51b0dcb016dca689ee5a6606d; новый blob SHA NOVA_CONTEXT_PROMPT.md: 6e573471293b5eead288fe94df648672ccaa500e.
- В текущем чате доступна полная копия handoff-файла, а кодовые исходники доступны в GitHub. Новая кодовая задача в текущем сообщении не ставилась, поэтому source files и EXE не изменялись.
- Перед следующим изменением сначала получить актуальные исходники из main, изучить текущую реализацию, затем менять только необходимое; после изменения дождаться новой успешной Windows Actions сборки и проверить artifact.


---


---


---

# 18. НОВЫЙ ЗАПРОС ПОЛЬЗОВАТЕЛЯ И СОБСТВЕННЫЙ NOVA LAUNCH CENTER 0.2.0

## 18.1. Точный запрос и неизменяемое требование
Пользователь попросил: «так переделываем,делаем свой лоадер,не испьзуем лоадер воидстрап деаем СВОЙ! ТАКК ДАВАЙ УЛУЧШИ ИНТЕРФЕЙС ОТО ВЫХОДИТ ВСЕК ИЗ РАМОК ВСЕ ПРОТЕСТИ И ДАЙ ЗИП ВМЕСТЕ С EXE».
Затем уточнил: «ПРОДОЛЖИ,И НЕ НАДО КОПИРОВАТЬ ВОИДСТРАП Я ХОЧУ СОЗДАТЬ СВОЙ ПРОДОЛЖИ».
Это уточнение имеет приоритет над прежней фразой о похожем наборе функций: нельзя копировать loader, интерфейс, код, визуальные ресурсы, разметку или механику Voidstrap. NOVA создаётся как самостоятельный проект со своей айдентикой, своей компоновкой и собственной реализацией.

## 18.2. Версия 0.2.0 — состав изменений в локальной рабочей папке
Рабочая папка: `/mnt/data/nova_work/`.
Вместо прежнего монолитного MainForm переработанный интерфейс разложен по partial-классам:
- `MainForm.cs`: shell приложения, собственная верхняя панель NOVA, навигация и sidebar;
- `MainForm.Home.cs`: оригинальный Launch Center, карточка запуска Roblox, обнаружение клиента и быстрые переходы;
- `MainForm.Settings.cs`: настройки внешнего вида, производительности, About, адаптивная сетка страниц;
- `MainForm.Services.cs`: обнаружение установленного Roblox, штатная передача запуска `roblox://`, проверка процесса, открытие сайта, обслуживание логов и применение настроек;
- `MainForm.Components.cs`: собственные карточки, градиентные панели и рисуемые NOVA-компоненты;
- `BetaGateForm.*`: самостоятельный локальный beta gate со своими WinForms-компонентами.

Изменения компоновки: TableLayoutPanel, процентные размеры, Dock/Fill и прокручиваемые страницы вместо множества абсолютных координат. В окне запуска отображается наличие `RobloxPlayerBeta.exe`, сведения о версии и статусы запроса/процесса. Запуск передаётся стандартному системному URI `roblox://`; NOVA не заявляет, что может считывать внутренний прогресс загрузки Roblox. Если Roblox уже работает, лаунчер не отправляет повторный запрос запуска.

Исправлена ошибка жизненного цикла UI: поля `_launchButton`, `_installStatus`, `_installDetails`, `_launchFeedback` используются на домашней странице и отсоединяются от старой страницы перед её Dispose; это предотвращает попытку повторного использования уже уничтоженных WinForms-контролов при навигации. UI-тест дополнительно возвращается на Home после обхода Appearance, Performance и About.

Очистка логов ограничена файлами `*.log` в `%LocalAppData%\Roblox\logs`, срок изменения которых старше 14 дней. Другие файлы не удаляются.

## 18.3. Автоматические UI layout tests
`UiLayoutSelfTest.cs` запускает smoke-test beta gate и всех вкладок на нескольких размерах окна. Главное окно проверяется на 960×650, 1024×700, 1280×800, 1600×900 и 1920×1080; beta gate — на 960×600, 1000×640 и 1180×760. Проверяется повторная навигация на Home после остальных вкладок.
Workflow выполняет layout self-test до `dotnet publish`; при провале сборка останавливается и печатает отчёт `NOVA-UI-Layout-Test.txt`.
Важно: это автоматическая проверка размеров/границ Windows Forms controls, а не визуальное screenshot-тестирование на разных DPI и не ручной запуск Roblox.

## 18.4. Состояние перед загрузкой кода 0.2.0
- Кодовая версия: 0.2.0, подготовлена локально в `/mnt/data/nova_work/`.
- В текущем runtime .NET SDK отсутствует; локально собрать WinForms EXE здесь нельзя.
- GitHub `main` на момент подготовки: `6762f0b3c934cee51b0dcb016dca689ee5a6606d`.
- Предыдущая сборка версии 0.1.0 / beta gate: Actions run #15 `47340607208`, conclusion `success`, artifact `15843347884`. Это старый артефакт, не выдавать его за 0.2.0.
- Следующий шаг — загрузить исходники 0.2.0, дождаться Windows Actions, проверить layout test и publish; затем скачать, распаковать и проверить PE32+ Windows x64 artifact.
- Только после успешного build создать полный ZIP с исходниками, workflow, BAT, README, `.gitignore`, актуальным context prompt и новым EXE.

## 18.5. Полный текущий source snapshot 0.2.0
Ниже — полное содержимое всех файлов проекта на текущем локальном состоянии. При будущих изменениях обновлять эти блоки, а не оставлять устаревшие снимки единственным источником.


### FILE: `Program.cs`

```csharp
using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal static class Program
{
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        if (args.Any(argument => string.Equals(argument, "--layout-self-test", StringComparison.OrdinalIgnoreCase)))
        {
            Environment.ExitCode = UiLayoutSelfTest.Run();
            return;
        }

        using var betaGate = new BetaGateForm();
        if (betaGate.ShowDialog() != DialogResult.OK)
            return;

        Application.Run(new MainForm(AppSettings.Load()));
    }
}

internal sealed class AppSettings
{
    public string FontFamily { get; set; } = "Segoe UI";
    public string CursorStyle { get; set; } = "Стандартный";
    public int FpsHint { get; set; } = 144;
    public bool ReduceLauncherEffects { get; set; }
    public bool CleanOldLogs { get; set; }

    private static string SettingsDirectory => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "NovaRobloxLauncher");

    private static string SettingsPath => Path.Combine(SettingsDirectory, "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (!File.Exists(SettingsPath))
                return new AppSettings();

            return JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(SettingsPath))
                   ?? new AppSettings();
        }
        catch
        {
            return new AppSettings();
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(SettingsDirectory);
            File.WriteAllText(SettingsPath, JsonSerializer.Serialize(this,
                new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось сохранить настройки.\n{ex.Message}",
                "NOVA Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
```


### FILE: `BetaGateForm.cs`

```csharp
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

/// <summary>
/// Original NOVA beta access screen. All visuals are drawn by this project;
/// no external launcher assets or third-party UI source is used.
/// </summary>
internal sealed partial class BetaGateForm : Form
{
    // This is a local beta gate, not server-side authentication.
    // A real production access system must validate keys on a server.
    private const string BetaKeySha256 = "639181FD63CBAD6E274ECD205B79F5C3E7C11971CAC617EE8BDDCAC6E79B20E7";

    private readonly TextBox _keyBox = new();
    private readonly Label _feedback = new();
    private GateButton _continueButton = null!;
    private Button _revealButton = null!;

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll")]
    private static extern nint SendMessage(nint hWnd, int msg, nint wParam, nint lParam);

    public BetaGateForm()
    {
        Text = "NOVA / Beta Access";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(1000, 640);
        MinimumSize = new Size(960, 600);
        BackColor = Color.FromArgb(8, 11, 19);
        ForeColor = Color.FromArgb(241, 244, 255);
        Font = new Font("Segoe UI", 9.5f);
        KeyPreview = true;
        DoubleBuffered = true;

        var canvas = new GateCanvas { Dock = DockStyle.Fill };
        canvas.MouseDown += DragWindow;
        Controls.Add(canvas);

        var header = BuildHeader();
        var main = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            Padding = new Padding(46, 22, 46, 30),
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty
        };
        main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
        main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
        main.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        canvas.Controls.Add(main);
        canvas.Controls.Add(header);

        main.Controls.Add(BuildWelcomePanel(), 0, 0);
        main.Controls.Add(BuildAccessCardHost(), 1, 0);

        AcceptButton = _continueButton;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private Panel BuildHeader()
    {
        var header = new Panel
        {
            Dock = DockStyle.Top,
            Height = 72,
            BackColor = Color.Transparent
        };
        header.MouseDown += DragWindow;

        var mark = new NovaMark { Location = new Point(42, 18), Size = new Size(36, 36) };
        var wordmark = MakeLabel("NOVA", 13, FontStyle.Bold, Color.FromArgb(245, 247, 255));
        wordmark.Location = new Point(89, 15);
        wordmark.AutoSize = true;

        var subtitle = MakeLabel("ROBLOX TOOLKIT", 7.5f, FontStyle.Bold, Color.FromArgb(129, 144, 171));
        subtitle.Location = new Point(90, 38);
        subtitle.AutoSize = true;

        var environment = MakeLabel("●  PRIVATE BETA", 8, FontStyle.Bold, Color.FromArgb(91, 220, 170));
        environment.AutoSize = true;
        environment.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        environment.Location = new Point(Width - 196, 27);
        header.Resize += (_, _) => environment.Location = new Point(header.Width - 200, 27);

        var close = new Button
        {
            Text = "×",
            Size = new Size(38, 34),
            Location = new Point(header.Width - 54, 18),
            Anchor = AnchorStyles.Top | AnchorStyles.Right,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(159, 171, 194),
            Font = new Font("Segoe UI", 17),
            Cursor = Cursors.Hand,
            TabStop = false
        };
        close.FlatAppearance.BorderSize = 0;
        close.FlatAppearance.MouseOverBackColor = Color.FromArgb(68, 34, 52);
        close.Click += (_, _) => Close();

        header.Controls.Add(mark);
        header.Controls.Add(wordmark);
        header.Controls.Add(subtitle);
        header.Controls.Add(environment);
        header.Controls.Add(close);
        return header;
    }

    private static Panel BuildWelcomePanel()
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };

        var eyebrow = MakeLabel("A NEW WAY TO START", 8.5f, FontStyle.Bold, Color.FromArgb(184, 169, 255));
        eyebrow.Location = new Point(4, 42);
        eyebrow.AutoSize = true;

        var title = MakeLabel("Твоё игровое\nпространство.\nТвоя NOVA.", 32, FontStyle.Bold, Color.FromArgb(246, 247, 255));
        title.Location = new Point(0, 82);
        title.Size = new Size(420, 142);

        var description = MakeLabel(
            "Мы создаём собственный инструмент для Roblox —\nс отдельным интерфейсом, настройками и логикой.\nБез чужих оболочек и непонятных модификаций.",
            9.5f,
            FontStyle.Regular,
            Color.FromArgb(151, 165, 190));
        description.Location = new Point(3, 232);
        description.Size = new Size(410, 76);

        var chipOne = MakeChip("✦   ORIGINAL NOVA UI", 2, 326, 158);
        var chipTwo = MakeChip("⚡   QUICK ACCESS", 170, 326, 146);
        var chipThree = MakeChip("◈   SAFE TOOLING", 2, 366, 146);

        var projectLine = MakeLabel("BUILT FROM ZERO  /  NOVA PROJECT", 7.5f, FontStyle.Bold, Color.FromArgb(91, 108, 139));
        projectLine.AutoSize = true;
        projectLine.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        projectLine.Location = new Point(4, Math.Max(0, panel.ClientSize.Height - 24));
        panel.Resize += (_, _) => projectLine.Location = new Point(4, Math.Max(0, panel.ClientSize.Height - 24));

        panel.Controls.Add(eyebrow);
        panel.Controls.Add(title);
        panel.Controls.Add(description);
        panel.Controls.Add(chipOne);
        panel.Controls.Add(chipTwo);
        panel.Controls.Add(chipThree);
        panel.Controls.Add(projectLine);
        return panel;
    }

}
```


### FILE: `BetaGateForm.Layout.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal sealed partial class BetaGateForm
{
    private Panel BuildAccessCardHost()
    {
        var host = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        var card = new GateCard
        {
            Size = new Size(414, 452),
            Anchor = AnchorStyles.None,
            Location = new Point(0, 0)
        };
        host.Controls.Add(card);

        void CenterCard()
        {
            // Keep the card inside the available column on compact windows.
            // Its content fits within 382 px, so a 395 px card retains a safe margin.
            card.Width = Math.Min(414, Math.Max(390, host.ClientSize.Width - 16));
            card.Location = new Point(
                Math.Max(0, (host.ClientSize.Width - card.Width) / 2),
                Math.Max(0, (host.ClientSize.Height - card.Height) / 2));
        }
        host.Resize += (_, _) => CenterCard();
        Shown += (_, _) => CenterCard();

        var badge = MakeLabel("✦   BETA ACCESS", 8.5f, FontStyle.Bold, Color.FromArgb(193, 180, 255));
        badge.Location = new Point(34, 32);
        badge.AutoSize = true;

        var heading = MakeLabel("Добро пожаловать", 22, FontStyle.Bold, Color.FromArgb(244, 246, 255));
        heading.Location = new Point(32, 79);
        heading.AutoSize = true;

        var explanation = MakeLabel("Введи beta-ключ, чтобы продолжить.\nДоступ открыт участникам тестирования.", 9, FontStyle.Regular, Color.FromArgb(145, 159, 184));
        explanation.Location = new Point(35, 122);
        explanation.Size = new Size(340, 42);

        var keyCaption = MakeLabel("ACCESS KEY", 8, FontStyle.Bold, Color.FromArgb(174, 188, 213));
        keyCaption.Location = new Point(35, 190);
        keyCaption.AutoSize = true;

        var input = new GateCard
        {
            Location = new Point(32, 216),
            Size = new Size(350, 58),
            Radius = 12,
            FillColor = Color.FromArgb(11, 17, 29),
            BorderColor = Color.FromArgb(48, 62, 89)
        };

        _keyBox.BorderStyle = BorderStyle.None;
        _keyBox.BackColor = Color.FromArgb(11, 17, 29);
        _keyBox.ForeColor = Color.FromArgb(244, 246, 255);
        _keyBox.Font = new Font("Segoe UI", 12, FontStyle.Regular);
        _keyBox.UseSystemPasswordChar = true;
        _keyBox.Location = new Point(16, 18);
        _keyBox.Width = 244;
        _keyBox.TabIndex = 0;
        _keyBox.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                ValidateKey();
            }
        };

        _revealButton = new Button
        {
            Text = "SHOW",
            Size = new Size(66, 30),
            Location = new Point(270, 13),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(11, 17, 29),
            ForeColor = Color.FromArgb(136, 151, 178),
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            TabStop = false
        };
        _revealButton.FlatAppearance.BorderSize = 0;
        _revealButton.Click += (_, _) =>
        {
            _keyBox.UseSystemPasswordChar = !_keyBox.UseSystemPasswordChar;
            _revealButton.Text = _keyBox.UseSystemPasswordChar ? "SHOW" : "HIDE";
            _keyBox.Focus();
        };

        input.Controls.Add(_keyBox);
        input.Controls.Add(_revealButton);

        _continueButton = new GateButton("CONTINUE TO NOVA")
        {
            Location = new Point(32, 299),
            Size = new Size(350, 54),
            TabIndex = 1
        };
        _continueButton.Click += (_, _) => ValidateKey();

        _feedback.Text = "Требуется ключ раннего доступа.";
        _feedback.Location = new Point(35, 367);
        _feedback.Size = new Size(342, 25);
        _feedback.AutoSize = false;
        _feedback.Font = new Font("Segoe UI", 8.5f);
        _feedback.ForeColor = Color.FromArgb(145, 159, 184);
        _feedback.BackColor = Color.Transparent;

        var line = new Panel { Location = new Point(34, 407), Size = new Size(346, 1), BackColor = Color.FromArgb(42, 55, 78) };
        var footerLeft = MakeLabel("NOVA LABS", 7.5f, FontStyle.Bold, Color.FromArgb(115, 131, 158));
        footerLeft.Location = new Point(35, 424);
        footerLeft.AutoSize = true;
        var footerRight = MakeLabel("BUILD 0.2.0  /  BETA", 7.5f, FontStyle.Bold, Color.FromArgb(115, 131, 158));
        footerRight.Location = new Point(244, 424);
        footerRight.AutoSize = true;

        card.Controls.Add(badge);
        card.Controls.Add(heading);
        card.Controls.Add(explanation);
        card.Controls.Add(keyCaption);
        card.Controls.Add(input);
        card.Controls.Add(_continueButton);
        card.Controls.Add(_feedback);
        card.Controls.Add(line);
        card.Controls.Add(footerLeft);
        card.Controls.Add(footerRight);
        AcceptButton = _continueButton;

        return host;
    }

    private void ValidateKey()
    {
        byte[] entered = SHA256.HashData(Encoding.UTF8.GetBytes(_keyBox.Text));
        byte[] expected = Convert.FromHexString(BetaKeySha256);
        if (CryptographicOperations.FixedTimeEquals(entered, expected))
        {
            DialogResult = DialogResult.OK;
            Close();
            return;
        }

        _feedback.Text = "Ключ не подошёл. Проверь ввод и попробуй снова.";
        _feedback.ForeColor = Color.FromArgb(255, 112, 132);
        _keyBox.Clear();
        _keyBox.Focus();
    }

    private void DragWindow(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        ReleaseCapture();
        SendMessage(Handle, 0xA1, (nint)2, nint.Zero);
    }

    private static Label MakeLabel(string text, float size, FontStyle style, Color color)
    {
        return new Label
        {
            Text = text,
            AutoSize = true,
            ForeColor = color,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", size, style),
            UseMnemonic = false
        };
    }

    private static Label MakeChip(string text, int x, int y, int width)
    {
        return new Label
        {
            Text = text,
            Location = new Point(x, y),
            Size = new Size(width, 31),
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.FromArgb(190, 201, 224),
            BackColor = Color.FromArgb(24, 32, 51),
            Font = new Font("Segoe UI", 7.5f, FontStyle.Bold)
        };
    }
}
```


### FILE: `BetaGateComponents.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal sealed class GateCanvas : Panel
{
    public GateCanvas() { DoubleBuffered = true; ResizeRedraw = true; }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using (var background = new LinearGradientBrush(ClientRectangle,
            Color.FromArgb(8, 12, 22), Color.FromArgb(13, 16, 31), 25f))
            g.FillRectangle(background, ClientRectangle);

        using (var glow = new SolidBrush(Color.FromArgb(30, 116, 87, 220)))
            g.FillEllipse(glow, Width - 520, -260, 650, 650);
        using (var glow = new SolidBrush(Color.FromArgb(18, 54, 115, 220)))
            g.FillEllipse(glow, -320, Height - 270, 600, 600);

        using var dot = new SolidBrush(Color.FromArgb(24, 152, 167, 202));
        for (int x = 20; x < Width; x += 38)
            for (int y = 88; y < Height; y += 38)
                g.FillEllipse(dot, x, y, 1.5f, 1.5f);

        using var border = new Pen(Color.FromArgb(44, 104, 119, 152), 1);
        g.DrawRectangle(border, 0, 0, Width - 1, Height - 1);
    }
}

internal sealed class GateCard : Panel
{
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 18;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color FillColor { get; set; } = Color.FromArgb(18, 25, 41);

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color BorderColor { get; set; } = Color.FromArgb(45, 59, 83);

    public GateCard() { DoubleBuffered = true; ResizeRedraw = true; }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = MakePath();
        using var brush = new SolidBrush(FillColor);
        e.Graphics.FillPath(brush, path);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = MakePath();
        using var pen = new Pen(BorderColor, 1);
        e.Graphics.DrawPath(pen, path);
    }

    private GraphicsPath MakePath()
    {
        var bounds = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
        int d = Math.Min(Radius * 2, Math.Min(bounds.Width, bounds.Height));
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}

internal sealed class NovaMark : Panel
{
    public NovaMark() { DoubleBuffered = true; ResizeRedraw = true; }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = new GraphicsPath();
        int d = Math.Min(20, Math.Min(Width, Height));
        path.AddArc(0, 0, d, d, 180, 90);
        path.AddArc(Width - d, 0, d, d, 270, 90);
        path.AddArc(Width - d, Height - d, d, d, 0, 90);
        path.AddArc(0, Height - d, d, d, 90, 90);
        path.CloseFigure();
        using var brush = new LinearGradientBrush(ClientRectangle,
            Color.FromArgb(156, 124, 255), Color.FromArgb(83, 133, 255), 35f);
        e.Graphics.FillPath(brush, path);
        using var pen = new Pen(Color.FromArgb(220, 241, 239, 255), 2.5f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };
        float left = Width * 0.28f;
        float right = Width * 0.72f;
        e.Graphics.DrawLine(pen, left, Height * 0.72f, left, Height * 0.28f);
        e.Graphics.DrawLine(pen, left, Height * 0.28f, right, Height * 0.72f);
        e.Graphics.DrawLine(pen, right, Height * 0.72f, right, Height * 0.28f);
    }
}

internal sealed class GateButton : Button
{
    private bool _hovered;

    public GateButton(string text)
    {
        Text = text;
        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        BackColor = Color.Transparent;
        ForeColor = Color.White;
        Font = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        Cursor = Cursors.Hand;
        UseVisualStyleBackColor = false;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        MouseEnter += (_, _) => { _hovered = true; Invalidate(); };
        MouseLeave += (_, _) => { _hovered = false; Invalidate(); };
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = new GraphicsPath();
        int d = Math.Min(24, Math.Min(bounds.Width, bounds.Height));
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        Color first = _hovered ? Color.FromArgb(177, 148, 255) : Color.FromArgb(151, 120, 255);
        Color second = _hovered ? Color.FromArgb(111, 156, 255) : Color.FromArgb(86, 132, 246);
        using var brush = new LinearGradientBrush(bounds, first, second, 0f);
        e.Graphics.FillPath(brush, path);
        TextRenderer.DrawText(e.Graphics, Text, Font, bounds, ForeColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }
}
```


### FILE: `MainForm.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

/// <summary>
/// Original NOVA launch center. The layout is built from responsive WinForms
/// containers; no Voidstrap code, images, themes, or UI resources are used.
/// </summary>
internal sealed partial class MainForm : Form
{
    private static readonly Color BackgroundColor = Color.FromArgb(9, 12, 21);
    private static readonly Color SidebarColor = Color.FromArgb(12, 17, 29);
    private static readonly Color SurfaceColor = Color.FromArgb(17, 24, 39);
    private static readonly Color SurfaceRaisedColor = Color.FromArgb(23, 31, 49);
    private static readonly Color SurfaceHoverColor = Color.FromArgb(34, 43, 65);
    private static readonly Color AccentColor = Color.FromArgb(143, 111, 255);
    private static readonly Color MainTextColor = Color.FromArgb(242, 245, 255);
    private static readonly Color MutedTextColor = Color.FromArgb(145, 159, 184);
    private static readonly Color BorderColor = Color.FromArgb(42, 54, 78);
    private static readonly Color SuccessColor = Color.FromArgb(103, 221, 175);
    private static readonly Color WarningColor = Color.FromArgb(255, 190, 107);

    private readonly AppSettings _settings;
    private readonly Panel _pageHost = new()
    {
        Dock = DockStyle.Fill,
        BackColor = BackgroundColor,
        Margin = Padding.Empty
    };
    private readonly Button _homeNav;
    private readonly Button _appearanceNav;
    private readonly Button _performanceNav;
    private readonly Button _aboutNav;
    private readonly Label _statusLabel;
    private readonly Label _installStatus = new()
    {
        Dock = DockStyle.Fill,
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleLeft,
        Font = new Font("Segoe UI", 11, FontStyle.Bold),
        ForeColor = MainTextColor,
        BackColor = Color.Transparent
    };
    private readonly Label _installDetails = new()
    {
        Dock = DockStyle.Fill,
        AutoSize = false,
        TextAlign = ContentAlignment.TopLeft,
        Font = new Font("Segoe UI", 8.5f),
        ForeColor = MutedTextColor,
        BackColor = Color.Transparent
    };
    private readonly Label _launchFeedback = new()
    {
        Dock = DockStyle.Fill,
        AutoSize = false,
        TextAlign = ContentAlignment.MiddleLeft,
        Font = new Font("Segoe UI", 8.5f),
        ForeColor = Color.FromArgb(194, 204, 225),
        BackColor = Color.Transparent,
        Text = "NOVA готова. Запуск передаётся штатному приложению Roblox."
    };
    private readonly Button _launchButton;
    private readonly System.Windows.Forms.Timer _launchTimer = new() { Interval = 1000 };
    private DateTime _launchDeadlineUtc;
    private bool _launchPending;

    public MainForm(AppSettings settings)
    {
        _settings = settings;

        Text = "NOVA Launcher";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(960, 650);
        Size = new Size(1280, 820);
        BackColor = BackgroundColor;
        ForeColor = MainTextColor;
        Font = new Font("Segoe UI", 9.5f);
        AutoScaleMode = AutoScaleMode.Dpi;
        DoubleBuffered = true;

        _launchButton = MakeAccentButton("ЗАПУСТИТЬ ROBLOX", 210, 46);
        _launchButton.Click += (_, _) => LaunchRoblox();

        var shell = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = BackgroundColor,
            ColumnCount = 2,
            RowCount = 2,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 224));
        shell.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        shell.RowStyles.Add(new RowStyle(SizeType.Absolute, 76));
        shell.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var topBar = BuildTopBar();
        var sidebar = BuildSidebar(out _homeNav, out _appearanceNav, out _performanceNav,
            out _aboutNav, out _statusLabel);

        shell.Controls.Add(topBar, 0, 0);
        shell.SetColumnSpan(topBar, 2);
        shell.Controls.Add(sidebar, 0, 1);
        shell.Controls.Add(_pageHost, 1, 1);
        Controls.Add(shell);

        _homeNav.Click += (_, _) => ShowDashboard();
        _appearanceNav.Click += (_, _) => ShowAppearance();
        _performanceNav.Click += (_, _) => ShowPerformance();
        _aboutNav.Click += (_, _) => ShowAbout();

        _launchTimer.Tick += LaunchTimerTick;
        FormClosing += (_, _) =>
        {
            _launchTimer.Stop();
            _launchTimer.Dispose();
            _settings.Save();
        };
        Shown += (_, _) =>
        {
            RefreshInstallationStatus();
            if (_settings.CleanOldLogs)
                CleanOldRobloxLogs(showResult: false);
        };

        ApplyAppearance();
        ShowDashboard();
    }

    private Panel BuildTopBar()
    {
        var bar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.FromArgb(13, 18, 31),
            Padding = new Padding(22, 0, 24, 0),
            Margin = Padding.Empty
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 2,
            RowCount = 1,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var brand = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            FlowDirection = FlowDirection.LeftToRight,
            WrapContents = false,
            Padding = new Padding(0, 17, 0, 0),
            Margin = Padding.Empty
        };
        brand.Controls.Add(new NovaMark { Size = new Size(40, 40), Margin = new Padding(0, 0, 12, 0) });

        var brandText = new Panel { Size = new Size(240, 44), BackColor = Color.Transparent, Margin = Padding.Empty };
        var brandName = MakeLabel("NOVA", 15, FontStyle.Bold, MainTextColor);
        brandName.Dock = DockStyle.Top;
        brandName.Height = 23;
        var brandSubtitle = MakeLabel("ROBLOX LAUNCH CENTER", 7.5f, FontStyle.Bold, MutedTextColor);
        brandSubtitle.Dock = DockStyle.Top;
        brandSubtitle.Height = 18;
        brandText.Controls.Add(brandSubtitle);
        brandText.Controls.Add(brandName);
        brand.Controls.Add(brandText);

        var tags = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(4, 0, 0, 0),
            Padding = new Padding(0, 18, 0, 16)
        };
        tags.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52));
        tags.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
        tags.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        tags.Controls.Add(MakePill("ORIGINAL NOVA UI", Color.FromArgb(45, 38, 78), Color.FromArgb(205, 190, 255)), 0, 0);
        tags.Controls.Add(MakePill("BETA 0.2.0", Color.FromArgb(28, 61, 58), SuccessColor), 1, 0);

        layout.Controls.Add(brand, 0, 0);
        layout.Controls.Add(tags, 1, 0);
        bar.Controls.Add(layout);
        return bar;
    }

    private Panel BuildSidebar(out Button home, out Button appearance, out Button performance,
        out Button about, out Label status)
    {
        var sidebar = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = SidebarColor,
            Padding = new Padding(14, 22, 14, 16),
            Margin = Padding.Empty
        };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 1,
            RowCount = 7,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 30));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));

        var section = MakeLabel("WORKSPACE", 8, FontStyle.Bold, MutedTextColor);
        section.Dock = DockStyle.Fill;
        section.Padding = new Padding(10, 0, 0, 0);
        layout.Controls.Add(section, 0, 0);

        home = MakeNavButton("⌂", "Главная");
        appearance = MakeNavButton("◈", "Внешний вид");
        performance = MakeNavButton("ϟ", "Оптимизация");
        about = MakeNavButton("ⓘ", "О NOVA");
        layout.Controls.Add(home, 0, 1);
        layout.Controls.Add(appearance, 0, 2);
        layout.Controls.Add(performance, 0, 3);
        layout.Controls.Add(about, 0, 4);

        var footer = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        var separator = new Panel
        {
            Dock = DockStyle.Top,
            Height = 1,
            BackColor = BorderColor,
            Margin = new Padding(0, 0, 0, 9)
        };
        status = MakeLabel("●  READY", 8, FontStyle.Bold, SuccessColor);
        status.Dock = DockStyle.Fill;
        status.Padding = new Padding(8, 0, 0, 0);
        footer.Controls.Add(status);
        footer.Controls.Add(separator);
        layout.Controls.Add(footer, 0, 6);

        var spacer = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        layout.Controls.Add(spacer, 0, 5);

        sidebar.Controls.Add(layout);
        return sidebar;
    }

    private static Button MakeNavButton(string icon, string text)
    {
        var button = new Button
        {
            Text = $"{icon}    {text}",
            Dock = DockStyle.Fill,
            Height = 44,
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(13, 0, 8, 0),
            Margin = new Padding(0, 2, 0, 2),
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            BackColor = Color.Transparent,
            ForeColor = MutedTextColor,
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = SurfaceHoverColor;
        return button;
    }

    private void SetActiveNavigation(Button active)
    {
        foreach (var button in new[] { _homeNav, _appearanceNav, _performanceNav, _aboutNav })
        {
            bool selected = button == active;
            button.BackColor = selected ? Color.FromArgb(48, 42, 82) : Color.Transparent;
            button.ForeColor = selected ? Color.White : MutedTextColor;
        }
    }

}
```


### FILE: `MainForm.Home.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal sealed partial class MainForm
{
    private void ShowDashboard()
    {
        SetActiveNavigation(_homeNav);
        var (page, grid) = CreatePage(4, 72, 278, 174, 76);
        AddPageControl(grid, BuildPageHeading("Твой Roblox. Твоя NOVA.",
            "Собственный launch center — без чужих оболочек и модификаций клиента."), 0, 12);
        AddPageControl(grid, BuildLaunchHero(), 1, 8);
        AddPageControl(grid, BuildInstallCard(), 1, 4);
        AddPageControl(grid, BuildShortcutCard("ВНЕШНИЙ ВИД", "Настрой шрифт и курсор самого лаунчера.",
            "ОТКРЫТЬ НАСТРОЙКИ", ShowAppearance, Color.FromArgb(65, 53, 117)), 2, 6);
        AddPageControl(grid, BuildShortcutCard("ПРОИЗВОДИТЕЛЬНОСТЬ", "Управляй безопасными настройками NOVA.",
            "ПЕРЕЙТИ К НАСТРОЙКАМ", ShowPerformance, Color.FromArgb(35, 83, 91)), 2, 6, 6);
        AddPageControl(grid, BuildNoticeCard(
            "NOVA запускает Roblox штатным способом. Мы не патчим клиент, не внедряем DLL и не обещаем скрытый FPS unlock."), 3, 12);
        ShowPage(page);
        RefreshInstallationStatus();
    }

    private Control BuildLaunchHero()
    {
        var hero = new NovaGradientPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            Padding = new Padding(26, 20, 24, 18),
            Radius = 22,
            ColorA = Color.FromArgb(50, 42, 103),
            ColorB = Color.FromArgb(29, 75, 112),
            ReducedEffects = _settings.ReduceLauncherEffects
        };

        var stack = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 1,
            RowCount = 4,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        stack.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 58));
        stack.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        stack.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

        var eyebrow = MakeLabel("YOUR GAME  /  YOUR SPACE", 8, FontStyle.Bold, Color.FromArgb(203, 195, 255));
        eyebrow.Dock = DockStyle.Fill;
        var title = MakeLabel("Время играть.", 27, FontStyle.Bold, Color.White);
        title.Dock = DockStyle.Fill;
        var description = MakeLabel(
            "Один клик — и NOVA передаст запуск установленному Roblox через официальный системный протокол.",
            9.2f, FontStyle.Regular, Color.FromArgb(221, 229, 250));
        description.Dock = DockStyle.Fill;
        description.Padding = new Padding(0, 3, 12, 3);

        var actionRow = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        actionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 222));
        actionRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        actionRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var launchHost = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
        _launchButton.Dock = DockStyle.Fill;
        launchHost.Controls.Add(_launchButton);
        actionRow.Controls.Add(launchHost, 0, 0);
        _launchFeedback.Padding = new Padding(14, 0, 0, 0);
        actionRow.Controls.Add(_launchFeedback, 1, 0);

        stack.Controls.Add(eyebrow, 0, 0);
        stack.Controls.Add(title, 0, 1);
        stack.Controls.Add(description, 0, 2);
        stack.Controls.Add(actionRow, 0, 3);
        hero.Controls.Add(stack);
        return hero;
    }

    private Control BuildInstallCard()
    {
        var card = new NovaCard
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            Padding = new Padding(20),
            FillColor = SurfaceColor,
            BorderColor = BorderColor,
            Radius = 20
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 1,
            RowCount = 5,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 43));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));

        var tag = MakeLabel("ROBLOX CLIENT", 8, FontStyle.Bold, MutedTextColor);
        tag.Dock = DockStyle.Fill;
        _installStatus.Dock = DockStyle.Fill;
        _installDetails.Dock = DockStyle.Fill;
        var separator = new Panel { Dock = DockStyle.Fill, Height = 1, BackColor = BorderColor };
        var actions = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var refresh = MakeSecondaryButton("ПРОВЕРИТЬ", 88, 30);
        refresh.Dock = DockStyle.Fill;
        refresh.Margin = new Padding(0, 0, 4, 0);
        refresh.Click += (_, _) => RefreshInstallationStatus();
        var website = MakeSecondaryButton("САЙТ", 62, 30);
        website.Dock = DockStyle.Fill;
        website.Margin = new Padding(4, 0, 0, 0);
        website.Click += (_, _) => OpenRobloxWebsite();
        actions.Controls.Add(refresh, 0, 0);
        actions.Controls.Add(website, 1, 0);

        layout.Controls.Add(tag, 0, 0);
        layout.Controls.Add(_installStatus, 0, 1);
        layout.Controls.Add(_installDetails, 0, 2);
        layout.Controls.Add(separator, 0, 3);
        layout.Controls.Add(actions, 0, 4);
        card.Controls.Add(layout);
        return card;
    }

    private Control BuildShortcutCard(string tag, string title, string buttonText, Action action, Color accent)
    {
        var card = new NovaCard
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            Padding = new Padding(20),
            FillColor = SurfaceColor,
            BorderColor = BorderColor,
            Radius = 18
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36));

        var tagLabel = MakeLabel(tag, 7.5f, FontStyle.Bold, accent);
        tagLabel.Dock = DockStyle.Fill;
        var titleLabel = MakeLabel(title, 12.5f, FontStyle.Bold, MainTextColor);
        titleLabel.Dock = DockStyle.Fill;
        var description = MakeLabel(buttonText == "ОТКРЫТЬ НАСТРОЙКИ"
            ? "Шрифты, курсоры и предпросмотр интерфейса NOVA."
            : "Памятка FPS, безопасная очистка логов и параметры окна.",
            8.5f, FontStyle.Regular, MutedTextColor);
        description.Dock = DockStyle.Fill;
        var actionButton = MakeTextButton(buttonText + "  →", 8.2f, 230);
        actionButton.Dock = DockStyle.Fill;
        actionButton.TextAlign = ContentAlignment.MiddleLeft;
        actionButton.Click += (_, _) => action();

        layout.Controls.Add(tagLabel, 0, 0);
        layout.Controls.Add(titleLabel, 0, 1);
        layout.Controls.Add(description, 0, 2);
        layout.Controls.Add(actionButton, 0, 3);
        card.Controls.Add(layout);
        return card;
    }

    private Control BuildNoticeCard(string text)
    {
        var card = new NovaCard
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            Padding = new Padding(18, 12, 18, 12),
            FillColor = Color.FromArgb(15, 23, 37),
            BorderColor = Color.FromArgb(36, 51, 74),
            Radius = 14
        };
        var label = MakeLabel("i", 12, FontStyle.Bold, Color.FromArgb(190, 176, 255));
        label.Dock = DockStyle.Left;
        label.Width = 26;
        var body = MakeLabel(text, 8.5f, FontStyle.Regular, MutedTextColor);
        body.Dock = DockStyle.Fill;
        body.Padding = new Padding(6, 0, 0, 0);
        card.Controls.Add(body);
        card.Controls.Add(label);
        return card;
    }

}
```


### FILE: `MainForm.Components.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal static class LayoutDiagnostics
{
    internal static void Inspect(Control parent, string prefix, List<string> errors)
    {
        foreach (Control child in parent.Controls)
        {
            bool horizontalOverflow = child.Left < 0 || child.Right > parent.ClientSize.Width + 1;
            bool parentCanScrollVertically = parent is ScrollableControl scrollable && scrollable.AutoScroll;
            bool verticalOverflow = !parentCanScrollVertically && (child.Top < 0 || child.Bottom > parent.ClientSize.Height + 1);
            if (horizontalOverflow || verticalOverflow)
            {
                errors.Add($"{prefix}{parent.GetType().Name} -> {child.GetType().Name} bounds={child.Bounds}, parent={parent.ClientSize}");
            }

            Inspect(child, prefix, errors);
        }
    }
}

internal sealed class NovaCard : Panel
{
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 18;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color FillColor { get; set; } = Color.FromArgb(17, 24, 39);

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color BorderColor { get; set; } = Color.FromArgb(42, 54, 78);

    public NovaCard()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Parent?.BackColor ?? Color.Transparent);
        using var path = MakePath();
        using var brush = new SolidBrush(FillColor);
        e.Graphics.FillPath(brush, path);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = MakePath();
        using var pen = new Pen(BorderColor, 1);
        e.Graphics.DrawPath(pen, path);
    }

    private GraphicsPath MakePath()
    {
        var bounds = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
        int diameter = Math.Min(Radius * 2, Math.Min(bounds.Width, bounds.Height));
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}

internal sealed class NovaGradientPanel : Panel
{
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public int Radius { get; set; } = 20;

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color ColorA { get; set; } = Color.FromArgb(50, 42, 103);

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public Color ColorB { get; set; } = Color.FromArgb(29, 75, 112);

    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    public bool ReducedEffects { get; set; }

    public NovaGradientPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = MakePath();
        if (ReducedEffects)
        {
            using var solid = new SolidBrush(Color.FromArgb(36, 47, 72));
            e.Graphics.FillPath(solid, path);
        }
        else if (ClientRectangle.Width > 0 && ClientRectangle.Height > 0)
        {
            using var brush = new LinearGradientBrush(ClientRectangle, ColorA, ColorB, 25f);
            e.Graphics.FillPath(brush, path);
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var path = MakePath();
        using var pen = new Pen(Color.FromArgb(80, 190, 185, 255), 1);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.DrawPath(pen, path);
    }

    private GraphicsPath MakePath()
    {
        var bounds = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
        int diameter = Math.Min(Radius * 2, Math.Min(bounds.Width, bounds.Height));
        var path = new GraphicsPath();
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}

internal sealed class LauncherMark : Panel
{
    public LauncherMark() { DoubleBuffered = true; ResizeRedraw = true; }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 4 || Height < 4) return;
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = new GraphicsPath();
        int d = Math.Min(18, Math.Min(Width, Height));
        path.AddArc(0, 0, d, d, 180, 90);
        path.AddArc(Width - d, 0, d, d, 270, 90);
        path.AddArc(Width - d, Height - d, d, d, 0, 90);
        path.AddArc(0, Height - d, d, d, 90, 90);
        path.CloseFigure();
        using var brush = new LinearGradientBrush(ClientRectangle,
            Color.FromArgb(156, 124, 255), Color.FromArgb(83, 133, 255), 35f);
        e.Graphics.FillPath(brush, path);
        using var pen = new Pen(Color.FromArgb(235, 244, 243, 255), 2.4f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round
        };
        float left = Width * 0.28f;
        float right = Width * 0.72f;
        e.Graphics.DrawLine(pen, left, Height * 0.72f, left, Height * 0.28f);
        e.Graphics.DrawLine(pen, left, Height * 0.28f, right, Height * 0.72f);
        e.Graphics.DrawLine(pen, right, Height * 0.72f, right, Height * 0.28f);
    }
}
```


### FILE: `MainForm.Settings.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal sealed partial class MainForm
{
    private void ShowAppearance()
    {
        SetActiveNavigation(_appearanceNav);
        var (page, grid) = CreatePage(3, 72, 252, 112);
        AddPageControl(grid, BuildPageHeading("Внешний вид", "Настройки применяются к интерфейсу NOVA, а не к окну игрового клиента."), 0, 12);

        var card = new NovaCard
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            Padding = new Padding(22),
            FillColor = SurfaceColor,
            BorderColor = BorderColor,
            Radius = 20
        };
        var settings = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
            ColumnCount = 1,
            RowCount = 3,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        settings.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        settings.RowStyles.Add(new RowStyle(SizeType.Absolute, 32));
        settings.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        settings.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        var heading = MakeLabel("ПЕРСОНАЛИЗАЦИЯ", 8, FontStyle.Bold, MutedTextColor);
        heading.Dock = DockStyle.Fill;
        var fontCombo = MakeCombo(new[] { "Segoe UI", "Arial", "Calibri", "Consolas", "Georgia", "Trebuchet MS" });
        fontCombo.SelectedItem = _settings.FontFamily;
        if (fontCombo.SelectedIndex < 0) fontCombo.SelectedIndex = 0;
        fontCombo.SelectedIndexChanged += (_, _) =>
        {
            _settings.FontFamily = Convert.ToString(fontCombo.SelectedItem) ?? "Segoe UI";
            ApplyAppearance();
            _settings.Save();
        };

        var cursorCombo = MakeCombo(new[] { "Стандартный", "Рука", "Прицел" });
        cursorCombo.SelectedItem = _settings.CursorStyle;
        if (cursorCombo.SelectedIndex < 0) cursorCombo.SelectedIndex = 0;
        cursorCombo.SelectedIndexChanged += (_, _) =>
        {
            _settings.CursorStyle = Convert.ToString(cursorCombo.SelectedItem) ?? "Стандартный";
            ApplyAppearance();
            _settings.Save();
        };

        settings.Controls.Add(heading, 0, 0);
        settings.Controls.Add(BuildSettingRow("Шрифт интерфейса", "Меняет надписи внутри NOVA.", fontCombo), 0, 1);
        settings.Controls.Add(BuildSettingRow("Курсор", "Меняет курсор только при наведении на NOVA.", cursorCombo), 0, 2);
        card.Controls.Add(settings);

        AddPageControl(grid, card, 1, 12);
        AddPageControl(grid, BuildPreviewCard(), 2, 12);
        ShowPage(page);
        ApplyAppearance();
    }

    private Control BuildSettingRow(string title, string description, ComboBox combo)
    {
        var row = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 4, 0, 4),
            Padding = Padding.Empty
        };
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        row.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var textPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = new Padding(0, 5, 8, 5)
        };
        textPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        textPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        textPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 45));
        var titleLabel = MakeLabel(title, 10, FontStyle.Bold, MainTextColor);
        titleLabel.Dock = DockStyle.Fill;
        var descriptionLabel = MakeLabel(description, 8.2f, FontStyle.Regular, MutedTextColor);
        descriptionLabel.Dock = DockStyle.Fill;
        textPanel.Controls.Add(titleLabel, 0, 0);
        textPanel.Controls.Add(descriptionLabel, 0, 1);
        combo.Dock = DockStyle.Fill;
        combo.Margin = new Padding(8, 12, 0, 12);
        row.Controls.Add(textPanel, 0, 0);
        row.Controls.Add(combo, 1, 0);
        return row;
    }

    private Control BuildPreviewCard()
    {
        var card = new NovaCard
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            Padding = new Padding(20),
            FillColor = SurfaceRaisedColor,
            BorderColor = BorderColor,
            Radius = 18
        };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var caption = MakeLabel("ПРЕДПРОСМОТР", 7.5f, FontStyle.Bold, MutedTextColor);
        caption.Dock = DockStyle.Fill;
        var sample = MakeLabel("NOVA  •  твои настройки, твой стиль.", 14, FontStyle.Bold, MainTextColor);
        sample.Dock = DockStyle.Fill;
        layout.Controls.Add(caption, 0, 0);
        layout.Controls.Add(sample, 0, 1);
        card.Controls.Add(layout);
        return card;
    }

    private void ShowPerformance()
    {
        SetActiveNavigation(_performanceNav);
        var (page, grid) = CreatePage(4, 72, 206, 174, 78);
        AddPageControl(grid, BuildPageHeading("Оптимизация", "Полезные инструменты без вмешательства во внутренности Roblox."), 0, 12);
        AddPageControl(grid, BuildFpsCard(), 1, 6);
        AddPageControl(grid, BuildCleanupCard(), 1, 6, 6);
        AddPageControl(grid, BuildAutomationCard(), 2, 12);
        AddPageControl(grid, BuildNoticeCard(
            "Очистка логов и оформление окна не повышают FPS игры сами по себе. NOVA не использует DLL injection, memory patching или обход защиты."), 3, 12);
        ShowPage(page);
        ApplyAppearance();
    }

    private Control BuildFpsCard()
    {
        var card = CreateStandardCard();
        var stack = CreateVerticalStack(24, 40, 48, -1);
        var tag = MakeLabel("FRAME RATE", 7.5f, FontStyle.Bold, MutedTextColor);
        tag.Dock = DockStyle.Fill;
        var title = MakeLabel("Ориентир FPS", 13, FontStyle.Bold, MainTextColor);
        title.Dock = DockStyle.Fill;
        var description = MakeLabel("Это памятка для штатного меню Roblox, а не FPS unlocker.", 8.2f, FontStyle.Regular, MutedTextColor);
        description.Dock = DockStyle.Fill;
        var fpsCombo = MakeCombo(new[] { "60 FPS", "120 FPS", "144 FPS", "240 FPS" });
        fpsCombo.SelectedItem = $"{_settings.FpsHint} FPS";
        if (fpsCombo.SelectedIndex < 0) fpsCombo.SelectedIndex = 2;
        fpsCombo.Dock = DockStyle.Left;
        fpsCombo.Width = 150;
        fpsCombo.SelectedIndexChanged += (_, _) =>
        {
            var value = Convert.ToString(fpsCombo.SelectedItem) ?? "144 FPS";
            _settings.FpsHint = int.TryParse(value.Split(' ')[0], out int fps) ? fps : 144;
            _settings.Save();
        };
        stack.Controls.Add(tag, 0, 0);
        stack.Controls.Add(title, 0, 1);
        stack.Controls.Add(description, 0, 2);
        stack.Controls.Add(fpsCombo, 0, 3);
        card.Controls.Add(stack);
        return card;
    }

    private Control BuildCleanupCard()
    {
        var card = CreateStandardCard();
        var stack = CreateVerticalStack(24, 40, 52, -1);
        var tag = MakeLabel("CLEANUP", 7.5f, FontStyle.Bold, MutedTextColor);
        tag.Dock = DockStyle.Fill;
        var title = MakeLabel("Старые логи Roblox", 13, FontStyle.Bold, MainTextColor);
        title.Dock = DockStyle.Fill;
        var description = MakeLabel("Удаляются только файлы логов старше 14 дней в папке Roblox\\logs.", 8.2f, FontStyle.Regular, MutedTextColor);
        description.Dock = DockStyle.Fill;
        var button = MakeSecondaryButton("ОЧИСТИТЬ ЛОГИ", 170, 36);
        button.Dock = DockStyle.Left;
        button.Width = 170;
        button.Click += (_, _) => CleanOldRobloxLogs(showResult: true);
        stack.Controls.Add(tag, 0, 0);
        stack.Controls.Add(title, 0, 1);
        stack.Controls.Add(description, 0, 2);
        stack.Controls.Add(button, 0, 3);
        card.Controls.Add(stack);
        return card;
    }

    private Control BuildAutomationCard()
    {
        var card = CreateStandardCard();
        var stack = CreateVerticalStack(24, 42, 42);
        var heading = MakeLabel("АВТОМАТИЗАЦИЯ", 7.5f, FontStyle.Bold, MutedTextColor);
        heading.Dock = DockStyle.Fill;

        var cleanToggle = new CheckBox
        {
            Text = "Автоматически удалять логи старше 14 дней при запуске NOVA",
            Checked = _settings.CleanOldLogs,
            AutoSize = false,
            Dock = DockStyle.Fill,
            ForeColor = MainTextColor,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 9),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = new Padding(0, 0, 0, 4)
        };
        cleanToggle.CheckedChanged += (_, _) =>
        {
            _settings.CleanOldLogs = cleanToggle.Checked;
            _settings.Save();
        };

        var reduceToggle = new CheckBox
        {
            Text = "Уменьшить визуальные эффекты самого лаунчера",
            Checked = _settings.ReduceLauncherEffects,
            AutoSize = false,
            Dock = DockStyle.Fill,
            ForeColor = MainTextColor,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", 9),
            Cursor = Cursors.Hand,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = Padding.Empty
        };
        reduceToggle.CheckedChanged += (_, _) =>
        {
            _settings.ReduceLauncherEffects = reduceToggle.Checked;
            _settings.Save();
            _statusLabel.Text = reduceToggle.Checked ? "●  LOW EFFECTS" : "●  READY";
            foreach (Control control in _pageHost.Controls)
                UpdateGradientPanels(control, reduceToggle.Checked);
        };

        stack.Controls.Add(heading, 0, 0);
        stack.Controls.Add(cleanToggle, 0, 1);
        stack.Controls.Add(reduceToggle, 0, 2);
        card.Controls.Add(stack);
        return card;
    }

    private void ShowAbout()
    {
        SetActiveNavigation(_aboutNav);
        var (page, grid) = CreatePage(3, 72, 190, 150);
        AddPageControl(grid, BuildPageHeading("О NOVA", "Собственный проект. Собственный интерфейс. Свой путь."), 0, 12);

        var identity = new NovaGradientPanel
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(8),
            Padding = new Padding(24),
            Radius = 20,
            ColorA = Color.FromArgb(45, 40, 91),
            ColorB = Color.FromArgb(26, 58, 82),
            ReducedEffects = _settings.ReduceLauncherEffects
        };
        var identityStack = CreateVerticalStack(30, 54, -1);
        var tag = MakeLabel("NOVA LAUNCHER  /  VERSION 0.2.0", 8, FontStyle.Bold, Color.FromArgb(202, 193, 255));
        tag.Dock = DockStyle.Fill;
        var title = MakeLabel("Создано самостоятельно.", 22, FontStyle.Bold, Color.White);
        title.Dock = DockStyle.Fill;
        var description = MakeLabel("NOVA использует собственные формы, компоненты и логику запуска. Проект не включает код или ресурсы Voidstrap.", 9, FontStyle.Regular, Color.FromArgb(213, 223, 245));
        description.Dock = DockStyle.Fill;
        identityStack.Controls.Add(tag, 0, 0);
        identityStack.Controls.Add(title, 0, 1);
        identityStack.Controls.Add(description, 0, 2);
        identity.Controls.Add(identityStack);
        AddPageControl(grid, identity, 1, 12);
        AddPageControl(grid, BuildNoticeCard(
            "Beta-доступ локальный и не является серверной авторизацией. Не используй его как защиту лицензий или пользовательских данных."), 2, 12);
        ShowPage(page);
    }

    private Control BuildPageHeading(string title, string subtitle)
    {
        var panel = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent, Margin = new Padding(8, 0, 8, 4) };
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 60));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 40));
        var heading = MakeLabel(title, 20, FontStyle.Bold, MainTextColor);
        heading.Dock = DockStyle.Fill;
        var sub = MakeLabel(subtitle, 8.5f, FontStyle.Regular, MutedTextColor);
        sub.Dock = DockStyle.Fill;
        layout.Controls.Add(heading, 0, 0);
        layout.Controls.Add(sub, 0, 1);
        panel.Controls.Add(layout);
        return panel;
    }

    private static (Panel Page, TableLayoutPanel Grid) CreatePage(int rowCount, params int[] rowHeights)
    {
        var page = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = BackgroundColor,
            AutoScroll = true,
            Padding = new Padding(22, 20, 22, 24),
            Margin = Padding.Empty
        };
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Color.Transparent,
            ColumnCount = 12,
            RowCount = rowCount,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        for (int i = 0; i < 12; i++)
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 12f));
        for (int i = 0; i < rowCount; i++)
        {
            int height = i < rowHeights.Length ? rowHeights[i] : 120;
            grid.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        }
        page.Controls.Add(grid);
        return (page, grid);
    }

    private static void AddPageControl(TableLayoutPanel grid, Control control, int row, int columnSpan, int column = 0)
    {
        control.Dock = DockStyle.Fill;
        grid.Controls.Add(control, column, row);
        if (columnSpan > 1)
            grid.SetColumnSpan(control, columnSpan);
    }

    private void ShowPage(Control page)
    {
        _pageHost.SuspendLayout();
        foreach (Control oldPage in _pageHost.Controls.Cast<Control>().ToArray())
        {
            // These controls are shared across Home page rebuilds. Detach them
            // before disposing the previous page so navigation cannot leave
            // the launch button or status labels in a disposed state.
            _launchButton.Parent?.Controls.Remove(_launchButton);
            _installStatus.Parent?.Controls.Remove(_installStatus);
            _installDetails.Parent?.Controls.Remove(_installDetails);
            _launchFeedback.Parent?.Controls.Remove(_launchFeedback);

            _pageHost.Controls.Remove(oldPage);
            oldPage.Dispose();
        }
        _pageHost.Controls.Add(page);
        _pageHost.ResumeLayout(true);
        ApplyAppearance();
    }

    private static NovaCard CreateStandardCard() => new()
    {
        Dock = DockStyle.Fill,
        Margin = new Padding(8),
        Padding = new Padding(20),
        FillColor = SurfaceColor,
        BorderColor = BorderColor,
        Radius = 18
    };

    private static TableLayoutPanel CreateVerticalStack(params int[] rowHeights)
    {
        var panel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = rowHeights.Length,
            BackColor = Color.Transparent,
            Margin = Padding.Empty,
            Padding = Padding.Empty
        };
        panel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        for (int i = 0; i < rowHeights.Length; i++)
        {
            int height = rowHeights[i];
            panel.RowStyles.Add(height < 0
                ? new RowStyle(SizeType.Percent, 100)
                : new RowStyle(SizeType.Absolute, height));
        }
        return panel;
    }

}
```


### FILE: `MainForm.Services.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

internal sealed partial class MainForm
{
    private void RefreshInstallationStatus()
    {
        string? executable = FindRobloxExecutable();
        if (executable is null)
        {
            _installStatus.Text = "Клиент не найден";
            _installStatus.ForeColor = WarningColor;
            _installDetails.Text = "Установленный RobloxPlayerBeta.exe не обнаружен в папке LocalAppData\\Roblox\\Versions.";
            return;
        }

        _installStatus.Text = "Клиент обнаружен";
        _installStatus.ForeColor = SuccessColor;
        try
        {
            var info = FileVersionInfo.GetVersionInfo(executable);
            string version = string.IsNullOrWhiteSpace(info.FileVersion) ? "версия не указана" : info.FileVersion;
            _installDetails.Text = $"Версия {version}\n{Path.GetFileName(Path.GetDirectoryName(executable))}";
        }
        catch
        {
            _installDetails.Text = "RobloxPlayerBeta.exe найден. Сведения о версии недоступны.";
        }
    }

    private static string? FindRobloxExecutable()
    {
        try
        {
            string versions = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Roblox", "Versions");
            if (!Directory.Exists(versions))
                return null;

            return Directory.GetDirectories(versions)
                .Select(directory => Path.Combine(directory, "RobloxPlayerBeta.exe"))
                .Where(File.Exists)
                .Select(path => new FileInfo(path))
                .OrderByDescending(file => file.LastWriteTimeUtc)
                .Select(file => file.FullName)
                .FirstOrDefault();
        }
        catch
        {
            return null;
        }
    }

    private void LaunchRoblox()
    {
        if (_launchPending)
            return;

        if (IsRobloxRunning())
        {
            _launchFeedback.ForeColor = SuccessColor;
            _launchFeedback.Text = "Roblox уже запущен. Можно переключиться в игру.";
            _statusLabel.Text = "●  ROBLOX RUNNING";
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo("roblox://") { UseShellExecute = true });
            _launchPending = true;
            _launchDeadlineUtc = DateTime.UtcNow.AddSeconds(25);
            _launchFeedback.ForeColor = Color.FromArgb(221, 229, 250);
            _launchFeedback.Text = "Запрос передан Windows. Проверяем, появился ли процесс Roblox...";
            _statusLabel.Text = "●  STARTING ROBLOX";
            _launchButton.Enabled = false;
            _launchTimer.Start();
        }
        catch (Exception ex)
        {
            _launchFeedback.ForeColor = Color.FromArgb(255, 150, 164);
            _launchFeedback.Text = "Не удалось открыть протокол roblox://. Используй кнопку сайта Roblox.";
            _statusLabel.Text = "●  LAUNCH ERROR";
            MessageBox.Show(
                $"Не удалось передать запуск Roblox.\n{ex.Message}",
                "NOVA Launcher", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void LaunchTimerTick(object? sender, EventArgs e)
    {
        if (IsRobloxRunning())
        {
            _launchTimer.Stop();
            _launchPending = false;
            _launchButton.Enabled = true;
            _launchFeedback.ForeColor = SuccessColor;
            _launchFeedback.Text = "Процесс Roblox обнаружен. Приятной игры!";
            _statusLabel.Text = "●  ROBLOX RUNNING";
            return;
        }

        if (DateTime.UtcNow >= _launchDeadlineUtc)
        {
            _launchTimer.Stop();
            _launchPending = false;
            _launchButton.Enabled = true;
            _launchFeedback.ForeColor = WarningColor;
            _launchFeedback.Text = "Процесс не обнаружен. Проверь установку Roblox или открой сайт.";
            _statusLabel.Text = "●  READY";
        }
    }

    private static bool IsRobloxRunning()
    {
        try
        {
            Process[] processes = Process.GetProcessesByName("RobloxPlayerBeta");
            foreach (Process process in processes)
            {
                using (process)
                {
                    if (!process.HasExited)
                        return true;
                }
            }
        }
        catch
        {
            // Process visibility may be restricted; the launch status remains unconfirmed.
        }
        return false;
    }

    private void CleanOldRobloxLogs(bool showResult)
    {
        string logsPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Roblox", "logs");

        if (!Directory.Exists(logsPath))
        {
            if (showResult)
                MessageBox.Show("Папка логов Roblox не найдена. Возможно, Roblox ещё не запускался.",
                    "NOVA Launcher", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        int deleted = 0;
        DateTime limit = DateTime.UtcNow.AddDays(-14);
        try
        {
            foreach (string file in Directory.EnumerateFiles(logsPath, "*.log", SearchOption.TopDirectoryOnly))
            {
                try
                {
                    if (File.GetLastWriteTimeUtc(file) < limit)
                    {
                        File.Delete(file);
                        deleted++;
                    }
                }
                catch
                {
                    // A locked log is skipped; the cleanup continues.
                }
            }

            if (showResult)
                MessageBox.Show($"Готово. Удалено старых .log-файлов: {deleted}.", "NOVA Launcher",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            if (showResult)
                MessageBox.Show($"Не удалось завершить очистку.\n{ex.Message}", "NOVA Launcher",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void OpenRobloxWebsite()
    {
        try
        {
            Process.Start(new ProcessStartInfo("https://www.roblox.com/home") { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось открыть сайт Roblox.\n{ex.Message}", "NOVA Launcher",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void ApplyAppearance()
    {
        string family = FontFamilyExists(_settings.FontFamily) ? _settings.FontFamily : "Segoe UI";
        ApplyFontToTree(this, family);

        Cursor cursor = _settings.CursorStyle switch
        {
            "Рука" => Cursors.Hand,
            "Прицел" => Cursors.Cross,
            _ => Cursors.Arrow
        };
        ApplyCursorToTree(this, cursor);
    }

    private static bool FontFamilyExists(string family)
    {
        try
        {
            using var font = new Font(family, 10);
            return string.Equals(font.Name, family, StringComparison.OrdinalIgnoreCase);
        }
        catch
        {
            return false;
        }
    }

    private static void ApplyFontToTree(Control root, string family)
    {
        foreach (Control child in root.Controls)
        {
            try
            {
                if (!string.Equals(child.Font.Name, family, StringComparison.OrdinalIgnoreCase))
                    child.Font = new Font(family, child.Font.Size, child.Font.Style, GraphicsUnit.Point);
            }
            catch
            {
                // A missing font or unsupported control falls back to its current font.
            }
            ApplyFontToTree(child, family);
        }
    }

    private static void ApplyCursorToTree(Control root, Cursor cursor)
    {
        root.Cursor = cursor;
        foreach (Control child in root.Controls)
            ApplyCursorToTree(child, cursor);
    }

    private static void UpdateGradientPanels(Control root, bool reduced)
    {
        if (root is NovaGradientPanel gradient)
        {
            gradient.ReducedEffects = reduced;
            gradient.Invalidate();
        }
        foreach (Control child in root.Controls)
            UpdateGradientPanels(child, reduced);
    }

    private static Label MakeLabel(string text, float size, FontStyle style, Color color)
    {
        return new Label
        {
            Text = text,
            AutoSize = false,
            ForeColor = color,
            BackColor = Color.Transparent,
            Font = new Font("Segoe UI", size, style),
            UseMnemonic = false,
            TextAlign = ContentAlignment.MiddleLeft,
            Margin = Padding.Empty
        };
    }

    private static Panel MakePill(string text, Color fill, Color foreground)
    {
        var pill = new NovaCard
        {
            Dock = DockStyle.Fill,
            Margin = new Padding(4, 0, 4, 0),
            Padding = new Padding(8, 2, 8, 2),
            FillColor = fill,
            BorderColor = fill,
            Radius = 10
        };
        var label = MakeLabel(text, 7, FontStyle.Bold, foreground);
        label.Dock = DockStyle.Fill;
        label.TextAlign = ContentAlignment.MiddleCenter;
        pill.Controls.Add(label);
        return pill;
    }

    private static ComboBox MakeCombo(string[] values)
    {
        var combo = new ComboBox
        {
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            BackColor = SurfaceRaisedColor,
            ForeColor = MainTextColor,
            Font = new Font("Segoe UI", 9),
            IntegralHeight = false,
            Height = 36,
            Cursor = Cursors.Hand,
            Margin = Padding.Empty
        };
        combo.Items.AddRange(values);
        return combo;
    }

    private static Button MakeAccentButton(string text, int width, int height)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(width, height),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(244, 243, 255),
            ForeColor = Color.FromArgb(55, 48, 105),
            Font = new Font("Segoe UI", 8.5f, FontStyle.Bold),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
            Margin = Padding.Empty
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = Color.White;
        button.FlatAppearance.MouseDownBackColor = Color.FromArgb(223, 219, 255);
        return button;
    }

    private static Button MakeSecondaryButton(string text, int width, int height)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(width, height),
            FlatStyle = FlatStyle.Flat,
            BackColor = SurfaceRaisedColor,
            ForeColor = MainTextColor,
            Font = new Font("Segoe UI", 8, FontStyle.Bold),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
            Margin = Padding.Empty
        };
        button.FlatAppearance.BorderColor = BorderColor;
        button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.MouseOverBackColor = SurfaceHoverColor;
        return button;
    }

    private static Button MakeTextButton(string text, float fontSize, int width)
    {
        var button = new Button
        {
            Text = text,
            Size = new Size(width, 32),
            FlatStyle = FlatStyle.Flat,
            TextAlign = ContentAlignment.MiddleLeft,
            BackColor = Color.Transparent,
            ForeColor = Color.FromArgb(183, 166, 255),
            Font = new Font("Segoe UI", fontSize, FontStyle.Bold),
            Cursor = Cursors.Hand,
            UseVisualStyleBackColor = false,
            Padding = new Padding(0),
            Margin = Padding.Empty
        };
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = SurfaceHoverColor;
        return button;
    }

    internal void NavigateForLayoutTest(string page)
    {
        switch (page)
        {
            case "home": ShowDashboard(); break;
            case "appearance": ShowAppearance(); break;
            case "performance": ShowPerformance(); break;
            case "about": ShowAbout(); break;
            default: throw new ArgumentOutOfRangeException(nameof(page));
        }
    }

    internal IReadOnlyList<string> GetLayoutErrors(string label)
    {
        var errors = new List<string>();
        LayoutDiagnostics.Inspect(this, $"{label}: ", errors);
        return errors;
    }
}
```


### FILE: `UiLayoutSelfTest.cs`

```csharp
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace NovaRobloxLauncher;

/// <summary>
/// Headless Windows Forms layout smoke test. It exercises every page at common
/// desktop sizes and writes a report consumed by the GitHub Actions workflow.
/// </summary>
internal static class UiLayoutSelfTest
{
    private static readonly Size[] MainWindowSizes =
    {
        new(960, 650),
        new(1024, 700),
        new(1280, 800),
        new(1600, 900),
        new(1920, 1080)
    };

    private static readonly Size[] GateClientSizes =
    {
        new(960, 600),
        new(1000, 640),
        new(1180, 760)
    };

    public static int Run()
    {
        var failures = new List<string>();
        var passed = new List<string>();

        try
        {
            using (var gate = new BetaGateForm())
            {
                gate.Show();
                Application.DoEvents();
                foreach (Size size in GateClientSizes)
                {
                    gate.ClientSize = size;
                    ForceLayout(gate);
                    Application.DoEvents();
                    var found = new List<string>();
                    LayoutDiagnostics.Inspect(gate, $"BetaGate {size.Width}x{size.Height}: ", found);
                    if (found.Count == 0)
                        passed.Add($"BetaGate {size.Width}x{size.Height}");
                    else
                        failures.AddRange(found);
                }
            }

            using (var main = new MainForm(new AppSettings()))
            {
                main.Show();
                Application.DoEvents();
                string[] pages = { "home", "appearance", "performance", "about", "home" };
                foreach (Size size in MainWindowSizes)
                {
                    main.Size = size;
                    Application.DoEvents();
                    foreach (string page in pages)
                    {
                        main.NavigateForLayoutTest(page);
                        ForceLayout(main);
                        Application.DoEvents();
                        var found = new List<string>();
                        LayoutDiagnostics.Inspect(main, $"Main {size.Width}x{size.Height} / {page}: ", found);
                        if (found.Count == 0)
                            passed.Add($"Main {size.Width}x{size.Height} / {page}");
                        else
                            failures.AddRange(found);
                    }
                }
            }
        }
        catch (Exception ex)
        {
            failures.Add("Test harness exception: " + ex);
        }

        string reportPath = Path.Combine(Path.GetTempPath(), "NOVA-UI-Layout-Test.txt");
        var report = new List<string>
        {
            "NOVA Launcher UI layout self-test",
            $"Passed cases: {passed.Count}",
            $"Failures: {failures.Count}",
            ""
        };
        report.AddRange(passed.Select(item => "PASS  " + item));
        report.AddRange(failures.Select(item => "FAIL  " + item));
        File.WriteAllLines(reportPath, report);

        return failures.Count == 0 ? 0 : 1;
    }

    private static void ForceLayout(Control root)
    {
        if (!root.IsHandleCreated)
            root.CreateControl();

        root.PerformLayout();
        if (root is TableLayoutPanel table)
            table.PerformLayout();

        foreach (Control child in root.Controls)
            ForceLayout(child);
    }
}
```


### FILE: `NovaRobloxLauncher.csproj`

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net10.0-windows</TargetFramework>
    <UseWindowsForms>true</UseWindowsForms>
    <EnableWindowsTargeting>true</EnableWindowsTargeting>
    <ImplicitUsings>enable</ImplicitUsings>
    <Nullable>enable</Nullable>
    <AssemblyName>NOVA Launcher</AssemblyName>
    <RootNamespace>NovaRobloxLauncher</RootNamespace>
    <Version>0.2.0</Version>
    <AssemblyVersion>0.2.0.0</AssemblyVersion>
    <FileVersion>0.2.0.0</FileVersion>
  </PropertyGroup>
</Project>
```


### FILE: `BuildNOVA.bat`

```text
@echo off
setlocal
cd /d "%~dp0"

echo ========================================
echo        NOVA Launcher - Windows build
echo ========================================
echo.

echo Running NOVA UI layout tests...
dotnet run --project ".\NovaRobloxLauncher.csproj" --configuration Release --no-launch-profile -- --layout-self-test
if errorlevel 1 (
    echo.
    echo UI layout test failed. Check the NOVA-UI-Layout-Test.txt report in the temp folder.
    pause
    exit /b 1
)

echo.
echo Publishing Windows x64 executable...
dotnet publish ".\NovaRobloxLauncher.csproj" -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o ".\publish"
if errorlevel 1 (
    echo.
    echo Build failed. Install the .NET 10 SDK and try again.
    pause
    exit /b 1
)

echo.
echo Build complete: %~dp0publish\NOVA Launcher.exe
pause
```


### FILE: `README.md`

````text
# NOVA Launcher 0.2.0

NOVA Launcher — самостоятельный Windows launcher для Roblox на C# и .NET 10 WinForms. Интерфейс, компоненты и логика запуска создаются в рамках NOVA. Код, изображения, ресурсы и оболочка Voidstrap не используются.

## Что есть в 0.2.0

- Собственный экран beta-доступа NOVA.
- Новый NOVA Launch Center: переработанная главная панель, карточка запуска Roblox, определение локальной установки и статуса процесса.
- Отдельные страницы внешнего вида, оптимизации и сведений о проекте.
- Адаптивная компоновка на `TableLayoutPanel`, `Dock`, процентах и прокручиваемых областях вместо набора жёстких координат.
- Настройки шрифта и курсора для окна NOVA.
- Памятка по штатной настройке Maximum Frame Rate в Roblox.
- Безопасная очистка только файлов логов Roblox старше 14 дней.
- Сохранение настроек в `%AppData%\NovaRobloxLauncher\settings.json`.
- UI layout self-test для beta-gate и всех страниц на размерах 960×650, 1024×700, 1280×800, 1600×900 и 1920×1080.

## Запуск

На Windows введите beta-ключ `BETA` (заглавными буквами). Это локальный тестовый gate, а не серверная авторизация или система лицензирования.

Для сборки на Windows с установленным .NET 10 SDK запустите:

```bat
BuildNOVA.bat
```

Скрипт вызывает один `dotnet publish`; отдельный ручной `dotnet restore` не нужен. При первом запуске SDK может автоматически подготовить зависимости в составе `publish`.

## GitHub Actions

Workflow **Build NOVA Launcher (Windows)** запускает UI layout self-test, затем публикует self-contained single-file Windows x64 EXE и загружает его как артефакт `NOVA-Launcher-win-x64`.

## Технические границы

NOVA передаёт запуск через штатный `roblox://` URI и проверяет, появился ли процесс Roblox. Приложение не утверждает, что может измерять внутреннюю загрузку игры. Оно не внедряет DLL, не патчит клиент, не записывает память процесса и не обходит защиту Roblox. Значение FPS в настройках — только памятка для штатного меню игры, не FPS unlocker. Очистка затрагивает исключительно файлы `*.log` старше 14 дней в папке `Roblox\logs`.
````

Скрипт вызывает один `dotnet publish`; отдельный ручной `dotnet restore` не нужен. При первом запуске SDK может автоматически подготовить зависимости в составе `publish`.

## GitHub Actions

Workflow **Build NOVA Launcher (Windows)** запускает UI layout self-test, затем публикует self-contained single-file Windows x64 EXE и загружает его как артефакт `NOVA-Launcher-win-x64`.

## Технические границы

NOVA передаёт запуск через штатный `roblox://` URI и проверяет, появился ли процесс Roblox. Приложение не утверждает, что может измерять внутреннюю загрузку игры. Оно не внедряет DLL, не патчит клиент, не записывает память процесса и не обходит защиту Roblox. Значение FPS в настройках — только памятка для штатного меню игры, не FPS unlocker. Очистка затрагивает исключительно файлы `*.log` старше 14 дней в папке `Roblox\logs`.
````


### FILE: `.gitignore`

```text
**/bin/
**/obj/
/publish/
/artifacts/
.vs/
*.user
*.suo
```


### FILE: `.github/workflows/build-windows.yml`

```text
name: Build NOVA Launcher (Windows)

on:
  push:
    branches: [ main ]
    paths-ignore:
      - 'NOVA_CONTEXT_PROMPT.md'
  workflow_dispatch:

permissions:
  contents: read

jobs:
  publish:
    runs-on: windows-latest
    steps:
      - name: Checkout source
        uses: actions/checkout@v4

      - name: Install .NET 10 SDK
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: 10.0.x

      - name: Run UI layout self-tests
        shell: pwsh
        run: |
          dotnet run --project ./NovaRobloxLauncher.csproj --configuration Release --no-launch-profile -- --layout-self-test
          if ($LASTEXITCODE -ne 0) {
            $report = Join-Path $env:TEMP 'NOVA-UI-Layout-Test.txt'
            if (Test-Path $report) { Get-Content $report }
            exit $LASTEXITCODE
          }
          $report = Join-Path $env:TEMP 'NOVA-UI-Layout-Test.txt'
          if (!(Test-Path $report)) { throw 'UI layout self-test did not produce its report.' }
          Get-Content $report

      - name: Publish single-file Windows executable
        shell: pwsh
        run: >-
          dotnet publish ./NovaRobloxLauncher.csproj
          --configuration Release
          --runtime win-x64
          --self-contained true
          -p:PublishSingleFile=true
          -p:IncludeNativeLibrariesForSelfExtract=true
          -p:EnableCompressionInSingleFile=true
          --output ./artifacts

      - name: Upload executable
        uses: actions/upload-artifact@v4
        with:
          name: NOVA-Launcher-win-x64
          path: ./artifacts/NOVA Launcher.exe
          if-no-files-found: error
          compression-level: 0
```


### FILE: `CreateGitHubRepo.bat`

```text
@echo off
setlocal EnableExtensions
cd /d "%~dp0"

cls
echo ================================================
echo       GITHUB REPOSITORY CREATOR
echo ================================================
echo.
echo Folder: %CD%
echo This script creates a GitHub repository or pushes this folder
echo to an existing repository, after showing you the files first.
echo.

where git >nul 2>&1
if errorlevel 1 (
    echo ERROR: Git for Windows is not installed.
    echo Install it from: https://git-scm.com/download/win
    echo Then reopen this window and run this BAT again.
    pause
    exit /b 1
)

where gh >nul 2>&1
if errorlevel 1 (
    echo GitHub CLI is not installed. Trying to install it automatically...
    echo.
    where winget >nul 2>&1
    if errorlevel 1 (
        echo ERROR: Windows Package Manager ^(winget^) is not available.
        echo Install GitHub CLI manually from:
        echo https://cli.github.com/
        echo Then reopen this window and run this BAT again.
        pause
        exit /b 1
    )

    winget install --id GitHub.cli --exact --source winget --accept-package-agreements --accept-source-agreements
    if errorlevel 1 (
        echo.
        echo WARNING: Automatic installation did not complete successfully.
        echo You can install GitHub CLI manually from:
        echo https://cli.github.com/
        pause
        exit /b 1
    )

    rem Refresh PATH for this BAT process; winget usually updates only new terminals.
    if exist "%ProgramFiles%\GitHub CLI\gh.exe" set "PATH=%ProgramFiles%\GitHub CLI;%PATH%"
    if exist "%LOCALAPPDATA%\Programs\GitHub CLI\gh.exe" set "PATH=%LOCALAPPDATA%\Programs\GitHub CLI;%PATH%"
)

where gh >nul 2>&1
if errorlevel 1 (
    echo.
    echo GitHub CLI was installed, but this window cannot find gh.exe yet.
    echo Close this window, open a new one, and run this BAT again.
    echo If it still fails, install manually from https://cli.github.com/
    pause
    exit /b 1
)

gh auth status >nul 2>&1
if errorlevel 1 (
    echo GitHub CLI is not signed in. Starting secure browser login...
    gh auth login --hostname github.com --git-protocol https --web
    if errorlevel 1 (
        echo ERROR: GitHub browser login did not complete.
        pause
        exit /b 1
    )
)

gh auth setup-git >nul 2>&1
if errorlevel 1 (
    echo WARNING: Could not configure Git credential helper automatically.
    echo Git push may ask you to authenticate.
)

set "GH_USER="
set "GH_ID="
for /f "delims=" %%A in ('gh api user --jq .login 2^>nul') do set "GH_USER=%%A"
for /f "delims=" %%A in ('gh api user --jq .id 2^>nul') do set "GH_ID=%%A"
if not defined GH_USER (
    echo ERROR: Could not read the signed-in GitHub username.
    pause
    exit /b 1
)

echo.
echo Signed in to GitHub as: %GH_USER%
echo.
set "REPO_NAME=NOVA-Launcher"
set /p "REPO_NAME=Repository name [NOVA-Launcher]: "
if not defined REPO_NAME set "REPO_NAME=NOVA-Launcher"
if not "%REPO_NAME:\=%"=="%REPO_NAME%" goto InvalidRepoName
if not "%REPO_NAME:/=%"=="%REPO_NAME%" goto InvalidRepoName

set "VISIBILITY_FLAG=--public"
set /p "VISIBILITY=Visibility (public/private) [public]: "
if /I "%VISIBILITY%"=="private" set "VISIBILITY_FLAG=--private"
if /I not "%VISIBILITY%"=="" if /I not "%VISIBILITY%"=="public" if /I not "%VISIBILITY%"=="private" goto InvalidVisibility

set "DESCRIPTION=NOVA project repository"
set /p "DESCRIPTION=Repository description [NOVA project repository]: "
if not defined DESCRIPTION set "DESCRIPTION=NOVA project repository"

set "FULL_REPO=%GH_USER%/%REPO_NAME%"
set "TARGET_URL=https://github.com/%FULL_REPO%.git"
echo.
echo Target repository: https://github.com/%FULL_REPO%
echo Local folder:      %CD%
echo.

if not exist ".git" (
    git init
    if errorlevel 1 (
        echo ERROR: Could not initialise Git in this folder.
        pause
        exit /b 1
    )
)

git branch -M main
if errorlevel 1 (
    echo ERROR: Could not set the local branch to main.
    pause
    exit /b 1
)

for /f "delims=" %%A in ('git config user.name 2^>nul') do set "GIT_AUTHOR=%%A"
if not defined GIT_AUTHOR git config user.name "%GH_USER%"
for /f "delims=" %%A in ('git config user.email 2^>nul') do set "GIT_EMAIL=%%A"
if not defined GIT_EMAIL git config user.email "%GH_ID%+%GH_USER%@users.noreply.github.com"

echo Staging files in this folder...
git add -A
if errorlevel 1 (
    echo ERROR: git add failed.
    pause
    exit /b 1
)

echo.
echo Files staged for upload:
git status --short
echo.
echo IMPORTANT: Make sure the list does not contain passwords, API tokens,
echo private keys, .env files, or other confidential information.
set "CONFIRM_FILES="
set /p "CONFIRM_FILES=Publish these files to GitHub? Type Y to continue: "
if /I not "%CONFIRM_FILES%"=="Y" (
    echo Cancelled. Nothing was pushed to GitHub. Staged files remain local.
    pause
    exit /b 0
)

git diff --cached --quiet
if errorlevel 1 (
    git commit -m "Publish project files"
    if errorlevel 1 (
        echo ERROR: Git commit failed.
        pause
        exit /b 1
    )
) else (
    git rev-parse --verify HEAD >nul 2>&1
    if errorlevel 1 (
        echo ERROR: There are no files to commit. Add project files and try again.
        pause
        exit /b 1
    )
)

gh repo view "%FULL_REPO%" --json name --jq .name >nul 2>&1
if errorlevel 1 (
    echo Creating GitHub repository...
    gh repo create "%REPO_NAME%" %VISIBILITY_FLAG% --description "%DESCRIPTION%"
    if errorlevel 1 (
        echo ERROR: GitHub repository creation failed.
        echo Check the GitHub CLI message above. No force-push was attempted.
        pause
        exit /b 1
    )
) else (
    echo Repository already exists. It will be used.
)

git remote get-url origin >nul 2>&1
if errorlevel 1 (
    git remote add origin "%TARGET_URL%"
) else (
    git remote get-url origin | findstr /I /X /C:"%TARGET_URL%" >nul
    if errorlevel 1 (
        echo.
        echo An origin remote is already configured:
        git remote get-url origin
        echo Target origin: %TARGET_URL%
        choice /C YN /N /M "Replace origin with the target repository? (Y/N): "
        if errorlevel 2 (
            echo Cancelled. The existing remote was not changed.
            pause
            exit /b 0
        )
        git remote set-url origin "%TARGET_URL%"
    )
)
if errorlevel 1 (
    echo ERROR: Could not configure the origin remote.
    pause
    exit /b 1
)

echo.
echo Pushing main branch to GitHub...
git push -u origin main
if errorlevel 1 (
    echo ERROR: Push failed. The remote may contain unrelated commits.
    echo This script intentionally does not force-push or overwrite remote history.
    pause
    exit /b 1
)

echo.
echo ================================================
echo SUCCESS! Repository is ready:
echo https://github.com/%FULL_REPO%
echo ================================================
echo.
echo Send this repository URL in ChatGPT. The assistant can inspect it if it is
echo public or the connected GitHub account has permission to access it.
echo.
pause
exit /b 0

:InvalidRepoName
echo ERROR: Use only a repository name, without slashes or folder paths.
pause
exit /b 1

:InvalidVisibility
echo ERROR: Visibility must be public or private.
pause
exit /b 1
```

# 19. ИСПРАВЛЕНИЯ ПОСЛЕ ПЕРВОЙ ПРОВЕРКИ WINDOWS ACTIONS — 2026-12-04

После push версии 0.2.0 commit `b20b290173e3634307a6bec92be8bbcb8a45344d` GitHub Actions run #16 (`47349483133`) запустил установку .NET 10 и UI layout self-test. Checkout и .NET setup прошли успешно; тестовый шаг остановил публикацию из-за двух compile errors:
- `MainForm.Components.cs`: `Control` не имеет свойства `AutoScroll`. Проверку заменили на `parent is ScrollableControl scrollable && scrollable.AutoScroll`.
- `BetaGateForm.Layout.cs`: отсутствовали `using System.Security.Cryptography;` и `using System.Text;` для SHA256, Encoding и CryptographicOperations.

Эти две ошибки исправлены в локальной рабочей копии. Следующий коммит должен включить исправленные файлы и актуальный handoff prompt; после него обязателен новый run с повторным UI self-test и publish. Run #16 не создал EXE artifact, поэтому не считать 0.2.0 собранной на основании run #15.

Текущая версия остаётся самостоятельным NOVA проектом: не копировать Voidstrap UI/code/assets. Безопасные ограничения запуска Roblox и очистки логов остаются прежними.

# 20. ИСПРАВЛЕНИЕ UI LAYOUT SELF-TEST И АДАПТИВНОЙ BETA-КАРТОЧКИ — 2026-12-04

Windows Actions run #17 (`47350172114`) успешно скомпилировал проект, затем self-test выявил 121 overflow-отчёт. Анализ уникальных записей показал две причины:
1. Beta gate при ClientSize 960×600 имел host шириной 411 px, тогда как фиксированная карточка была 414 px — карточка выходила за доступную область на 3 px.
2. Остальные повторяющиеся случаи затрагивали Dock/Fill controls на top bar и карточках: тест измерял невидимые формы до завершения фактического WinForms layout, поэтому оставались временные Bounds (высота 100 px вместо высоты ячейки).

Исправления:
- BetaGateForm.Layout.cs: ширина карточки адаптируется к host: `Math.Min(414, Math.Max(390, host.ClientSize.Width - 16))`; позиция центрируется после изменения размеров.
- UiLayoutSelfTest.cs: test показывает beta gate и MainForm, прокачивает WinForms message queue через `Application.DoEvents()` после показа/смены размера/навигации, вызывает повторный `PerformLayout()` для TableLayoutPanel.
- Проверка по-прежнему покрывает пять основных размеров окна, четыре страницы, возврат на Home и три размера beta gate. Публикация остаётся заблокирована до успешного теста.

На этой точке run #17 не создал EXE artifact. Не выдавать старую сборку за новый выпуск. Следующий коммит должен включить исправленные файлы и актуальный handoff prompt; затем проверить следующий Actions run и его artifact.

# 21. ИСПРАВЛЕНИЕ ОДНОСТРОЧНЫХ TABLELAYOUTPANEL — 2026-12-04

После запуска с показанными окнами beta gate прошёл все три размера, но MainForm всё ещё давал повторяющиеся переполнения. Уникальные записи журнала указывали на однострочные TableLayoutPanel без RowStyle: верхняя панель (brand/tags), запускная панель с кнопкой Roblox, нижняя строка карточки установки и строка выбора параметра внешнего вида. При отсутствии явной строки WinForms оставлял preferred height около 100 px, хотя доступная высота была 52–76 px.

Добавлены RowStyles SizeType.Percent, 100 в:
- MainForm.cs: внутренняя таблица верхней панели и таблица двух badge/pill элементов;
- MainForm.Home.cs: строка кнопки запуска и строка кнопок проверки/сайта;
- MainForm.Settings.cs: строка настройки с описанием и ComboBox.

BetaGate width fix from section 20 is retained. UI self-test still shows forms and processes events before checking geometry. Next Actions run must confirm that MainForm no longer overflows; only then should publish run.

# 22. УСПЕШНАЯ WINDOWS-СБОРКА NOVA LAUNCH CENTER 0.2.0 — 2026-12-04

### GitHub Actions
- Последний функциональный коммит: `5e0468df9cdee26401cd162c328f271d96fa55ee` (`Fix NOVA single-row table layout sizing`).
- GitHub Actions run #19: `47351015183`.
- Workflow `Build NOVA Launcher (Windows)`: conclusion `success`; job `publish` завершился `success`.
- UI layout self-test: **28 passed, 0 failures**.
- Проверены beta gate: 960×600, 1000×640, 1180×760; главное окно и страницы Home, Appearance, Performance, About на 960×650, 1024×700, 1280×800, 1600×900, 1920×1080; после остальных страниц проверен возврат на Home.
- Артефакт ID: `15849108531`, имя `NOVA-Launcher-win-x64`, размер ZIP `51679219` bytes, digest `sha256:5685a898324241f6e3ed2ae4da90284dd992313816b22bfee2fdc51f143bf632`, artifact не expired.
- Run URL: https://github.com/abu600x-create/NOVA-Launcher/actions/runs/47351015183

### Проверка бинарника
- Скачанный artifact содержит `NOVA Launcher.exe`, размер `51679071` bytes.
- SHA-256 EXE: `225e2675e05ce749834cf4e5124eee8320bd0cf2f3fc62d2279aa90c46941177`.
- `file` распознал бинарник как `PE32+ executable for MS Windows 6.00 (GUI), x86-64`, 9 sections; заголовок `MZ`.
- Artifact ZIP integrity test `zipfile.testzip()` вернул `None`.

### Финальный пакет
- Полный пакет 0.2.0: `/mnt/data/NOVA-Launcher-0.2.0-Complete.zip`.
- Пакет должен включать исходники, workflow, README, `.gitignore`, оба BAT-скрипта, этот handoff prompt, `BUILD-REPORT.txt` и `publish/NOVA Launcher.exe` из run #19.
- EXE в пакете должен совпадать с standalone EXE по SHA-256 выше.
- Успешный UI layout self-test — автоматический Windows Forms bounds smoke-test; это не screenshot-тест на разных DPI и не ручной интерактивный runtime-тест на ПК пользователя. Roblox запуск вручную здесь не проверялся.

### Технический scope и авторство
NOVA Launcher 0.2.0 — самостоятельная реализация: свой NOVA Launch Center, собственная WinForms-разметка и компоненты. Код, дизайн, ресурсы и loader Voidstrap не копировались. Запуск Roblox передаётся стандартному `roblox://`; нет DLL injection, client patching, memory writes, anti-cheat bypass или обещания FPS unlock. BETA остаётся локальным демонстрационным ключом, не серверной лицензией.

# 23. ПОЛНЫЙ ПАКЕТ NOVA 0.2.0 СОБРАН И ПРОВЕРЕН — 2026-12-04

- Создан `/mnt/data/NOVA-Launcher-0.2.0-Complete.zip` — полный пакет проекта с исходниками, workflow, README, `.gitignore`, BAT-файлами, BUILD-REPORT и настоящим Windows x64 EXE из Actions run #19.
- ZIP содержит 19 элементов. `zipfile.testzip()` вернул `None`; все ожидаемые файлы присутствуют.
- EXE внутри архива сравнен со standalone `/mnt/data/NOVA-Launcher-0.2.0.exe`; SHA-256 совпадает: `225e2675e05ce749834cf4e5124eee8320bd0cf2f3fc62d2279aa90c46941177`.
- Standalone EXE имеет размер 51,679,071 bytes; тип PE32+ Windows GUI x86-64.
- Обновлённый handoff prompt также включён в ZIP. Пользователю предоставлены отдельные ссылки на ZIP, EXE и этот контекстный файл.
- Проверка относится к Windows Actions runner и автоматическому WinForms layout smoke-test (28 passed, 0 failures). Ручной интерактивный runtime-тест на личном ПК пользователя и ручной фактический запуск Roblox не выполнялись.
- Остаются прежние безопасные ограничения: не использовать код/дизайн/ресурсы Voidstrap; не вмешиваться в Roblox client/process; FPS пункт остаётся рекомендацией штатного меню Roblox.
