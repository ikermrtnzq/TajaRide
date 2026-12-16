// Ejecutar desde tests/Recogidas con playwright-core, Chrome y la compilación Chat.
const { chromium } = require('playwright-core');
const { spawn } = require('node:child_process');
const path = require('node:path');
const assert = require('node:assert/strict');
const root = path.resolve('../../tajaride.frontend/dist/tajaride-web/browser');
const host = spawn('dotnet', ['bin/Chat/net10.0/Recogidas.dll', '--chat', '--navegador'], {windowsHide:true});
host.stderr.pipe(process.stderr);

async function probar() {
  const base = await new Promise((resolve,reject) => {
    host.stdout.on('data', data => {
      const texto = String(data);
      for (const l of texto.split('\n')) if (l.startsWith('OK ')) console.log(l.trim());
      const url = texto.match(/^http:\/\/127\.0\.0\.1:\d+/m);
      if (url) resolve(url[0]);
    });
    host.on('exit', () => reject(new Error('Host de pruebas cerrado')));
  });
  const browser = await chromium.launch({channel:'chrome',headless:true});
  try {
    async function abrir(id,width) {
      const p = await browser.newPage({viewport:{width,height:820}});
      p.setDefaultTimeout(10000);
      p.on('pageerror', e => { console.error(e); process.exitCode = 1; });
      await p.addInitScript(id => sessionStorage.setItem('token','prueba-'+id), id);
      await p.route('**/*', r => {
        const u = new URL(r.request().url());
        if (u.hostname.includes('azurewebsites')) return r.fulfill({json:{usuario:{
          idUsuario:id,nombre:id === 207 ? 'Iker' : 'Zaryab',apellidos:'Cuenta'}}});
        if (u.origin !== base) return r.abort();
        if (/^\/(api|hubs)\//.test(u.pathname) || u.pathname === '/push-sw.js') return r.continue();
        return r.fulfill({path:path.join(root,u.pathname === '/chat' ? 'index.html' : u.pathname)});
      });
      await p.goto(base+'/chat');
      await p.locator('.titulo small').filter({hasText:'En línea'}).waitFor();
      return p;
    }
    const a = await abrir(218,375);
    const b = await abrir(207,1280);
    const hilo = p => p.locator('.contacto').filter({hasText:'#4'});
    await hilo(a).click();
    await hilo(b).click();
    await a.locator('form input').fill('Mensaje desde móvil');
    await a.locator('form input').press('Enter');
    await b.getByText('Mensaje desde móvil',{exact:true}).filter({visible:true}).last().waitFor();
    await a.locator('article.propio').filter({hasText:'Mensaje desde móvil'}).filter({hasText:'Leído'}).waitFor();
    await b.locator('form input').fill('Respuesta desde escritorio');
    await b.locator('form button').click();
    await a.locator('article').filter({hasText:'Respuesta desde escritorio'}).waitFor();
    assert(await a.evaluate(() => document.documentElement.scrollWidth <= innerWidth));
    await a.getByLabel('Volver a mensajes').click();
    await hilo(a).waitFor();
    await a.close();
    const nueva = await abrir(218,375);
    await hilo(nueva).click();
    await nueva.locator('article').filter({hasText:'Respuesta desde escritorio'}).waitFor();
    console.log('OK Chrome móvil, escritorio, lectura y nueva sesión');
  } finally { await browser.close(); }
}

probar().catch(e => {console.error(e); process.exitCode=1;}).finally(() => host.stdin.end('\n'));
