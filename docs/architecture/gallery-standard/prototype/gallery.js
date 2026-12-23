(() => {
  const root = document.getElementById('reference');
  const db = { ...galleryCatalog, media: galleryMedia, pics: galleryPreviews };
  const data = db.entries;
  const icon = (name) =>
    '<svg aria-hidden="true" class="lucide lucide-' +
    name +
    '" width="16" height="16" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.75" stroke-linecap="round" stroke-linejoin="round">' +
    (galleryIcons[name] || galleryIcons.box) +
    '</svg>';
  const brand = '<img alt="AtomUI OSS" src="' + db.media.wordmark + '">';
  const compactBrand = '<img alt="AtomUI" src="' + db.media.symbol + '">';
  const repositoryLinks = [
    ['GitHub', 'https://github.com/AtomUI/AtomUI', '0 0 1024 1024', 'M511.6 76.3C264.3 76.2 64 276.4 64 523.5 64 718.9 189.3 885 363.8 946c23.5 5.9 19.9-10.8 19.9-22.2v-77.5c-135.7 15.9-141.2-73.9-150.3-88.9C215 726 171.5 718 184.5 703c30.9-15.9 62.4 4 98.9 57.9 26.4 39.1 77.9 32.5 104 26 5.7-23.5 17.9-44.5 34.7-60.8-140.6-25.2-199.2-111-199.2-213 0-49.5 16.3-95 48.3-131.7-20.4-60.5 1.9-112.3 4.9-120 58.1-5.2 118.5 41.6 123.2 45.3 33-8.9 70.7-13.6 112.9-13.6 42.4 0 80.2 4.9 113.5 13.9 11.3-8.6 67.3-48.8 121.3-43.9 2.9 7.7 24.7 58.3 5.5 118 32.4 36.8 48.9 82.7 48.9 132.3 0 102.2-59 188.1-200 212.9a127.5 127.5 0 0 1 38.1 91v112.5c.8 9 0 17.9 15 17.9 177.1-59.7 304.6-227 304.6-424.1 0-247.2-200.4-447.3-447.5-447.3z'],
    ['Gitee', 'https://gitee.com/AtomUI/AtomUI', '0 0 1024 1024', 'M512 1021.72444445A509.72444445 509.72444445 0 1 1 512 2.27555555a509.72444445 509.72444445 0 0 1 0 1019.4488889z m257.99338667-566.37667556H480.54272a25.19495111 25.19495111 0 0 0-25.19495111 25.19495111v62.91456c0 13.90819555 11.28675555 25.19495111 25.12213333 25.19495111h176.21902223c13.98101333 0 25.19495111 11.28675555 25.1949511 25.12213334v12.59747555c0 41.72458667-33.78744889 75.51203555-75.51203555 75.51203555H367.23825778a25.19495111 25.19495111 0 0 1-25.12213333-25.12213333V417.62816c0-41.72458667 33.78744889-75.51203555 75.43921777-75.51203555h352.43804445c13.83537778 0 25.12213333-11.28675555 25.12213333-25.19495112v-62.91456a25.19495111 25.19495111 0 0 0-25.12213333-25.19495111h-352.43804445a188.74368 188.74368 0 0 0-188.74368 188.81649778v352.36522667c0 13.90819555 11.28675555 25.19495111 25.19495111 25.19495111h371.22503112a169.88387555 169.88387555 0 0 0 169.95669333-169.88387556V480.54272a25.19495111 25.19495111 0 0 0-25.19495111-25.19495111z'],
    ['AtomGit', 'https://atomgit.com/AtomUI/AtomUI', '0 0 24 24', 'M15.4791 4.97677C15.6201 4.89789 15.7691 4.8145 15.93 4.72314C15.9494 4.82848 15.9683 4.92046 15.9854 5.00383C16.0157 5.15091 16.0406 5.2719 16.0525 5.39144C16.1479 6.4296 16.6697 7.1933 17.4092 7.36527C18.4908 7.61639 19.5106 7.20133 20.06 6.28555C20.72 5.18673 20.4334 3.84099 19.3097 3.03098C16.1851 0.777435 12.7523 0.155888 9.05448 1.24127C1.08137 3.59371 -1.64675 13.3884 4.01196 19.3949C6.43291 21.9642 9.50695 23.0727 12.9963 22.9889C17.4663 22.8839 20.6857 20.6563 22.7408 16.7954C24.1978 14.0561 22.6139 11.0619 19.5805 10.4396C17.8481 10.0908 16.0765 9.97756 14.3137 10.103C13.7272 10.1594 13.1579 10.3325 12.6394 10.6124C12.0592 10.9135 11.8915 11.5383 11.9565 12.1575C12.0171 12.7217 12.4498 13.0601 12.965 13.1453C14.0024 13.3077 15.0522 13.402 16.1 13.4881C16.4032 13.5136 16.7093 13.5166 17.0149 13.5197C17.4534 13.5241 17.8912 13.5285 18.3187 13.5991C19.5385 13.8007 19.9574 14.7905 19.33 15.8495C19.1763 16.1041 18.9971 16.3424 18.7951 16.5607C17.9745 17.4632 16.9014 18.0981 15.7152 18.3827C13.55 18.9127 11.3827 18.9425 9.22755 18.2617C6.77347 17.4875 5.31042 15.6849 5.25902 13.2584C5.2398 11.7619 5.61972 10.2874 6.35969 8.9865C6.694 8.38013 6.87751 7.75562 6.82593 7.06851C6.80422 6.77557 6.79219 6.48231 6.77927 6.16716C6.77239 5.99944 6.76526 5.82551 6.75628 5.64214C7.00484 5.69431 7.25032 5.76016 7.49161 5.83943C8.43027 6.21622 9.35415 6.38811 10.3702 6.11155C10.9481 5.97335 11.5455 5.93511 12.1363 5.9985C13.0877 6.07606 14.0387 5.84361 14.847 5.33586C15.0488 5.2176 15.2539 5.10279 15.4791 4.97677Z'],
  ].map(([name, url, viewBox, path]) =>
    `<a href="${url}" target="_blank" rel="noopener noreferrer" aria-label="${name}" title="${name}"><svg aria-hidden="true" viewBox="${viewBox}" fill="currentColor"><path d="${path}"/></svg></a>`
  ).join('');
  const logoPath =
    'M57.9,77.3c6.8-3.3,15.5,0.1,19,6.6c15.4,26,30.6,52.1,45.8,78.2c-7.1,0-14.3,0.1-21.3-0.3 c-9.3-16-19-31.8-28.3-47.8c-2.9-5.1-6.6-9.5-9.4-14.6c-10.1,16.3-19.8,32.6-29.8,49c12.8,0,25.7,0,38.6,0c2.7,4.5,5.4,9.1,8,13.6 c-25.4,0-50.8,0-76.2,0c14.9-25.2,30.2-50.2,45.1-75.2C51.5,83.1,53.9,79.1,57.9,77.3L57.9,77.3z';
  // Reproduce AdaptiveLayout slot allocation in DIP for this offline reference.
  const growth = (width, start, end) => Math.max(0, Math.min(width, end) - start);
  function navigation(width, collapsed) {
    const icons = growth(width, 608, 672);
    const extent = icons + (collapsed ? 0 : growth(width, 811, 943));
    return { extent, open: extent >= 44, expanded: extent >= 168 };
  }
  const glyphs = [
    'box',
    'panels-top-left',
    'compass',
    'text-cursor-input',
    'chart-no-axes-combined',
    'message-square-text',
    'shapes',
  ];
  const categories = [
    ['通用', 'General'],
    ['布局', 'Layout'],
    ['导航', 'Navigation'],
    ['数据录入', 'Data entry'],
    ['数据展示', 'Data display'],
    ['反馈', 'Feedback'],
    ['其他', 'Other'],
  ];
  const findPage = (key) => data.find((e) => e[0] === key);
  const designs = ['Ant Design', 'PrimeNG', 'shadcn'];
  const demos = ['Button', 'DataGrid', 'DatePicker', 'ColorPicker', 'ToggleSwitch', 'Modal'];
  const pick = [...demos, 'Slider', 'Avatar', 'Steps'];
  const marks = [
    '<svg viewBox="0 0 24 24" width="16" height="16"><path d="M12 2 2 12l10 10 3-3M12 2l4 4" fill="none" stroke="#2475ff" stroke-width="3" stroke-linejoin="round"/><path d="m18 8 4 4-5 5" fill="none" stroke="#ff455e" stroke-width="3"/><circle cx="12" cy="12" r="3.2" fill="#ff4058"/></svg>',
    '<svg viewBox="0 0 24 24" width="16" height="16"><path d="M2 3 12 6 22 3 19 18 12 22 5 18Z" fill="#10b981"/><path d="m7 9 5 7 5-7" fill="none" stroke="white" stroke-width="2"/></svg>',
    '<svg width="15" height="15" viewBox="0 0 16 16"><path d="M1 14 14 1M8 15l7-7" stroke="currentColor" stroke-linecap="round" stroke-width="2"/></svg>',
  ];
  const escapeHtml = (value) =>
    String(value)
      .replaceAll('&', '&amp;')
      .replaceAll('<', '&lt;')
      .replaceAll('>', '&gt;')
      .replaceAll('"', '&quot;');
  const norm = (s) => s.toLowerCase().replace(/[\s_-]+/gu, '');
  function search(term) {
    const text = norm(term);
    return data
      .map((e) => {
        const terms = [e[2], ...e[2].split('/'), e[3]];
        let score = 3;
        for (const label of terms) {
          const a = norm(label);
          score = Math.min(score, a === text ? 0 : a.startsWith(text) ? 1 : a.includes(text) ? 2 : 3);
        }
        return [score, e];
      })
      .filter((v) => v[0] < 3)
      .sort((a, b) => a[0] - b[0])
      .map((x) => x[1]);
  }
  function artwork(id) {
    const code = `<svg class="hero-art" viewBox="0 0 440 195" preserveAspectRatio="xMidYMid meet" aria-hidden="true">
 <defs>
  <linearGradient id="${id}p" x1="0" y1=".6" x2="1" y2=".18"><stop stop-color="#ffb56a"/><stop offset=".27" stop-color="#ff6550"/><stop offset=".65" stop-color="#ff3641"/><stop offset="1" stop-color="#d70035"/></linearGradient>
  <linearGradient id="${id}e"><stop stop-color="#ee5e3e"/><stop offset=".13" stop-color="#ff9476"/><stop offset=".37" stop-color="#ef2c2c"/><stop offset=".49" stop-color="#ff746b"/><stop offset=".55" stop-color="#ffbbb0"/><stop offset=".62" stop-color="#d71433"/><stop offset=".96" stop-color="#e30034"/><stop offset="1" stop-color="#ff8456"/></linearGradient>
  <linearGradient id="${id}m" x1="0" y1="1" x2=".9" y2=".05"><stop stop-color="#fffef3"/><stop offset=".2" stop-color="#ffb584"/><stop offset=".63" stop-color="#ff3441"/><stop offset="1" stop-color="#ffbb84"/></linearGradient>
  <linearGradient id="${id}b" x1="0" y1="1" x2="1" y2=".1"><stop stop-color="#ffdac5"/><stop offset=".4" stop-color="#fff4e9"/><stop offset=".65" stop-color="#ff6d67"/><stop offset="1" stop-color="#fff4e4"/></linearGradient>
  <linearGradient id="${id}shine" x1="0" y1=".4" x2=".5" y2="1"><stop stop-color="#fff9dd"/><stop offset=".48" stop-color="#ff807388"/><stop offset="1" stop-color="#ffe9ba"/></linearGradient>
  <radialGradient id="${id}ball" cx=".27" cy=".2" r=".85"><stop stop-color="#fff8e6"/><stop offset=".19" stop-color="#ffad82"/><stop offset=".52" stop-color="#ff4848"/><stop offset=".8" stop-color="#d90c3a"/><stop offset="1" stop-color="#ffac6d"/></radialGradient>
  <radialGradient id="${id}pearl" cx=".3" cy=".2" r=".85"><stop stop-color="#fff"/><stop offset=".45" stop-color="#fffaf5"/><stop offset=".82" stop-color="#ffad97"/><stop offset="1" stop-color="#fff5df"/></radialGradient>
  <pattern id="${id}lines" width="62" height="32" patternUnits="userSpaceOnUse"><path d="M0 16 31 32 62 16 31 0Z" stroke="#e96b51" fill="none" stroke-width=".6" opacity=".34"/></pattern>
  <linearGradient id="${id}fade"><stop stop-color="white" stop-opacity="0"/><stop offset=".4" stop-color="white" stop-opacity=".65"/><stop offset="1" stop-color="white"/></linearGradient>
  <mask id="${id}mask"><rect width="440" height="195" fill="url(#${id}fade)"/></mask>
  <filter id="${id}blur" x="-60%" y="-120%" width="220%" height="340%"><feGaussianBlur stdDeviation="12"/></filter>
  <path id="${id}face" d="M-101 -3Q-115 -11 -97 -19L-8 -56Q5 -62 20 -54L105 -8Q120 0 102 9L12 53Q-3 60 -19 51Z"/>
  <path id="${id}wall" d="M-108 -11Q-109 -6 -101 -3L-19 51Q-3 60 12 53L102 9Q112 4 112 0V10Q112 15 102 19L12 63Q-3 70 -19 61L-101 7Q-108 3 -108 0Z"/>
  <path id="${id}mark" d="${logoPath}" transform="matrix(.84 .48 -.76 .36 37 -74)"/>
 </defs>
 <rect width="440" height="195" fill="url(#${id}lines)" mask="url(#${id}mask)"/>
 <g fill="none" stroke="#ff815e" stroke-width=".8"><ellipse cx="246" cy="108" rx="187" ry="52" transform="rotate(-18 246 108)" opacity=".57" stroke-dasharray="3 4"/><ellipse cx="246" cy="101" rx="166" ry="78" transform="rotate(16 246 101)" stroke="white" opacity=".85"/></g>
 <ellipse cx="245" cy="148" rx="97" ry="26" fill="#bc2331" opacity=".29" filter="url(#${id}blur)"/>
 <g transform="translate(245 119)"><use href="#${id}wall" fill="url(#${id}b)" stroke="#fff2e9"/><use href="#${id}face" fill="url(#${id}b)" stroke="#fff9eb" stroke-width="2"/></g>
 <g transform="translate(245 94)"><use href="#${id}wall" fill="url(#${id}e)" opacity=".77"/><use href="#${id}face" fill="url(#${id}m)" stroke="#ffe7cf" stroke-width="1.8"/></g>
 <g transform="translate(245 69)"><use href="#${id}wall" fill="url(#${id}e)"/><use href="#${id}face" fill="url(#${id}p)" stroke="url(#${id}shine)" stroke-width="1.7"/>
 <path d="M-92 -17 -3 -53Q8 -58 21 -50L95 -11" fill="none" stroke="#fff4e6" opacity=".6"/>
 <use href="#${id}mark" fill="#b71524" transform="translate(0 5)" opacity=".45"/>
 <use href="#${id}mark" fill="#ffd3b6" transform="translate(0 3)"/><use href="#${id}mark" fill="#ffe5d9" transform="translate(0 1.6)"/><use href="#${id}mark" fill="#fffdf8"/>
 </g>
 <g fill="url(#${id}ball)"><circle cx="103" cy="102" r="14"/><circle cx="380" cy="31" r="8"/></g>
 <circle cx="371" cy="140" r="19" fill="url(#${id}pearl)"/><circle cx="142" cy="33" r="6" fill="url(#${id}pearl)"/>
 <path d="M66 153Q103 196 279 145T423 48" fill="none" stroke="#fff" stroke-width="1.2" opacity=".85"/>
 <g stroke="#ff7156" stroke-width="1.2"><path d="M111 158h9m-4.5-4.5v9M352 65h8m-4-4v8M198 13h6m-3-3v6"/></g>
 </svg>`;
    return code;
  }

  function originalPreview(key, index, dark) {
    const slot = db.index[key][index + (dark ? 3 : 0)];
    // The bundled WebP captures contain two source pixels per DIP, regardless of display scale.
    return `<img class="rendered" srcset="${db.pics[slot]} 2x" draggable="false" alt="" />`;
  }
  function art(e, mode) {
    const n = data.indexOf(e),
      key = e[0];
    const a = ['#236afb', '#7661ef', '#f25e48', '#da55a2', '#0cb595', '#e99a28'];
    const c = a[(pick.includes(key) ? pick.indexOf(key) : n) % 6];
    const wash = `color-mix(in srgb,${c} ${mode === 'dark' ? 12 : 9}%,var(--paper))`;
    const slot = db.concepts[key][mode === 'dark' ? 1 : 0];
    const preview = `<img class="rendered" src="${db.pics[slot]}" width="208" height="104" draggable="false" alt="" />`;
    return `<div class="art original" data-key="${key}" style="--wash:${wash}">${preview}</div>`;
  }

  // Presets describe reproducible starting points. Navigation inside the window is independent.
  const scenes = {
    overview: { title: '概览与安装', page: 'overview', rules: 'G04' },
    catalog: { title: '组件图鉴', page: 'home', rules: 'G01 · G05 · G20' },
    community: { title: '社区与支持', page: 'community', rules: 'G10' },
    rows: { title: '按钮 · 混合分栏', page: 'Button', focus: false, width: 1242, rules: 'G06 · G16 · G21 · G22 · G24' },
    focus: { title: '间距 · 右侧目录', page: 'SpaceShowCase', width: 984, rules: 'G07 · G11 · G16' },
    compact: { title: '紧凑 · 图标栏', page: 'SpaceShowCase', width: 761, rules: 'G02 · G07' },
    narrow: { title: '窄窗 · 临时导航', page: 'SpaceShowCase', width: 520, rules: 'G02 · G12' },
    wide: { title: '数据表格 · 宽预览', page: 'DataGrid', width: 1242, rules: 'G07 · G08 · G16' },
    adaptive: {
      title: '自适应分栏 · 通栏',
      page: 'AdaptiveLayoutShowCase',
      focus: false,
      width: 1242,
      rules: 'G06',
    },
    combo: { title: '组合框 · 交互与源码', page: 'ComboBox', example: 3, width: 1100, rules: 'G08 · G12 · G17 · G18 · G19' },
    parts: { title: '组合框 · 语义部件', page: 'ComboBox', tab: 'parts', part: 10, width: 1100, rules: 'G09' },
    grid: {
      title: '栅格布局 · 英文导航',
      page: 'GridShowCase',
      en: true,
      width: 1242,
      platform: 'win',
      rules: 'G01 · G03 · G11',
    },
  };
  // Keep English headings paired with the same AXAML and declaration index.
  const englishCases = {};
  for (const [key, [intro, labels]] of Object.entries(db.english)) {
    const [meta, items, parts] = db.cases[key];
    englishCases[key] = [
      [intro, ...meta.slice(1)],
      items.map((item, index) => [...labels[index], ...item.slice(2)]),
      parts,
    ];
  }
  const picker = document.getElementById('scene');
  const hash = location.hash.slice(1);
  const sceneKey = Object.hasOwn(scenes, hash) ? hash : 'overview';
  const scene = scenes[sceneKey];
  for (const [key, v] of Object.entries(scenes)) picker.add(new Option(v.title, key));
  picker.value = sceneKey;
  picker.onchange = () => {
    location.hash = picker.value;
  };
  window.addEventListener('hashchange', () => location.reload());
  document.getElementById('restart').onclick = () => location.reload();
  document.getElementById('requirements').textContent = scene.rules;
  document.title = scene.title + ' · ' + document.title;
  function build(app, id) {
    const defaults = () => ({
      page: scene.page,
      example: scene.example ?? 0,
      part: scene.part ?? 0,
      focus: scene.focus ?? true,
      stack: false,
      en: !!scene.en,
      mode: 'light',
      design: 0,
      docLocale: '',
      installKind: 0,
      all: false,
      opened: findPage(scene.page) ? [findPage(scene.page)[1]] : [],
      hidden: false,
      tab: scene.tab ?? 'demo',
      accent: null,
    });

    const s = defaults(),
      look = { radius: 13, custom: '#df3639', cats: true, poster: 56 };
    const $ = (sel) => app.querySelector(sel),
      $$ = (sel) => [...app.querySelectorAll(sel)];
    const t = (z, en) => (s.en ? en : z),
      cat = (k) => categories[k][+s.en],
      current = () => findPage(s.page);
    const container = app.parentElement;
    const controls = document.createElement('div'),
      stage = document.createElement('div');
    controls.className = 'au-measure';
    stage.className = 'au-stage';
    controls.innerHTML = `<label class="au-platform">${icon('monitor')}<select aria-label="预览操作系统"><option value="mac">macOS</option><option value="win">Windows</option><option value="linux">Linux · X11</option><option value="wayland">Linux · Wayland</option></select></label>
 <input type="range" min="520" max="1300" step="1" aria-label="模拟窗口宽度" value="761"><output>761 DIP</output>
 <div class="au-modes">${[
   [1300, '宽屏'],
   [761, '紧凑'],
   [520, '窄窗'],
   [0, '自适应'],
 ]
   .map((pair) => `<button type="button" data-dip="${pair[0]}">${pair[1]}</button>`)
   .join('')}</div>`;
    container.prepend(controls);
    container.append(stage);
    stage.append(app);
    const grip = document.createElement('div'),
      reopen = document.createElement('button');
    grip.className = 'au-grip';
    grip.setAttribute('aria-hidden', 'true');
    reopen.className = 'au-reopen';
    reopen.type = 'button';
    reopen.hidden = true;
    stage.append(grip, reopen);
    const slider = controls.querySelector('input'),
      osPick = controls.querySelector('select');

    let preferred = scene.width ?? 0,
      width = 761,
      navPane = null;
    let windowMode = 'normal',
      pinned = false,
      windowX = 0,
      scale = 1,
      platform = scene.platform ?? 'mac',
      moving = null;
    osPick.value = platform;
    const small = () => !navPane?.expanded || s.hidden;
    const capWidth = () => Math.max(520, Math.min(1300, container.clientWidth - 2));
    function positionWindow() {
      const maxOffset = Math.max(0, stage.clientWidth - (width + 2) * scale);
      windowX = Math.min(Math.max(0, windowX), maxOffset);
      app.style.marginLeft = windowX / scale + 'px';
      grip.style.left = Math.min(stage.clientWidth - 7, windowX + (width + 2) * scale) + 'px';
    }
    function measure() {
      const available = container.clientWidth;
      if (!available) return;
      const prev = small(),
        max = capWidth(),
        filled = windowMode !== 'normal';
      width = filled ? Math.max(520, available - 2) : preferred || max;
      scale = Math.min(1, available / (width + 2));
      app.style.width = width + 2 + 'px';

      app.style.zoom = scale;
      stage.style.height = Math.ceil(720 * scale) + 'px';
      app.dataset.os = platform;
      app.dataset.window = windowMode;
      grip.hidden = filled || !windowSettings.resize || app.hidden || available <= 522;
      if (filled) windowX = 0;
      positionWindow();
      slider.max = Math.max(1300, width);
      slider.value = width;
      slider.disabled = false;
      controls.querySelector('output').textContent = width + ' DIP';
      controls
        .querySelectorAll('[data-dip]')
        .forEach((n) => n.setAttribute('aria-pressed', String(+n.dataset.dip === (filled ? 0 : preferred))));
      navPane = navigation(width, s.hidden);
      if ($('.workspace')) {
        if (!small()) mobile = false;
        else if (!prev && app.ownerDocument.activeElement === $('.find input')) mobile = true;
        $('.workspace').classList.toggle('mobile-open', mobile);
        syncPanes();
      }
    }
    // Each 222 DIP illustration panel has two 1 DIP card borders.
    function layoutCatalog() {
      const grid = $('.tilegrid');
      if (!grid) return;
      const style = getComputedStyle(grid);
      const gap = parseFloat(style.columnGap);
      const fit = Math.floor((grid.clientWidth + gap) / (224 + gap));
      const columns = Math.max(1, Math.min(grid.children.length, Number(style.getPropertyValue('--column-limit')), fit));
      grid.style.gridTemplateColumns = `repeat(${columns}, minmax(0, 1fr))`;
    }

    function syncPanes() {
      navPane = navigation(width, s.hidden);
      const before = document.activeElement;
      const status = !small() ? 'full' : navPane.open ? 'rail' : 'off';
      app.style.setProperty('--allocated', navPane.extent + 'px');
      app.dataset.labels = String(navPane.extent >= 96);
      app.dataset.nav = status;
      const rail = $('.au-rail');
      if (rail) {
        rail.hidden = status !== 'rail';
        rail.inert = mobile;
      }
      const nav = $('aside');
      if (nav) nav.inert = small() && !mobile;
      if ((nav?.contains(before) && nav.inert) || (rail?.contains(before) && rail.hidden))
        $('.sideaction')?.focus({ preventScroll: true });
      if ($('.sideaction')) $('.sideaction').setAttribute('aria-expanded', String(status === 'full' || mobile));
      layoutCatalog();
      layoutExamples();
      const measures = [
        ['W', width],
        ['N', navPane.extent],
        ['C', $('.content-slot')?.offsetWidth],
        ['B', $('.guide.overview')?.clientWidth],
        ['E', $('.showroom')?.clientWidth],
        ['D', $('.examplesGrid')?.clientWidth],
        ['V', $('.focus-demo')?.offsetWidth],
        ['R', $('.focusShell') ? Number($('.showroom').dataset.indexWidth) : undefined],
      ];
      document.getElementById('metrics').textContent =
        measures
          .filter(([, value]) => value != null)
          .map(([name, value]) => name + ' ' + value)
          .join('  ·  ') +
        ' DIP' +
        (scale < 1 ? '   /   显示 ' + Math.round(scale * 100) + '%' : '');
      placeMenu();
    }
    function resizeTo(target) {
      const wasFilled = windowMode !== 'normal';
      if (app.hidden) {
        app.hidden = false;
        reopen.hidden = true;
      }

      windowMode = 'normal';
      preferred = target;
      if (wasFilled) updateChrome();
      measure();
    }
    slider.oninput = (ev) => resizeTo(+ev.target.value);
    controls
      .querySelectorAll('[data-dip]')
      .forEach((button) => (button.onclick = () => resizeTo(+button.dataset.dip)));
    osPick.onchange = () => {
      platform = osPick.value;
      if (platform === 'wayland') pinned = false;
      updateChrome();
      measure();
    };
    let resizing = null;
    grip.onpointerdown = (ev) => {
      if (ev.button !== 0) return;
      ev.preventDefault();
      if (grip.setPointerCapture && ev.pointerId !== undefined)
        try {
          grip.setPointerCapture(ev.pointerId);
        } catch {}
      resizing = { x: ev.clientX, width, scale };
      stage.classList.add('resizing');
    };
    const trackWidth = (ev) => {
      if (!resizing) return;
      const stop = Math.min(1300, Math.round((stage.clientWidth - windowX) / resizing.scale) - 2);
      const w = Math.max(
        520,
        Math.min(stop, Math.round(resizing.width + (ev.clientX - resizing.x) / resizing.scale)),
      );
      resizeTo(w);
    };
    function releaseResize() {
      resizing = null;
      stage.classList.remove('resizing');
    }
    stage.addEventListener('pointermove', trackWidth);
    grip.onlostpointercapture = releaseResize;
    document.addEventListener('pointerup', releaseResize);
    document.addEventListener('pointercancel', releaseResize);
    reopen.onclick = () => {
      app.hidden = false;
      reopen.hidden = true;
      measure();
      $('.sideaction')?.focus({ preventScroll: true });
    };
    const action = (a, label, cls = '', attrs = '') =>
      `<button type="button" data-act="${a}" class="${cls}" ${attrs}>${label}</button>`;
    const ib = (a, g, desc, cls = '') =>
      action(a, icon(g), 'icon ' + cls, `aria-label="${desc}" title="${desc}"`);

    const group = () => (s.page.startsWith('g:') ? Number(s.page.slice(2)) : -1);
    const heading = () =>
      s.page === 'overview'
        ? t('概览', 'Overview')
        : s.page === 'community'
          ? t('社区', 'Community')
          : current()
            ? current()[2]
            : group() >= 0
              ? cat(group())
              : t('组件图鉴', 'Components');
    let mobile = false,
      q = '',
      active = 0,
      matches = [],
      composing = false,
      timer,
      dialogOrigin, zoomOrigin, catalogOrigin, browsePosition;
    const windowSettings = { pin: true, full: true, min: true, max: true, move: true, resize: true };
    measure();
    const tint = () => s.accent || ['#236aff', '#0baa83', s.mode === 'dark' ? '#e5e7ed' : '#27282e'][s.design];
    function theme() {
      const mode = s.mode,
        d = mode === 'dark';
      app.dataset.mode = mode;
      app.style.colorScheme = mode;
      app.style.setProperty('--rad', look.radius + 'px');
      app.style.setProperty('--poster-width', look.poster + '%');

      app.style.setProperty('--accent', d ? '#ff7474' : look.custom);
      app.style.setProperty('--demo', tint());
      app.style.setProperty('--db', ['6px', '9px', '5px'][s.design]);
      app.style.setProperty('--dt', d && s.design === 2 && !s.accent ? '#19191d' : 'white');
    }
    function toast(msg) {
      clearTimeout(timer);
      $('.toast').textContent = msg;
      timer = setTimeout(() => {
        if ($('.toast')) $('.toast').textContent = '';
      }, 2050);
    }
    function queryBar() {
      return `<label class="find">${icon('search')}<input aria-label="${t('搜索组件', 'Search components')}" placeholder="${t('搜索组件', 'Search')}" autocomplete="off" spellcheck="false" role="combobox" aria-expanded="false" aria-controls="${id}nav" value="${escapeHtml(q)}"><kbd>${platform === 'mac' ? '⌘ K' : 'Ctrl K'}</kbd>${ib('clear', 'x', t('清空', 'Clear'), 'clear')}</label>`;
    }
    function titleBar() {
      const mac = platform === 'mac',
        full = windowMode === 'full',
        max = windowMode === 'max';
      const cap = (key, g, desc, flag = '') =>
        action(
          'win:' + key,
          icon(g),
          'caption ' + key + ' ' + flag,
          `aria-label="${desc}" title="${desc}" ${key === 'pin' ? 'aria-pressed="' + pinned + '"' : ''} ${flag ? 'disabled' : ''}`,
        );
      const osButtons = mac
        ? `<div class="traffic">
    ${cap('close', 'x', t('关闭窗口', 'Close window'))}
    ${cap('min', 'minus', t('最小化', 'Minimize'), !windowSettings.min || full ? 'unavailable' : '')}
    ${cap('full', full ? 'minimize' : 'maximize', full ? t('退出全屏', 'Exit full screen') : t('全屏', 'Full screen'), !windowSettings.full ? 'unavailable' : '')}
   </div>`
        : '';
      const pin =
        platform !== 'wayland' && windowSettings.pin
          ? cap(
              'pin',
              pinned ? 'pin-off' : 'pin',
              pinned ? t('取消置顶', 'Unpin') : t('窗口置顶', 'Always on top'),
            )
          : '';
      const captionGroup = mac
        ? pin
        : (windowSettings.full && !max
            ? cap(
                'full',
                full ? 'minimize' : 'maximize',
                full ? t('退出全屏', 'Exit full screen') : t('全屏', 'Full screen'),
              )
            : '') +
          pin +
          (!full && windowSettings.min ? cap('min', 'minus', t('最小化', 'Minimize')) : '') +
          (!full && windowSettings.max
            ? cap(
                'max',
                max ? 'copy' : 'square',
                max ? t('还原窗口', 'Restore window') : t('最大化', 'Maximize'),
              )
            : '') +
          cap('close', 'x', t('关闭窗口', 'Close window'));
      const title =
        s.page === 'home'
          ? 'AtomUI Gallery'
          : escapeHtml(heading()) + '<span class="title-suffix"> — AtomUI Gallery</span>';
      const menuItem = (key, glyph, label, hint = '') =>
        action(key, icon(glyph) + '<span class="grow">' + label + '</span>' + hint, 'menu-entry');
      return `<div class="leading">
   ${osButtons}
   ${action('side', icon('panel-left') + compactBrand, 'icon sideaction', `aria-label="${t('切换侧栏', 'Toggle sidebar')}" title="${t('切换侧栏', 'Toggle sidebar')}"`)}
   <div class="main-menu">
    ${action('menu', icon('ellipsis'), 'icon menu-key', `aria-expanded="false" aria-label="${t('应用菜单', 'App menu')}" title="${t('应用菜单', 'App menu')}"`)}
    <div class="window-menu" hidden>
     ${menuItem('search', 'search', t('搜索组件', 'Search components'), '<kbd>' + (mac ? '⌘ K' : 'Ctrl K') + '</kbd>')}
     ${menuItem('windowPrefs', 'panels-top-left', t('窗口选项', 'Window options'), icon('chevron-right'))}
     ${menuItem('settings', 'palette', t('主题设置', 'Themes'), icon('chevron-right'))}
     ${menuItem('language', 'languages', t('界面语言', 'Language'), s.en ? 'English' : '简体中文')}
     ${menuItem('direction', 'arrow-left-right', t('布局方向', 'Layout direction'), app.dataset.rtl === 'yes' ? 'RTL' : 'LTR')}
     <hr>${menuItem('overview', 'house', t('概览', 'Overview'))}${menuItem('community', 'users', t('社区', 'Community'))}
    </div>
   </div>
  </div>
  <div class="title-drag"><span>${title}</span></div>
  <div class="trailing">
   <div class="tools">
    ${ib('search', 'search', t('搜索', 'Search'), 'compact')}
    <div class="chooser">${action('design', marks[s.design] + '<span>' + designs[s.design] + '</span>' + icon('chevron-down'), 'design', 'aria-label="' + t('设计语言', 'Design language') + '" aria-expanded="false"')}
     <div class="pop" hidden>${designs.map((x, j) => action('choose:' + j, marks[j] + '<span class="grow">' + x + '</span>' + (j === s.design ? icon('check') : ''), 'row')).join('')}</div>
    </div>
    ${ib('language', 'languages', t('Switch to English', '切换到中文'), 'optional')}
    ${ib('appearance', s.mode === 'light' ? 'moon' : 'sun', t('切换明暗', 'Toggle appearance'))}
   </div>
   ${captionGroup ? '<span class="rule"></span><div class="captions">' + captionGroup + '</div>' : ''}
  </div>`;
    }
    function updateChrome() {
      if (!$('.toolbar')) return;
      $('.toolbar').innerHTML = titleBar();
      $('.toolbar').classList.remove('revealed');
      $('.find kbd').textContent = platform === 'mac' ? '⌘ K' : 'Ctrl K';
    }
    function windowAction(key) {
      if (key === 'close' || key === 'min') {
        if (key === 'min' && (!windowSettings.min || windowMode === 'full')) return;
        if (key === 'close') {
          windowMode = 'normal';
          pinned = false;
          updateChrome();
        }
        reopen.innerHTML =
          compactBrand +
          (key === 'close'
            ? t('重新打开 Gallery', 'Reopen Gallery')
            : t('恢复 Gallery 窗口', 'Restore Gallery'));
        app.hidden = true;
        grip.hidden = true;
        reopen.hidden = false;
        reopen.focus({ preventScroll: true });
        return;
      }
      if (key === 'pin') pinned = !pinned;
      if (key === 'max' && windowSettings.max && windowMode !== 'full')
        windowMode = windowMode === 'max' ? 'normal' : 'max';
      if (key === 'full' && windowSettings.full) windowMode = windowMode === 'full' ? 'normal' : 'full';
      if (key === 'exit') windowMode = 'normal';
      updateChrome();
      measure();
      if (key === 'pin') toast(pinned ? t('窗口已置顶', 'Pinned') : t('已取消置顶', 'Unpinned'));
    }
    function windowPrefs() {
      const opts = [
        ['full', '全屏', 'Full screen'],
        ['pin', '置顶', 'Pin'],
        ['min', '最小化', 'Minimize'],
        ['max', '最大化', 'Maximize'],
        ['move', '允许移动', 'Allow moving'],
        ['resize', '允许调整大小', 'Allow resizing'],
      ];
      dialog(
        t('窗口选项', 'Window options'),
        opts
          .filter(([k]) => k !== 'pin' || platform !== 'wayland')
          .map(
            ([k, zh, en]) =>
              `<label class="row spread" style="margin:14px 0">${t(zh, en)}<input type="checkbox" class="toggle" data-wpref="${k}" ${windowSettings[k] ? 'checked' : ''}></label>`,
          )
          .join('') +
          '<div class="row" style="justify-content:end;margin-top:20px">' +
          action('dismiss', t('完成', 'Done'), 'primary') +
          '</div>',
      );
    }
    function frame() {
      app.lang = s.en ? 'en' : 'zh-CN';
      theme();
      app.innerHTML = `<div class="reveal-edge"></div><header class="toolbar">${titleBar()}</header>
  <div class="workspace${mobile ? ' mobile-open' : ''}">
   <div class="au-rail" hidden><div class="rail-items scroll">${action('side', compactBrand, 'rail-brand', `aria-label="${t('打开导航', 'Open navigation')}"`)}${action('search', icon('search'), 'icon rail-find', `aria-label="${t('搜索', 'Search')}"`)}${ib('overview', 'house', t('概览', 'Overview'), s.page === 'overview' ? 'on' : '')}${ib('home', 'layout-grid', t('组件图鉴', 'Components'), s.page === 'home' ? 'on' : '')}${ib('community', 'users', t('社区', 'Community'), s.page === 'community' ? 'on' : '')}<span></span>${categories.map((v, k) => ib('cat:' + k, glyphs[k], cat(k), group() === k || current()?.[1] === k ? 'on' : '')).join('')}</div>
   <div class="repository-links">${repositoryLinks}</div></div>
   <button class="close-nav" data-act="side" aria-label="${t('关闭导航', 'Close navigation')}"></button>
   <aside>
   ${action('home', brand, 'brand-wide', 'aria-label="AtomUI Gallery"')}
   ${queryBar()}
   <div class="navitems scroll" id="${id}nav"></div>
   <div class="navfoot">
   <div class="mono" dir="ltr">v${db.version}</div>
   <div class="repository-links">${repositoryLinks}</div>
   </div></aside>
   <div class="content-slot"><main class="panel scroll"></main></div>
  </div>
  <div class="modal-slot"></div><div class="toast" role="status"></div>`;
      syncPanes();
      bindSearch();
      nav();
      view();
    }
    function navbutton(a, g, text, selected, tail = '') {
      return action(
        a,
        icon(g) + '<span>' + text + '</span>' + (tail ? '<span class="chev">' + tail + '</span>' : ''),
        'navbutton' + (selected ? ' cur' : ''),
        selected ? 'aria-current="page"' : '',
      );
    }
    function navEntry(e, index) {
      const name = escapeHtml(t(e[3], e[2]));
      const activePage = s.page === e[0],
        hit = index !== undefined;
      const attrs = hit
        ? `id="${id}hit${index}" role="option" aria-selected="${index === active}"`
        : activePage
          ? 'aria-current="page"'
          : '';
      return action(
        'go:' + e[0],
        `<span class="nav-name">${name}</span>` + (hit ? icon('corner-down-left') : ''),
        hit ? 'searchitem' : 'navbutton subnav' + (activePage ? ' cur' : ''),
        attrs,
      );
    }
    function navHint(ev) {
      const button = ev.target.closest('.subnav,.searchitem');
      if (!button) return;
      const text = button.querySelector('.nav-name');
      if (text.scrollWidth > text.clientWidth) button.title = text.textContent;
      else button.removeAttribute('title');
    }
    app.addEventListener('pointerover', navHint, true);
    app.addEventListener('focusin', navHint, true);
    function nav() {
      const list = $('.navitems'),
        input = $('.find input'),
        on = !!norm(q);
      list.lang = t('zh-CN', 'en');
      $('.clear').hidden = !q;
      $('.find kbd').hidden = !!q;
      input.setAttribute('aria-expanded', String(on));
      input.removeAttribute('aria-activedescendant');
      list.setAttribute('role', on ? 'listbox' : 'navigation');
      if (on) {
        matches = search(q);
        active = Math.min(active, Math.max(0, matches.length - 1));
        list.innerHTML =
          `<div class="row spread muted small" style="padding:6px 8px 9px" aria-live="polite">${t('搜索结果', 'Results')}<span>${matches.length}</span></div>` +
          (matches.length
            ? matches.map((e, j) => navEntry(e, j)).join('')
            : `<div class="cover small">${icon('search-x')}${t('未找到组件', 'No results')}</div>`);
        highlight();
        return;
      }
      matches = [];
      list.innerHTML =
        navbutton('overview', 'house', t('概览', 'Overview'), s.page === 'overview') +
        navbutton('home', 'layout-grid', t('组件图鉴', 'Components'), s.page === 'home') +
        navbutton('community', 'users', t('社区', 'Community'), s.page === 'community') +
        `<div class="navcaption">${t('组件分类', 'CATEGORIES')}<span class="mono">80</span></div>` +
        categories
          .map((g, i) => {
            const expanded = s.opened.includes(i),
              pages = data.filter((e) => e[1] === i);
            return (
              navbutton(
                'group:' + i,
                glyphs[i],
                cat(i),
                group() === i,
                (look.cats ? String(pages.length) : '') + icon(expanded ? 'chevron-down' : 'chevron-right'),
              ) + (expanded ? `<div class="nested">${pages.map((e) => navEntry(e)).join('')}</div>` : '')
            );
          })
          .join('');
    }
    function visible(el, box) {
      if (!el || !box) return;
      const b = box.getBoundingClientRect(),
        r = el.getBoundingClientRect();
      if (r.bottom > b.bottom) box.scrollTop += r.bottom - b.bottom + 7;
      if (r.top < b.top) box.scrollTop -= b.top - r.top + 7;
    }
    function highlight() {
      $$('.searchitem').forEach((el, j) => {
        el.setAttribute('aria-selected', String(j === active));
        const glyph = el.lastElementChild;
        if (glyph) glyph.style.opacity = j === active ? '1' : '0';
        if (j === active) {
          $('.find input').setAttribute('aria-activedescendant', el.id);
          visible(el, $('.navitems'));
        }
      });
    }
    function focusFind() {
      if (small()) mobile = true;
      $('.workspace').classList.toggle('mobile-open', mobile);
      syncPanes();
      $('.find input').focus({ preventScroll: true });
      $('.find input').select();
    }
    function bindSearch() {
      const input = $('.find input');
      input.oncompositionstart = () => (composing = true);
      input.oncompositionend = () => {
        composing = false;
        update();
      };
      input.oninput = (e) => {
        if (!e.isComposing && !composing) update();
      };
      function update() {
        q = input.value;
        active = 0;
        $('.navitems').scrollTop = 0;
        nav();
      }
      input.onkeydown = (e) => {
        if (e.isComposing || composing || e.keyCode === 229) return;
        if (e.key === 'Escape') {
          e.preventDefault();
          e.stopPropagation();
          if (q) {
            input.value = '';
            update();
          } else {
            input.blur();
            if (mobile) {
              mobile = false;
              $('.workspace').classList.remove('mobile-open');
            }
          }
        }
        if (!matches.length) return;
        if (['ArrowDown', 'ArrowUp'].includes(e.key)) {
          e.preventDefault();
          active = (active + (e.key === 'ArrowDown' ? 1 : -1) + matches.length) % matches.length;
          highlight();
        }
        if (e.key === 'Enter') {
          e.preventDefault();
          go(matches[active][0]);
        }
      };
    }
    function tiles(rows) {
      return `<div class="tilegrid">${rows
        .map(
          (e) => `<article class="tile">
   ${action('go:' + e[0], art(e, s.mode) + `<div class="tlabel"><b>${e[2]}</b>${s.en ? '' : '<span>' + e[3] + '</span>'}</div>`, 'tile-open')}
   ${db.index[e[0]] ? ib('inspect:' + e[0], 'maximize-2', t('查看原尺寸预览', 'View actual-size preview') + ' ' + e[2], 'inspect') : ''}</article>`,
        )
        .join('')}</div>`;
    }
    function localInfo() {
      const locale = Object.hasOwn(db.labels, s.docLocale) ? s.docLocale : s.en ? 'en-US' : 'zh-CN';
      const txt = db.labels[locale],
        l = (k) => escapeHtml(txt[k]);
      const info = s.page === 'overview';
      const labels = {
        'zh-CN': ['概览', '社区', '交流与动态', '查看大图', '使用示例', '下载与安装'],
        'zh-TW': ['概覽', '社群', '交流與動態', '查看大圖', '使用範例', '下載與安裝'],
        'en-US': [
          'Overview',
          'Community',
          'Join the community',
          'View QR code',
          'Try a sample',
          'Installation',
        ],
        'pt-BR': [
          'Visão geral',
          'Comunidade',
          'Participe da comunidade',
          'Ampliar código QR',
          'Ver exemplo',
          'Instalação',
        ],
      }[locale];
      const header = `<div class="info-heading"><h1>${labels[info ? 0 : 1]}</h1>
   <label class="docs-language">${icon('languages')}<select aria-label="${t('页面语言', 'Page language')}" data-docs-lang>${Object.entries(
     { 'zh-CN': '简体中文', 'zh-TW': '繁體中文', 'en-US': 'English', 'pt-BR': 'Português (Brasil)' },
   )
     .map(([v, name]) => `<option value="${v}" ${v === locale ? 'selected' : ''}>${name}</option>`)
     .join('')}</select></label></div>`;
      const href = (url, content, cls, desc = '') =>
        `<a href="${url}" target="_blank" rel="noopener noreferrer" class="${cls}" ${desc ? 'aria-label="' + desc + '"' : ''}>${content}${icon('arrow-up-right')}</a>`;
      if (info) {
        const ref = ['DotNetCliTab', 'PackageReferenceTab', 'PackageManagerTab'],
          kind = Math.max(0, Math.min(2, Math.round(s.installKind) || 0));
        const how = ref
          .map((k, i) => action('install:' + i, l(k), '', `aria-pressed="${i === kind}"`))
          .join('');
        const [catalogTitle, ...captions] = {
          'zh-CN': [
            '组件图鉴',
            `按分类浏览 ${data.length} 个桌面组件`,
            '体验按钮交互，查看 AXAML 源码',
            '查看项目动态，加入开发者交流群',
          ],
          'zh-TW': [
            '元件圖鑑',
            `依分類瀏覽 ${data.length} 個桌面元件`,
            '體驗按鈕互動，查看 AXAML 原始碼',
            '查看專案動態，加入開發者社群',
          ],
          'en-US': [
            'Components',
            `Browse ${data.length} desktop components`,
            'Try a button and inspect its AXAML',
            'Get updates and meet developers',
          ],
          'pt-BR': [
            'Componentes',
            `Explore ${data.length} componentes`,
            'Teste um botão e veja o AXAML',
            'Confira novidades e participe',
          ],
        }[locale];
        const jumps = [
          ['home', 'layout-grid', catalogTitle],
          ['tutorial', 'square-code', labels[4]],
          ['community', 'users', labels[1]],
        ];
        return `<section class="guide overview" lang="${locale}">${header}
     <div class="overview-lead">
      <img class="release" src="${db.media.release}" alt="AtomUI OSS · Enhancement and Extension Library for Avalonia">
      <nav class="overview-jumps" aria-label="${labels[0]}">
       ${jumps.map(([target, glyph, name], i) => action(target, `<span class="jump-glyph">${icon(glyph)}</span><span class="jump-copy">${name}<small>${captions[i]}</small></span>${icon('chevron-right')}`, 'overview-jump cursor-interaction')).join('')}
      </nav>
     </div>
     <div class="section-line"><h2>${l('InstallTitle')}</h2><span>.NET 8.0</span><span>.NET 10</span></div>
     <p>${l('InstallDescription')}</p>
     <div class="installbox">
      <div class="install-tabs">${how}</div>
      <div class="command"><code>${escapeHtml(installCommand(kind))}</code>${action('copycmd', icon('copy') + l('Copy'), 'soft')}</div>
     </div>
     <h2>${l('LearningLinksTitle')}</h2><p>${l('LearningLinksDescription')}</p>
     <div class="study">${['UserManual', 'ApiDocs'].map((key, j) => href(db.links[j], icon(j ? 'code-xml' : 'book-open') + `<div><b>${l(key + 'Title')}</b><p>${l(key + 'Description')}</p></div>`, 'study-item', l('OpenLearningLink') + ' · ' + l(key + 'Title'))).join('')}</div>
    </section>`;
      }
      const variant = s.mode === 'dark' ? '-white' : '';
      const qr = ['WeChatOfficial', 'TelegramGroup', 'WeChatGroup', 'QQGroup'];
      return `<section class="guide" lang="${locale}">${header}
   <div class="about-block">
    <div class="about-copy"><h2>${l('AboutAtomUI')}</h2>
     <p><b>${l('VisionLabel')}</b> ${l('VisionText')}</p>
     <p><b>${l('MissionLabel')}</b> ${l('MissionText')}</p>
     <div class="site-links">${[l('HomePage'), 'Gitee', 'GitHub'].map((v, j) => href(db.links[2 + j], v, 'soft')).join('')}</div>
    </div>
    <img class="company" alt="原子创新" src="${db.media['atom' + variant]}">
   </div>
   <div class="incubation">
    <img alt="通明湖中心" src="${db.media['center' + variant]}">
    <div><div class="inc-title">${l('IncubationEyebrow')}</div><h2>${l('IncubationTitle')}</h2><p>${l('IncubationDescription')}</p>
    <div class="points">${['OpenSource', 'Ecosystem', 'License'].map((k, i) => `<span><em>0${i + 1}</em>${l('IncubationPoint' + k)}</span>`).join('')}</div></div>
   </div>
   <h2>${labels[2]}</h2>
   <div class="channels">${qr.map((key) => action('qr:' + key, `<div class="qr-white"><img src="${db.media[key]}" alt="">${icon('maximize-2')}</div><b>${l(key)}</b><small>${l(key + 'Description')}</small>`, 'channel', `aria-label="${l(key)} · ${labels[3]}"`)).join('')}</div>
   <div class="resource-foot">${href('https://github.com/AtomUI/AtomUI/issues', t('问题反馈', 'Report an issue'), 'short')}${action('overview', labels[5] + icon('arrow-right'), 'short')}</div>
  </section>`;
    }
    function installCommand(i) {
      const name = 'AtomUI.Desktop.Controls',
        v = db.version;
      return [
        `dotnet add package ${name} --version ${v}`,
        `<PackageReference Include="${name}" Version="${v}" />`,
        `Install-Package ${name} -Version ${v}`,
      ][i];
    }
    async function copyCmd() {
      const el = $('.command code');
      if (!el) return;
      const text = el.textContent;
      try {
        await navigator.clipboard.writeText(text);
        toast(t('安装命令已复制', 'Copied'));
      } catch {
        const sel = window.getSelection(),
          r = document.createRange();
        r.selectNodeContents(el);
        sel.removeAllRanges();
        sel.addRange(r);
        toast(t('已选中命令，按 ⌘C 或 Ctrl+C 复制', 'Selected. Press ⌘C or Ctrl+C to copy.'));
      }
    }
    function nativeZoom(key, index = s.design, dark = s.mode === 'dark') {
      const e = findPage(key);
      const picks = designs
        .map((d, j) =>
          action('inspect:' + key + ',' + j + ',' + Number(dark), d, '', `aria-pressed="${index === j}"`),
        )
        .join('');
      dialog(
        t(e[2] + ' ' + e[3], e[2]),
        `<div class="zoom-top"><div class="switcher">${picks}</div>${ib('inspect:' + key + ',' + index + ',' + Number(!dark), dark ? 'sun' : 'moon', t('切换预览明暗', 'Toggle preview appearance'))}</div>
  <div class="isolated" data-theme="${dark ? 'dark' : 'light'}">${originalPreview(key, index, dark)}</div>
  <div class="resource-foot"><small>${t('AtomUI 默认主题 · 实际渲染', 'AtomUI default theme · Rendered control')}</small>${action('go:' + key, t('查看示例', 'View example') + icon('arrow-right'), 'short')}</div>`,
      );
    }
    function catalog() {
      const home = s.page === 'home',
        featured = home && !s.all;
      const rows = home ? (featured ? pick.map(findPage) : data) : data.filter((e) => e[1] === group());
      const name = featured ? t('精选组件', 'Featured') : home ? t('全部组件', 'All components') : heading();
      return `${
        home
          ? `<div class="banner">
   ${artwork(id + 'h')}<div>
    <h1>AtomUI Gallery</h1>
    <p>${t('探索适用于 Avalonia 的 80 个桌面演示页', 'Explore 80 desktop demos for Avalonia')}</p>
    <div class="actions">${action('start', t('快速开始', 'Get started') + icon('arrow-right'), 'primary')}${action('settings', icon('palette') + t('主题设置', 'Themes'), 'soft')}</div>
   </div></div>`
          : ''
      }
   <div class="catalog-bar" ${home ? '' : 'style="margin-top:5px"'}><div class="row"><h2>${name}</h2>${featured ? '' : '<span class="muted small">' + rows.length + '</span>'}</div>
   ${home ? action('all', (featured ? t('全部组件', 'View all') : t('精选组件', 'Featured')) + icon('arrow-right'), 'short') : ''}</div>
   ${tiles(rows)}
   ${featured ? '<div class="footlink">' + action('all', t('查看全部 80 个演示页', 'View all 80 demos') + icon('arrow-right'), 'link') + '</div>' : ''}`;
    }
    function backToCatalog() {
      const origin = catalogOrigin;
      const key = s.page;
      catalogOrigin = null;
      s.all = origin?.all ?? true;
      go(origin?.page ?? 'g:' + current()[1]);
      const target = $('.tile-open[data-act="go:' + (origin?.key ?? key) + '"]') || $('.tile-open');
      if (target) {
        const main = $('main');
        main.scrollTop += (target.getBoundingClientRect().top - main.getBoundingClientRect().top) / scale
          - (origin?.offset ?? 18);
        target.focus({ preventScroll: true });
      }
    }
    function go(page) {
      if (page === s.page) {
        q = '';
        mobile = false;
        $('.find input').value = '';
        $('.workspace').classList.remove('mobile-open');
        nav();
        syncPanes();
        (small() ? $('.sideaction') : $('.subnav.cur') || $('.navbutton.cur'))?.focus({ preventScroll: true });
        return;
      }
      const tile = $('.tile-open[data-act="go:' + page + '"]');
      if (!current()) {
        catalogOrigin = tile ? {
          key: page, page: s.page, all: s.all,
          offset: Math.max(0, Math.min($('main').clientHeight - tile.offsetHeight,
            (tile.getBoundingClientRect().top - $('main').getBoundingClientRect().top) / scale)),
        } : null;
      }
      if (findPage(page)) {
        const i = findPage(page)[1];
        if (!s.opened.includes(i)) s.opened.push(i);
      }
      states.clear();
      browsePosition = null;
      visibility.value = 'all';
      s.example = 0;
      s.part = 0;
      s.page = page;
      s.tab = 'demo';
      q = '';
      active = 0;
      mobile = false;
      frame();
      visible($('.subnav.cur'), $('.navitems'));
    }
    const colors = ['#236aff', '#7361e9', '#e43d65', '#f37c2d', '#15aa89', '#1586ad'];
    function swatches(value, a) {
      return colors
        .map((color, j) =>
          action(
            a + ':' + j,
            '',
            'chip',
            `aria-label="${color}" aria-pressed="${color === value}" style="background:${color}"`,
          ),
        )
        .join('');
    }
    function playground(e) {
      const key = e[0];
      if (key === 'Modal') return action('confirm', t('打开对话框', 'Open dialog'), 'live');
      if (key === 'DatePicker') {
        return `<div class="calendar"><b style="grid-column:1/-1">${t('2026 年 12 月', 'December 2026')}</b>${(s.en
          ? 'M T W T F S S'
          : '一 二 三 四 五 六 日'
        )
          .split(' ')
          .map((d) => '<span class="muted">' + d + '</span>')
          .join(
            '',
          )}<span></span>${Array.from({ length: 31 }, (_, n) => action('date:' + (n + 1), n + 1, n + 1 === demo().date ? 'chosen' : '')).join('')}</div>`;
      }
      if (key === 'ToggleSwitch')
        return `<label class="row" style="gap:20px">${t('启用通知', 'Notifications')}<input type="checkbox" class="toggle" data-opt="checked" ${demo().checked ? 'checked' : ''}/></label>`;
      if (key === 'DataGrid') {
        const rows = [
          ['Button', cat(0), '14'],
          ['DatePicker', cat(3), '8'],
          ['Tag', cat(4), '5'],
        ];
        if (demo().sort) rows.reverse();
        return `<div class="databox">${action('sort', t('名称', 'Name') + (demo().sort ? ' ↓' : ' ↑'), '', 'style="font-weight:550;background:var(--panel);padding:8px 12px;border-radius:0"')}<b>${t('分类', 'Category')}</b><b>${t('状态', 'Status')}</b>${rows.map(([k, g], i) => action('row:' + i, k, '', `style="padding:8px 12px;color:var(--demo);background:${demo().chosen === i ? 'var(--tint)' : 'inherit'}"`) + '<span>' + g + '</span><span style="color:light-dark(#098462,#5ad7b1)">● ' + t('启用', 'On') + '</span>').join('')}</div>`;
      }
    }

    const cities = [
      ['OSL', 'Oslo'],
      ['PAR', 'Paris'],
      ['LIS', 'Lisbon'],
    ];
    const poems = ['床前明月光', '疑是地上霜', '举头望明月', '低头思故乡'];
    const selVal = () => cities[demo().city] || ['—', ''];
    const isCombo = () => s.page === 'ComboBox',
      isButton = () => s.page === 'Button';
    const catalogPage = () => (s.en && englishCases[s.page]) || db.cases[s.page],
      eHTML = escapeHtml;
    const states = new Map();
    const visibility = document.getElementById('examples');
    let rendering;
    function demo() {
      const key = rendering ?? s.example;
      if (!states.has(key)) states.set(key, {
        type: 'Primary', size: 'Middle', city: 0, commits: 0, checked: true,
        date: 18, hue: '#246cff', chosen: 0,
      });
      return states.get(key);
    }
    function renderExample(i, render) {
      const prior = rendering;
      rendering = i;
      try { return render(i); } finally { rendering = prior; }
    }
    function recordInteraction(ev) {
      const card = ev.target.closest('[data-example]');
      if (card) s.example = Number(card.dataset.example);
    }
    for (const event of ['click', 'input', 'change'])
      app.addEventListener(event, recordInteraction, true);
    visibility.addEventListener('change', () => {
      if ($('.dialog')) dismiss();
      if ($('.show-zoom')) exitZoom();
      view();
    });
    function visibleExamples() {
      const indices = catalogPage()[1].map((_, i) => i);
      if (!isCombo()) return indices;
      switch (visibility.value) {
        case 'skip': return indices.filter(i => i !== 3);
        case 'one': return [4];
        case 'none': return [];
        default: return indices;
      }
    }
    function skyline(seed, key) {
      const l = key === 1,
        p = key === 2,
        [sky, start, back, hill, front, ink, sun] = l
          ? ['#ffeed9', '#ffbfaa', '#fe987f', '#dc7582', '#934769', '#653c63', '#fff3bd']
          : p
            ? ['#fff4cd', '#f9ce92', '#f8a468', '#d9734e', '#416f78', '#214156', '#fffcd5']
            : ['#e4f6ff', '#a7d3fa', '#839eea', '#5c7ac3', '#38529e', '#253d7a', '#fff6c4'];
      const name = id + 'city' + seed;
      let houses = '',
        trees = '',
        water = '',
        clouds = '';
      for (let i = 0; i < 27; i++) {
        const x = 10 + 22 * i,
          y = 133 - ((7 * i) % 19),
          w = 16 + (i % 5);
        const wall = ['#ffdd9e', '#fff4da', '#ef7964', '#ffbc7f', '#ffede6', '#a2caeb'][i % 6];
        houses += `<g transform="translate(${x} ${y})"><path d="M0 0l${w / 2} -9 ${w / 2} 9v32H0Z" fill="${wall}"/><path d="M-1 1l${1 + w / 2} -10 ${1 + w / 2} 10" stroke="${ink}" stroke-width="2" fill="none"/><path d="M${w / 2} -8v39h${w / 2}V0Z" fill="${ink}" opacity=".15"/><path d="M4 4h3m4 0h3M4 12h3m4 0h3M4 20h3m4 0h3" stroke-width="4" stroke="${ink}" opacity=".74"/></g>`;
        if (i % 2 === 0)
          trees += `<path fill="${i % 4 ? front : ink}" d="M${x - 3} 149l7 -${18 + (i % 9)} 7 ${18 + (i % 9)}Z"/>`;
      }
      for (let j = 0; j < 48; j++)
        water += `<path d="M${(j * 71) % 540} ${157 + ((j * 23) % 48)}h${10 + (j % 24)}" stroke="${j % 3 ? '#fff' : front}" stroke-width="${1 + (j % 2)}" opacity=".55" stroke-linecap="round"/>`;
      for (let i = 0; i < 5; i++)
        clouds += `<path d="M${60 + 103 * i} ${32 + ((i * 23) % 40)}q7-8 18-6q9-15 25-2q14-4 21 8Z" fill="#fff" opacity=".6"/>`;
      const main = l
        ? `<g fill="${ink}"><path d="M349 151Q384 113 394 24L398 8l3 17q13 91 48 126h-29a22 22 0 0 0-44 0Zm45-94-12 49h33l-14-49Z" fill-rule="evenodd"/><path d="M388 46h21v5h-21zM375 98h48v6h-48zm-9 20h66v6h-66z"/><path d="M393 64l17 29h-24l16-29m-20 44 34 8m-35 0 35-8" stroke="${ink}" stroke-width="3" fill="none"/></g>`
        : p
          ? `<g fill="${ink}"><path d="M279 146v-61h35v61m-40-60 22-25 23 25zM437 147V65h18v82zm-6-83 15-24 16 24z"/><path d="M195 60Q246 91 348 34Q412 112 536 63M198 90h370m-220-63v101m-10-101v101m-3-97h17" stroke="#b94a38" stroke-width="4" fill="none"/><path d="M266 95h59v12h-59zM235 100h10v40h-10z"/></g>`
          : `<g fill="${ink}"><path d="M343 142V79h34v63M403 142V79h34v63M339 80l21-39 21 39zm60 0 21-39 21 39z"/><path d="M374 128V85h31v43M358 50V27h3v23M419 48V28h2v20" fill="${front}"/><path d="M379 99h22m-22 6h22m-22 6h22M349 92h22m38 0h22" stroke="#fff3b1" stroke-width="3" stroke-dasharray="3 3"/><circle cx="420" cy="88" r="5" fill="#ffdc8e"/></g><path fill="#f6fbff" d="M198 150l66-24 35-18 44 42Z"/><path fill="#749bd7" d="M242 148l57-40-6 26 37 14Z"/>`;
      return `<svg class="skyline" viewBox="0 0 540 204" preserveAspectRatio="xMaxYMax meet" aria-hidden="true"><defs><linearGradient id="${name}" x2="0" y2="1"><stop stop-color="${sky}"/><stop offset=".66" stop-color="${start}"/><stop offset=".75" stop-color="${back}"/><stop offset="1" stop-color="${start}"/></linearGradient></defs>
   <path fill="url(#${name})" d="M0 0h540v204H0z"/><circle cx="300" cy="71" r="46" fill="${sun}" opacity=".25"/><circle cx="300" cy="71" r="37" fill="${sun}"/>${clouds}
   <path fill="${back}" d="M0 128L124 94l18 6 98-34 41 36 38-11 34 8 108-42 83 22v74H0Z"/>
   <path fill="${hill}" d="M0 144L152 96l73 24 32-9 63 25 131-52 56-15 36 1v82H0Z"/>
   <path d="M230 53q6-3 10 2 3-6 11-5m-13-12q5 0 7 3 4-4 8-4m79 12q5-3 10 1 3-5 9-5" stroke="${ink}" stroke-width="1.8" fill="none" stroke-linecap="round"/>
   ${houses}${trees}${main}<path fill="${ink}" d="M0 146h540v7H0z"/><path fill="${sky}" opacity=".33" d="M0 153h540v51H0z"/>${water}<path d="M452 138v39h-28zM456 146v31h15Z" fill="#fffdf6"/><path d="M422 179h54l-6 5h-42Z" fill="${ink}"/><path d="M303 158v29h-19zM306 162v25h12Z" fill="#fff"/><path d="M280 188h42l-5 4h-31Z" fill="${front}"/></svg>`;
    }
    function choices(k) {
      return k === 'city'
        ? cities.map((x) => x[1])
        : k === 'f'
          ? ['Alpha', 'Alpine', 'Beta', 'Gamma', 'Delta']
          : k === 'empty'
            ? []
            : poems;
    }
    function combo(k, placeholder, extra = '') {
      const editable = k === 'f' || k === 'empty',
        i = k === 'city' ? demo().city : (demo()[k] ?? (k === 'bound' ? 1 : -1));
      const text = choices(k)[i] || '',
        disabled = k === 'disabled';
      const clear = k === 'city' || k === 'bound',
        label = placeholder || t('请选择', 'Select an item');
      return `<div class="cb ${extra}" data-box="${k}">${k === 'prefix' ? icon('user') : ''}${editable ? `<input type="text" role="combobox" aria-expanded="false" aria-label="${label}" placeholder="${label}" value="${eHTML(demo()[k + 'Input'] ?? text)}" autocomplete="off" />` : action('cb', eHTML(text) || `<span>${label}</span>`, 'cb-value', `role="combobox" aria-expanded="false" aria-label="${label}" ${disabled ? 'disabled' : ''}`)}${k === 'prefix' ? icon('info') : ''}${clear && text ? ib('erase', 'circle-x', t('清空选择', 'Clear selection')) : ''}${icon('chevron-down')}</div>`;
    }
    function dismissList() {
      $('.pickPopover')?.remove();
      $('.dmBtn[aria-expanded=true]')?.setAttribute('aria-expanded', 'false');
      const b = $('.cb.is-open');
      if (b) {
        b.classList.remove('is-open');
        const el = b.querySelector('[role=combobox]');
        el.setAttribute('aria-expanded', 'false');
        el.removeAttribute('aria-activedescendant');
        el.removeAttribute('aria-controls');
      }
    }
    function moveChoice(pos) {
      const opts = $$('.pickPopover [role=option]');
      if (!opts.length) return;
      const on = opts[(pos + opts.length) % opts.length];
      opts.forEach((n) => n.classList.toggle('active', on === n));
      $('.cb.is-open [role=combobox]')?.setAttribute('aria-activedescendant', on.id);
    }
    function placeMenu() {
      const trigger = $('.dmBtn[aria-expanded=true]'),
        menu = $('.dmList');
      if (trigger && menu) {
        const box = app.getBoundingClientRect(),
          r = trigger.getBoundingClientRect(),
          z = box.width / app.offsetWidth;
        const dir = Number(trigger.dataset.place),
          w = menu.offsetWidth,
          h = menu.offsetHeight;
        const x = (r.left - box.left) / z + ((r.width / z - w) * (dir % 3)) / 2;
        const above = (r.top - box.top) / z - h - 7,
          below = (r.bottom - box.top) / z + 5;
        menu.style.left = Math.max(4, Math.min(x, app.clientWidth - w - 4)) + 'px';
        menu.style.top = ((dir < 3 && above >= 0) || below + h > app.clientHeight ? above : below) + 'px';
        return;
      }
      const el = $('.cb.is-open'),
        pop = $('.pickPopover');
      if (!el || !pop) return;
      const a = app.getBoundingClientRect(),
        r = el.getBoundingClientRect(),
        z = a.width / app.offsetWidth;
      const y = (r.bottom - a.top) / z + 3,
        up = y + pop.offsetHeight > app.clientHeight - 8;
      pop.style.cssText = `width:${r.width / z}px;left:${Math.max(2, (r.left - a.left) / z - 1)}px;top:${up ? (r.top - a.top) / z - pop.offsetHeight - 6 : y}px`;
    }
    function openList(box, typed = false) {
      dismissList();
      const k = box.dataset.box,
        el = box.querySelector('[role=combobox]');
      if (el.disabled) return;
      const q = typed ? el.value.toLowerCase() : '',
        selected = k === 'city' ? demo().city : (demo()[k] ?? (k === 'bound' ? 1 : -1));
      const items = choices(k)
        .map((v, j) =>
          v.toLowerCase().includes(q)
            ? action(
                'chooseValue:' + j,
                (k === 'city' ? `<b>${cities[j][0]}</b>` : '') + v + (j === selected ? icon('check') : ''),
                '',
                `role="option" id="${id}opt${j}" aria-selected="${j === selected}"`,
              )
            : '',
        )
        .join('');
      box.classList.add('is-open');
      el.setAttribute('aria-expanded', 'true');
      el.focus({ preventScroll: true });
      el.setAttribute('aria-controls', id + 'choices');
      app.insertAdjacentHTML(
        'beforeend',
        `<div id="${id}choices" class="pickPopover" role="listbox">${items || `<p>${t('暂无匹配项', 'No matches')}</p>`}</div>`,
      );
      placeMenu();
      moveChoice(
        Math.max(
          0,
          $$('.pickPopover [role=option]').findIndex((n) => n.getAttribute('aria-selected') === 'true'),
        ),
      );
    }
    function selectItem(k, i) {
      dismissList();
      if (k === 'city') {
        demo().city = i;
        if (i >= 0) demo().commits++;
      } else {
        demo()[k] = i;
        delete demo()[k + 'Input'];
      }
      view();
      $('.cb[data-box="' + k + '"] [role=combobox]')?.focus({ preventScroll: true });
    }
    app.addEventListener('pointerdown', (ev) => {
      if (!ev.target.closest('.dmBtn,.cb,.pickPopover')) dismissList();
      if (!ev.target.closest('.menu-index')) {
        $('.indexlist')?.setAttribute('hidden', '');
        $('.menu-index button')?.setAttribute('aria-expanded', 'false');
      }
    });
    app.addEventListener('mousedown', (ev) => {
      if (ev.target.closest('.pickPopover')) ev.preventDefault();
    });
    app.addEventListener('input', (ev) => {
      const k = ev.target.closest('.cb')?.dataset.box;
      if (k) {
        demo()[k + 'Input'] = ev.target.value;
        if (!ev.isComposing) openList(ev.target.closest('.cb'), true);
      }
      if (ev.target.dataset.demoSlider) {
        demo().slider = ev.target.value;
        const out = ev.target.parentElement.querySelector('.meter');
        if (out) out.textContent = ev.target.value + '%';
      }
      if (ev.target.dataset.layout) {
        const w = +ev.target.value;
        demo().width = w;
        $('.lab-layout').dataset.bp = w >= 820 ? 'wide' : w >= 630 ? 'mid' : 'small';
        $('.lab-size').textContent = w + ' DIP';
      }
    });
    app.addEventListener(
      'keydown',
      (ev) => {
        const trigger = $('.dmBtn[aria-expanded=true]');
        if (trigger) {
          if (ev.key === 'Escape') {
            dismissList();
            trigger.focus({ preventScroll: true });
            ev.preventDefault();
            ev.stopImmediatePropagation();
            return;
          }
          if (ev.key === 'ArrowDown' || ev.key === 'ArrowUp') {
            ev.preventDefault();
            const cells = $$('.dmList button'),
              active = cells.indexOf(ev.target);
            cells[
              active < 0
                ? ev.key === 'ArrowDown'
                  ? 0
                  : cells.length - 1
                : (active + (ev.key === 'ArrowDown' ? 1 : -1) + cells.length) % cells.length
            ].focus({ preventScroll: true });
            return;
          }
          if (ev.key === 'Tab') dismissList();
        }
        const box = ev.target.closest('.cb');
        if (ev.key === 'Escape' && $('.indexlist:not([hidden])')) {
          $('.indexlist').hidden = true;
          $('.menu-index button').focus();
          ev.stopImmediatePropagation();
          ev.preventDefault();
          return;
        }
        if (box && ev.key === 'Tab') dismissList();
        if (box && !ev.isComposing && ['ArrowDown', 'ArrowUp', 'Enter', 'Escape'].includes(ev.key)) {
          if (ev.key === 'Escape' && !$('.pickPopover')) return;
          ev.stopImmediatePropagation();
          ev.preventDefault();
          if (ev.key === 'Escape') {
            dismissList();
            return;
          }
          if (!$('.pickPopover')) {
            openList(box);
            return;
          }
          const n = $('.pickPopover .active');
          if (ev.key === 'Enter') {
            n?.click();
            return;
          }
          moveChoice($$('.pickPopover [role=option]').indexOf(n) + (ev.key === 'ArrowUp' ? -1 : 1));
        }
      },
      true,
    );
    app.addEventListener(
      'scroll',
      (ev) => {
        if (ev.target.matches?.('main,.focus-demo,.show-zoom')) dismissList();
      },
      true,
    );
    function heroCity() {
      const [code] = selVal();
      return `<div class="cityScene" data-zone="${demo().city}">${skyline('h', demo().city)}
    <div class="destination"><div class="row dest-title">${icon('map-pin')}${t('目的地城市', 'Destination')}</div>
    ${combo('city', t('选择城市', 'Select city'))}
    <div class="metrics"><span>SelectedValue <b>${code}</b></span><span>${t('确认次数', 'Commits')} <b>${demo().commits}</b></span></div></div></div>`;
    }
    function comboSample(i) {
      if (i === 3) return heroCity();
      if (i === 2)
        return `<div class="v-stack">${combo('bound')}<div class="row">${action('bind:2', t('设为第三项', 'Select third'), 'soft')}<span class="muted small">${poems[demo().bound ?? 1] || '—'}</span></div></div>`;
      if (i === 4 || i === 5)
        return combo(
          i === 4 ? 'f' : 'empty',
          i === 4 ? t('输入 Alp 过滤', 'Type Alp to filter') : t('空数据源', 'Empty list'),
        );
      if (i === 7 || i === 8 || i === 11)
        return (
          '<div class="v-stack">' +
          (i === 7
            ? ['Large', 'Middle', 'Small', 'Custom']
            : i === 8
              ? ['Outlined', 'Filled', 'Borderless', 'Underlined']
              : ['Error', 'Warning']
          )
            .map((k) => combo(k, k, k))
            .join('') +
          '</div>'
        );
      if (i === 9) return '<div class="add-on"><span>http://</span>' + combo('url') + '<span>.com</span></div>';
      return combo(
        ['basic', 'items', '', '', '', '', 'disabled', '', '', '', 'prefix', '', 'custom'][i],
        i === 1 ? t('选择诗句', 'Choose a line') : '',
        i === 12 ? 'custom' : '',
      );
    }

    const liveIndexes = () =>
      ({
        DropdownButton: [1, 2, 3, 4, 5],
        AdaptiveLayoutShowCase: [1],
        ToggleSwitch: [1, 2, 3, 4, 5],
        DataGrid: [1, 3, 5],
        DatePicker: [6, 9, 10, 11],
        Modal: [2, 4],
        Slider: [2, 6],
        ColorPicker: [3, 4, 6],
        Rate: [1, 4],
        Alert: [1, 2, 3, 4],
      })[s.page] || [];
    function labBar(i) {
      const help = i === 1,
        w = demo()['px' + i] || (help ? 560 : 640);
      const left = help ? 0 : Math.min(120, Math.max(0, w - 480)),
        right = help ? Math.max(0, Math.min(200, w - 360)) : Math.max(0, Math.min(120, w - 240));
      const piece = (d, ic, title, min) =>
        `<span>${d < 44 ? '' : d < 96 ? ib('expandPane:' + min, ic, title) : '<b>' + title + '</b><small>' + d + ' DIP</small>'}</span>`;
      const side = help
        ? `<span>${demo().hideHelp ? '' : '<b>' + t('帮助', 'Help') + '</b><small>' + right + ' DIP</small>'}</span>`
        : piece(right, 'info', t('详情', 'Details'), 360);
      return `<div class="lab-layout" style="grid-template-columns:${(left / w) * 100}% auto ${(right / w) * 100}%;width:${(w / (help ? 680 : 760)) * 100}%">${piece(left, 'panel-left', t('导航', 'Navigation'), 600)}<strong>${help ? t('偏好设置', 'Preferences') : t('文档', 'Document')}<small>${w - left - right} DIP</small></strong>${side}</div>`;
    }
    function dropdownDemo(i) {
      const arrow = icon('chevron-down');
      const button = (name, variant = 'Default', pos = 4) =>
        action(
          'drop:' + i,
          name + arrow,
          'dmBtn live ' + variant,
          'aria-haspopup="menu" aria-expanded="false" data-place="' + pos + '"',
        );
      if (i === 1)
        return [t('主要按钮', 'Primary'), t('默认按钮', 'Default'), t('文本按钮', 'Text')]
          .map((v, k) => button(v, ['Primary', 'Default', 'Text'][k]))
          .join('');
      if (i === 2)
        return [t('大号', 'Large'), t('中号', 'Middle'), t('小号', 'Small')]
          .map((v, k) => button(v, 'Default ' + ['Large', '', 'Small'][k]))
          .join('');
      if (i === 3) return button(t('显示箭头', 'Show arrow'));
      if (i === 4)
        return (
          '<div class="dmPicker">' +
          [
            t('左上', 'Top left'),
            t('上方', 'Top'),
            t('右上', 'Top right'),
            t('左下', 'Bottom left'),
            t('下方', 'Bottom'),
            t('右下', 'Bottom right'),
          ]
            .map((v, j) => button(v, 'Default', j))
            .join('') +
          '</div>'
        );
      if (i === 5) return button(t('自定义菜单', 'Custom menu'), 'Primary');
      return button(t('悬停', 'Hover me'), 'Link');
    }
    function openDropdown(trigger) {
      dismissList();
      trigger.setAttribute('aria-expanded', 'true');
      const names = [t('剪切', 'Cut'), t('复制', 'Copy'), t('粘贴', 'Paste'), t('删除', 'Delete')];
      const items = names
        .map((v, j) =>
          action(
            'dropPick:' + j,
            icon(['scissors', 'copy', 'clipboard', 'trash-2'][j]) +
              v +
              '<small>' +
              ['Ctrl+X', 'Ctrl+C', 'Ctrl+V', 'Del'][j] +
              '</small>',
            '',
            'role="menuitem"',
          ),
        )
        .join('');
      const i = trigger.dataset.act.split(':')[1];
      app.insertAdjacentHTML(
        'beforeend',
        '<div role="menu" class="pickPopover dmList ' +
          (i === '3' ? 'arrow' : '') +
          '" ' +
          (i === '5' ? 'style="border:1px solid var(--demo);border-radius:15px"' : '') +
          '>' +
          items +
          '</div>',
      );
      placeMenu();
    }
    let dropDelay;
    app.addEventListener('pointerover', (ev) => {
      if (ev.pointerType === 'touch') return;
      const b = ev.target.closest('.dmBtn');
      if (b || ev.target.closest('.dmList')) clearTimeout(dropDelay);
      if (b && b.getAttribute('aria-expanded') !== 'true') openDropdown(b);
    });
    app.addEventListener('pointerout', (ev) => {
      if (ev.target.closest('.dmBtn,.dmList') && !ev.relatedTarget?.closest?.('.dmList,.dmBtn')) {
        clearTimeout(dropDelay);
        dropDelay = setTimeout(() => {
          if ($('.dmList') && !$('.dmList:focus-within')) dismissList();
        }, 230);
      }
    });
    function dynamicDemo(key, i) {
      if (key === 'DropdownButton') return dropdownDemo(i);
      if (key === 'AdaptiveLayoutShowCase') {
        const w = demo()['px' + i] || (i ? 560 : 640);
        return `<div class="lab"><div class="row"><input data-pane-range="${i}" aria-label="${titleFor(i)}" type="range" min="${i ? 400 : 220}" max="${i ? 680 : 760}" value="${w}"><span class="lab-size mono">${w} DIP</span></div>${labBar(i)}</div>`;
      }
      if (key === 'DataGrid') {
        const rows = [
          ['Button', cat(0), '#2671f0'],
          ['DataGrid', cat(4), '#7654df'],
          ['Slider', cat(3), '#0a9c96'],
        ];
        if (demo().sort) rows.reverse();
        const hd = [
          action('sort', t('组件', 'Component') + icon(demo().sort ? 'arrow-down' : 'arrow-up'), 'hd'),
          '<b class="hd">' + t('分类', 'Category') + '</b>',
          '<b class="hd">' + t('状态', 'Status') + '</b>',
          '<b class="hd">' + t('操作', 'Action') + '</b>',
        ].join('');
        return (
          '<div class="databox ' +
          (i === 3 ? 'compact' : '') +
          '">' +
          hd +
          rows
            .map(([k, v, c], j) => {
              const cl = demo().chosen === j ? ' rowSel' : '';
              return (
                action('row:' + j, `<b style="background:${c}1e;color:${c}">${k[0]}</b>${k}`, 'who' + cl) +
                '<span class="' +
                cl +
                '">' +
                v +
                '</span><span class="' +
                cl +
                '"><em class="statePill" style="font-style:normal">' +
                icon('circle-check') +
                t('可用', 'Ready') +
                '</em></span>' +
                action('go:' + k, t('查看', 'Open'), 'op' + cl)
              );
            })
            .join('') +
          '</div>'
        );
      }
      if (key === 'DatePicker') {
        const label = '2026-12-' + String(demo().date).padStart(2, '0');
        const date = (val, attr = '') => action('cal', val + icon('calendar-days'), 'f-date', attr);
        if (i === 9) return date(label, 'disabled');
        if (i === 6) return date('12-01  →  12-' + demo().date);
        if (i === 10)
          return (
            '<div class="v-stack">' +
            [40, 32, 24].map((h) => date(label, 'style="height:' + h + 'px"')).join('') +
            '</div>'
          );
        if (i === 11)
          return date(label, 'style="border-color:#fa4d4d"') + date(label, 'style="border-color:#ecad17"');
        return (
          '<div class="c-pane">' + date(label) + (!demo().hideCal ? playground(current()) : '') + '</div>'
        );
      }
      if (key === 'ToggleSwitch') {
        const on = (j, k, w = 1) =>
          `<label class="row">${k}<input class="toggle" data-on="${i + '-' + j}" style="zoom:${w}" type="checkbox" ${(demo()['on' + i + '-' + j] ?? j === 0) ? 'checked' : ''} ${i === 1 || i === 4 ? 'disabled' : ''}/></label>`;
        return (
          on(
            0,
            i === 2
              ? icon('check')
              : i === 4
                ? icon('loader-circle')
                : i === 0
                  ? t('接收通知', 'Notifications')
                  : '',
            i === 3 ? 1.35 : 1,
          ) + (i === 0 ? '' : on(1, i === 2 ? icon('x') : '', i === 3 ? 0.8 : 1))
        );
      }
      if (key === 'Modal' && i === 2)
        return ['Info', 'Success', 'Error'].map((k) => action('messageBox:' + k, k, 'soft')).join('');
      if (key === 'Modal' && i === 4)
        return (
          '<div class="miniDialog"><b>' +
          t('保存更改', 'Save changes') +
          '</b><p>' +
          t('保留当前外观设置？', 'Keep appearance settings?') +
          '</p><div class="row">' +
          action('notify', t('稍后', 'Later'), 'soft') +
          action('confirm', t('立即保存', 'Save'), 'primary') +
          '</div></div>'
        );
      if (key === 'Alert') {
        const x = (txt, ico, c) =>
          `<div class="row" style="color:${c};background:${c}11;border:1px solid ${c}44;border-radius:8px;padding:10px 14px">${icon(ico)} ${txt}${i === 2 ? ib('closeAlert', 'x', t('关闭', 'Close')) : ''}</div>`;
        if (i === 2 && demo().closed) return action('showAlert', t('重新显示', 'Show again'), 'soft');
        return i === 1
          ? x('Info', 'info', '#4184ed') + x('Warning', 'triangle-alert', '#d07710')
          : x(
              i === 3 ? t('已保存更改，下次启动时生效。', 'Saved. Restart to apply.') : t('保存成功', 'Saved'),
              'circle-check',
              '#16a572',
            );
      }
      if (key === 'ColorPicker' && i === 4)
        return (
          '<div style="border-radius:9px;height:44px;width:82%;background:linear-gradient(100deg,#16b6ac,' +
          demo().hue +
          ',#bb65d2)"></div>'
        );
      if (key === 'ColorPicker' && i)
        return [24, 32, 40]
          .map((x, j) =>
            action(
              'color:' + j,
              '<i style="background:' + colors[j] + '"></i>',
              'paletteBtn',
              'aria-label="' +
                colors[j] +
                '" style="height:' +
                x +
                'px;width:auto;padding:0 5px" ' +
                (i === 6 ? 'disabled' : ''),
            ),
          )
          .join('');
      if (key === 'Rate' && i === 4)
        return '<div class="row" style="color:#eaa119">' + Array(5).fill(icon('star')).join('') + '</div>';
      if (key === 'Slider' && i)
        return `<input aria-label="Slider" min="0" max="100" type="range" ${i === 2 ? 'disabled' : 'step="25"'} value="50">`;
      return uniquePreview(key);
    }
    app.addEventListener('input', (ev) => {
      const el = ev.target;
      if (el.dataset.on) demo()['on' + el.dataset.on] = el.checked;
      if (!el.hasAttribute('data-pane-range')) return;
      const i = +el.dataset.paneRange,
        w = +el.value;
      demo()['px' + i] = w;
      if (i === 1) demo().hideHelp = w < (demo().hideHelp ? 532 : 520);
      el.nextElementSibling.textContent = w + ' DIP';
      el.closest('.lab').querySelector('.lab-layout').outerHTML = labBar(i);
    });

    function buttonLab() {
      const drop = (k, items) =>
        `<select aria-label="${k}" data-labopt="${k}">${items.map((q) => `<option ${demo()[k] === q ? 'selected' : ''}>${q}</option>`).join('')}</select>`;
      const toggle = (k, txt) =>
        `<label class="row"><input class="toggle" type="checkbox" data-labopt="${k}" ${demo()[k] ? 'checked' : ''}>${txt}</label>`;
      return `<div class="btnLab"><div class="row">${drop('type', ['Primary', 'Default', 'Text', 'Link'])}${drop('size', ['Large', 'Middle', 'Small'])}${toggle('danger', t('危险', 'Danger'))}${toggle('disabled', t('禁用', 'Disabled'))}</div><div class="previewSample">${buttonExample()}</div></div>`;
    }
    function buttonExample() {
      const title = t('立即创建', 'Create');
      return (
        action(
          'try',
          title,
          'live ' + demo().type + ' ' + demo().size + (demo().danger ? ' danger' : ''),
          demo().disabled ? 'disabled' : '',
        ) +
        `<code>${eHTML(`<atom:Button ButtonType="${demo().type}" SizeType="${demo().size}"${demo().danger ? ' IsDanger="True"' : ''}${demo().disabled ? ' IsEnabled="False"' : ''} Content="${title}" />`)}</code>`
      );
    }
    app.addEventListener('change', (ev) => {
      const target = ev.target,
        k = target.dataset.labopt;
      if (!k) return;
      demo()[k] = target.type === 'checkbox' ? target.checked : target.value;
      $('.previewSample').innerHTML = buttonExample();
    });

    function btnSample(i) {
      const buttons = (names, classes, styles = []) =>
        names
          .map((txt, j) =>
            action(
              'try',
              txt,
              'live ' + classes[j],
              i === 9 && j % 2 ? 'disabled' : 'style="' + (styles[j] || '') + '"',
            ),
          )
          .join('');
      const common = [
        t('主要按钮', 'Primary'),
        t('默认按钮', 'Default'),
        t('文本按钮', 'Text'),
        t('链接按钮', 'Link'),
      ];
      if (i === 0)
        return buttons(
          [common[0], common[1], t('虚线按钮', 'Dashed'), common[2], common[3]],
          ['Primary', 'Default', 'Dashed', 'Text', 'Link'],
        );
      if (i === 1) {
        const types = ['Primary', 'Default', 'Text', 'Link'];
        return ['standard', 'pill', 'circle'].map(shape =>
          `<div class="shapeRow" data-shape="${shape}">${buttons(shape === 'circle' ? types.map(() => 'Aa') : common, types)}</div>`
        ).join('');
      }
      if (i === 2) return buttons(['Large', 'Middle', 'Small'], ['Primary Large', 'Primary', 'Primary Small']);
      if (i === 3 || i === 4)
        return buttons(
          [icon('search') + t('搜索', 'Search'), t('下一步', 'Next') + icon('arrow-right')],
          ['Primary', 'Default'],
        );
      if (i === 5)
        return action(
          'busy',
          demo().busy ? icon('loader-circle') + t('加载中', 'Loading') : t('开始加载', 'Load'),
          'live Primary',
        );
      if (i === 6) return buttons(['Block'], ['Primary'], ['width:100%']);
      if (i === 7) return buttons(common.slice(0, 2), ['Primary danger', 'Default danger']);
      if (i === 8)
        return `<div class="ghostExamples">${buttons(common.slice(0, 2), ['Primary', 'Default'])}</div>`;
      if (i === 9)
        return buttons([common[0], common[0], common[1], common[1]], ['Primary', 'Primary', 'Default', 'Default']);
      if (i === 10)
        return buttons(
          ['Gradient'],
          ['Primary'],
          ['background:linear-gradient(105deg,#5749df,#ee4b96);color:white'],
        );
      if (i === 11)
        return buttons(
          ['Blue', 'Green', 'Coral'],
          ['Primary', 'Primary', 'Primary'],
          [
            'background:#1677ff;color:white',
            'background:#12ab89;color:white',
            'background:#ff5948;color:white',
          ],
        );
      if (i === 12)
        return buttons(
          [icon('heart') + t('喜欢', 'Like')],
          ['Primary'],
          ['background:#bd3778;color:white;border-radius:22px'],
        );
      return buttons(common.slice(0, 2), ['Primary', 'Default']);
    }
    function uniquePreview(key) {
      const n = demo().n ?? 0;
      const count = (val, ic) => ib('n:' + val, ic, ic);
      const next = (txt, cls = 'soft') => action('n:' + ((n + 1) % 3), txt, cls);
      const ctl = (txt, cls = 'live Primary') => action('notify', txt, cls);
      const steps = ['Draft', 'Review', 'Done'];
      const tabs = (values = steps) =>
        '<div class="switcher">' +
        values.map((k, i) => action('n:' + i, k, '', 'aria-pressed="' + (n === i) + '"')).join('') +
        '</div>';
      const set = (vals) =>
        vals
          .map((v, i) =>
            action('n:' + i, v, 'soft', i === n ? 'style="color:var(--demo);border-color:currentColor"' : ''),
          )
          .join('');
      const words = ['Oslo', 'Paris', 'Lisbon'];
      const card = (body) => '<div class="mock-card">' + body + '</div>';
      const range = (val = 60) =>
        `<input type="range" min="0" max="100" style="width:56%;accent-color:var(--demo)" aria-label="Value" data-demo-slider="v" value="${demo().slider ?? val}"><b class="meter">${demo().slider ?? val}%</b>`;
      const field = (ph) => `<input class="demo-field" placeholder="${ph}" aria-label="${ph}"/>`;
      const line = () => '<span style="height:1px;background:var(--line);width:24%"></span>';
      const status = () => '<b class="statePill">' + icon('circle-check') + ' Ready</b>';
      const block = (k = 3) =>
        Array.from(
          { length: k },
          (_, i) =>
            `<b class="block" style="${key === 'MasonryShowCase' ? 'height:' + [67, 107, 83][i % 3] + 'px' : ''}">${i + 1}</b>`,
        ).join('');
      const scatter = () =>
        ['#1677FF', '#0ca58e', '#fb6738']
          .map((c, i) => `<span class="avatarChip" style="background:${c}">${['A', 'UI', 'M'][i]}</span>`)
          .join('');
      const folder = (label, k = 'folder') => '<div class="row">' + icon(k) + label + '</div>';
      const arrows = (a, b) =>
        count(Math.max(0, n - 1), 'chevron-left') + a + count(Math.min(n + 1, b), 'chevron-right');
      switch (key) {
        case 'Palette':
        case 'CustomizeTheme':
        case 'ColorPicker':
          return `<div class="v-stack"><div class="row">${swatches(demo().hue, 'color')}</div><div class="row tonebar">${Array.from({ length: 8 }, (_, i) => `<span style="background:color-mix(in srgb,${demo().hue} ${20 + 10 * i}%,var(--paper))"></span>`).join('')}</div><b class="mono">${demo().hue.toUpperCase()}</b></div>`;
        case 'Icon':
          return (
            '<div class="iconCloud">' +
            [
              'home',
              'user',
              'mail',
              'sun',
              'aperture',
              'image',
              'globe',
              'box',
              'send',
              'settings',
              'heart',
              'search',
              'calendar',
              'bookmark',
              'layers',
              'briefcase',
              'cloud',
              'bell',
            ]
              .map((v, i) => ib('n:' + i, v, v, n === i ? 'on' : ''))
              .join('') +
            '</div><span class="mono">' +
            [
              'Home',
              'User',
              'Mail',
              'Sun',
              'Aperture',
              'Image',
              'Globe',
              'Box',
              'Send',
              'Settings',
              'Heart',
              'Search',
              'Calendar',
              'Bookmark',
              'Layers',
              'Briefcase',
              'Cloud',
              'Bell',
            ][n] +
            '</span>'
          );
        case 'FloatButton':
          return ctl(icon('plus'), 'live Primary circle') + ctl(icon('message-circle'), 'live Default circle');
        case 'SplitButton':
          return '<div class="row">' + ctl(t('新建', 'New')) + next(icon('chevron-down')) + '</div>' + steps[n];
        case 'Separator':
          return line() + t('今天', 'Today') + line();
        case 'TextBlock':
          return '<strong style="font-size:26px">AtomUI</strong><span class="muted">Design for desktop</span>';
        case 'Window':
        case 'Splash':
          return card(
            '<div class="row">' +
              icon('app-window') +
              ' AtomUI Gallery <span class="grow"></span>' +
              icon('minus') +
              icon('square') +
              icon('x') +
              '</div><div style="margin:20px auto;max-width:126px">' +
              brand +
              '</div>',
          );
        case 'AdaptiveLayoutShowCase':
        case 'SplitterShowCase': {
          const w = demo().width || 940;
          return `<div class="lab"><div class="row"><input data-layout="true" aria-label="Layout width" type="range" min="430" max="1180" value="${w}"><span class="lab-size mono">${w} DIP</span></div><div class="lab-layout" data-bp="${w >= 820 ? 'wide' : w >= 630 ? 'mid' : 'small'}"><span>${icon('panel-left')}<b>${t('导航', 'Nav')}</b></span><strong>${t('工作区', 'Workspace')}</strong><span>${icon('sliders-horizontal')}<b>${t('属性', 'Tools')}</b></span></div></div>`;
        }
        case 'GridShowCase':
          return block(4);
        case 'MasonryShowCase':
          return block(3);
        case 'FlexPanelShowCase':
        case 'SpaceShowCase':
          return (
            '<div class="row" style="gap:' +
            [6, 16, 32][n] +
            'px">' +
            block(3) +
            '</div>' +
            next(t('间距 ', 'Gap ') + [6, 16, 32][n])
          );
        case 'Breadcrumb':
          return (
            action('home', icon('house'), 'icon') + ' / ' + action('cat:2', cat(2), 'link') + ' / Breadcrumb'
          );
        case 'ButtonSpinner':
        case 'NumberUpDown':
          return card(
            '<div class="row spread">' +
              count(n - 1, 'minus') +
              '<b>' +
              n +
              '</b>' +
              count(n + 1, 'plus') +
              '</div>',
          );
        case 'Select':
        case 'TreeSelect':
        case 'Cascader':
        case 'AutoComplete':
          return combo(key === 'AutoComplete' ? 'f' : 'bound', t('请选择', 'Select'));
        case 'Menu':
        case 'Nav':
        case 'TabControl':
        case 'TabStrip':
          return (
            '<div class="v-stack"><div class="row">' +
            set(words) +
            '</div>' +
            folder(words[n], 'map-pin') +
            '</div>'
          );
        case 'Segmented':
          return tabs(words);
        case 'Pagination':
          return arrows(set([1, 2, 3, 4, 5]), 4);
        case 'Steps':
          return steps
            .map((a, i) =>
              action(
                'n:' + i,
                (n > i ? icon('check') : i + 1) + ' ' + a,
                'soft',
                n === i ? 'style="color:var(--demo);border-color:currentColor"' : '',
              ),
            )
            .join(line().replace('24%', '7%'));
        case 'RadioButton':
        case 'CheckBox':
          return ['Alpha', 'Beta', 'Gamma']
            .map(
              (v, i) =>
                `<label class="row"><input style="accent-color:var(--demo)" name="${id}group" type="${key === 'CheckBox' ? 'checkbox' : 'radio'}" ${i === 0 ? 'checked' : ''}>${v}</label>`,
            )
            .join('');
        case 'DatePicker':
        case 'Calendar':
        case 'DateViewer':
          return playground(findPage('DatePicker'));
        case 'TimePicker':
          return '<input class="demo-field" aria-label="Time" type="time" value="09:30">';
        case 'Form':
          return (
            '<div class="v-stack">' +
            field(t('项目名称', 'Project name')) +
            ctl(t('创建项目', 'Create project')) +
            '</div>'
          );
        case 'Mentions':
          return field('@AtomUI');
        case 'LineEdit':
          return field(t('输入内容', 'Type here'));
        case 'Rate':
          return (
            '<div class="row rating">' +
            [0, 1, 2, 3, 4]
              .map((i) => ib('n:' + (i + 1), 'star', String(i + 1), i < (n || 4) ? 'lit' : ''))
              .join('') +
            '</div>'
          );
        case 'Slider':
          return range();
        case 'ToggleSwitch':
          return playground(current());
        case 'Transfer':
          return (
            card(n % 2 ? 'Paris' : 'Oslo') + next(icon('arrow-right-left')) + card(n % 2 ? 'Oslo' : 'Paris')
          );
        case 'Upload':
          return demo().queued
            ? action('selectMock', icon('file') + ' Gallery.axaml ' + icon('x'), 'soft')
            : action('selectMock', icon('upload') + t('添加示例文件', 'Add sample file'), 'soft');
        case 'Avatar':
          return scatter();
        case 'Badge':
          return `<div class="badgeBox">${icon('mail')}<b>${n + 1}</b></div>` + count(n + 1, 'plus');
        case 'Carousel':
        case 'ImagePreviewer':
        case 'Card':
          return arrows('<div class="postcard">' + skyline(key, n) + '</div>', 2);
        case 'Collapse':
        case 'Expander':
          return card(
            action(
              'n:' + (n ? 0 : 1),
              icon(n ? 'chevron-down' : 'chevron-right') + ' AtomUI.Desktop.Controls',
              'row',
            ) + (n ? '<p style="padding:12px">Button · Slider · DatePicker</p>' : ''),
          );
        case 'Descriptions':
        case 'GroupBox':
          return card('<strong>AtomUI Gallery</strong><hr/>' + folder('v' + db.version, 'package'));
        case 'DataGrid':
          return playground(current());
        case 'Empty':
          return '<div class="v-stack">' + icon('inbox') + t('暂无数据', 'No data') + '</div>';
        case 'List':
        case 'TreeView':
          return card(
            '<div class="v-stack">' +
              action('n:' + (n ? 0 : 1), icon(n ? 'folder' : 'folder-open') + ' AtomUI', 'row') +
              (!n ? folder('Controls') + folder('Gallery.axaml', 'file-code') : '') +
              '</div>',
          );
        case 'QRCode':
          return (
            '<img style="height:138px;border-radius:8px" alt="WeChat" src="' + db.media.WeChatOfficial + '"/>'
          );
        case 'Statistic':
          return card('Downloads <strong style="font-size:25px">26,540</strong>');
        case 'Tag':
          return ['Design', 'Avalonia', 'C#']
            .map((v, i) =>
              action(
                'n:' + i,
                v,
                'statePill',
                'style="background:' +
                  ['#236aff16', '#13ae9216', '#8b5cf616'][i] +
                  ';color:' +
                  ['#4482f7', '#10a488', '#9e67e9'][i] +
                  '"',
              ),
            )
            .join('');
        case 'Timeline':
          return card('<div class="v-stack">' + steps.map((k) => folder(k, 'circle-dot')).join('') + '</div>');
        case 'InfoFlyout':
        case 'Tooltip':
        case 'PopupConfirm':
        case 'Tour':
          return (
            '<div class="v-stack">' +
            (n ? card(t('操作提示', 'Quick tip')) : '') +
            action('n:' + (n ? 0 : 1), t('显示提示', 'Toggle tip'), 'soft') +
            '</div>'
          );
        case 'Alert':
        case 'Result':
          return status() + t('更改已保存', 'Changes saved');
        case 'Drawer':
          return action('openCode:0', t('打开抽屉', 'Open drawer'), 'live Primary');
        case 'Modal':
          return playground(current());
        case 'Message':
        case 'Notification':
          return ctl(t('显示消息', 'Show message'));
        case 'ProgressBar':
          return (
            `<progress max="100" value="${[32, 68, 100][n]}" style="width:54%;accent-color:var(--demo)"></progress>` +
            next([32, 68, 100][n] + '%')
          );
        case 'Skeleton':
          return n
            ? next('AtomUI Gallery')
            : action('n:1', '<i></i><i></i><i></i>', 'skeleton', 'aria-label="Load"');
        case 'Spin':
          return '<span class="spin-mark">' + icon('loader-circle') + '</span> Loading';
        case 'Watermark':
          return '<div class="water">' + Array(10).fill('AtomUI').join('　') + '</div>';
        case 'BorderBeam':
          return '<div class="beam">' + card('AtomUI Gallery') + '</div>';
        case 'TextEffects':
          return action('n:' + (n + 1), 'AtomUI Gallery', 'type-reveal');
      }
    }

    const cityNames = [
      '基础用法',
      '数据模板',
      '双向绑定',
      '城市选择',
      '可编辑过滤',
      '自定义空态',
      '禁用状态',
      '尺寸',
      '外观变体',
      '前后置标签',
      '前后缀',
      '校验状态',
      '语义样式',
    ];
    function titleFor(i) {
      if (isCombo())
        return s.en
          ? [
              'Basic usage',
              'Data templates',
              'Two-way binding',
              'City picker',
              'Type to filter',
              'Empty list',
              'Disabled',
              'Sizes',
              'Variants',
              'Add-ons',
              'Prefix & suffix',
              'Validation',
              'Part styles',
            ][i]
          : cityNames[i];
      return catalogPage()[1][i]?.[0] || heading();
    }
    const liveAt = (i) => isCombo() || isButton() || i === 0 || liveIndexes().includes(i);
    const lf = String.fromCharCode(10);
    const codeAt = (i) => catalogPage()[1][i]?.[2];
    const description = (i) => catalogPage()[1][i]?.[1] || '';
    const currentIndex = () => {
      const indices = visibleExamples();
      return indices.find(i => i >= s.example) ?? indices.at(-1) ?? -1;
    };
    function snippet(i) {
      const raw = codeAt(i);
      if (!raw) return '';
      let depth = 0;
      return raw
        .replace(/>\s*</g, '>' + lf + '<')
        .split(lf)
        .map((row) => {
          const close = row.startsWith('</');
          if (close) depth = Math.max(0, depth - 1);
          const pad = '  '.repeat(depth);
          if (!close && !row.endsWith('/>') && !row.includes('</')) depth++;
          return (
            pad +
            (row.length > 75
              ? row.replace(/ ("[^"]*"|[\w.:|-]+="[^"]*")/g, (_, attr) => lf + pad + '    ' + attr)
              : row)
          );
        })
        .join(lf);
    }
    function codeView(i, compact = false) {
      if (!codeAt(i)) return '';
      const x = snippet(i);
      const lines = x
        .split(lf)
        .map((v, j) => {
          const html = v
            .split(/("[^"]*")/g)
            .map((token, p) =>
              p % 2
                ? '<span>' + eHTML(token) + '</span>'
                : eHTML(token)
                    .replace(/(&lt;\/?[\w.:]+)/g, '<u>$1</u>')
                    .replace(/([\w.:]+)=/g, '<b>$1</b>='),
            )
            .join('');
          return `<div><i>${j + 1}</i><div>${html}</div></div>`;
        })
        .join('');
      return `<div class="snip ${compact ? 'embedded' : ''}"><div class="row"><b>AXAML${catalogPage()[1][i][3] ? t(' 摘录', ' excerpt') : ''}</b><span class="mono grow">${s.page.replace('ShowCase', '')}ShowCase.axaml</span>${ib('copyEx:' + i, 'copy', t('复制代码', 'Copy code'))}${compact ? ib('openCode:' + i, 'maximize-2', t('展开源码', 'Expand source')) : ''}</div><div class="editor scroll">${lines}</div></div>`;
    }
    function indexList(indices) {
      return indices.map((i, position) => {
        const title = eHTML(titleFor(i));
        const number = String(position + 1).padStart(2, '0');
        const selected = s.focus && s.example === i;
        const meta = !liveAt(i) ? t(' · 仅摘录', ' · Excerpt') : '';
        return action('jump:' + i,
          `<span class="num">${number}</span><span>${title}</span>`,
          'ix' + (selected ? ' here' : ''),
          `title="${title}${meta}" aria-label="${number} ${title}${meta}"` + (selected ? ' aria-current="true"' : ''));
      }).join('');
    }
    function sources(i) {
      dialog(
        titleFor(i),
        `<div class="sheet-inner">${description(i) ? '<p>' + eHTML(description(i)) + '</p>' : ''}${codeView(i)}</div>`,
      );
    }
    function basicDemo(i, top = false) {
      const scene = isCombo() && i === 3;
      return `<div class="liveDemo ${scene ? 'isScene' : ''} ${top ? 'featureDemo' : ''}" data-kind="${s.page}">${isCombo() ? comboSample(i) : isButton() ? btnSample(i) : dynamicDemo(s.page, i)}</div>`;
    }
    function leadActions(i, top) {
      const inlineCode = top && s.focus && visibleExamples().length > 1;
      return `<div class="row controlsX">${top && isButton() && i === 0 ? ib('configure', 'sliders-horizontal', t('示例参数', 'Example settings'), demo().configure ? 'on' : '') : ''}${top ? ib('clean', 'rotate-ccw', t('重置示例', 'Reset sample')) : ''}${!inlineCode && codeAt(i) ? (top ? action('openCode:' + i, icon('code-xml') + t('源码', 'Code'), 'check-code') : ib('openCode:' + i, 'code-xml', t('查看源码', 'View source') + ' · ' + titleFor(i))) : ''}${ib('big:' + i, 'maximize-2', t('放大预览', 'Zoom') + ' · ' + titleFor(i))}</div>`;
    }
    function lead(i, focus = false) {
      if (!liveAt(i))
        return `<div class="read-example"><h2>${titleFor(i)}</h2><small class="muted">${t('仅提供示例摘录','Excerpt only')}</small><p>${eHTML(description(i))}</p></div>${codeView(i, true)}`;
      const title = isCombo() && i === 3 ? t('城市代码与选择确认', 'City selection and binding') : titleFor(i);
      const desc =
        s.page === 'AdaptiveLayoutShowCase'
          ? t(
              '拖动滑块，观察两侧面板如何在完整内容、图标和收起状态之间切换。',
              'Resize to compare pane states.',
            )
          : s.page === 'DataGrid'
            ? t('点击表头排序，或从操作列打开对应组件。', 'Sort by name or open a control.')
            : isCombo() && i === 3
              ? t('选中城市后显示名称，绑定值保留城市代码。', 'Display the name and bind the code.')
              : description(i);
      return `<article class="spotlight" data-example="${i}">${basicDemo(i, true)}${isButton() && demo().configure && i === 0 ? buttonLab() : ''}<div class="featureEnd"><div class="grow"><h3>${title}</h3>${desc ? `<p>${eHTML(desc)}</p>` : ''}</div>${leadActions(i, true)}</div></article>${focus ? codeView(i, true) : ''}`;
    }
    // Product input. A large focus budget is independent of browse column count.
    const previewWidths = {
      DataGrid: 760, AdaptiveLayoutShowCase: 760, GridShowCase: 760,
      SplitterShowCase: 760, MasonryShowCase: 760, FlexPanelShowCase: 760,
    };
    const stretchExamples = new Set(['Watermark']);
    const singleColumn = new Set([
      'AdaptiveLayoutShowCase', 'GridShowCase', 'SplitterShowCase', 'MasonryShowCase', 'FlexPanelShowCase',
    ]);
    const rowSpans = {
      DataGrid: [1, 3, 5],
      DropdownButton: [4],
      Button: [6, 9, 11, 12],
      ComboBox: [3],
      ToggleSwitch: [5],
      Alert: [7],
      Slider: [7],
      ColorPicker: [1, 13],
    };
    const needSpace = {
      DropdownButton: { 1: 360, 2: 360 },
      ComboBox: { 2: 390, 9: 388 },
      Modal: { 4: 380 },
      DatePicker: { 6: 350, 11: 420 },
    };
    function layoutExamples() {
      const room = $('.showroom');
      if (!room) return;
      const w = room.clientWidth;
      const reserve = previewWidths[s.page] ?? 520;
      const extent = $('.focusShell') ? growth(w, reserve, reserve + 200) : 0;
      const compact = extent < 168;
      const active = document.activeElement;
      const inMenu = active.closest('.menu-index');
      const inIndex = active.closest('.localIndex');
      room.dataset.indexWidth = extent;
      room.style.setProperty('--index-width', extent + 'px');
      room.dataset.compact = String(compact);
      room.dataset.numbered = String(extent < 112);
      const index = $('.localIndex');
      if (index) {
        index.hidden = extent < 44;
        if (!compact) {
          $('.indexlist').hidden = true;
          $('.menu-index button').setAttribute('aria-expanded', 'false');
        }
        if (inMenu && !compact) $('.localIndex .here')?.focus({ preventScroll: true });
        if (inIndex && index.hidden) $('.menu-index button')?.focus({ preventScroll: true });
        if (!index.hidden) visible($('.localIndex .here'), index);
      }
      const panelWidth = $('.examplesGrid')?.clientWidth ?? w;
      room.dataset.one = String(panelWidth < 656);
      const slot = (panelWidth - 16) / 2;
      let pending;
      for (const card of $$('.examplesGrid .specimen')) {
        const i = +card.dataset.example;
        const wide =
          s.stack ||
          slot < 320 ||
          singleColumn.has(s.page) ||
          !liveAt(i) ||
          rowSpans[s.page]?.includes(i) ||
          slot < (needSpace[s.page]?.[i] || 0);
        card.classList.toggle('fullrow', !!wide);
        if (wide) {
          pending?.classList.add('fullrow');
          pending = null;
        } else pending = pending ? null : card;
      }
      pending?.classList.add('fullrow');
    }
    function cardSample(i) {
      const summary = description(i);
      return `<article data-example="${i}" class="specimen"><div class="sampleHead">
        <div class="grow"><h3>${eHTML(titleFor(i))}</h3>${summary ? `<p>${eHTML(summary)}</p>` : ''}</div>
        ${leadActions(i, false)}</div>${basicDemo(i)}</article>`;
    }
    function sample(i) {
      if (liveAt(i)) return renderExample(i, cardSample);
      const title = eHTML(titleFor(i));
      return `<article data-example="${i}" class="specimen fullrow excerpt">
        <div class="sampleHead"><h3>${title}</h3><div class="row muted small">${t('仅摘录','Excerpt')}
        ${codeAt(i) ? ib('openCode:' + i, 'code-xml', t('查看源码', 'View source') + ' · ' + title) : ''}</div></div>
        <p>${eHTML(description(i))}</p></article>`;
    }
    function partsDemo(parts) {
      const j = Math.max(0, Math.min(parts.length - 1, s.part || 0)),
        [name, desc] = parts[j];
      const mark = (key, txt) => `<span class="${key === name ? 'loc' : ''}">${txt}</span>`;
      const visual = isCombo()
        ? mark(
            'root',
            mark(
              'frame',
              `<div class="partField">${mark('prefix', icon('search'))}${mark('content', mark(name === 'placeholder' ? 'placeholder' : 'input', name === 'placeholder' ? t('请选择', 'Select') : 'Al'))}${mark('suffix', mark('clear', icon('circle-x')) + mark('indicator', icon('chevron-down')))}</div>`,
            ),
          ) +
          mark(
            'popup.root',
            mark(
              'popup.list',
              '<div class="partMenu">' +
                (name === 'popup.empty'
                  ? mark(name, t('暂无数据', 'No results'))
                  : mark('popup.listItem', 'Alpha') + '<div>Alpine</div>') +
                '</div>',
            ),
          )
        : isButton()
          ? mark(
              'root',
              '<div class="live Primary">' +
                mark('icon', icon('plus')) +
                mark('content', t('新建', 'New')) +
                '</div>',
            )
          : basicDemo(0, true);
      return `<div class="partsView"><div><div class="partPicture"><div class="part-content" data-c="${isCombo()}">${visual}</div></div><div class="infoPart"><b class="mono">${name}</b><p>${eHTML(desc)}</p></div></div><div class="partNames scroll">${parts.map(([k], i) => action('part:' + i, icon('scan') + k, 'ix ' + (j === i ? 'here' : ''))).join('')}</div></div>`;
    }
    function detail(e) {
      const [meta, , parts] = catalogPage(),
        list = visibleExamples(),
        i = currentIndex(),
        count = list.length,
        tab = s.tab === 'parts' && parts.length;
      s.example = i;
      const shortcut = action(
        'meta',
        icon('package') + '<span>' + eHTML(meta[2] || 'AtomUI') + '</span>',
        'short meta-btn',
        'aria-label="' + t('组件信息', 'Component info') + '"',
      );
      const intro = isCombo()
        ? t(
            '从下拉列表中选择一项，支持输入过滤、自定义选项和数据绑定。',
            'Select an option, type to filter, or bind a value.',
          )
        : meta[0] ||
          {
            Card: t('把相关内容放在一起展示。', 'Group related content together.'),
            List: t('分组浏览与选择列表项。', 'Browse and select items by group.'),
            TextEffects: t('点击文字，重新播放渐显效果。', 'Click the text to replay the reveal.'),
            Expander: t('展开或折叠详细内容。', 'Expand and collapse details.'),
          }[s.page] ||
          '';
      const expanded = s.focus && count > 1;
      const tabBtn = (v, ic, title, badge = '') =>
        action(
          'tab:' + v,
          icon(ic) + title + (badge ? '<small>' + badge + '</small>' : ''),
          'row ' + ((v === 'parts' ? tab : !tab) ? 'current' : ''),
        );
      const related = data.filter((k) => k[1] === e[1] && k !== e).slice(0, 4);
      const switcher = `<div class="switcher">${[t('浏览示例', 'Browse'), t('专注模式', 'Focus')].map((v, j) => action('layoutEx:' + j, icon(j ? 'panel-right-open' : 'layout-grid'), '', `aria-label="${v}" title="${v}" aria-pressed="${!!j === s.focus}"`)).join('')}</div>`;
      const browse = () => {
        const [first, ...rest] = list;
        const leadItem = renderExample(first, lead);
        if (!rest.length) return leadItem;
        const columns = singleColumn.has(s.page) ? '' : action('columns',
          icon(s.stack ? 'columns-2' : 'rows-2') + (s.stack ? t('双列', 'Grid') : t('单列', 'List')), 'short');
        return leadItem + `<div class="headingEx row spread"><h2>${t('更多用法', 'More examples')}</h2>${columns}</div>
          <div class="examplesGrid ${s.stack ? 'single' : ''}">${rest.map(sample).join('')}</div>`;
      };
      const stage = !count
        ? `<div class="read-example"><p>${t('当前条件下没有可用示例。', 'No examples match this selection.')}</p>
            ${action('returnCatalog', t('返回图鉴', 'Back to components'), 'soft')}</div>`
        : expanded
          ? `<div class="focusShell"><div class="focus-demo">${lead(i, true)}</div><nav aria-label="${t('本页示例', 'On this page')}" class="localIndex scroll"><h3>${icon('list')}${t('本页示例', 'On this page')}</h3>${indexList(list)}</nav></div>`
          : browse();
      return `<div class="showroom" data-focused="${!!expanded}">
    <div class="row spread topline"><div class="bread">${action('returnCatalog', t('组件图鉴', 'Components'))}${icon('chevron-right')}${action('cat:' + e[1], cat(e[1]))}</div><div class="row meta-line">${shortcut}<span class="rule"></span>${ib('settings', 'palette', t('主题设置', 'Themes'))}</div></div>
    <div class="page-head"><h1><span lang="en">${e[2]}</span>${s.en ? '' : '<small lang="zh-CN">' + e[3] + '</small>'}</h1>${meta[4] ? '<span class="status-mini"><span>' + (s.en ? ({ 稳定: 'Stable', 预览: 'Preview' }[meta[4]] ?? meta[4]) : meta[4]) + '</span></span>' : ''}</div>
    <p class="pdesc">${eHTML(intro)}</p>
    <div class="stripX"><div class="tabs">${tabBtn('demo', 'blocks', t('示例', 'Examples'), count)}${parts.length ? tabBtn('parts', 'scan-line', t('语义部件', 'Semantic parts')) : ''}</div>
     ${!tab && count > 1 ? `<div class="row extraTools"><div class="menu-index">${action('jumpmenu', icon('list') + t('示例目录', 'Index') + icon('chevron-down'), 'short', 'aria-expanded="false"')}<div class="indexlist scroll" hidden>${indexList(list)}</div></div>${switcher}</div>` : ''}
    </div>
    ${tab ? partsDemo(parts) : stage}
    <div class="relativeLinks"><h3>${t('同类组件', 'Related')}</h3>${related.map((x) => action('go:' + x[0], x[2] + icon('arrow-up-right'), 'short')).join('')}</div>
   </div>`;
    }
    function jump(i, render = true) {
      s.example = i;
      const b = $('.indexlist');
      if (b) b.hidden = true;
      if (s.focus && render) view();
      const item = s.focus ? $('.focusShell') : $('[data-example="' + i + '"]');
      const main = $('main');
      if (s.focus || i === visibleExamples()[0]) {
        main.scrollTop = 0;
      } else if (item) {
        const inset = $('.stripX').offsetHeight + 16;
        main.scrollTop += (item.getBoundingClientRect().top - main.getBoundingClientRect().top) / scale - inset;
      }
      if (s.focus) {
        visible($('.localIndex .here'), $('.localIndex'));
        ($('.showroom').dataset.compact === 'true' ? $('.menu-index button') : $('.localIndex .here'))?.focus({
          preventScroll: true,
        });
      } else if (item) {
        item.classList.remove('pulsed');
        void item.offsetWidth;
        item.classList.add('pulsed');
      }
    }
    function zoomCase(i) {
      const live = $('[data-example="' + i + '"] .liveDemo');
      if (!live) return;
      zoomOrigin = $('[data-act="big:' + i + '"]') || app.ownerDocument.activeElement;
      const pos = document.createElement('div');
      pos.className = 'keepPos';
      pos.style.height = live.offsetHeight + 'px';
      live.replaceWith(pos);
      const close = t('退出放大', 'Exit zoom');
      const stretch = stretchExamples.has(s.page);
      app.insertAdjacentHTML(
        'beforeend',
        `<section class="replace show-zoom" role="dialog" aria-modal="true" aria-labelledby="zoom-title">
          <div class="zoomLayout${stretch ? ' stretch' : ''}">
            <div class="zoomHeader">
              <h2 id="zoom-title">${eHTML(titleFor(i))}</h2>
              <div class="row">
                ${codeAt(i) ? ib('openCode:' + i, 'code-xml', t('查看源码', 'View code')) : ''}
                ${action('exitBig', icon('minimize-2') + close + '<kbd>Esc</kbd>', 'row zoomExit', `aria-label="${close}"`)}
              </div>
              ${description(i) ? `<p class="scroll">${eHTML(description(i))}</p>` : ''}
            </div>
            <div class="zoomBody scroll"></div>
          </div>
        </section>`,
      );
      $('.zoomBody').append(live);
      $('.replace').dataset.which = i;
      $('.workspace').inert = true;
      $('.toolbar').inert = true;
      $('.show-zoom [data-act="exitBig"]').focus({ preventScroll: true });
    }
    function exitZoom() {
      const xx = $('.show-zoom');
      if (!xx) return;
      dismissList();
      $('.keepPos')?.replaceWith(xx.querySelector('.liveDemo'));
      xx.remove();
      $('.workspace').inert = false;
      $('.toolbar').inert = false;
      const trigger = $('[data-act="big:' + xx.dataset.which + '"]');
      restoreFocus(zoomOrigin, trigger);
      zoomOrigin = null;
    }
    async function copyExample(i) {
      try {
        await navigator.clipboard.writeText(snippet(i));
        toast(t('已复制 AXAML', 'Copied'));
      } catch {
        const ed = $('.sheet-inner .editor') || $('.embedded .editor');
        if (!ed) return;
        const r = document.createRange(),
          sel = window.getSelection();
        r.selectNodeContents(ed);
        sel.removeAllRanges();
        sel.addRange(r);
        toast(t('已选中，按 ⌘C 或 Ctrl+C 复制', 'Selected. Press Ctrl/Cmd+C'));
      }
    }
    function handleDemo(a, b, btn) {
      const i = Number(b);
      if (a === 'drop') {
        openDropdown(btn);
        return;
      }
      if (a === 'dropPick') {
        dismissList();
        toast([t('已剪切', 'Cut'), t('已复制', 'Copied'), t('已粘贴', 'Pasted'), t('已删除', 'Deleted')][i]);
        return;
      }
      if (a === 'expandPane') {
        demo().px0 = i;
        view();
        return;
      }
      if (a === 'messageBox') {
        dialog(
          b,
          '<div style="margin:20px 0">' +
            t('操作结果', 'Result') +
            ' · ' +
            eHTML(b) +
            '</div>' +
            action('dismiss', t('确定', 'OK'), 'primary'),
        );
        return;
      }
      if (a === 'showAlert' || a === 'closeAlert') {
        demo().closed = a === 'closeAlert';
        view();
        return;
      }
      if (a === 'cal') {
        if (btn.closest('.c-pane')) {
          demo().hideCal = !demo().hideCal;
          view();
        } else dialog(t('选择日期', 'Date'), playground(current()));
        return;
      }
      if (a === 'selectMock') {
        demo().queued = !demo().queued;
        view();
        return;
      }
      if (a === 'jumpmenu') {
        const menu = $('.indexlist');
        menu.hidden = !menu.hidden;
        btn.setAttribute('aria-expanded', String(!menu.hidden));
        if (!menu.hidden) visible(menu.querySelector('.here'), menu);
        return;
      }
      if (a === 'jump') {
        jump(i);
        $('.menu-index button')?.setAttribute('aria-expanded', 'false');
        return;
      }
      if (a === 'big') {
        zoomCase(i);
        return;
      }
      if (a === 'exitBig') {
        exitZoom();
        return;
      }
      if (a === 'openCode') {
        sources(i);
        return;
      }
      if (a === 'copyEx') {
        copyExample(i);
        return;
      }
      if (a === 'layoutEx') {
        if (s.focus === !!i) return;
        const main = $('main');
        const target = currentIndex();
        if (i) browsePosition = { target, offset: main.scrollTop };
        s.focus = !!i;
        s.example = target;
        view();
        // Preserve a valid viewport. Only restore a deeper offset if the shorter view clamped it.
        if (i) browsePosition.clamped = main.scrollTop < browsePosition.offset;
        else if (browsePosition?.target !== target) jump(target, false);
        else if (browsePosition.clamped) main.scrollTop = browsePosition.offset;
        $('[data-act="layoutEx:' + i + '"]').focus({ preventScroll: true });
        return;
      }
      if (a === 'columns') {
        s.stack = !s.stack;
        view();
        return;
      }
      if (a === 'part') {
        s.part = i;
        const pos = $('.partNames').scrollTop;
        view();
        $('.partNames').scrollTop = pos;
        visible($('.partNames .here'), $('.partNames'));
        return;
      }
      if (a === 'meta') {
        const info = catalogPage()[0];
        dialog(
          heading(),
          '<div class="section">' +
            [t('命名空间', 'Namespace'), t('所属包', 'Package'), t('基类', 'Base class')]
              .map((n, j) =>
                info[j + 1] ? '<p>' + n + '</p><div class="mono">' + eHTML(info[j + 1]) + '</div>' : '',
              )
              .join('') +
            '</div>',
        );
        return;
      }
      if (a === 'chooseValue') {
        const k = $('.cb.is-open')?.dataset.box;
        if (k) selectItem(k, i);
        return;
      }
      if (a === 'erase') {
        selectItem(btn.closest('.cb').dataset.box, -1);
        return;
      }
      if (a === 'bind') {
        selectItem('bound', i);
        return;
      }
      if (a === 'cb') {
        const box = btn.closest('.cb');
        if (box.classList.contains('is-open')) dismissList();
        else openList(box);
        return;
      }
      if (a === 'notify') {
        toast(t('已触发示例操作', 'Action triggered'));
        return;
      }
      if (a === 'clean') {
        states.delete(s.example);
        view();
        return;
      }
      if (a === 'busy') {
        demo().busy = !demo().busy;
        view();
        return;
      }
      if (a === 'n') {
        demo().n = i;
        view();
        return;
      }
      if (a === 'configure') {
        demo().configure = !demo().configure;
        view();
        return;
      }
    }

    function view() {
      dismissList();
      const zoom = $('.show-zoom')?.dataset.which;
      if (zoom !== undefined) exitZoom();
      document.getElementById('visibilityTest').hidden = !isCombo() || s.tab !== 'demo';
      const main = $('main'),
        y = main.scrollTop;
      main.innerHTML = `<div class="inside">${s.page === 'overview' || s.page === 'community' ? localInfo() : current() ? detail(current()) : catalog()}</div>`;
      syncPanes();
      main.scrollTop = y;
      if (zoom !== undefined) zoomCase(+zoom);
    }
    function restoreFocus(origin, fallback) {
      for (const node of [origin, fallback, $('.menu-index button'), $('.sideaction')]) {
        if (node?.isConnected && node.getClientRects().length && !node.closest('[inert]')) {
          node.focus({ preventScroll: true });
          if (document.activeElement === node) break;
        }
      }
    }
    function dialog(title, content) {
      dialogOrigin = app.ownerDocument.activeElement;
      const host = $('.show-zoom') || $('.workspace');
      host.inert = true;
      $('.toolbar').inert = true;
      $('.modal-slot').innerHTML =
        `<div class="shade"><section class="dialog" role="dialog" aria-modal="true" aria-label="${title}"><div class="row spread"><h3>${title}</h3>${ib('dismiss', 'x', t('关闭', 'Close'))}</div>${content}</section></div>`;
      $('.dialog button').focus({ preventScroll: true });
    }
    function dismiss() {
      $('.modal-slot').replaceChildren();
      ($('.show-zoom') || $('.workspace')).inert = false;
      $('.toolbar').inert = !!$('.show-zoom');
      restoreFocus(dialogOrigin, $('.show-zoom [data-act="exitBig"]'));
      dialogOrigin = null;
    }
    function settings() {
      const choices = (items, selected, act) =>
        '<div class="switcher" style="width:fit-content;gap:2px;flex-wrap:wrap">' +
        items.map((n, k) => action(act + ':' + k, n, '', 'aria-pressed="' + (k === selected) + '"')).join('') +
        '</div>';
      dialog(
        t('外观设置', 'Appearance'),
        `<div class="section">${t('显示模式', 'Appearance')}${choices([t('浅色', 'Light'), t('深色', 'Dark')], s.mode === 'light' ? 0 : 1, 'mode')}</div>
   <div class="section">${t('设计语言', 'Design language')}${choices(designs, s.design, 'style')}</div>
   <div class="section">${t('组件主色', 'Component color')}<div class="row" style="gap:16px;padding:4px">${swatches(tint(), 'accent')}</div></div>
   <div class="section">${t('界面语言', 'Language')}${choices(['简体中文', 'English'], +s.en, 'lang')}</div>
   <div class="row" style="margin-top:27px;justify-content:end">${action('dismiss', t('完成', 'Done'), 'primary')}</div>`,
      );
    }
    function refresh() {
      const pos = $('main').scrollTop,
        navpos = $('.navitems').scrollTop;
      frame();
      $('main').scrollTop = pos;
      $('.navitems').scrollTop = navpos;
    }
    function handle(a, b, button) {
      const n = Number(b);
      if (a === 'returnCatalog') return backToCatalog();
      if (['home', 'overview', 'community'].includes(a)) {
        if (a === 'home' && s.page !== 'home') s.all = false;
        go(a);
      } else if (a === 'go' && !composing) go(b);
      else if (a === 'menu') {
        $('.window-menu').hidden = !$('.window-menu').hidden;
        button.setAttribute('aria-expanded', String(!$('.window-menu').hidden));
      } else if (a === 'direction') {
        app.dataset.rtl = app.dataset.rtl === 'yes' ? 'no' : 'yes';
        updateChrome();
        syncPanes();
      } else if (a === 'win') {
        windowAction(b);
      } else if (a === 'windowPrefs') {
        windowPrefs();
      } else if (a === 'side') {
        if (mobile) {
          mobile = false;
          $('.workspace').classList.remove('mobile-open');
        } else if (s.hidden && navigation(width, false).expanded) {
          s.hidden = false;
        } else if (small()) {
          mobile = true;
          $('.workspace').classList.add('mobile-open');
        } else {
          s.hidden = true;
          mobile = false;
        }
        syncPanes();
      } else if (a === 'search') {
        focusFind();
      } else if (a === 'clear') {
        q = '';
        $('.find input').value = '';
        nav();
        focusFind();
      } else if (a === 'group' || a === 'cat') {
        if (a === 'group' && s.opened.includes(n)) {
          s.opened = s.opened.filter((i) => i !== n);
          nav();
        } else {
          s.opened = [...new Set([...s.opened, n])];
          go('g:' + n);
        }
      } else if (a === 'all') {
        s.all = !s.all;
        view();
        $('main').scrollTop = 0;
      } else if (a === 'tab') {
        s.tab = b;
        view();
      } else if (a === 'try') {
        toast(t('已触发按钮点击', 'Button clicked'));
      } else if (a === 'modal-ok') {
        dismiss();
        toast(t('已确认', 'Confirmed'));
      } else if (a === 'confirm') {
        dialog(
          t('保存更改？', 'Save changes?'),
          `<p>${t('保存后将使用新的显示设置。', 'Your new display settings will take effect.')}</p><div class="row" style="justify-content:flex-end">${action('dismiss', t('取消', 'Cancel'), 'soft')}${action('modal-ok', t('确认', 'Confirm'), 'primary')}</div>`,
        );
      } else if (['sort', 'date', 'color', 'row'].includes(a)) {
        if (a === 'date') {
          demo().date = n;
          if ($('.dialog .calendar')) dismiss();
        }
        if (a === 'sort') demo().sort = !demo().sort;
        if (a === 'row') demo().chosen = n;
        if (a === 'color') demo().hue = colors[n];
        view();
      } else if (a === 'start') {
        go('overview');
      } else if (a === 'install') {
        s.installKind = n;
        view();
      } else if (a === 'copycmd') {
        copyCmd();
      } else if (a === 'inspect') {
        const [k, index, dark] = b.split(',');
        nativeZoom(
          k,
          index === undefined ? s.design : +index,
          dark === undefined ? s.mode === 'dark' : !!+dark,
        );
      } else if (a === 'qr') {
        const txt = db.labels[s.docLocale] || db.labels[s.en ? 'en-US' : 'zh-CN'];
        dialog(
          escapeHtml(txt[b]),
          `<div class="qr-large"><img src="${db.media[b]}" alt="${escapeHtml(txt[b])}"></div><p class="qr-note">${escapeHtml(txt[b + 'Description'])}</p>`,
        );
      } else if (a === 'tutorial') {
        go('Button');
      } else if (a === 'dismiss') {
        dismiss();
      } else if (a === 'design') {
        $('.pop').hidden = !$('.pop').hidden;
        button.setAttribute('aria-expanded', String(!$('.pop').hidden));
      } else if (a === 'settings') {
        settings();
      } else if (['style', 'choose', 'mode', 'lang', 'accent', 'appearance', 'language'].includes(a)) {
        if (a === 'mode') s.mode = n ? 'dark' : 'light';
        if (a === 'style' || a === 'choose') {
          s.design = n;
          s.accent = null;
        }
        if (a === 'lang') {
          s.en = !!n;
          s.docLocale = '';
        }
        if (a === 'accent') s.accent = colors[n];
        if (a === 'appearance') s.mode = s.mode === 'light' ? 'dark' : 'light';
        if (a === 'language') {
          s.en = !s.en;
          s.docLocale = '';
        }
        refresh();
        if (['mode', 'style', 'lang', 'accent'].includes(a)) settings();
      } else handleDemo(a, b, button);
    }
    app.addEventListener('click', (ev) => {
      const btn = ev.target.closest('[data-act]');
      if (!ev.target.closest('.menu-key')) {
        $('.window-menu').hidden = true;
        $('.menu-key').setAttribute('aria-expanded', 'false');
      }
      if (!ev.target.closest('.chooser')) {
        $('.pop').hidden = true;
        $('.design').setAttribute('aria-expanded', 'false');
      }
      if (ev.target.matches('.shade')) {
        dismiss();
        return;
      }
      if (!btn || btn.disabled) {
        const box = ev.target.closest('.cb');
        if (box) {
          if (box.classList.contains('is-open')) dismissList();
          else openList(box);
        }
        return;
      }
      ev.preventDefault();
      const [a, b] = btn.dataset.act.split(':');
      handle(a, b, btn);
    });
    app.addEventListener('change', (ev) => {
      const el = ev.target,
        k = el.dataset.opt;
      if (el.hasAttribute('data-docs-lang')) {
        s.docLocale = el.value;
        view();
        return;
      }
      if (el.dataset.wpref) {
        const key = el.dataset.wpref;
        windowSettings[key] = el.checked;
        if (key === 'pin' && !el.checked) pinned = false;
        if ((key === 'full' || key === 'max') && windowMode === key && !el.checked) windowMode = 'normal';
        updateChrome();
        measure();
        return;
      }
      if (!k) return;
      demo()[k] = el.type === 'checkbox' ? el.checked : el.value;
    });
    app.addEventListener('keydown', (ev) => {
      if (ev.isComposing || composing) return;
      if (ev.key === 'Escape') {
        if (ev.defaultPrevented) return;
        if ($('.shade') || $('.replace') || !$('.window-menu').hidden || !$('.pop').hidden || mobile)
          ev.preventDefault();
        if ($('.shade')) dismiss();
        else if ($('.replace')) exitZoom();
        else if (!$('.window-menu').hidden) {
          $('.window-menu').hidden = true;
          $('.menu-key').setAttribute('aria-expanded', 'false');
          $('.menu-key').focus({ preventScroll: true });
        } else if (!$('.pop').hidden) {
          $('.pop').hidden = true;
          $('.design').setAttribute('aria-expanded', 'false');
        } else if (mobile) {
          mobile = false;
          $('.workspace').classList.remove('mobile-open');
          syncPanes();
          $('.sideaction').focus({ preventScroll: true });
        }
      }
      if (ev.key === 'Tab' && ($('.dialog') || $('.show-zoom'))) {
        const host = $('.dialog') || $('.show-zoom');
        const items = [...host.querySelectorAll('button,a[href],input,select,textarea,[tabindex="0"]')]
            .filter(el => !el.disabled && el.getClientRects().length),
          first = items[0],
          last = items.at(-1);
        if (ev.shiftKey && ev.target === first) {
          ev.preventDefault();
          last.focus();
        }
        if (!ev.shiftKey && ev.target === last) {
          ev.preventDefault();
          first.focus();
        }
      }
    });
    function isCaptionSurface(el) {
      return el.closest('.toolbar') && !el.closest('button,.main-menu,.chooser,.traffic,.captions,.tools');
    }
    app.addEventListener('dblclick', (ev) => {
      if (isCaptionSurface(ev.target) && windowMode !== 'full') windowAction('max');
    });
    app.addEventListener('pointerdown', (ev) => {
      if (!isCaptionSurface(ev.target) || !windowSettings.move || ev.button !== 0 || windowMode !== 'normal')
        return;
      moving = { x: ev.clientX, offset: windowX };
      app.setPointerCapture(ev.pointerId);
    });
    app.addEventListener('pointermove', (ev) => {
      if (moving) {
        windowX = moving.offset + ev.clientX - moving.x;
        positionWindow();
      }
      if (windowMode === 'full' && ev.target.closest('.reveal-edge')) $('.toolbar').classList.add('revealed');
      if (
        windowMode === 'full' &&
        !ev.target.closest('.toolbar,.reveal-edge') &&
        $('.window-menu').hidden &&
        $('.pop').hidden
      )
        $('.toolbar').classList.remove('revealed');
    });
    app.addEventListener('lostpointercapture', () => {
      moving = null;
    });
    document.addEventListener('keydown', (ev) => {
      if (app.getClientRects().length && ev.key === 'Escape' && windowMode === 'full' && !ev.defaultPrevented)
        windowAction('exit');
      if (
        app.getClientRects().length &&
        (ev.metaKey || ev.ctrlKey) &&
        ev.key.toLowerCase() === 'k' &&
        !$('.shade') &&
        !$('.replace')
      ) {
        ev.preventDefault();
        focusFind();
      }
    });

    frame();
    visible($('.subnav.cur'), $('.navitems'));
    measure();
    syncPanes();
    if (globalThis.ResizeObserver)
      new ResizeObserver(() => {
        measure();
        syncPanes();
      }).observe(container);
  }

  build(root.querySelector('.gallery'), 'gallery');
})();
