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
import { FormsModule } from '@angular/forms';

@NgModule({
  declarations: [App, Inicio, Footer, Menu, Eventos, CrearEvento],
  imports: [BrowserModule, AppRoutingModule,FormsModule],
  providers: [ServiceEventos],
  bootstrap: [App],
})
export class AppModule {}
