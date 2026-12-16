import {
  AfterViewInit, Component, ElementRef, EventEmitter, Input, OnChanges,
  OnDestroy, Output, ViewChild, signal
} from '@angular/core';
import type * as Leaflet from 'leaflet';
import { Coordenadas, Solicitud } from '../../models/Viaje';

export const TAJAMAR = {
  latitud: 40.396985,
  longitud: -3.6499016,
  puntoEncuentro: 'Colegio Tajamar, Calle Pío Felipe, 12'
} as const;

@Component({
  selector: 'app-mapa-recogidas',
  standalone: false,
  templateUrl: './mapa-recogidas.html',
  styleUrl: './mapa-recogidas.css'
})
export class MapaRecogidas implements AfterViewInit, OnChanges, OnDestroy {
  @ViewChild('mapa') contenedor!: ElementRef<HTMLDivElement>;
  @Input() solicitudes: Solicitud[] = [];
  @Input() editable = false;
  @Input() inicial: Coordenadas | null = null;
  @Output() seleccion = new EventEmitter<Coordenadas>();

  readonly error = signal('');
  readonly buscando = signal(false);
  readonly listo = signal(false);
  private L!: typeof Leaflet;
  private mapa?: Leaflet.Map;
  private grupo?: Leaflet.LayerGroup;
  private marcador?: Leaflet.Marker;
  private observador?: ResizeObserver;
  private destruido = false;
  private ultimaVista = '';
  private revision = 0;

  async ngAfterViewInit() {
    try {
      const leaflet = await import('leaflet');
      this.L = (leaflet as { default?: typeof Leaflet }).default ?? leaflet;
      if (this.destruido) return;
      const nodo = this.contenedor.nativeElement;
      const mapa = this.mapa = this.L.map(nodo, { zoomAnimation: false, trackResize: false });
      this.L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
        maxZoom: 19,
        attribution: '&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a>'
      }).addTo(mapa);
      this.grupo = this.L.layerGroup().addTo(mapa);
      if (this.editable) {
        mapa.on('click', e => this.elegir(e.latlng));
        const punto = this.inicial ?? TAJAMAR;
        this.elegir(this.L.latLng(punto.latitud, punto.longitud), true, false);
      }
      this.observador = new ResizeObserver(() => {
        if (this.destruido) return;
        mapa.invalidateSize({ animate: false });
        this.dibujar();
      });
      this.observador.observe(nodo);
      this.dibujar();
      this.listo.set(true);
    } catch {
      this.error.set('No se pudo cargar el mapa. Vuelve a abrir el viaje.');
    }
  }

  ngOnChanges() {
    this.dibujar();
  }

  private icono(color: string) {
    return this.L.divIcon({
      className: 'marca-recogida',
      html: '<i class="bi bi-geo-alt-fill" style="color:' + color +
        ';font-size:36px;line-height:1;filter:drop-shadow(0 1px 2px white)"></i>',
      iconSize: [36, 36], iconAnchor: [18, 36], popupAnchor: [0, -34]
    });
  }

  private dibujar() {
    if (!this.mapa || !this.grupo || this.editable || !this.mapa.getSize().x) return;
    const puntos = this.solicitudes.filter(s => s.punto);
    const vista = JSON.stringify(puntos);
    if (vista === this.ultimaVista) return;
    this.ultimaVista = vista;
    this.grupo.clearLayers();
    const limites = this.L.latLngBounds([]);
    for (const s of puntos) {
      const p = s.punto!;
      const color = s.estadoSolicitud === 'ACEPTADA' ? '#15803d'
        : p.propuestoPor === 'CONDUCTOR' ? '#2563eb' : '#dc6803';
      const texto = document.createElement('span');
      texto.textContent = [s.nombre, p.horaRecogida?.slice(0, 5), p.puntoEncuentro]
        .filter(Boolean).join(' · ');
      const posicion = this.L.latLng(p.latitud, p.longitud);
      limites.extend(posicion);
      this.L.marker(posicion, { icon: this.icono(color), title: texto.textContent })
        .bindPopup(texto).addTo(this.grupo);
    }
    if (limites.isValid()) {
      this.mapa.fitBounds(limites, { padding: [42, 42], maxZoom: 16, animate: false });
    } else {
      this.mapa.setView([TAJAMAR.latitud, TAJAMAR.longitud], 17);
    }
  }

  private elegir(posicion: Leaflet.LatLng, centrar = false, emitir = true) {
    if (!this.mapa) return;
    this.revision++;
    this.error.set('');
    const lugar = posicion.wrap();
    if (!this.marcador) {
      this.marcador = this.L.marker(lugar, {
        draggable: true, icon: this.icono('#2563eb'), title: 'Ajustar recogida'
      }).addTo(this.mapa);
      this.marcador.on('dragend', () => this.elegir(this.marcador!.getLatLng()));
    } else {
      this.marcador.setLatLng(lugar);
    }
    if (centrar) this.mapa.setView(lugar, 17, { animate: false });
    if (!emitir) return;
    this.seleccion.emit({
      latitud: +lugar.lat.toFixed(6), longitud: +lugar.lng.toFixed(6)
    });
  }

  localizar() {
    const revision = this.revision;
    const fallo = (e?: GeolocationPositionError) => {
      this.buscando.set(false);
      if (this.destruido || revision !== this.revision) return;
      const motivo = e?.code === 1 ? 'Permiso de ubicación denegado.'
        : e?.code === 3 ? 'Se agotó el tiempo de espera.'
        : 'Ubicación no disponible. Comprueba el GPS.';
      this.error.set(motivo + ' Puedes elegir el punto en el mapa.');
    };
    if (!navigator.geolocation) return fallo();
    this.error.set('');
    this.buscando.set(true);
    navigator.geolocation.getCurrentPosition(({ coords }) => {
      this.buscando.set(false);
      if (!this.destruido && revision === this.revision)
        this.elegir(this.L.latLng(coords.latitude, coords.longitude), true);
    }, fallo, { timeout: 12000, enableHighAccuracy: true, maximumAge: 0 });
  }

  ngOnDestroy() {
    this.destruido = true;
    this.observador?.disconnect();
    this.mapa?.remove();
  }
}
