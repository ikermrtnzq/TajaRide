import { ChangeDetectorRef, Component, ElementRef, OnInit, PendingTasks, ViewChild, inject } from '@angular/core';
import { Institucional, SesionUsuarioService } from '../../services/sesion-usuario.service';
import { DatosPerfil, PerfilService, Resumen } from '../../services/perfil.service';

type Seccion = 'perfil' | 'preferencias' | 'avisos' | 'visibilidad';

@Component({
  selector: 'app-perfil',
  standalone: false,
  templateUrl: './perfil.html',
  styleUrl: './perfil.css'
})
export class Perfil implements OnInit {
  private pendientes = inject(PendingTasks);
  private sesion = inject(SesionUsuarioService);
  private api = inject(PerfilService);
  private cdr = inject(ChangeDetectorRef);
  @ViewChild('modal') modal!: ElementRef<HTMLDialogElement>;

  usuario?: Institucional;
  datos?: Resumen;
  borrador!: DatosPerfil;
  seccion: Seccion = 'perfil';
  error = '';
  aviso = '';
  guardando = false;
  foto?: File;
  quitar = false;
  previa = '';
  imagenFallida = '';
  readonly titulos = {
    perfil: 'Editar perfil', preferencias: 'Preferencias de viaje',
    avisos: 'Notificaciones', visibilidad: 'Privacidad'
  };
  readonly opciones = [
    { valor: 1, icono: 'music-note-beamed', texto: 'Música' },
    { valor: 2, icono: 'chat', texto: 'Me gusta conversar' },
    { valor: 4, icono: 'volume-mute', texto: 'Prefiero viajar en silencio' },
    { valor: 8, icono: 'ban', texto: 'Sin humo' },
    { valor: 16, icono: 'snow', texto: 'Aire acondicionado' },
    { valor: 32, icono: 'suitcase-lg', texto: 'Espacio para equipaje' }
  ];
  readonly ajustes = {
    avisos: ['Solicitudes de plaza e invitaciones', 'Aceptaciones y rechazos', 'Cancelaciones y retiradas',
      'Propuestas de recogida', 'Mensajes del chat y del viaje', 'Plazas en lista de espera'],
    visibilidad: ['Fotografía', 'Localidad habitual', 'Preferencias de viaje', 'Descripción personal']
  };

  get rol() { return this.usuario?.role || sessionStorage.getItem('role'); }
  get iniciales() {
    return ((this.usuario?.nombre?.trim()[0] || '') + (this.usuario?.apellidos?.trim()[0] || '')).toUpperCase();
  }
  get imagen() {
    const url = this.datos?.perfil.foto || this.usuario?.imagen;
    return url === this.imagenFallida ? '' : url;
  }

  async ngOnInit() {
    const finalizar = this.pendientes.add();
    this.error = '';
    try {
      const [usuario, datos] = await Promise.all([this.sesion.obtenerPerfil(), this.api.obtener()]);
      if (Number(usuario.idUsuario) !== datos.perfil.idUsuario) throw new Error();
      this.usuario = usuario;
      this.datos = datos;
    } catch {
      this.error = 'No se pudo cargar tu perfil. Comprueba tu sesión y vuelve a intentarlo.';
    } finally {
      this.cdr.markForCheck();
      finalizar();
    }
  }

  abrir(seccion: Seccion) {
    this.seccion = seccion;
    this.borrador = { ...this.datos!.perfil };
    this.error = this.aviso = '';
    this.quitar = false;
    this.foto = undefined;
    this.previa = this.imagen || '';
    this.cdr.detectChanges();
    this.modal.nativeElement.showModal();
  }

  activo(valor: number, opcion: number) { return !!(valor & opcion); }

  alternar(campo: Exclude<Seccion, 'perfil'>, valor: number) {
    if (campo === 'preferencias' && (valor === 2 || valor === 4)) {
      this.borrador.preferencias &= ~(6 ^ valor);
    }
    this.borrador[campo] ^= valor;
  }

  seleccionar(input: HTMLInputElement) {
    const archivo = input.files?.[0];
    input.value = '';
    if (!archivo) return;
    if (!['image/jpeg', 'image/png'].includes(archivo.type) || archivo.size > 2097152) {
      this.error = 'Selecciona un JPG o PNG de hasta 2 MB.';
      return;
    }
    const lector = new FileReader();
    lector.onload = () => {
      if (this.foto !== archivo) return;
      this.previa = String(lector.result);
      this.cdr.markForCheck();
    };
    lector.onerror = () => { this.error = 'No se pudo leer la foto.'; this.cdr.markForCheck(); };
    this.foto = archivo;
    this.quitar = false;
    this.error = '';
    lector.readAsDataURL(archivo);
  }

  restaurar() {
    this.foto = undefined;
    this.quitar = true;
    this.previa = this.usuario?.imagen || '';
    this.error = '';
  }

  async guardar() {
    if (this.guardando) return;
    this.guardando = true;
    this.error = '';
    try {
      this.datos!.perfil = await this.api.guardar(this.borrador, this.foto, this.quitar);
      this.modal.nativeElement.close();
      this.aviso = 'Cambios guardados correctamente.';
    } catch (e: any) {
      this.error = typeof e.error === 'string' && e.status === 400 ? e.error : 'No se pudieron guardar los cambios. Inténtalo de nuevo.';
    } finally {
      this.guardando = false;
      this.cdr.markForCheck();
    }
  }
}
