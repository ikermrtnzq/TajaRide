import { Component } from '@angular/core';

@Component({
  selector: 'app-menu',
  standalone: false,
  styleUrl: './menu.css',
  templateUrl: './menu.html',
})
export class Menu {
  menuAbierto = false;
}
