# Technoscope vMix Panel · User manual {#baslangic}

Windows 10 / 11 · by Kamil Özgen · Technoscope

![Main window](../ekran/panel-en-acik.png)

## What does it do? {#ne}

A ready-made vMix graphic for live shows with 1 to 6 guests, plus a small program that controls it. The graphic has one camera frame per guest, a name and title strap for each guest, a bottom bar with logo, topic, ticker, clock, date and location, and a LIVE badge and a label at the top.

The graphic is added to vMix as a **Web Browser** input. You type everything in the program; after **Send to air** the graphic in vMix changes in about 1 second. No Reload in vMix, no flicker.

## Quick start {#hizli}

1. Download the zip, unzip it, double-click the exe. No installation needed.
2. On the **vMix** tab, press **…** and choose a folder for the template (e.g. `D:\vMix\Technoscope`). The program installs the template there.
3. Press **Copy vMix address**.
4. In vMix open **Add Input → Web Browser**. Paste the address into **URL**, set **Width 3840**, **Height 2160** (1920 × 1080 in a 1080p project) and press **OK**.
5. On the **Guests** tab choose the number of guests and the layout, type the names and press **Send to air** (F5).

> If Windows shows "unknown publisher": **More info → Run anyway**.

## vMix settings {#vmix}

- **Input type:** Web Browser. Browser Version can stay as it is, leave the CSS box empty.
- **Width / Height:** must match the program's **Resolution**: 3840 × 2160 for 2160p, 1920 × 1080 for 1080p. Change vMix's suggested 4096 to 3840, otherwise the graphic is shifted.
- **Cameras:** put the graphic on the top layer (overlay, or top layer of a Multi View). The camera frames are transparent; place the cameras underneath.
- **Folder:** the URL in vMix and the folder in the program must be the same. If you copy the template elsewhere, the program does not update that copy.
- The fonts (Chakra Petch, Inter) are loaded from the internet. Without internet the graphic uses a Windows font.

## Guests {#konuklar}

