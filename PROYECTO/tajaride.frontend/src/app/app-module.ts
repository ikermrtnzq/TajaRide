import { Notificaciones } from './components/notificaciones/notificaciones';
import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing-module';
import { App } from './app';

import { FormsModule } from '@angular/forms';
import { provideHttpClient } from '@angular/common/http';

// Componentes
import { Inicio } from './components/inicio/inicio';
import { Footer } from './components/footer/footer';
import { Menu } from './components/menu/menu';
import { Eventos } from './components/eventos/eventos';
import { CrearEvento } from './components/crear-evento/crear-evento';
import { MapaRecogidas } from './components/mapa-recogidas/mapa-recogidas';
import { EditorRecogida } from './components/editor-recogida/editor-recogida';
import { ListaGrupos } from './components/lista-grupos/lista-grupos';
import { DetalleGrupo } from './components/detalle-grupo/detalle-grupo';
import { Login } from './components/login/login';
import { Perfil } from './components/perfil/perfil';
import { Viajes } from './components/viajes/viajes';
import { ComoFunciona } from './components/como-funciona/como-funciona';

// Servicios
import { ServiceEventos } from './services/eventos.service';
import { ServiceViajes } from './services/viajes.service';
import { GruposService } from './services/grupos.service';
import { SesionUsuarioService } from './services/sesion-usuario.service';
import { AuthService } from './services/auth.service';

@NgModule({
  declarations: [
    App,
    Inicio,
    Footer,
    Menu,
    Notificaciones,
    Eventos,
    CrearEvento,
    ListaGrupos,
    DetalleGrupo,
    Login,
    Perfil,
    Viajes,
    MapaRecogidas,
    EditorRecogida,
    ComoFunciona
  ],
  imports: [
    BrowserModule,
    AppRoutingModule,
    FormsModule
  ],
  providers: [
    ServiceEventos,
    ServiceViajes,
    GruposService,
    SesionUsuarioService,
    AuthService,
    provideHttpClient()
  ],
  bootstrap: [App]
})
export class AppModule {}
