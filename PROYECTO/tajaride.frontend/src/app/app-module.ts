import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing-module';
import { App } from './app';
import { Inicio } from './components/inicio/inicio';
import { Footer } from './components/footer/footer';
import { Menu } from './components/menu/menu';
import { Eventos } from './components/eventos/eventos';
import { ServiceEventos } from './services/eventos.service';
import { CrearEvento } from './components/crear-evento/crear-evento';
import { ServiceViajes } from './services/viajes.service';
import { provideHttpClient } from '@angular/common/http';
import { FormsModule } from '@angular/forms';
import { HttpClientModule } from '@angular/common/http';
import { ListaGrupos } from './components/lista-grupos/lista-grupos';
import { DetalleGrupo } from './components/detalle-grupo/detalle-grupo';
import { GruposService } from './services/grupos.service';
import { SesionUsuarioService } from './services/sesion-usuario.service';

@NgModule({
  declarations: [App, Inicio, Footer, Menu, Eventos, CrearEvento, ListaGrupos, DetalleGrupo],
  imports: [BrowserModule, AppRoutingModule, FormsModule, HttpClientModule],
  providers: [ServiceEventos, GruposService, SesionUsuarioService],
import { Login } from './components/login/login';
import { AuthService } from './services/auth.service';
import { Perfil } from './components/perfil/perfil';
import { Viajes } from './components/viajes/viajes';
import { ComoFunciona } from './components/como-funciona/como-funciona';

@NgModule({
  declarations: [
    App,
    Inicio,
    Footer,
    Menu,
    Eventos,
    CrearEvento,
    Login,
    Perfil,
    Viajes,
    ComoFunciona,
  ],
  imports: [BrowserModule, AppRoutingModule, FormsModule],
  providers: [ServiceEventos, AuthService, ServiceViajes, provideHttpClient()],
  bootstrap: [App],
})
export class AppModule {}
