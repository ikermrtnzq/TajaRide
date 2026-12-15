import { Component, inject } from '@angular/core';
import { isActive, Router } from '@angular/router';

@Component({
  selector: 'app-root',
  templateUrl: './app.html',
  standalone: false,
  styleUrl: './app.css'
})
export class App {
  readonly enLogin = isActive('/', inject(Router), { paths: 'exact' });
}
