import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { Inicio } from './components/inicio/inicio';
import { Eventos } from './components/eventos/eventos';
import { CrearEvento } from './components/crear-evento/crear-evento';

const routes: Routes = [
  { path: '', component: Inicio },
  { path: 'eventos', component: Eventos },
  {path: 'crear-evento',component: CrearEvento},
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}