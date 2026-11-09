(() => {
  const canvasWidth = 1920;
  const canvasHeight = 1080;
  const screens = [
    ['hud.html', 'Run HUD', '01'],
    ['level-up.html', 'Level up', '02'],
    ['level-up-special.html', 'Special level-up', '02B'],
    ['stats.html', 'TAB stats', '03'],
    ['run-history.html', 'Run history', '04'],
    ['run-summary.html', 'Run summary', '04B'],
    ['hero-wizard.html', 'Loadout', '05'],
    ['main-menu.html', 'Main menu', '06'],
    ['catalog.html', 'Catalog · Schools and perks', '07'],
    ['mobs-catalog.html', 'Catalog · Mobs', '08']
  ];
  const embedded = window.self !== window.top;
  const fileName = decodeURIComponent(window.location.pathname.split('/').pop());
  const screenIndex = screens.findIndex(([file]) => file === fileName);
  const navHeight = embedded ? 0 : 58;

  function numbered(index) {
    return screens[index][2];
  }

  function addReviewNavigation() {
    if (embedded || screenIndex < 0) return;
    const nav = document.createElement('nav');
    nav.className = 'review-nav';
    const previous = screenIndex > 0
      ? `<a href="${screens[screenIndex - 1][0]}" aria-label="Previous preview">←</a>`
      : '<span class="nav-disabled">←</span>';
    const next = screenIndex < screens.length - 1
      ? `<a href="${screens[screenIndex + 1][0]}" aria-label="Next preview">→</a>`
      : '<span class="nav-disabled">→</span>';
    nav.innerHTML = `${previous}<a class="review-title" href="index.html">` +
      `${numbered(screenIndex)} · ${screens[screenIndex][1]}</a>${next}`;
    document.body.appendChild(nav);
  }

  function fitScreen() {
    const screen = document.querySelector('.screen');
    if (!screen) return;

    const availableHeight = window.innerHeight - navHeight;
    const scale = Math.min(
      window.innerWidth / canvasWidth,
      availableHeight / canvasHeight
    );

    screen.style.position = 'fixed';
    screen.style.left = `${(window.innerWidth - canvasWidth * scale) / 2}px`;
    screen.style.top = `${navHeight + (availableHeight - canvasHeight * scale) / 2}px`;
    screen.style.transformOrigin = 'top left';
    screen.style.transform = `scale(${scale})`;
  }

  document.documentElement.style.background = '#171126';
  document.body.style.overflow = 'hidden';
  addReviewNavigation();
  if (!embedded) {
    window.addEventListener('keydown', event => {
      if (event.key === 'ArrowLeft' && screenIndex > 0)
        window.location.href = screens[screenIndex - 1][0];
      if (event.key === 'ArrowRight' && screenIndex < screens.length - 1)
        window.location.href = screens[screenIndex + 1][0];
    });
  }
  window.addEventListener('resize', fitScreen);
  fitScreen();
})();
