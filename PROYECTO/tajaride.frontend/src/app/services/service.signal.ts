import { Injectable, signal } from '@angular/core';

@Injectable({
    providedIn: 'root'
})
export class ServiceSignal {
    public usuario = signal('');
}