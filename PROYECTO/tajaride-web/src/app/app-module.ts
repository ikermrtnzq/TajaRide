import { NgModule } from '@angular/core';
import { BrowserModule } from '@angular/platform-browser';
import { AppRoutingModule } from './app-routing-module';
import { App } from './app';
import { Inicio } from './components/inicio/inicio';
import { Footer } from './components/footer/footer';
import { Menu } from './components/menu/menu';
import { Eventos } from './components/eventos/eventos';

@NgModule({
  declarations: [App, Inicio, Footer, Menu, Eventos],
  imports: [BrowserModule, AppRoutingModule],
  providers: [],
  bootstrap: [App],
})
export class AppModule {}