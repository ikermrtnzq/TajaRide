import { NgModule } from '@angular/core';
import { RouterModule, Routes } from '@angular/router';
import { Inicio } from './components/inicio/inicio';
import { Eventos } from './components/eventos/eventos';

const routes: Routes = [
  { path: '', component: Inicio },
  { path: 'eventos', component: Eventos }
];

@NgModule({
  imports: [RouterModule.forRoot(routes)],
  exports: [RouterModule]
})
export class AppRoutingModule {}