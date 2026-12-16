self.addEventListener('pushsubscriptionchange', event => {
  event.waitUntil(self.clients.matchAll({ type: 'window', includeUncontrolled: true })
    .then(clients => clients.forEach(client => client.postMessage('renovar-push'))));
});

self.addEventListener('push', event => {
  const aviso = event.data?.json();
  if (!aviso) return;
  event.waitUntil((async () => {
    if (aviso.url?.startsWith('/chat?') && (await self.clients.matchAll({type:'window', includeUncontrolled:true}))
        .some(c => c.visibilityState === 'visible')) return;
    await self.registration.showNotification('TajaRide', {
      body: aviso.titulo, tag: 'aviso-' + aviso.id, data: aviso.url
    });
  })());
});

self.addEventListener('notificationclick', event => {
  event.notification.close();
  const destino = event.notification.data;
  const url = new URL(/^\/(viajes\?viaje|chat\?id)=\d+$/.test(destino) ? destino : '/viajes', self.location.origin);
  event.waitUntil(self.clients.openWindow(url.href));
});
