(() => {
  const canvasWidth = 1920;
  const canvasHeight = 1080;

  function fitScreen() {
    const screen = document.querySelector('.screen');
    if (!screen) return;

    const scale = Math.min(
      window.innerWidth / canvasWidth,
      window.innerHeight / canvasHeight
    );

    screen.style.position = 'fixed';
    screen.style.left = `${(window.innerWidth - canvasWidth * scale) / 2}px`;
    screen.style.top = `${(window.innerHeight - canvasHeight * scale) / 2}px`;
    screen.style.transformOrigin = 'top left';
    screen.style.transform = `scale(${scale})`;
  }

  document.documentElement.style.background = '#171126';
  document.body.style.overflow = 'hidden';
  window.addEventListener('resize', fitScreen);
  fitScreen();
})();
