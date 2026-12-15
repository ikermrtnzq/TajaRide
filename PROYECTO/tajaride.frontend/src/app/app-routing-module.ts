import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { Inicio } from './components/inicio/inicio';
import { Eventos } from './components/eventos/eventos';
import { CrearEvento } from './components/crear-evento/crear-evento';
import { ListaGrupos } from './components/lista-grupos/lista-grupos';
import { DetalleGrupo } from './components/detalle-grupo/detalle-grupo';

const routes: Routes = [
  { path: '', component: Inicio },
  { path: 'eventos', component: Eventos },
  { path: 'crear-evento', component: CrearEvento },
  { path: 'grupos', component: ListaGrupos },
  { path: 'grupos-evento/:idEvento', component: ListaGrupos },
  { path: 'detalle-grupo/:idGrupo', component: DetalleGrupo },
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}