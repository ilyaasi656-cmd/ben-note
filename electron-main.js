/* Ben Note — Electron entry (desktop app) */
const { app, BrowserWindow, Menu, shell } = require('electron');
const path = require('path');

const SMOKE = process.env.PAPER_NOTES_SMOKE === '1';

// launch flags: --delay=SECONDS (start hidden then appear) and --note=TEXT (add a note at start)
function argValue(name) {
  const p = '--' + name + '=';
  const a = process.argv.find(x => x.indexOf(p) === 0);
  return a ? a.slice(p.length) : '';
}
const DELAY = Math.max(0, +argValue('delay') || 0);
const NOTE = argValue('note');

// fixed data folder so notes survive app renames
app.setPath('userData', path.join(app.getPath('appData'), 'Ben Note'));

if (!app.requestSingleInstanceLock()) {
  app.quit();
} else {
  let win = null;
  app.on('second-instance', () => {
    if (win) { if (win.isMinimized()) win.restore(); win.focus(); }
  });

  function createWindow() {
    Menu.setApplicationMenu(null);
    win = new BrowserWindow({
      width: 1440,
      height: 900,
      minWidth: 900,
      minHeight: 600,
      backgroundColor: '#f5efdf',
      title: 'Ben Note',
      icon: path.join(__dirname, 'assets', 'icon.ico'),
      autoHideMenuBar: true,
      show: !SMOKE && DELAY === 0,
      skipTaskbar: !SMOKE && DELAY > 0,
      webPreferences: {
        contextIsolation: true,
        nodeIntegration: false,
        sandbox: true,
        spellcheck: false
      }
    });
    win.setMenuBarVisibility(false);
    win.webContents.setWindowOpenHandler(({ url }) => {
      if (/^https?:/i.test(url)) shell.openExternal(url);
      return { action: 'deny' };
    });
    let revealed = false;
    const reveal = () => {
      if (revealed || SMOKE || !win || win.isDestroyed()) return;
      revealed = true;
      win.setSkipTaskbar(false);
      win.show();
      win.focus();
    };
    win.once('ready-to-show', () => { if (DELAY === 0) reveal(); });
    win.webContents.on('did-finish-load', () => {
      if (SMOKE) { console.log('PAPER_NOTES_LOADED'); setTimeout(() => app.quit(), 300); return; }
      if (DELAY > 0) setTimeout(reveal, DELAY * 1000);
      else reveal();
    });
    win.webContents.on('did-fail-load', (e, code, desc) => {
      console.error('PAPER_NOTES_FAIL', code, desc);
      if (SMOKE) app.exit(1);
    });
    win.loadFile(path.join(__dirname, 'index.html'), NOTE ? { query: { note: NOTE } } : undefined);
  }

  app.whenReady().then(createWindow);
  app.on('window-all-closed', () => { if (process.platform !== 'darwin') app.quit(); });
  app.on('activate', () => { if (BrowserWindow.getAllWindows().length === 0) createWindow(); });
}