- **Guests:** 1 to 6. Changing the number arranges the windows automatically.
- **Preset:** save recurring shows (guests, topic, ticker, colours, logo, layout) under a name and load them again with one click. Details: [Presets](#hazir).
- **Layout, name strap position, name / title size and title position** are set per output on its own tab: [Outputs](#video). The Guests tab only has the number of guests, presets and the names.
- The rows match the windows left to right, top to bottom.
- **Name** and **title** appear exactly as typed (upper or lower case). **Title** is optional.
- If name and title are empty, that guest's strap hides itself. To switch straps on and off one by one, use the [control panel](#companion).
- **Guest list:** save regular guests.
  - **+** saves the row's name and title (updates the title if the name exists).
  - Picking a person writes the name and title into that row.
  - **−** removes the selected person from the list.

## Broadcast details {#yayin}

| Field | Where it appears |
|---|---|
| Topic label | Blue box in the bottom bar (e.g. TOPIC). Hidden when empty. |
| Topic | Large text in the bottom bar. Leading and inner spaces are kept, so you can shift the topic with spaces. With **Centre** ticked the topic is centred; the topic label stays on the left. |
| Ticker | Scrolling line in the bottom bar. Hidden when **Show** is off or it is empty. |
| Ticker speed | Seconds per pass. Smaller = faster. |
| Top label | Label at the top right |
| LIVE badge | Badge with red dot at the top left; text can be changed |
| Clock and date | Bottom right. From the two lists next to it: **1st clock** (this computer or one of 30 countries) and **2nd clock** (none or a country). With two clocks the codes show side by side (e.g. TR 21:00  DE 19:00); the date follows the 1st clock. Daylight saving is automatic. For a place not in the list choose **Custom…**: type a name and pick the GMT offset (no automatic daylight saving there). |
| Location | Under the clock, e.g. LONDON or STUDIO 2 |
| Font | Font of the topic, ticker, top label, LIVE, clock and location: Google Fonts or installed fonts (must be installed on the vMix computer too). |
| Subscribe video | Video that plays in place of the clock (mp4 / webm; green screen becomes transparent). When ticked it plays every N minutes. **▶ Show now** plays it once. **Set up…**: video, size, right / left, up / down, **Loop** and **With sound**. With **Automatically mix audio** on for the vMix input, sound is heard only while that input is on air. |

- **Send to air (F5 or Ctrl+Enter)** sends the changes to vMix.
- **Send automatically on every change** sends half a second after you stop typing. Keep it off if you don't want viewers to see text change letter by letter.
- An orange note at the bottom right means there are unsent changes.
- The date is written in the program's language (Türkçe, English, Deutsch).

## Appearance {#gorunum}

**Colours:** nine colours can be changed separately: accent (corners, clock), frames and lines, bar background, name strap background, name strap stripe, name text, title text, ticker text and LIVE dot.

- Type the colour code (e.g. `#00A8FF`) or click the colour box to pick. An invalid code turns red.
- The darker shades of the bar and strap backgrounds are calculated automatically.
- **Colour template:** save colours, fonts and window frame under a name with **Save…** and bring them back with **Recall**. The 6 templates marked ★ come with the program (Blue = technoscope colours, Red, Green, Purple, Orange, Black-gold) and can't be deleted.

**Window frame:** colour ("Window frame" in the colour list), thickness (0 = no frame) and corner radius (0 = square); corner accents and glow can be switched off. The frame is drawn around the camera, so it stays visible even when the camera layer is on top; camera positions don't change.

**Fonts:** separate fonts for name and title. **Ticker size** scales the ticker in the bottom bar (60–150 %). **Topic text** and **Topic label** scale the topic and the TOPIC label separately (60–250 %). If topic and ticker don't fit the bar together, both shrink proportionally. Name and title size and the strap and title position are set per output (Outputs tab); text too long for the strap is cut with "…".

- Fonts in the list are loaded from the internet (Google Fonts) and support Turkish and German characters.
- You can also type the name of an installed font (e.g. Segoe UI, Bahnschrift). No internet needed then; the font must be installed on the vMix computer.

## Logo {#logo}

Logo and background settings are on the **Appearance** tab, in the section opened with the **Logo and background** button at the top right.

- **technoscope · round** and **technoscope · wide banner** are built into the template.
- **My own logo:** choose a PNG, JPG, WEBP, SVG or GIF with **Choose file…**. A PNG with transparent background works best. Pick **Round** or **Wide** (the program guesses from the image proportions).
- The program copies the logo into the template folder as `ozel_logo`. If you change the same file and send again, the new version appears.

**Reset settings…** (vMix tab) returns the program to its first-run state: guest names and list, broadcast details, colours, logo, template folder, YouTube link, API key, comments and presets are cleared. To keep a backup first, use [Export…](#yedek). Language and theme are kept. Use it before handing the program to someone else or before a screen recording.

**Check for updates** (in the header, next to Contact) looks for a new version while the program is running; if there is one it asks and downloads it.

**Create desktop shortcut** (vMix tab) puts a "Technoscope vMix Panel" shortcut on the desktop, or points an existing one at this version. When the program updates itself, desktop shortcuts open the new version automatically.

**Background** (Appearance tab → **Logo and background**): the graphic's background can be **transparent** (default; vMix shows the inputs below), a **solid colour**, a **two-colour gradient** or an **image**. Click the colour box or type a colour code; clicking a swatch below sets colour 1 (**Shift + click**: gradient colour 2). The image is copied to the template folder as `arka_plan` and covers the screen. Cameras sit above the graphic in vMix, so the background doesn't affect them, and no separate background input is needed. The background is part of presets; exports embed the image.

## YouTube comments {#yorumlar}

![YouTube comments](../ekran/yorumlar-en.png)

See the YouTube comments of your live stream in the program and show the one you pick on the **Question card**. Nothing appears on air unless you show it.

1. On the **YouTube comments** tab paste the stream link into **Live stream link** (e.g. `https://www.youtube.com/live/…` or `https://www.youtube.com/watch?v=…`; the YouTube Studio link works too).
2. Enter the **YouTube API key** once (see below).
3. Press **Get comments**. Comments arrive every 10 seconds, newest on top.
4. Click a comment: the name and text go to the **Question card** section on the right of the same tab, with a preview of the card. Correct it if needed, then press **Show**. **Remove** takes the card off screen.

- **Blank card** clears the boxes; type your own question and press **Show**.
- The ticker can also show **RSS** headlines and **exchange rates** (CBRT: USD, EUR, GBP / TRY and EUR/USD): Broadcast details → **Add to ticker**. Changing the ticker speed no longer restarts it. **Position on screen** (same tab) moves the top label, LIVE badge and location to the top left or top right corner; the clock and date always sit in the bottom bar, on the right. **Extra logo…** (Appearance → Logo and background) places your own logo anywhere; the bar logo stays.
- **Remove from list** (or Delete) hides an unwanted comment from the incoming list.
- Emojis are shown in colour in the list and the preview; the edit box shows them in black and white. YouTube's coloured faces are shown with the program's own drawings in the same colour; the edit box keeps their code (`:face-blue-smiling:`), leave it as is. Other YouTube emojis are replaced by a similar emoji; those without a match are removed.
- When sending from the control panel the original comment is filled in; press **Apply correction** to use the spelling suggestion.
- The longer the ticker, the longer a pass, so the speed stays the same.
- When the stream ends the program says so and stops. Changing language or theme does not stop it.

**How to get an API key** (once, free)

1. Sign in at [console.cloud.google.com](https://console.cloud.google.com) with your Google account and create a **New project** (e.g. *Technoscope vMix*).
2. Under **APIs & Services → Library** find **YouTube Data API v3** and press **Enable**.
3. **APIs & Services → Credentials → Create credentials → API key**. Copy the key (starts with `AIza…`) into the program.
4. Optionally restrict it: **Restrict key → API restrictions → YouTube Data API v3**.

> Quota: YouTube allows 10,000 units a day; asking every 10 seconds lasts about 5.5 hours of streaming. The quota resets at midnight Pacific time. The stream must be public or unlisted; chats of private and members-only streams can't be read.

## Question card {#kart}

Shows a viewer question or your own text in the bottom bar: while the card is on, it takes the place of the topic and the ticker; logo and clock stay. The card never enters the camera area, so it is not hidden under the cameras in vMix. The question shows on up to two lines; long questions get a smaller font automatically. **Text size** (60–200 %) sets the size of the card text, at the bottom bar and in the empty slot of the video output; text that doesn't fit shrinks until it fits. The name appears in the accent colour, the question in the name text colour. YouTube comments carry the YouTube icon, your own texts a **QUESTION** label.

- The question card is on the right of the **YouTube comments** tab (no tab of its own). Click a comment, correct it, press **Show**. For your own question use **Blank card**.
- When **Time on screen** runs out the card closes by itself (0 = stays until you press **Remove card**). The remaining time is shown on the tab.

## Guests + Video {#video}

A second graphic output for guests talking in small windows while a video plays (formerly DSF). The layout follows the number of guests: **1–3 guests** video on the left, guests in one column on the right; **4 guests** video in the middle, 2 guests on each side; **5 guests** 3 on the left, 2 on the right; **6 guests** 3 on each side. The guest columns line up with the top and bottom edge of the video; name straps below the windows. The video is 16:9; guest windows are not, the cameras are cropped at the sides. With 1–3 guests the video is full height. With 4, 5 and 6 guests pick the format under **Windows**: **4:3**, **square** or **full-height video** (largest video, narrow windows). Default: square for 4 guests, 4:3 for 5 and 6. The choice is kept per guest count and shared with the preset outputs.

**Empty slot (5 guests):** choose what fills the free place in the right column under **Empty slot**: **Question card** (the question then shows in this box instead of the bottom bar), **Exchange rates**, **RSS headlines** (next headline every 8 seconds; RSS address on the Broadcast details tab), **Logo** or **Empty**.

- In vMix add a separate **Web Browser** input for each video output; copy its address from the matching small tab on the **Outputs** tab (e.g. **5 guests + video**). Width / Height as the normal input.
- Place the cameras and the video on this input as layers. The values are on the **Guests + Video** tab of the **Window positions…** window; the video area is at the end of the list. The normal layout's values are on the **Normal** tab of the same window.
- The normal layout and its crops do not change.
- **Preset outputs:** small tabs at the top: for 1, 2, 3, 4, 5 and 6 guests one output without and one with video (`&k=3`, `&video&k=3` …). Each has a preview, a layout choice, its vMix and network address (Copy) and a **Manual setup and camera resolutions…** link. Add each as its own Web Browser input in vMix: the **Add to vMix** button does this for you and names the input (e.g. "5 guests + video"); the vMix address is on the **vMix** tab. **Add to vMix** also sends the camera positions: vMix input 1 goes to Layer 1 (guest 1), input 2 to Layer 2 …; in video outputs the input after the last guest is the video. Position, size and crop follow the camera resolution (vMix 27 or later). If you later change the **Windows** format or the layout, the program finds the input with the same name in vMix (e.g. "4 guests + video") and updates the camera layers' position, size and crop without asking. Set the input's Width / Height as for the main input; the guest count is fixed per output. On air just switch inputs in vMix. The video layout now takes up to 6 guests; with "video left" the guest column lines up with the video.
- **1 and 2 guests:** `&k=1`, `&k=2` (with video: `&video&k=1`, `&video&k=2`). With 1 guest there is no window frame: put the camera full screen; strap, bottom bar and clock sit on top.
- On the **1 guest + video** output you can choose the **Name strap** position (below the window or inside the frame) and turn the **Window frame** on or off.
- **Settings per output:** **Name size** and **Title size** (%, e.g. 100 for 3 guests, 85 for 4), **Title position** (below the name or to its right on the same line) and, in outputs without video, **Name strap** (below the window or inside the frame; inside, the frame wraps camera and strap together). Changing the strap position changes the camera windows; the program updates the camera layers of the vMix input with the same name itself. In video outputs the strap is below the window (selectable for 1 guest + video). With the title below the name, **Name ↕** moves only the name and **Title ↕** only the title (pixels; plus up, minus down), **Gap** widens or narrows the space between them and **Left** moves both away from the left edge.
- Names, topic, ticker, clock, LIVE and logo are shared by both outputs.

## Control panel {#tuslar}

Use vMix with on-screen buttons, no Stream Deck needed. Set the buttons up on the **Control panel** tab; they work in a separate window opened with **Open button window**. If this window is open when the program closes, it opens again at the next start.

- **Window:** looks like Elgato's Virtual Stream Deck. Drag it by the gaps between the buttons to any monitor; its place is remembered. The buttons at the top right minimise it (restore it from the taskbar) make it full screen or close it with **×**. Right-click a gap for the menu. It closes together with the panel.
- **Window settings…:** number of columns and rows (up to 50), key size, frame colour, border colour (you can copy and paste the colour code) and thickness, opacity, always on top, show / hide hotkey, hide unused keys, hide on leave or on use. If another program already uses the hotkey, choose a different one.
- **Setting up a button:** click it on the tab and choose its type on the right. **Preview** puts the input in Preview, **Program** cuts the input straight to air, **Function** is either **Key** (turns the input on / off in overlay 1–8) or a transition that takes Preview to air (Cut, Fade, Stinger 1–4, Merge, Wipe…). On a Key button, the text in **Name on button** (Logo, Ad, Live…) replaces KEY 1. Duration is in milliseconds; 0 uses the duration of the same transition button in vMix.
- The **Function** list also has: start / stop **recording** and **streaming**, **fullscreen** on / off, **video** play / pause, restart, loop (choose the input; the play key shows the time left). The strip changes colour while on. If you are streaming but not recording, the record key blinks **NOT REC**. For a stream key choose **All** or **Stream 1–5**. You can give these keys a **name** and a logo. The **Logo** list has YouTube, Facebook, Instagram, Twitch, TikTok, X, Kick and Vimeo built in; **My own picture…** picks any other image. The name appears in the top strip; ON / OFF stays below. On the settings tab you can **drag** a key to another place; drop it on a used key to swap them. To see a key before putting it on air, give a button **Function > Key preview**, choose the key number and input; it is green while shown in Preview. While that key is on air the button says **ON AIR** and does nothing, so it cannot take it off. **Function > Play sound effect**: choose the sound file, the **Sound output** device and the volume. Press to play (key turns red), press again to stop. **Button type > Panel** keys are the program’s own switches: question card, ticker, LIVE, top text, place, clock. **Red** when on, **green** when off. Transition keys (Fade, Wipe…) can use your own picture from the **Logo** list. The key shows the duration; in the key window the **mouse wheel** over it changes it by 100 ms (set the duration to 0 on the settings tab to use vMix’s again). A Preview key turns **green** while its input is in Preview, a Program key **red** while its input is on air; otherwise grey. Record and stream keys are **red** while on and **green** while off. **To start or stop, hold the key for 1 second** (the command is sent when the red bar is full). **Drag an edge or corner** of the window to resize it; the key size (px) is shown while dragging. **Button type > Voicemeeter**: enter the position of the Macro Buttons button (1 = first). The key presses it; the selected one is red, the others green. Behavior can be set to “On / off”. Voicemeeter must run on the same PC. “From Stream Deck” also brings over panel keys, Stream Deck Play Audio keys (file, volume, image) and headphone keys, keeping their positions. Panel keys also cover the subscribe video (play, sound, loop), guest names, presets (hold to load), ticker speed and the empty space. Several **pages** are possible: “+ Add page” / “Delete this page” on the Control panel tab; switch with the numbers at the window’s top left. From Stream Deck adds a new page and deletes nothing. Button names and pictures are read from the Macro Buttons file automatically (if not found, choose it with “Voicemeeter button file…”). **Button type > Page**: a key with a big number jumps to that page; there are also next / previous page keys and one that shows the current page number. **Button type > Live Subtitles**: controls the Technoscope Live Subtitles program (start / stop, spoken and subtitle language, saved setting, bar, text size, position and more). If the program is closed, the Start key opens it. **Button type > Audio device**: selects the Windows microphone or headphones / speaker; the selected one is red, the others green, and a Bluetooth device that is not connected is connected when pressed. **Function > Microphone: audio on / off**: mutes / unmutes one or several vMix inputs (green when on, red when off). **Button type > System**: open an application, file or folder or website, send a keyboard shortcut, type a ready text, and media keys (play / pause, next, previous, volume up / down, mute). Shortcut and text go to the program you are working in; they do not reach programs running as administrator. **From Stream Deck** also brings Stream Deck’s application, folder, website, hotkey, text and page keys; choosing **ALL PAGES** replaces your keys with every page and folder of the backup. **Back up… / Restore…**: all pages of the control panel with pictures, sound effects and opened documents travel in one file (.tpanel). Programs and folders are not inside the file. **Button type > Window placement**: places the foreground window on half or a third of the screen, maximizes it or moves it to your own position; the screen can be chosen. For a custom position press **Take (in 3 s)** and click the window whose place you want. Stream Deck Window Mover keys are converted to these on import.
- **PTZ camera:** choose **PTZ camera: go to preset** in the Function list. Enter the camera IP, the preset number saved in the camera and a name for the button. The command goes straight to the camera over VISCA over IP (no controller or vMix needed). If the button shows **No reply**, change **Connection** and **Port**; if the preset is off by one, enter one less / more.
- **Colours:** the strip on a Key button is red while the input is on air, grey when it is not.
- **Audio bars:** Master, Bus A–G and the audio of any inputs you tick (**Choose inputs…**). Turn the wheel over a bar or drag it; **Ctrl + wheel** is gain (0–24 dB); click the name to mute / unmute. Wheel steps are set on the tab. The choice belongs to the page.
- **Thumbnails** only work when vMix runs on this computer and add some load to vMix; turn them off or choose 5 seconds if you do not need them.
- If you delete an input and add it again with the same name, the button finds it. If two inputs share a name, choose one on the tab.
- **Settings → Web Controller** must be on in vMix; the address is the one on the **vMix** tab. Buttons are included in exports.
- **Presets:** **Update** or **Save as…** also stores the current buttons in the preset; **Load** switches the buttons together with the guests. Window position, size, colours and audio bars stay as they are. A preset without buttons leaves them alone.
- **From backup…:** imports the Preview, Program and Function buttons of the **Kamil vMix Panel** plugin from a Virtual Stream Deck (or Stream Deck) backup, in the same places; they replace the buttons in the window. Panel, audio and other buttons are not imported. The settings of the official vMix plugin are not in the backup.

## Remote control: phone, tablet, Stream Deck {#companion}

The **Remote control** tab has the **Open remote control** button at the top, with the port, command addresses and Companion settings below. Changes are saved automatically. Access from other devices on the network is always on.

**Remote control** (no extra device needed): open `http://localhost:8090/` in a browser (**Remote control** tab → **Open remote control**). On the buttons **red = on air**, **green = off**; tap to toggle. There are buttons for the LIVE badge, top label, location, clock, ticker, question card and presets (name straps are managed in the program). The status refreshes every second; changes made in the program show up too.

The **Show** section has on / off buttons for the LIVE badge, top label, location, clock and date, ticker and question card. The **Texts** section changes the topic label and topic, ticker and its duration, location, top label and LIVE text. A changed field gets a yellow border; **Send texts to air** sends only the changed fields. The **Question card** section sets the question, the asker, the YouTube icon and how long it stays on air; **Show card on air** / **Remove card**. Guest names, colours, fonts, logo and number of guests stay in the program.

The **YouTube comments** section lists incoming comments (newest first): **Show on card** or **Hide**. At the top of the section you can paste the stream link and start or stop fetching with **▶ Get comments** / **■ Stop**. At the bottom of the panel vMix's own web controller appears (address from **vMix address** on the program's **Remote control** tab); use its **Shortcuts** button for vMix shortcuts. The API key is not in the panel; enter it once in the program. On a phone or tablet open the **Remote control** address from the **Network address…** window (same network, program running). Give it only to the person running the show.

**Ready-made file for Stream Deck+:** the program zip contains `Technoscope_vMix_Panel.companionconfig` (in the repository under `companion/`). Made for Bitfocus Companion 4.x / 5.x.

1. Install and start Bitfocus Companion (free). Close the Stream Deck app: only one program can use the Stream Deck at a time.
2. In Companion choose **Import / Export → Import**, pick the file and choose **Full import**. This replaces the buttons, connections and variables in Companion, which is fine on a fresh install. If the Generic HTTP module is missing, install it under **Modules**.
3. In the program, tick **Report status to Companion** on the **Remote control** tab.

Buttons: top row **CANLI** (LIVE), **ÜST YAZI** (top label), **YER** (location), **SAAT** (clock); bottom row **KAYAN YAZI** (ticker), **SORU KARTI** (question card). A button is red while on and green while off; pressing it toggles. If the program is closed or Companion has had no status for 20 seconds, the buttons turn grey.

Dials (left to right; the touch strip shows the current choice):

1. **Preset:** turning moves the selection in the preset list on the **Guests** tab and shows its name; pressing loads that preset and sends it to air. While the selected preset is not loaded yet, the strip and the **Load** button in the program light up orange.
2. **Ticker speed:** turn right for faster, left for slower (2 seconds per click). The strip shows the duration of one pass.
3. (empty: the question dial was removed in v5.4)
4. **Empty space:** picks what the empty space in the 5-guest video layout shows: question card, exchange rates, RSS headlines, logo or nothing.

If the program runs on another computer, replace `localhost` with that computer's IP address in Companion under **Connections → vMixPanel**. If Companion opens on a network address (e.g. `http://192.168.1.10:8000`), enter that address in the program's **Companion address** box, without anything like `/buttons/1` at the end.

With Elgato's own Stream Deck app (no Companion): add the **System → Website** action, URL `http://localhost:8090/abone/ver`, and tick **GET request in background**. Other commands work the same way.

**Stream Deck / Bitfocus Companion** (if you have one):

1. In Companion add a **Generic HTTP** connection with `http://localhost:8090/` as base URL.
2. Give each button a **GET** action with a command. Commands go to air immediately.

| Command | What it does |
|---|---|
| `isimlik/1/gizle`, `isimlik/1/goster`, `isimlik/1/degistir` | Guest 1 strap (1–6): hide, show, toggle |
| `isimlik/hepsi/gizle`, `isimlik/hepsi/goster` | All straps |
| `kart/goster`, `kart/kaldir` | Show the Question card tab text / remove the card. `kart/goster?ad=Anna&metin=Hello` sends text too |
| `canli/degistir` (goster, gizle) | LIVE badge |
| `kayan/degistir` (goster, gizle) | Ticker |
| `hazir/1`, `hazir/Sunday talk` | Load a preset (by number or name) and send to air |
| `hazir/sonraki`, `hazir/onceki`, `hazir/uygula` | Move the selection in the preset list / send the selected preset to air |
| `kayan/hizli`, `kayan/yavas` | Ticker 2 seconds faster / slower |
| `bosyer/sonraki`, `bosyer/onceki` | Change what the empty space in the 5-guest video layout shows |
| `gonder` | Send to air (F5) |
| `abone/ses/degistir` (goster, gizle) | Subscribe video sound on / off |
| `abone/ver` | Play the subscribe video now |
| `abone/dongu/degistir` (goster, gizle) | Subscribe video loop |

- By default only this computer can reach the address. If Companion runs elsewhere, tick **Allow other computers on the network** and use this computer's IP instead of `localhost`; Windows Firewall may ask once.
- If the port is in use, a red note appears; choose another port. The default port is **8090**. 8088 and 8099 are vMix's own ports (Web and TCP API) and cannot be chosen; an old setting of 8099 is moved to 8090 on start, with a one-time note.
- Opening `http://localhost:8090/` in a browser lists all commands as clickable links.

**Stream Deck button colours** (e.g. red while a strap is on air, green when off): the program reports the status to Companion variables on every change. 1 = on / on air, 0 = off.

| Variable | Shows |
|---|---|
| `isimlik1` … `isimlik6` | Whether that guest's strap is on air |
| `canli` | LIVE badge |
| `kayan` | Ticker |
| `kart` | Whether the question card is on air |
| `ust` | Top label |
| `yer` | Location |
| `saat` | Clock |
| `hazirAd`, `kayanSure`, `bosYer` | What the dials show on the strip |
| `nabiz` | Whether the program is running (turns buttons grey) |
| `hazirBekliyor` | Selected preset not loaded yet: 1, loaded: 0 (strip turns orange) |

1. In Companion create these variables once under **Variables → Custom Variables** (start value 0).
2. Set the button background to the "off" colour (e.g. green).
3. Add the Internal feedback that checks a variable's value (**Variable: Check value**): if `$(custom:isimlik1)` = `1`, background red.
4. On the program's **Remote control** tab keep **Report status to Companion** ticked (off by default). The default Companion address is `http://127.0.0.1:8000`; enter its address if Companion runs on another computer.

The window shows the connection status and lists variables missing in Companion. If Companion is closed, the program carries on silently.

**Opening the graphic on another computer** (e.g. vMix runs on a different PC, or to watch on a tablet): the easiest way is the **Network address…** button on the Logo and vMix tab. The program turns on network access if needed (it asks first) and shows two addresses, **For vMix** and **For viewing in a browser**, each with a **Copy** button, ready to paste into an e-mail or message. Manually: the address `http://<this computer's IP>:8090/grafik/?vmix` is at the top of the list on the **Remote control** tab and under the Logo and vMix tab. Paste it as the URL of a **Web Browser** input in vMix on the other computer (Width / Height as the resolution). The graphic updates from this program without any file sharing. To just look at it in a browser, remove `?vmix` at the end. Windows Firewall may ask once; allow it for **Private networks**. The address only works while the program is running.

## Presets {#hazir}

For shows that repeat every week, save all broadcast settings under a name and load them with one click. The list is at the top of the **Guests** tab.

- **Update** overwrites the preset selected in the list with the current settings (asks first); its name and position stay the same. If a setting changes after a preset was loaded, **Update** lights up orange; if the selected preset is not loaded yet, **Load** lights up orange.
- **Save as…** stores the current settings under a new name (e.g. *Sunday talk*). If the name exists, it asks before overwriting.
- Pick one and press **Load** to load it into the form; it goes to air with **Send to air** (F5), or at once if "Send automatically on every change" is on.
- **Delete** removes the selected preset.
- When the program opens, the preset you loaded last is selected.
- A preset contains: guests (number, layout, frame ratio, names and titles), topic label and topic, ticker, top label, LIVE badge, clock and location, colours, logo, fonts and sizes, window frame, name strap position.
- Since v4.1 these are included too: template folder, resolution, camera resolutions, vMix and Companion address, YouTube link, API key and comment settings, remote control settings. A preset stores every setting of the program. Older presets without them leave these settings unchanged. When exporting without the API key, it is removed from the presets as well.
- Stream Deck / Companion: `hazir/1` (position in the list) or `hazir/Sunday talk` (name) loads the preset and sends it to air immediately.

## Export / import settings {#yedek}

On the **vMix** tab, next to **Reset settings…**. For a backup or to move your settings to another computer.

- **Export…** writes all settings, the guest list, presets and your own logos into one `.vmp` file (older `.vgp` files still open). Logos are embedded in the file; no need to copy them separately.
- The YouTube API key is personal and is not written by default. Tick **Include the YouTube API key** in the dialog if you want it. Leave it out if you give the file to someone else.
- **Import…** asks for confirmation, then replaces the current settings, guest list and presets with those in the file. Language and theme stay. If the file has no API key, or its template folder doesn't exist on this computer, the current ones are kept.
- Embedded logos are extracted to `%APPDATA%\Technoscope\Logolar`.
- After importing press **Send to air** (F5); if the name strap position changed, paste the camera values into vMix again.

## Problems {#sorunlar}

**The graphic in vMix does not change.** Do the folder in the program and the URL in vMix point to the same folder? Copy the address again with **Copy vMix address** and compare. Does the bottom right say "Sent"?

From v1.25 the program refreshes an old template on start and the page in vMix reloads itself; with a template from v1.24 or older, do it once by hand. **New features (number of guests, colours) don't show in vMix.** The template in the folder is an older version; the program says so at the bottom right. Press **Install / refresh template** and **Reload** once in vMix.

**The graphic is shifted or cut off.** Width / Height of the vMix input must match the program's resolution (3840 × 2160 or 1920 × 1080). If the size is wrong, a red warning with the input's actual size appears in the middle of the graphic; it disappears once fixed. The note only appears with the address from the program (ending in `?vmix`); to look at the template in Chrome, use **Open in browser**; no warning there. For an input from v1.14 or older, renew the address once with **Copy vMix address**.

**I want to update the template.** From v1.25 this happens by itself: the program refreshes the template on start and the page in vMix reloads itself. Manually: A new program version comes with a new template. Press **Install / refresh template**; names and settings are kept. Then right-click the input in vMix once and choose **Reload**.

**The logo does not appear.** The file may have been moved or deleted; the program shows "File not found". Choose the logo again.

**"Not sent" error.** No write permission for the folder, or the file is open in another program. Choose another folder.

Questions and feedback: the **Contact** link in the header or info@technoscopetv.com
