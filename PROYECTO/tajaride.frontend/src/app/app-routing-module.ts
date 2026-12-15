import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { Inicio } from './components/inicio/inicio';
import { Eventos } from './components/eventos/eventos';
import { CrearEvento } from './components/crear-evento/crear-evento';
import { Login } from './components/login/login';
import { Perfil } from './components/perfil/perfil';
import { Viajes } from './components/viajes/viajes';
import { ComoFunciona } from './components/como-funciona/como-funciona';

const routes: Routes = [
  { path: '', component: Login },
  { path: 'inicio', component: Inicio },
  { path: 'eventos', component: Eventos },
  { path: 'viajes', component: Viajes },
  {path: 'crear-evento',component: CrearEvento},
  {path: 'perfil',component: Perfil},
  {path: 'como-funciona',component: ComoFunciona}

];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}
